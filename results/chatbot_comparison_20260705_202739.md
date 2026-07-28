# Kết quả Đánh giá Chatbot AI - So sánh Pipeline

**Ngày:** 05/07/2026 20:27
**Dataset:** hungsvdut2k2/vietnamese-medical-chat-data (HuggingFace)
**Provider:** Gemini (gemini-3.1-flash-lite, gemini_only)
**Số câu hỏi:** 30

## Bảng So sánh

| Chỉ số | RAG + LLM (Tiêu chuẩn) | RAG + ViHealthBERT + LLM (Mới) |
|--------|------------------------|-------------------------------|
| Tỉ lệ thành công | 100.0% | 100.0% |
| Thời gian TB (ms) | 7946.7 | 6953.3 |
| Thời gian nhanh nhất (ms) | 6183.4 | 6127.9 |
| Thời gian chậm nhất (ms) | 21062.9 | 9118.6 |
| Độ dài TB phản hồi (ký tự) | 1801.4 | 1761.2 |
| Chứa thuật ngữ y khoa | 100.0% | 100.0% |
| Chứa disclaimer | 100.0% | 100.0% |

## Câu hỏi Mẫu & Phản hồi

### Q01: Tôi muốn hỏi về Ciclopirox Topical. Có bất kỳ mối lo ngại nào về an toàn hoặc biện pháp phòng ngừa đ

**RAG + LLM:** Chào bác sĩ, dưới đây là thông tin chuyên môn về **Ciclopirox Topical** (thường dùng dưới dạng kem, gel, sơn móng tay 8%):

### 1. Chỉ định chính
*   Điều trị tại chỗ các bệnh nấm da (nấm da thân, nấm da đùi, nấm da chân) do *Trichophyton rubrum*, *T. mentagrophytes*, *Epidermophyton floccosum*, *Microsporum canis*.
*   Nấm móng (Onychomycosis) không có tổn thương nền móng (đối với dạng sơn móng tay).
*   Viêm da tiết bã (dạng dầu/kem).

### 2. Các lưu ý về an toàn và biện pháp phòng ngừa
*   **

**ViHealthBERT + LLM:** Dưới đây là kết quả phân tích dữ liệu từ hệ thống ViHealthBERT:

### **1. Tổng quan phân tích**
*   **Nhóm lâm sàng:** Khác
*   **Độ tin cậy của nhóm:** Thấp (0.4543)
*   **Mã ICD-10 gợi ý hàng đầu:** **I10** (Tăng huyết áp vô căn) với độ tương đồng 0.8336.

### **2. Danh sách các mã ICD-10 tiềm năng**
Dựa trên phân tích dữ liệu, các mã ICD-10 có độ tương đồng cao bao gồm:
*   **I10:** Tăng huyết áp vô căn (0.8336)
*   **N06:** Protein niệu đơn độc với thay đổi hình thái không xác định (0.8281)


---

### Q02: Tôi có một câu hỏi về DHEA. Có bất kỳ mối lo ngại nào về an toàn hoặc biện pháp phòng ngừa đặc biệt 

**RAG + LLM:** Chào bác sĩ, dưới đây là các thông tin chuyên môn về an toàn và thận trọng khi sử dụng **DHEA (Dehydroepiandrosterone)**:

### 1. Cơ chế và Bản chất
*   **DHEA** là một tiền hormone steroid nội sinh, được chuyển hóa thành cả Androgen (Testosterone) và Estrogen.
*   Việc bổ sung ngoại sinh có thể gây xáo trộn trục nội tiết, đặc biệt là ở những bệnh nhân có tiền sử bệnh lý phụ thuộc hormone.

### 2. Các mối lo ngại về an toàn (Safety Concerns)
*   **Bệnh lý phụ thuộc hormone:** Chống chỉ định hoặc

**ViHealthBERT + LLM:** Dưới đây là tổng hợp kết quả phân tích từ hệ thống ViHealthBERT dựa trên dữ liệu đầu vào:

### 1. Phân tích nhóm lâm sàng
*   **Nhóm phân loại:** Triệu chứng.
*   **Mức độ tin cậy:** Thấp (0.3267).

