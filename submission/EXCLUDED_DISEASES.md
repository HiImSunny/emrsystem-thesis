# Excluded Diseases from `PB3002/ViMedical_Disease` (50 Diseases, 1,000 Narratives)

The `PB3002/ViMedical_Disease` corpus contains 12,060 patient narratives across 603 disease labels.
Of these, 553 disease labels map unambiguously to 327 distinct 3-character ICD-10 codes in
Decision 4469/QD-BYT (11,060 narratives before exact deduplication; 10,546 distinct narratives across
552 diseases after exact deduplication, with 1 code `C71` having its sole post-dedupe narrative assigned to test).
The remaining 50 disease labels (20 narratives each; 1,000 narratives total) are non-specific symptom
descriptors, staging modifiers, or labels without an unambiguous single 3-character code in
`disease_to_icd_dictionary.json` and were excluded prior to deduplication and splitting.

| # | Disease Label (`ViMedical_Disease`) | Narratives Excluded |
|---:|---|---:|
| 1 | Băng Huyết Sau Sinh | 20 |
| 2 | Bướu Cổ Lành Tính | 20 |
| 3 | Bướu Giáp Keo | 20 |
| 4 | Bế Sản Dịch | 20 |
| 5 | Bệnh Mù Màu | 20 |
| 6 | Chóng Mặt Khi Nằm Xuống Giường | 20 |
| 7 | Chướng Bụng Đầy Hơi | 20 |
| 8 | Cúm A H5N1 | 20 |
| 9 | Dây Rốn Bám Màng | 20 |
| 10 | HPV | 20 |
| 11 | Hiếm Muộn | 20 |
| 12 | Hạt Xơ Dây Thanh Quảng | 20 |
| 13 | Insulinoma | 20 |
| 14 | Lỵ Amip | 20 |
| 15 | Mô Vú Dày Đặc | 20 |
| 16 | Mất Cân Bằng Nội Tiết Tố | 20 |
| 17 | Mụn Bọc | 20 |
| 18 | Mụn Cám | 20 |
| 19 | Mụn Cóc Ở Tay | 20 |
| 20 | Nhau Bám Thấp | 20 |
| 21 | Omicron Tàng Hình | 20 |
| 22 | Phát Ban Ở Ngực | 20 |
| 23 | Phế Cầu Khuẩn | 20 |
| 24 | Rau Bám Mép | 20 |
| 25 | Sa Tạng Chậu | 20 |
| 26 | Suy Giảm Testosterone | 20 |
| 27 | Són Tiểu | 20 |
| 28 | Sùi Mào Gà | 20 |
| 29 | Sùi Mào Gà Ở Nữ | 20 |
| 30 | Sốt Siêu Vi | 20 |
| 31 | Thay Đổi Sợi Bọc Tuyến Vú | 20 |
| 32 | Tim Đập Nhanh | 20 |
| 33 | Tinh Trùng Yếu | 20 |
| 34 | Tiểu Đêm | 20 |
| 35 | Tái Cực Sớm | 20 |
| 36 | Tê Bì Chân Tay | 20 |
| 37 | Tăng Men Gan | 20 |
| 38 | Tắc Tia Sữa Sau Sinh | 20 |
| 39 | Ung Thư Dạ Dày Di Căn | 20 |
| 40 | Ung Thư Dạ Dày Giai Đoạn Cuối | 20 |
| 41 | Ung Thư Vòm Họng | 20 |
| 42 | Ung Thư Vòm Họng Giai Đoạn 0 | 20 |
| 43 | Ung Thư Vòm Họng Giai Đoạn Đầu | 20 |
| 44 | Ung Thư Vú Giai Đoạn 0 | 20 |
| 45 | Viêm Thận Lupus | 20 |
| 46 | Vỡ Túi Ngực | 20 |
| 47 | Xuất Tinh Ngược Dòng | 20 |
| 48 | Ăn Không Tiêu | 20 |
| 49 | Đau Cổ Tay Sau Sinh | 20 |
| 50 | Đĩa Đệm Mất Nước | 20 |
