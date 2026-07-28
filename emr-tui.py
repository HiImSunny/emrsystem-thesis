#!/usr/bin/env python
"""
EMRSystem Terminal UI -- runs ASP.NET Web + Flask AI side by side.
Keyboard shortcuts:
  Tab / Left/Right  -- switch focus between panes
  r                 -- restart the focused service
  z                 -- toggle zoom (full-screen the focused pane)
  c                 -- copy last ~50 lines of focused pane to clipboard
  q / Ctrl+C        -- quit (stops both services)
Tip: Hold Shift while selecting with mouse to use terminal native selection.
"""

import asyncio
import os
import sys
from pathlib import Path

from textual import work
from textual.app import App, ComposeResult
from textual.binding import Binding
from textual.containers import Horizontal, Vertical
from textual.widgets import Footer, Header, RichLog, Static
import pyperclip

PROJECT_ROOT = Path(__file__).resolve().parent
WEB_PROJECT = str(PROJECT_ROOT / "src" / "EMRSystem.Web" / "EMRSystem.Web.csproj")
AI_DIR = str(PROJECT_ROOT / "src" / "EMRSystem.AI")

AES_KEY = os.environ.get("AES_ENCRYPTION_KEY", "<REDACTED_AES_ENCRYPTION_KEY>")


def find_python() -> str:
    candidates = [
        str(Path(AI_DIR) / "venv" / "Scripts" / "python.exe"),
        str(Path(AI_DIR) / "venv" / "bin" / "python"),
        sys.executable,
    ]
    for c in candidates:
        if os.path.isfile(c):
            return c
    return "python"


class ServicePane(Vertical):
    def __init__(self, label: str, **kwargs):
        super().__init__(**kwargs)
        self.label = label

    def compose(self) -> ComposeResult:
        yield Static(f" {self.label} ", classes="pane-title")
        yield RichLog(highlight=True, markup=True, max_lines=5000, wrap=True)


