# Hướng dẫn triển khai Documentation Site lên Vercel

## Yêu cầu
- Tài khoản Vercel (https://vercel.com)
- Node.js (không bắt buộc, có thể deploy qua Vercel CLI hoặc web UI)

## Cách 1: Deploy qua Vercel Web UI (Khuyên dùng)

1. Truy cập https://vercel.com/new
2. Import repository GitHub (hoặc kéo thả thư mục)
3. Cấu hình:
   - **Framework Preset:** Other
   - **Root Directory:** `docs/project-audit-site` (nếu deploy từ GitHub repo)
   - **Build Command:** để trống
   - **Output Directory:** để trống (mặc định `.`)
4. Nhấn **Deploy**

## Cách 2: Deploy bằng Vercel CLI

```bash
# Cài đặt Vercel CLI
npm install -g vercel

# Đăng nhập
vercel login

# Deploy
cd docs/project-audit-site
vercel --prod
```

## Cách 3: Deploy kéo thả (Drag & Drop)

1. Vào https://vercel.com/new
2. Chọn "Import" → "Deploy without Git"
3. Kéo thả thư mục `docs/project-audit-site` vào
4. Vercel tự động nhận diện dạng Static HTML
5. Nhấn **Deploy**

## Kiểm tra sau deploy

- URL sẽ có dạng: `https://emr-system-audit.vercel.app`
- Mở trình duyệt và kiểm tra tất cả sections
- Thử chức năng tìm kiếm (Search box)
- Kiểm tra responsive (mobile/desktop)

## Cấu trúc thư mục

```
docs/project-audit-site/
├── index.html           # Trang chính (tự chứa toàn bộ nội dung)
├── vercel.json          # Cấu hình Vercel
├── README_DEPLOY_VERCEL.md  # File này
└── assets/              # Tài nguyên (CSS, JS inline trong index.html)
```

## Lưu ý

- **Không cần build command** — site là static HTML thuần
- **Hoạt động offline** — mở index.html trực tiếp bằng trình duyệt
- **Không phụ thuộc API bên ngoài** — tất cả nội dung được nhúng sẵn
- Font Inter được tải từ Google Fonts (có fallback system font)