### 2. Các mã ICD-10 gợi ý (Dựa trên độ tương đồng)
Hệ thống ghi nhận các mã ICD-10 có độ tương đồng cao nhất với dữ liệu phân tích:
*   **I10:** Tăng huyết áp vô căn (nguyên phát) - (Độ tương đồng: 0.8505).
*   **N06:** Protein niệu đơn độc với tổn thương hình thái không xác định - (Độ tương đồng: 0

---

### Q03: Có lo ngại về an toàn hoặc biện pháp phòng ngừa đặc biệt liên quan đến Fidaxomicin không?

**RAG + LLM:** Chào bác sĩ, về việc sử dụng **Fidaxomicin** trong điều trị nhiễm khuẩn, dưới đây là các lưu ý quan trọng về an toàn và biện pháp phòng ngừa lâm sàng:

### 1. Chỉ định và Cơ chế
*   **Chỉ định chính:** Điều trị tiêu chảy do nhiễm *Clostridioides difficile* (CDI) ở người lớn.
*   **Đặc điểm:** Là kháng sinh đại phân tử (macrocyclic), hấp thu toàn thân rất thấp, tác dụng tại chỗ trong lòng ruột, giúp bảo tồn hệ vi khuẩn chí đường ruột tốt hơn so với Vancomycin.

### 2. Các biện pháp phòng ngừa và 

**ViHealthBERT + LLM:** Dưới đây là kết quả phân tích dữ liệu từ hệ thống ViHealthBERT:

### **1. Tổng quan phân tích**
*   **Nhóm lâm sàng dự kiến:** Tiêu hóa
*   **Độ tin cậy của nhóm:** Thấp (0.2709)

### **2. Các mã ICD-10 tiềm năng (Dựa trên phân tích mô hình)**
Dưới đây là các mã ICD-10 có độ tương đồng cao nhất được hệ thống ghi nhận:
*   **I10**: Tăng huyết áp vô căn (nguyên phát) (Độ tương đồng: 0.7905)
*   **K83.0**: Viêm đường mật (Độ tương đồng: 0.7804)
*   **I87.2**: Suy tĩnh mạch (mãn tính) (ngoại biên) (

---

### Q04: Tôi muốn biết liệu có bất kỳ lo ngại nào về an toàn hoặc biện pháp phòng ngừa đặc biệt đối với Gluco

**RAG + LLM:** Chào bác sĩ, dưới đây là các thông tin chuyên môn về an toàn và thận trọng khi chỉ định **Glucosamine hydrochloride**:

### 1. Các thận trọng lâm sàng chính
*   **Tiền sử dị ứng:** Glucosamine thường được chiết xuất từ vỏ giáp xác (tôm, cua, sò). Cần đặc biệt thận trọng hoặc chống chỉ định với bệnh nhân có **tiền sử dị ứng hải sản**.
*   **Kiểm soát đường huyết:** Mặc dù các nghiên cứu lâm sàng cho thấy tác động lên đường huyết ở người khỏe mạnh là không đáng kể, nhưng trên bệnh nhân **đái tháo 

**ViHealthBERT + LLM:** Dưới đây là tổng hợp kết quả phân tích từ hệ thống ViHealthBERT dựa trên dữ liệu đầu vào:

### 1. Phân tích nhóm bệnh lý
*   **Nhóm chuyên khoa:** Tiêu hóa.
*   **Độ tin cậy của mô hình:** Thấp (0.5325).

### 2. Các mã ICD-10 gợi ý (Dựa trên độ tương đồng)
Hệ thống ghi nhận các mã ICD-10 có độ tương đồng cao nhất với dữ liệu phân tích:
*   **N06:** Protein niệu đơn độc với thay đổi hình thái xác định (Độ tương đồng: 0.8366)
*   **I10:** Tăng huyết áp vô căn (nguyên phát) (Độ tương đồng: 0.8343)


---

### Q05: Tôi tò mò về quả Goji. Có bất kỳ mối lo ngại nào về an toàn hoặc biện pháp phòng ngừa đặc biệt mà tô

**RAG + LLM:** Chào bác sĩ, về việc sử dụng quả Goji (câu kỷ tử) trong thực hành lâm sàng hoặc tư vấn cho bệnh nhân, dưới đây là các lưu ý quan trọng về an toàn và tương tác thuốc:

### 1. Tương tác thuốc (Drug Interactions)
Đây là mối quan tâm lớn nhất đối với bệnh nhân đang điều trị bệnh lý nền:
*   **Thuốc chống đông máu (Warfarin/Coumadin):** Quả Goji có thể làm tăng tác dụng của Warfarin, dẫn đến tăng nguy cơ xuất huyết (tăng chỉ số INR). Cần thận trọng tối đa và theo dõi sát chỉ số đông máu nếu bệnh nhân

**ViHealthBERT + LLM:** Dưới đây là tổng hợp kết quả phân tích từ hệ thống ViHealthBERT:

### 1. Thông tin phân tích hệ thống
*   **Nhóm lâm sàng:** Khác
*   **Mức độ tin cậy:** Thấp (0.2861)

### 2. Các mã ICD-10 tiềm năng (Dựa trên phân tích dữ liệu)
Hệ thống ghi nhận các mã ICD-10 có độ tương đồng cao nhất với dữ liệu đầu vào:
*   **N06:** Protein niệu đơn độc với thay đổi hình thái xác định (Độ tương đồng: 0.847)
*   **I10:** Tăng huyết áp vô căn (nguyên phát) (Độ tương đồng: 0.844)
*   **D22:** Nevus hắc tố (Độ tư

---
