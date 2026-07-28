# Kết quả Đánh giá Chatbot AI - So sánh Pipeline

**Ngày:** 05/07/2026 18:58
**Dataset:** hungsvdut2k2/vietnamese-medical-chat-data (HuggingFace)
**Provider:** Gemini (gemini-3.1-flash-lite, gemini_only)
**Số câu hỏi:** 30

## Bảng So sánh

| Chỉ số | RAG + LLM (Tiêu chuẩn) | RAG + ViHealthBERT + LLM (Mới) |
|--------|------------------------|-------------------------------|
| Tỉ lệ thành công | 100.0% | 100.0% |
| Thời gian TB (ms) | 7235.5 | 7030.5 |
| Thời gian nhanh nhất (ms) | 6069.2 | 6293.6 |
| Thời gian chậm nhất (ms) | 20849.3 | 11133.5 |
| Độ dài TB phản hồi (ký tự) | 1804.2 | 1779.5 |
| Chứa thuật ngữ y khoa | 100.0% | 100.0% |
| Chứa disclaimer | 100.0% | 100.0% |

## Câu hỏi Mẫu & Phản hồi

### Q01: Tôi muốn hỏi về Ciclopirox Topical. Có bất kỳ mối lo ngại nào về an toàn hoặc biện pháp phòng ngừa đ

**RAG + LLM:** Chào bác sĩ, dưới đây là thông tin chuyên môn về **Ciclopirox (dạng dùng tại chỗ)** để bác sĩ tham khảo trong thực hành lâm sàng:

### 1. Chỉ định và Cơ chế
*   **Chỉ định:** Điều trị nấm da (tinea pedis, tinea cruris, tinea corporis), nấm Candida da và nấm móng (onychomycosis).
*   **Cơ chế:** Ức chế sự vận chuyển các tiền chất thiết yếu vào tế bào nấm, làm thay đổi màng tế bào nấm.

### 2. Các lưu ý về an toàn và biện pháp phòng ngừa
*   **Phản ứng tại chỗ:** Tác dụng phụ thường gặp nhất là kí

**ViHealthBERT + LLM:** Dưới đây là tổng hợp kết quả phân tích từ hệ thống ViHealthBERT dựa trên dữ liệu đầu vào:

### 1. Phân tích nhóm lâm sàng
*   **Nhóm lâm sàng:** Khác
*   **Độ tin cậy của nhóm:** Thấp (0.4543)

### 2. Các mã ICD-10 gợi ý (Dựa trên độ tương đồng)
Hệ thống ghi nhận các mã ICD-10 có độ tương đồng cao nhất với dữ liệu phân tích:
*   **I10:** Tăng huyết áp vô căn (nguyên phát) (Độ tương đồng: 0.8336)
*   **N06:** Protein niệu đơn độc với thay đổi hình thái không xác định (Độ tương đồng: 0.8281)
*   *

---

### Q02: Tôi có một câu hỏi về DHEA. Có bất kỳ mối lo ngại nào về an toàn hoặc biện pháp phòng ngừa đặc biệt 

**RAG + LLM:** Chào bác sĩ, dưới đây là các thông tin chuyên môn về an toàn và thận trọng khi sử dụng **DHEA (Dehydroepiandrosterone)**:

### 1. Cơ chế và Bản chất
DHEA là một tiền hormone steroid nội sinh, đóng vai trò là tiền chất của cả androgen và estrogen. Việc bổ sung ngoại sinh có thể gây ra những thay đổi đáng kể về nội tiết.

### 2. Các mối lo ngại về an toàn (Safety Concerns)
*   **Tác động lên các bệnh lý phụ thuộc hormone:** DHEA có thể làm tăng nồng độ testosterone và estrogen, do đó **chống chỉ đ

**ViHealthBERT + LLM:** Chào bác sĩ, dưới đây là tổng hợp kết quả phân tích từ hệ thống ViHealthBERT dựa trên dữ liệu đầu vào:

### 1. Phân tích nhóm lâm sàng
*   **Nhóm triệu chứng:** Phân loại thuộc nhóm Triệu chứng.
*   **Độ tin cậy:** Thấp (0.3267).