class EMRTui(App):
    CSS = """
    Screen {
        background: #0f1117;
    }
    Header {
        background: #1a1d2e;
        color: #e0e0e0;
    }
    Footer {
        background: #1a1d2e;
        color: #888;
    }
    .pane-title {
        background: #252838;
        color: #10D981;
        text-style: bold;
        padding: 0 1;
        height: 1;
    }
    .pane-title.focused {
        background: #2d3359;
        color: #ffffff;
    }
    RichLog {
        background: #0a0b10;
        color: #c9d1d9;
        border: solid #252838;
    }
    RichLog:focus-within {
        border: solid #10D981;
    }
    #web-pane .pane-title { color: #60a5fa; }
    #web-pane .pane-title.focused { background: #1e3a5f; }
    #ai-pane .pane-title { color: #f59e0b; }
    #ai-pane .pane-title.focused { background: #3d2e0a; }
    """

    BINDINGS = [
        Binding("q", "quit", "Quit", priority=True),
        Binding("r", "restart", "Restart"),
        Binding("z", "zoom_toggle", "Zoom"),
        Binding("c", "copy_visible", "Copy"),
        Binding("left", "focus_previous", "Prev", show=False),
        Binding("right", "focus_next", "Next", show=False),
    ]

    def __init__(self):
        super().__init__()
        self.web_proc = None
        self.ai_proc = None
        self.zoomed_pane = None

    def compose(self) -> ComposeResult:
        yield Header(show_clock=True, name="EMRSystem")
        with Horizontal(id="main-split"):
            yield ServicePane("[Web] ASP.NET  :5174", id="web-pane")
            yield ServicePane("[AI]  Flask    :5000", id="ai-pane")
        yield Footer()

    def update_title_styles(self):
        for pane_id in ("web-pane", "ai-pane"):
            title = self.query_one(f"#{pane_id} .pane-title", Static)
            log = self.query_one(f"#{pane_id} RichLog", RichLog)
            if log.has_focus:
                title.add_class("focused")
            else:
                title.remove_class("focused")

    def on_mount(self) -> None:
        self.set_interval(0.15, self.update_title_styles)
        self.start_services()

    def on_focus(self) -> None:
        self.update_title_styles()

    def action_zoom_toggle(self) -> None:
        web_pane = self.query_one("#web-pane", ServicePane)
        ai_pane = self.query_one("#ai-pane", ServicePane)
        if self.zoomed_pane is None:
            focused = self.focused
            web_log = self.query_one("#web-pane RichLog", RichLog)
            focused_in_web = focused is not None and web_pane in focused.ancestors
            if focused is web_pane or web_log.has_focus or focused_in_web:
                ai_pane.display = False
                self.zoomed_pane = "web"
                web_log.focus()
            else:
                web_pane.display = False
                self.zoomed_pane = "ai"
                self.query_one("#ai-pane RichLog", RichLog).focus()
        else:
            web_pane.display = True
            ai_pane.display = True
            self.zoomed_pane = None

    def action_restart(self) -> None:
        web_log = self.query_one("#web-pane RichLog", RichLog)
        ai_log = self.query_one("#ai-pane RichLog", RichLog)
        if web_log.has_focus:
            self.restart_web()
        elif ai_log.has_focus:
            self.restart_ai()

    @work(exclusive=True)
    async def restart_web(self) -> None:
        log = self.query_one("#web-pane RichLog", RichLog)
        log.write("\n[yellow]--- Restarting ASP.NET... ---[/]\n")
        if self.web_proc and self.web_proc.returncode is None:
            self.web_proc.terminate()
            try:
                await asyncio.wait_for(self.web_proc.wait(), timeout=5)
            except asyncio.TimeoutError:
                self.web_proc.kill()
                await self.web_proc.wait()
        self.launch_web(log)

    @work(exclusive=True)
    async def restart_ai(self) -> None:
        log = self.query_one("#ai-pane RichLog", RichLog)
        log.write("\n[yellow]--- Restarting Flask AI... ---[/]\n")
        if self.ai_proc and self.ai_proc.returncode is None:
            self.ai_proc.terminate()
            try:
                await asyncio.wait_for(self.ai_proc.wait(), timeout=5)
            except asyncio.TimeoutError:
                self.ai_proc.kill()
                await self.ai_proc.wait()
        self.launch_ai(log)

    def start_services(self) -> None:
        self.launch_web(self.query_one("#web-pane RichLog", RichLog))
        self.launch_ai(self.query_one("#ai-pane RichLog", RichLog))

    @staticmethod
    def _kill_port(port: int) -> None:
        """Kill any process listening on the given port."""
        import subprocess
        try:
            result = subprocess.run(
                ["netstat", "-ano"], capture_output=True, text=True, timeout=5
            )
            for line in result.stdout.splitlines():
                parts = line.strip().split()
                if len(parts) >= 5 and f":{port}" in parts[1]:
                    pid = parts[4]
                    subprocess.run(
                        ["taskkill", "/F", "/PID", pid],
                        capture_output=True, text=True, timeout=3,
                    )
        except Exception:
            pass

    @work
    async def launch_web(self, log: RichLog) -> None:
        import subprocess
        self._kill_port(5174)
        env = os.environ.copy()
        env["AES_ENCRYPTION_KEY"] = AES_KEY
        log.write("[cyan]Starting ASP.NET Core on http://localhost:5174 ...[/]\n")
        try:
            self.web_proc = await asyncio.create_subprocess_exec(
                "dotnet", "run", "--project", WEB_PROJECT,
                "--launch-profile", "http",
                stdout=asyncio.subprocess.PIPE,
                stderr=asyncio.subprocess.STDOUT,
                env=env,
                creationflags=0x08000000 if sys.platform == "win32" else 0,
            )
            self.stream_output(self.web_proc, log)
        except Exception as e:
            log.write(f"[red]FAILED to start ASP.NET: {e}[/]")

    @work
    async def launch_ai(self, log: RichLog) -> None:
        self._kill_port(5000)
        python_exe = find_python()
        log.write(f"[cyan]Starting Flask AI on http://localhost:5000 ...[/]\n")
        try:
            self.ai_proc = await asyncio.create_subprocess_exec(
                python_exe, "app.py",
                stdout=asyncio.subprocess.PIPE,
                stderr=asyncio.subprocess.STDOUT,
                cwd=AI_DIR,
            )
            self.stream_output(self.ai_proc, log)
        except Exception as e:
            log.write(f"[red]FAILED to start AI service: {e}[/]")

    @work
    async def stream_output(self, proc, log: RichLog) -> None:
        if not proc.stdout:
            return
        try:
            while True:
                line = await proc.stdout.readline()
                if not line:
                    break
                text = line.decode("utf-8", errors="replace").rstrip("\n\r")
                log.write(text)
        except asyncio.CancelledError:
            pass
        except Exception:
            pass

    def action_copy_visible(self) -> None:
        '''Copy the last ~50 lines of the focused pane to clipboard.'''
        web_log = self.query_one("#web-pane RichLog", RichLog)
        ai_log = self.query_one("#ai-pane RichLog", RichLog)
        if web_log.has_focus:
            log = web_log
            label = '[Web]'
        elif ai_log.has_focus:
            log = ai_log
            label = '[AI]'
        else:
            return
        lines = log.lines[-50:]
        text = '[EMR ' + label + ']' + chr(10) + (''.join(line.text + chr(10) for line in lines))
        try:
            pyperclip.copy(text)
        except Exception:
            pass
        self.notify(f'Copied {len(lines)} lines from {label} pane', timeout=2)

    def action_quit(self) -> None:
        self._stop_procs()
        self.exit()

    async def _on_exit_app(self) -> None:
        self._stop_procs()

    def _stop_procs(self) -> None:
        for proc in (self.web_proc, self.ai_proc):
            if proc and proc.returncode is None:
                try:
                    proc.terminate()
                except Exception:
                    pass


if __name__ == "__main__":
    app = EMRTui()
    app.run()