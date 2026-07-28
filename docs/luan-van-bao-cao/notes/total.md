# P01 - Trang bia
Xin chào quý thầy cô và các bạn. Tôi tên là [Tên], hôm nay tôi xin trình bày luận văn tốt nghiệp với đề tài: "Xây dựng hệ thống EMR thông minh với AI hỗ trợ chẩn đoán lâm sàng". Đây là hệ thống quản lý hồ sơ bệnh án điện tử tích hợp trí tuệ nhân tạo nhằm tối ưu hóa quy trình nghiệp vụ và nâng cao độ chính xác chẩn đoán.

# P02 - Muc luc
Nội dung bài báo cáo gồm 6 phần chính: 1. Đặt vấn đề và Giải pháp, 2. Cơ sở lý thuyết, 3. Phương pháp nghiên cứu và Thiết kế kiến trúc, 4. Kết quả triển khai thực tế, 5. Các Pipeline AI hỗ trợ lâm sàng, 6. Kết luận và Hướng đi tương lai.

# P03 - Dat van de
Các cơ sở y tế nhỏ tại Việt Nam gặp nhiều khó khăn: quản lý bệnh án giấy thủ công gây tốn thời gian, dễ thất lạc dữ liệu; bác sĩ thiếu công cụ hỗ trợ chẩn đoán trực tiếp; thông tin bệnh nhân nhạy cảm chưa được bảo mật đầy đủ.

# P04 - Van de & Giai phap
Để giải quyết các thách thức trên, đề tài đề xuất 3 hướng tiếp cận tương ứng: So hóa quy trình lâm sàng bằng EMR System Web-based; tích hợp pipeline AI hỗ trợ chẩn đoán (Ensemble + LLM RAG); và áp dụng mã hóa AES-256 bảo vệ danh tính bệnh nhân.

# P05 - Muc tieu
Mục tiêu cốt lõi của đề tài là xây dựng thành công một hệ thống EMR hoàn chỉnh về nghiệp vụ lâm sàng, thông minh nhờ sự trợ giúp của AI (đạt tỷ lệ Hit@1 95.3%), và an toàn thông tin theo chuẩn y tế của Bộ Y tế và danh mục ICD-10.

# P06 - Pham vi & Vai tro
Phạm vi hệ thống tập trung vào điều trị nội khoa với 35 bệnh phổ biến. Đối tượng sử dụng chính gồm 3 vai trò: Admin quản trị hệ thống, Bác sĩ thực hiện khám và điều trị, Nhân viên lễ tân tiếp nhận bệnh nhân và xếp lịch hẹn.

# P07 - Phuong phap nghien cuu
Quy trình nghiên cứu gồm 5 bước tuần tự từ khảo sát thực tế phòng khám, phân tích sơ đồ tác nhân, thiết kế kiến trúc 3 lớp, lập trình ứng dụng trên nền ASP.NET Core 8 & Flask AI Service, đến kiểm thử đánh giá bằng thống kê y học.

# P08 - Danh sach chuc nang
Hệ thống cung cấp đầy đủ các module chức năng bao gồm: Xác thực phân quyền JWT/BCrypt; Quản lý thông tin bệnh nhân mã hóa AES-256; Đặt lịch hẹn tự động kiểm tra trùng lịch; Hồ sơ bệnh án điện tử chuẩn hóa; Module chẩn đoán AI; Quản lý người dùng và Audit Log.

# P09 - Quy trinh nghiep vu chung
Quy trình lâm sàng khép kín gồm: Lễ tân tiếp nhận bệnh nhân, đặt lịch khám; Bác sĩ lập hồ sơ bệnh án, nhập triệu chứng; Hệ thống tự động gọi AI gợi ý chẩn đoán; Bác sĩ đánh giá, xác nhận mã bệnh ICD-10 chính thức; Kê đơn thuốc điện tử.

