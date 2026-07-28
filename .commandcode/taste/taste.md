# Workflow
- Create a plan file before implementation when user asks for plans (e.g., "lên plan đi"). Confidence: 0.80
- After completing SSH/remote work, always pull code and trained models back to local. Confidence: 0.85
- When user says "tiếp tục đi", continue with the next planned step without re-asking. Confidence: 0.85
- When user cancels SSH or training, check whether work is done before proceeding. Confidence: 0.75

# Documentation
- README and project documentation should be written in Vietnamese. Confidence: 0.90
- When user requests a README, include: project overview, detailed features, permissions, workflow, AI locations/capabilities/training, and how to use each AI. Confidence: 0.80
- Track all changes made throughout the project session when requested ("thêm phần đã chỉnh gì từ đầu đến giờ"). Confidence: 0.75

# Paper Writing (Springer LNCS)
See [paper-writing-(springer-lncs)/taste.md](paper-writing-(springer-lncs)/taste.md)
# Paper Structure (from user's checklist criteria)
See [paper-structure-(from-user's-checklist-criteria)/taste.md](paper-structure-(from-user's-checklist-criteria)/taste.md)
# Communication
- Respond in Vietnamese when user writes in Vietnamese. Confidence: 0.95
- Be concise but provide enough detail for the user to verify work. Confidence: 0.80
- When unsure about citations or references, ask the user explicitly to verify. Confidence: 0.80
- When user provides images, reference them and address what's visible. Confidence: 0.75