### 2. Các mã ICD-10 gợi ý (Dựa trên độ tương đồng)
Hệ thống ghi nhận các mã ICD-10 có độ tương đồng cao nhất như sau:
*   **I10:** Tăng huyết áp vô căn (nguyên phát) (Độ tương đồng: 0.8505)
*   **N06:** Protein niệu đơn độc với tổn thương hình thái không xác định (Độ 

---

### Q03: Có lo ngại về an toàn hoặc biện pháp phòng ngừa đặc biệt liên quan đến Fidaxomicin không?

**RAG + LLM:** Chào bác sĩ, về việc sử dụng **Fidaxomicin** trong điều trị nhiễm khuẩn, dưới đây là các lưu ý quan trọng về an toàn và biện pháp phòng ngừa lâm sàng:

### 1. Chỉ định và Cơ chế
*   **Chỉ định chính:** Điều trị tiêu chảy do nhiễm *Clostridioides difficile* (CDI) ở người lớn.
*   **Đặc điểm:** Là kháng sinh đại phân tử, hấp thu toàn thân rất thấp, tác dụng tại chỗ trong lòng ruột, giúp bảo tồn hệ vi sinh vật đường ruột tốt hơn so với Vancomycin.

### 2. Các biện pháp phòng ngừa và lưu ý an toàn
*

**ViHealthBERT + LLM:** Dưới đây là kết quả phân tích dữ liệu từ hệ thống ViHealthBERT:

### 1. Phân tích nhóm bệnh lý
*   **Nhóm lâm sàng:** Tiêu hóa
*   **Độ tin cậy của nhóm:** Thấp (0.2709)

### 2. Các mã ICD-10 gợi ý (Dựa trên phân tích tương đồng)
Hệ thống ghi nhận các mã ICD-10 có độ tương đồng cao nhất như sau:
*   **I10:** Tăng huyết áp vô căn (nguyên phát) (Độ tương đồng: 0.7904)
*   **K83.0:** Viêm đường mật (Độ tương đồng: 0.7804)
*   **I87.2:** Suy tĩnh mạch (mãn tính) (ngoại biên) (Độ tương đồng: 0.7773)


---

### Q04: Tôi muốn biết liệu có bất kỳ lo ngại nào về an toàn hoặc biện pháp phòng ngừa đặc biệt đối với Gluco

**RAG + LLM:** Chào bác sĩ, dưới đây là các thông tin chuyên môn về an toàn và thận trọng khi sử dụng **Glucosamine hydrochloride**:

### 1. Các lưu ý về an toàn và thận trọng
*   **Tiền sử dị ứng:** Glucosamine thường được chiết xuất từ vỏ giáp xác (tôm, cua, sò). Cần đặc biệt thận trọng hoặc chống chỉ định với bệnh nhân có **tiền sử dị ứng hải sản**.
*   **Kiểm soát đường huyết:** Mặc dù các nghiên cứu lâm sàng cho thấy Glucosamine ít ảnh hưởng đến chuyển hóa glucose ở người khỏe mạnh, nhưng trên bệnh nhân *

**ViHealthBERT + LLM:** Dưới đây là tổng hợp kết quả phân tích từ hệ thống ViHealthBERT dựa trên dữ liệu đầu vào:

### 1. Thông tin phân tích chung
*   **Nhóm lâm sàng dự đoán:** Tiêu hóa
*   **Độ tin cậy của nhóm:** Thấp (0.5325)

### 2. Các mã ICD-10 tiềm năng (Dựa trên phân tích tương đồng)
Hệ thống ghi nhận các mã ICD-10 có độ tương đồng cao nhất với dữ liệu phân tích:
*   **N06:** Protein niệu đơn độc với thay đổi hình thái xác định (Độ tương đồng: 0.8366)
*   **I10:** Tăng huyết áp vô căn (nguyên phát) (Độ tương 

---

### Q05: Tôi tò mò về quả Goji. Có bất kỳ mối lo ngại nào về an toàn hoặc biện pháp phòng ngừa đặc biệt mà tô

**RAG + LLM:** Chào bác sĩ, dưới đây là thông tin chuyên môn về việc sử dụng quả Goji (Câu kỷ tử - *Lycium barbarum*) trong thực hành lâm sàng:

### 1. Tương tác thuốc (Drug Interactions) - Lưu ý quan trọng nhất
*   **Thuốc chống đông máu (Warfarin):** Quả Goji có khả năng làm tăng tác dụng của Warfarin, dẫn đến tăng nguy cơ xuất huyết (INR tăng cao). Cần thận trọng và theo dõi sát chỉ số INR nếu bệnh nhân đang sử dụng thuốc này.
*   **Thuốc điều trị đái tháo đường:** Goji có tác dụng hạ đường huyết nhẹ. Bệnh 

**ViHealthBERT + LLM:** Dưới đây là kết quả phân tích dữ liệu từ hệ thống ViHealthBERT:

### **1. Phân tích nhóm lâm sàng**
*   **Nhóm lâm sàng:** Khác
*   **Độ tin cậy của nhóm:** Thấp (0.2861)

### **2. Các mã ICD-10 gợi ý (Dựa trên độ tương đồng)**
Dưới đây là danh sách các mã ICD-10 có độ tương đồng cao nhất từ hệ thống phân tích:
*   **N06**: Protein niệu đơn độc với thay đổi hình thái xác định (Độ tương đồng: 0.847)
*   **I10**: Tăng huyết áp vô căn (nguyên phát) (Độ tương đồng: 0.844)
*   **D22**: Nevus hắc tố (

---