# P10 - Quy trinh quan ly
Quy trình nghiệp vụ của Admin tập trung vào quản lý hệ thống. Admin có thể thực hiện quản lý tài khoản người dùng, phân vai trò chi tiết qua RoleClaim, quản lý danh mục y khoa, sao lưu và phục hồi dữ liệu y tế, kiểm tra nhật ký hệ thống.

# P11 - Quy trinh khambenh
Quy trình khám bệnh của bác sĩ có sự tích hợp sâu của AI. Khi bác sĩ nhập các triệu chứng lâm sàng, hệ thống sẽ tự động gọi AI Service để hiển thị gợi ý chẩn đoán, giúp bác sĩ tham khảo trực quan trước khi ra quyết định kê đơn thuốc.

# P12 - Quy trinh lichhen
Quy trình quản lý lịch hẹn do lễ tân đảm nhiệm. Lễ tân tìm kiếm thông tin bệnh nhân, chọn chuyên khoa, chọn bác sĩ và đặt lịch. Trạng thái lịch hẹn được cập nhật liên tục: Chờ xác nhận, Đã xác nhận, Đã khám xong, Đã hủy.

# P13 - Kien truc he thong
Kiến trúc hệ thống tách biệt thành 3 lớp (Web, Core, Infrastructure) giao tiếp với nhau qua các interface. Hệ thống kết nối với SQL Server và giao tiếp với Flask AI Microservice bên ngoài chạy độc lập thông qua giao thức HTTP REST API.

# P14 - Co so du lieu & Cong nghe
Cơ sở dữ liệu lưu trữ thông tin thực thể bệnh án. Hệ thống tích hợp danh mục ICD-10 chuẩn với hơn 12.219 mã bệnh và danh mục thuốc. Công nghệ chính gồm ASP.NET Core 8, EF Core 8, Python Flask, Google Generative AI SDK (Gemini 3.1 Flash Lite).

# P15 - Ket qua ung dung Phan 1
Kết quả triển khai giao diện Đăng nhập bảo mật cao bằng JWT và phân quyền chi tiết. Giao diện quản lý bệnh nhân hỗ trợ tìm kiếm nhanh, lưu trữ thông tin nhạy cảm như CCCD, số điện thoại dưới dạng mã hóa AES-256 an toàn.

# P16 - Ket qua ung dung Phan 2
Giao diện hồ sơ bệnh án hiển thị thông tin bệnh lý rõ ràng. Khi nhập triệu chứng "sốt, ho, khó thở", khung gợi ý AI chẩn đoán hiển thị trực quan top-3 bệnh đề xuất: Viêm phổi (J18.9) 75.3%, Viêm phế quản (J20.9) 12.1%, Lao phổi (A15.0) 5.6%.

# P17 - Ket qua ung dung Phan 3
Giao diện quản lý lịch hẹn hiển thị dạng bảng lịch biểu rõ ràng kèm bộ lọc trạng thái. Giao diện quản lý bác sĩ hỗ trợ quản lý hồ sơ bác sĩ, phân công khoa phòng và theo dõi lịch trực tuần tự, tránh xung đột lịch hẹn.

# P18 - Ket qua chatbot
Hệ thống cung cấp một trợ lý chatbot AI tư vấn y khoa (Medical Knowledge Chat) ngay tại màn hình khám bệnh. Bác sĩ có thể hỏi đáp các kiến thức chuyên môn hoặc phác đồ điều trị, hệ thống tự động chèn ngữ cảnh bệnh án thời gian thực để AI phản hồi chính xác.

# P19 - Ket qua ung dung Phan 4
Giao diện Dashboard trực quan hiển thị biểu đồ thống kê bệnh nhân theo tháng và phân bố theo khoa phòng bằng Chart.js. Module quản lý người dùng của Admin hiển thị danh sách người dùng kèm các vai trò và trạng thái hoạt động chi tiết.

# P20 - AI Pipeline Tong quan
Luồng xử lý AI gồm 2 luồng chính: Luồng truyền thống sử dụng TF-IDF và Soft Ensemble (XGB, RF, SVM, LR) đạt độ chính xác 81.5%; Luồng thông minh sử dụng PhoBERT / text2vec tạo embedding đưa vào Gemini 3.1 Flash Lite với RAG đạt Hit@1 95.3%.

# P21 - Mo hinh BERT
Mô hình PhoBERT-base được tinh chỉnh (fine-tuned) trên bộ dữ liệu triệu chứng nội khoa để chuyển đổi văn bản triệu chứng thành vector nhúng dense 768 chiều, sau đó dùng Cosine Similarity tìm kiếm các mã ICD-10 tương quan nhất làm ngữ cảnh RAG.

# P22 - XGBoost & Ensemble
Kết quả kiểm thử các mô hình học máy truyền thống cho thấy XGBoost đạt độ chính xác cao nhất với 80.93%. Khi kết hợp Soft Ensemble với trọng số tối ưu (XGB=0.35, RF=0.25, SVM=0.20, LR=0.20), độ chính xác chung tăng lên 81.50%.

# P23 - LLM + RAG Pipeline
Mô hình Gemini 3.1 Flash Lite kết hợp RAG là cốt lõi của trợ lý chẩn đoán, đạt Hit@1 95.3% và Hit@3 100%. Hệ thống hỗ trợ mô hình nhúng da ngôn ngữ text2vec và hỗ trợ local fallback bằng mô hình Qwen-2.5 3B chạy ngoại tuyến (offline).

# P24 - Danh gia ket qua
Đánh giá độ chính xác chẩn đoán giữa Gemini 3.1 Flash Lite có RAG và không RAG cho thấy RAG cải thiện rõ rệt từ 84.0% lên 95.3% Hit@1. Phân tích McNemar cho thấy sự khác biệt về mặt thống kê có ý nghĩa lớn giữa có và không có RAG.

# P25 - Feedback API
Hệ thống tích hợp Feedback API để thu thập đánh giá thực tế từ bác sĩ đối với các gợi ý của AI. Dữ liệu phản hồi gồm mã bệnh thực tế và phản hồi đúng/sai, được lưu vào DB để làm dữ liệu huấn luyện cải tiến mô hình trong tương lai.

# P26 - Diem manh
EMRSystem sở hữu 8 điểm mạnh nổi bật: Số hóa lâm sàng khép kín; Trợ lý AI độ chính xác cao 95.3%; Bảo mật mạnh mẽ AES-256; Kiến trúc 3 lớp dễ bảo trì; Tuân thủ ICD-10; Trợ lý hỏi đáp chuyên môn Chatbot AI; Hỗ trợ offline; Giao diện chuyên biệt y tế.

# P27 - Ket luan
Luận văn đã hoàn thành các mục tiêu đề ra: xây dựng thành công hệ thống EMRSystem nghiệp vụ hoàn chỉnh, tích hợp bộ đôi trợ lý chẩn đoán và chatbot AI thông minh dựa trên Gemini 3.1 Flash Lite, áp dụng an toàn thông tin chuẩn hóa lâm sàng.

# P28 - Han che & Huong phat trien
Hạn chế hiện tại là tập dữ liệu thử nghiệm còn nhỏ (2.000 mẫu), giới hạn ở 35 bệnh nội khoa và chưa kiểm thử lâm sàng diện rộng. Hướng phát triển là mở rộng quy mô dữ liệu, hỗ trợ phân loại đa nhãn (multi-label) và tích hợp kết quả cận lâm sàng.

# P29 - Cam on
Xin chân thành cảm ơn quý thầy cô trong Hội đồng và các bạn đã chú ý lắng nghe bài báo cáo khóa luận tốt nghiệp của em ngày hôm nay. Em xin nhận các ý kiến đóng góp từ thầy cô để hoàn thiện đề tài.
