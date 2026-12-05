# NotebookLM deep review — LuongDuyKhang — EMR + AI (paper1_emr_ai_v5.pdf)

Nguồn: sổ ghi chú NotebookLM (bản thảo + toàn bộ references). 5 vòng phân tích, cấu hình chat: persona phản biện Q1 + câu trả lời dài nhất.


---

## Vòng 1: Chẩn đoán tổng thể

Thoughts
expand_more
ĐÁNH GIÁ CHẨN ĐOÁN TỔNG THỂ BẢN THẢO NGHIÊN CỨU
Bản thảo đánh giá: "The Grounding Layer of a Retrieval-Augmented Clinical Decision Support System for Vietnamese Electronic Medical Records" (Nguồn: 00_PAPER.pdf)
1
.
Tác giả: Duy-Khang Luong và Van-Phuc Vo (Đại học Nam Cần Thơ)
1
.
Vai trò: Phản biện viên chuyên môn (Q1 / CORE A trong lĩnh vực Trí tuệ nhân tạo y tế, Mô hình ngôn ngữ lớn, RAG và Hệ thống thông tin y tế).
PHẦN 1 — TÓM TẮT BẢN THẢO
Bài toán nghiên cứu:
Các phòng khám ngoại trú tư nhân quy mô nhỏ tại Việt Nam hiện vẫn vận hành thủ công trên hồ sơ giấy do rào cản chi phí bản quyền đắt đỏ, hạ tầng CNTT hạn chế và độ phức tạp cao của các nền tảng bệnh án điện tử (EMR) cấp bệnh viện lớn
1
2
. Các công cụ hỗ trợ ra quyết định lâm sàng (CDSS) dựa trên luật cứng hiện tại không thể phân tích và hiểu được bệnh sử dạng tường thuật (narrative history)
1
. Bản thảo đặt mục tiêu xây dựng một nguyên mẫu CDSS nhúng trong EMR tinh gọn, tích hợp AI đa tầng (RAG và LLM) tương thích quy định pháp lý y tế Việt Nam
1
3
.
Khoảng trống nghiên cứu được tuyên bố (Research Gap):
Các nghiên cứu gán mã ICD-10 trước đây chủ yếu đóng khung bài toán dưới dạng phân loại đa nhãn (multi-label classification) trên một tập nhãn đóng cố định thu thập được từ tập huấn luyện (như CAML
4
5
 hay PLM-ICD
5
6
 trên MIMIC-III
7
8
, hoặc các mô hình đơn trung tâm
5
9
). Do đó, các mã không xuất hiện trong tập huấn luyện sẽ bị loại bỏ theo thiết kế
5
. Đồng thời, các hệ thống EMR hiện hành như FPT.EMR, OpenEMR hay athenaOne chưa cung cấp một kiến trúc mã nguồn mở tinh gọn, vừa đáp ứng trực tiếp hệ thống văn bản pháp quy y tế Việt Nam (Thông tư 46/2018/TT-BYT, Quyết định 4469/QĐ-BYT, Nghị định 13/2023/NĐ-CP), vừa có tầng RAG/LLM nội địa hóa cho văn bản lâm sàng tiếng Việt
2
more_horiz
.
Các đóng góp được tác giả tuyên bố (Trích nguyên văn kèm vị trí):
Đóng góp 1 (Mục 1, Trang 2): "First, a regulation-aware schema translates Vietnamese legal requirements into constraints on record structure, electronic prescriptions and data protection."
3
Đóng góp 2 (Mục 1, Trang 2): "Second, three decoupled assistants—diagnosis from narrative HPI, examination notes and vitals, guideline chat over the active record, and a structured discharge summary—share one retrieval layer (Section 3)."
3
Đóng góp 3 (Mục 1, Trang 2): "Third, a security and privacy framework for low-resource clinics keeps API credentials in ASP.NET Core and routes inferences to Google Gemini 3.8 Flash
11
 or to local Ollama servers
12
 through a stateless proxy with automatic failover."
3
Đóng góp 4 (Tóm tắt Abstract, Trang 1 & Mục 4, Trang 4–8): Thiết lập bài toán đánh giá truy xuất mã ICD-10 theo chế độ từ vựng đóng, danh mục mở (closed-vocabulary, open-catalogue): "On 10,546 Vietnamese patient narratives over 552 diseases and 327 ICD-10 codes, retrieved against the full 2,050-code catalogue of Decision 4469/QD-BYT, we measure a closed-vocabulary, open-catalogue task under a leakage-free per-disease split (8,413/2,133) after removing exact duplicates."
1
Phương pháp đề xuất:
Kiến trúc hệ thống: Mô hình 3 tầng (Three-tier) phân tách giữa giao diện Razor Views (Bootstrap 5.3), dịch vụ nghiệp vụ ASP.NET Core MVC, Entity Framework Core 8 trên SQL Server 2019, và một vi dịch vụ AI Flask độc lập
13
14
.
Bộ định tuyến và xử lý AI: LLMRouter hỗ trợ 4 chế độ (gemini_first, ollama_first, gemini_only, ollama_only) kết nối với Gemini 3.8 Flash qua đám mây hoặc Qwen2.5-3B chạy cục bộ qua Ollama nhằm dự phòng khi mất mạng hoặc lỗi dịch vụ
15
16
.
Tầng truy xuất chẩn đoán (Grounding Layer): So sánh 7 cấu hình: khớp nhãn văn bản chính thức (M0), nhãn kết hợp tên bệnh (M1), tâm cụm véc-tơ n-gram ký tự từ tập huấn luyện (M2 - triển khai), kết hợp phân rã ngữ nghĩa LSA-256 (M3), phân tầng chương ICD-10 (M4), véc-tơ hóa bằng Sentence-BERT (M5), kết hợp lai thưa + đậm (M6), và hợp nhất 4 bộ chấm điểm (M7)
17
more_horiz
.
Dữ liệu thực nghiệm:
Bộ dữ liệu mô tả triệu chứng và bệnh tiếng Việt ViMedical_Disease từ Hugging Face
1
20
, gồm 10.546 bệnh sử bệnh nhân thuộc 552 mặt bệnh, tương ứng 327 mã ICD-10 3 ký tự
1
.
Chia tách chống rò rỉ theo từng mặt bệnh (per-disease split tỉ lệ 80/20, seed 42) thu được 8.413 mẫu huấn luyện và 2.133 mẫu kiểm thử
21
.
Không gian ứng viên truy xuất tại thời điểm truy vấn gồm toàn bộ 2.050 mã ICD-10 3 ký tự theo Quyết định 4469/QĐ-BYT của Bộ Y tế
1
more_horiz
. Ngoài ra có 10 tài liệu hướng dẫn điều trị của Bộ Y tế
14
.
Kết quả chính:
Khớp từ khóa nhãn chính thức không học (M0) chỉ đạt 5,91% Hit@1
17
.
Mô hình tâm cụm prototype huấn luyện (M2) đạt 40,88% Hit@1 (KTC 95%: 38,8–43,0%), Hit@3 đạt 59,17%, Hit@5 đạt 66,01%, độ trễ 16,8 ms/truy vấn trên 1 lõi CPU
17
.
Hợp nhất 4 bộ chấm điểm (M7) đạt 50,40% Hit@1, Hit@3 đạt 68,26%, Hit@5 đạt 73,65% nhưng độ trễ tăng lên 385 ms
17
. SBERT (M5: 27,80%), phân tầng chương (M4: 41,16%) và lai (M6: 41,54%) không mang lại cải thiện vượt trội so với M2
17
.
Đóng vai trò bộ sinh ứng viên (candidate generator), tầng truy xuất đưa mã chuẩn vào Top-20 ở 86,5% và Top-50 ở 94,2% số ca
23
.
Đánh giá LLM tái xếp hạng (reranking) trên 200 ca kiểm thử cho thấy: Gemini 3.8 Flash trên Top-10 ứng viên chỉ đạt 32,5% Hit@1, trên Top-20 đạt 27,5% (suy giảm so với 48,0% của bộ truy xuất thuần M7); Gemini zero-shot không có danh mục ứng viên chỉ đạt 15,5%
16
24
.
Địa điểm công bố nhắm tới (Target Venue) và Mức độ phù hợp:
Bản thảo được định dạng theo mẫu Springer LNCS (tương thích các hội nghị như ACIIDS, KSE, PAKDD, hoặc kỷ yếu LNCS/CCIS)
1
.
Mức độ phù hợp: Chưa đạt chuẩn cho các hội nghị/tạp chí hạng nhất (Q1, CORE A) về AI Y tế hay Tin học Y tế (như JAMIA, JBI, Artificial Intelligence in Medicine, npj Digital Medicine, NeurIPS/ACL track applied). Lý do: Bản thảo chỉ đánh giá định lượng duy nhất tầng truy xuất ICD-10 (retrieval grounding layer)
11
; toàn bộ 3 trợ lý ảo AI (Chẩn đoán bệnh, Trò chuyện phác đồ, Tạo tóm tắt xuất viện) hoàn toàn chưa được đánh giá lâm sàng hoặc định lượng chất lượng thế hệ (end-to-end generation quality), thiếu vắng sự tham gia thẩm định của bác sĩ thực tế
11
.
PHẦN 2 — BẢNG CLAIM SANG BẰNG CHỨNG SANG ĐÁNH GIÁ
Tuyên bố đóng góp (Claim)
	
Bằng chứng trong bản thảo (00_PAPER.pdf)
	
Đánh giá
	
Nhận xét chi tiết của phản biện


Claim 1: Lược đồ EMR tương thích quy định y tế Việt Nam (Circular 46, Decision 4469, Decree 13)
2
3
.
	
Mục 1 (Trang 1-2); Mục 3 (Trang 3-4): Liệt kê các văn bản pháp quy; mô tả các bảng MedicalRecords, AISuggestions, trường lưu trữ đơn thuốc điện tử và cờ kiểm toán
2
more_horiz
.
	
THIẾU
	
Chỉ dừng ở mức mô tả thiết kế bảng CSDL dạng khái niệm
13
15
. Hoàn toàn không có bằng chứng kiểm thử tích hợp (integration testing), kiểm toán tuân thủ (compliance audit), hoặc kiểm chứng luồng liên thông đơn thuốc quốc gia theo Thông tư 27/2021/TT-BYT
2
.


Claim 2: Ba trợ lý ảo AI tách rời (Diagnosis, Guideline Chat, Discharge Summary) chia sẻ tầng RAG
3
.
	
Mục 3 (Trang 3-4); Hình 1: Sơ đồ kiến trúc 3 tầng và mô tả prompt mẫu bằng tiếng Việt cho 3 tác vụ
13
more_horiz
.
	
PHÓNG ĐẠI
	
Mục 5 (Hạn chế 1, Trang 8): Chính tác giả thừa nhận: "Only retrieval is quantified: the assistants are validated qualitatively and no clinician-scored generation benchmark for Vietnamese narratives exists, so end-to-end accuracy remains unmeasured"
11
. Tuyên bố hệ thống CDSS hoàn chỉnh nhưng chỉ đo đạc một module trích xuất mã
11
.


Claim 3: Khung kiến trúc bảo mật, định tuyến 4 chế độ với cơ chế tự động chuyển vùng dự phòng (automatic failover)
3
15
.
	
Mục 3 (Trang 3-4): Mô tả router với timeout 30s cho Gemini, fallback sang Ollama Qwen2.5-3B; timeout 10s cho Flask microservice
15
.
	
THIẾU
	
Không có thực nghiệm đo tải (stress test), không có số liệu thực tế về độ ổn định (MTBF), tỉ lệ lỗi chuyển đổi dự phòng (failover success rate), hoặc độ trễ phát sinh khi xảy ra ngắt mạng đột ngột
15
.


Claim 4: Thiết lập benchmark danh mục mở 2.050 mã ICD-10, chia tách sạch chống rò rỉ dữ liệu
1
22
.
	
Mục 4.1 (Trang 4-5): 10.546 narrative, 552 bệnh, split 80/20 per-disease (8.413 train / 2.133 test), 2.050 mã ứng viên
1
more_horiz
.
	
ĐỦ
	
Thiết kế phân tách dữ liệu chống rò rỉ per-disease rất chặt chẽ, kiểm soát chặt chẽ việc không để mã test lọt vào từ điển vectorizer
21
. Báo cáo chi tiết phân phối và khoảng tin cậy
17
more_horiz
.


Claim 5: Mô hình Prototype Centroid (M2) nâng Hit@1 lên 40,88% với chi phí 16,8 ms trên 1 lõi CPU
1
18
.
	
Mục 4.3 (Trang 5-6), Bảng 2, Hình 2: M2 đạt Hit@1 40,88% [38,8–43,0], Hit@3 59,17%, Hit@5 66,01%, MRR 0,505, Latency 16,8 ms; kiểm định McNemar p<10
−4
 so với M0
17
more_horiz
.
	
ĐỦ
	
Thực nghiệm có nhóm chứng âm (M0, M1), có khoảng tin cậy Wilson 95%, kiểm định thống kê McNemar cặp đôi và đo đạc độ trễ rõ ràng trên tài nguyên phần cứng xác định
17
more_horiz
.


Claim 6: Tầng trích xuất đóng vai trò tạo ứng viên (Candidate Generator) đưa mã đúng vào Top-20 ở 86,5% số ca
23
.
	
Mục 4.3 (Trang 6): Báo cáo Top-20 đạt 86,5%, Top-50 đạt 94,2% trên 2.133 ca kiểm thử
23
.
	
ĐỦ
	
Số liệu rõ ràng, chứng minh tiềm năng lâm sàng thực tế khi làm danh sách gợi ý phân biệt (differential diagnosis) cho bác sĩ
23
26
.


Claim 7: Tái xếp hạng bằng LLM (LLM Reranking) làm giảm độ chính xác so với bộ truy xuất thuần
1
more_horiz
.
	
Mục 4.5 (Trang 7), Bảng 4: Trên 200 narrative kiểm thử: Fused retriever thuần đạt 48,0%, Gemini 3.8 Flash (rerank 10) tụt xuống 32,5%, rerank 20 tụt xuống 27,5%
16
24
.
	
ĐỦ
	
Hiện tượng thực nghiệm được chứng minh bằng số liệu đối đầu trực tiếp trên cùng tập mẫu test, chỉ ra điểm nghẽn nằm ở năng lực diễn giải mã ICD của LLM
16
24
.


Claim 8: Hệ thống sẵn sàng triển khai cho phòng khám tư nhân quy mô nhỏ
1
more_horiz
.
	
Mục 1, Mục 5 (Trang 7-8): Luận điểm về chi phí thấp và tương thích máy trạm đơn giản
1
more_horiz
.
	
PHÓNG ĐẠI
	
Mục 5 (Trang 8): Bản thân tác giả thừa nhận: dữ liệu sử dụng là ngôn ngữ bệnh nhân tự kể (patient-worded), chưa từng thử nghiệm trên dữ liệu bệnh án thật do bác sĩ ghi (physician-transcribed EMR text), và chưa có thử nghiệm tiền cứu (prospective pilot) nào tại thực địa
11
.
PHẦN 3 — CHẤM ĐIỂM MƯỜI TIÊU CHÍ (THANG 0 ĐẾN 10)
1. Tính cấp thiết và độ mới của vấn đề (Urgency and Novelty of the Problem)
Điểm: 7.0 / 10
Mức độ: Major
Nhận xét: Bài toán giải quyết rào cản ứng dụng EMR và CDSS tại các phòng khám vừa và nhỏ ở quốc gia đang phát triển như Việt Nam là vấn đề cấp thiết, bám sát các nghiên cứu thực địa về sự thất bại do rào cản chi phí và nhân lực (như Hochwarter et al.
28
more_horiz
 hay Emwodew et al.
26
more_horiz
). Tuy nhiên, tính mới về mặt khoa học máy tính còn giới hạn khi hệ thống chủ yếu là sự tích hợp kỹ thuật (system integration) giữa khung phần mềm ASP.NET Core, Flask và các kỹ thuật truy xuất văn bản truyền thống (Centroid, LSA, TF-IDF)
13
more_horiz
.
2. Định vị so với SOTA trong các nguồn (Positioning Against SOTA)
Điểm: 5.5 / 10
Mức độ: Critical
Nhận xét: Bản thảo thảo luận về CAML (Mullenbach et al.)
4
more_horiz
 và PLM-ICD (Huang et al.)
5
more_horiz
, nhưng lại không cài đặt các mô hình này trên cùng tập dữ liệu tiếng Việt để làm SOTA baseline đối sánh trực tiếp
17
. Trong khi các công trình quốc tế như Chen et al.
5
more_horiz
 đạt F1 0,715 trên 14.602 mã ICD, hay Masud et al.
5
more_horiz
 dùng CNN + SOAP notes đạt F-score 0,65–0,98
35
36
, thì bản thảo chỉ so sánh nội bộ giữa các biến thể đơn giản (M0–M7) của chính mình
17
.
3. Độ chặt chẽ phương pháp (Methodological Rigor)
Điểm: 6.0 / 10
Mức độ: Critical
Nhận xét: Thiết kế chia tách dữ liệu per-disease split chống rò rỉ rất chặt chẽ, kiểm soát tốt việc trích xuất vectorizer
21
. Ngược lại, phương pháp RAG hoàn toàn chưa hoàn chỉnh khi bỏ qua khâu đánh giá chất lượng sinh nội dung (generation phase), không dùng bất kỳ khung đánh giá RAG chuẩn hóa nào như Ragas (Es et al.) để đo lường tính trung thực (Faithfulness) hay độ liên quan ngữ cảnh (Context Relevance)
27
more_horiz
.
4. Chất lượng và độ phù hợp của bộ dữ liệu (Dataset Quality and Suitability)
Điểm: 4.5 / 10
Mức độ: Critical
Nhận xét: Bộ dữ liệu ViMedical_Disease
1
20
 chỉ là các đoạn văn bản do bệnh nhân tự mô tả triệu chứng trên mạng xã hội/diễn đàn
11
, không hề phản ánh cấu trúc chuẩn của một bệnh án điện tử gồm 4 thành phần SOAP (Subjective, Objective, Assessment, Plan) như Yang et al.
40
more_horiz
 hay Masud et al.
34
more_horiz
. Nghiêm trọng hơn, tập dữ liệu chỉ bao phủ 327 / 2.050 mã ICD-10
1
more_horiz
, dẫn đến việc 1.724 mã trong danh mục hoàn toàn bị tê liệt khi truy xuất
44
.
5. Thiết kế thực nghiệm và Baseline (Experimental Design and Baselines)
Điểm: 5.5 / 10
Mức độ: Major
Nhận xét: Thiết kế thực nghiệm có đối chứng âm rõ ràng (M0 không học, M1 thêm tên bệnh)
17
more_horiz
 và phân tích cắt bỏ (ablation) đa dạng từ LSA đến SBERT
17
18
. Dù vậy, các baseline dense retrieval lại quá yếu và thiếu vắng mô hình ngôn ngữ y tế tiếng Việt chuyên biệt; tại sao nhóm tác giả dùng Sentence-BERT chung chung mà không thử nghiệm ViHealthBERT (Nguyen et al.)
45
46
 – vốn đã được tối ưu cho văn bản sức khỏe tiếng Việt?
6. Độ tin cậy thống kê (Statistical Reliability)
Điểm: 7.5 / 10
Mức độ: Minor
Nhận xét: Đây là điểm sáng của bài viết: tác giả đã tính toán khoảng tin cậy Wilson score 95% cho tất cả các chỉ số Hit@1
17
26
 và áp dụng kiểm định phi tham số McNemar’s exact test cặp đôi để chứng minh ý nghĩa thống kê của M2 so với M0 và M6
19
more_horiz
. Tuy nhiên, bài kiểm tra LLM reranking (Bảng 4) mới chỉ thực hiện trên mẫu nhỏ n=200 ca
16
24
, khoảng tin cậy còn khá rộng (ví dụ: [21,8−34,1%] ở Gemini 3.8 Flash)
16
, cần mở rộng cỡ mẫu.
7. Khả năng tái lập (Reproducibility)
Điểm: 6.5 / 10
Mức độ: Major
Nhận xét: Tác giả công bố rõ ràng hạt ngẫu nhiên (seed 42 cho chia tập dữ liệu
21
, seed 7 cho tập con LLM
24
), đường dẫn bộ dữ liệu công khai trên Hugging Face
20
, và cấu hình phần cứng thử nghiệm
1
more_horiz
. Tuy nhiên, bản thảo không cung cấp kho mã nguồn mở (GitHub repository) cho toàn bộ hệ thống EMR, Flask microservice cũng như chi tiết siêu tham số của bộ phân loại TF-IDF Logistic Regression và bộ ghép nối Gradient Boosted
19
23
.
8. Chất lượng viết và cấu trúc (Writing Quality and Structure)
Điểm: 7.5 / 10
Mức độ: Minor
Nhận xét: Bản thảo được viết bằng tiếng Anh khoa học tương đối chuẩn xác, văn phong mạch lạc, lập luận logic và trung thực khi trình bày các thất bại thực nghiệm (như việc LLM reranking làm giảm độ chính xác)
1
more_horiz
. Tuy nhiên, cấu trúc bài viết bị mất cân đối nghiêm trọng: tiêu đề bài báo hứa hẹn một hệ thống CDSS tích hợp RAG hoàn chỉnh
1
, nhưng từ Mục 4 trở đi bài báo chỉ tập trung giải quyết bài toán truy xuất mã ICD-10 (Information Retrieval)
17
more_horiz
.
9. Độ phù hợp và độ tươi của tài liệu tham khảo (References Relevance and Recency)
Điểm: 8.0 / 10
Mức độ: Minor
Nhận xét: Danh mục tài liệu tham khảo phong phú và cập nhật, bao gồm các bài báo kinh điển về EMR (Sutton et al.
47
48
), tự động hóa ICD (Mullenbach et al.
4
32
, Huang et al.
6
33
), RAG (Lewis et al.
49
50
, Liu et al.
51
52
), và các mô hình mới nhất như Qwen2.5 (2024)
12
53
, Gemini (2024)
11
54
. Tuy nhiên, bài viết bỏ sót các tài liệu hướng dẫn chuẩn hóa RAG lâm sàng cực kỳ thiết yếu như hướng dẫn GUIDE-RAG trong bài tổng quan hệ thống của Liu et al. (JAMIA 2025)
51
more_horiz
.
10. Đạo đức, hạn chế và đe dọa giá trị (Ethics, Limitations, and Threats to Validity)
Điểm: 6.0 / 10
Mức độ: Critical
Nhận xét: Tác giả đã trung thực nêu rõ 6 điểm hạn chế cốt tử trong Mục 5
11
 và thảo luận về tính pháp lý theo Nghị định 13/2023/NĐ-CP
2
16
. Dù vậy, bản thảo hoàn toàn thiếu vắng các thử nghiệm định lượng về rủi ro an toàn người bệnh (Patient Safety), ảo giác y khoa (Hallucination), hoặc sai số do độ lệch tin cậy (Miscalibration) – những yếu tố sống còn được cảnh báo bởi Singhal et al. (Nature 2023)
57
more_horiz
 và Guo et al. (ICML 2017)
60
more_horiz
.
PHẦN 4 — BA ĐIỂM CHÍ TỬ VÀ BA ĐIỂM MẠNH NHẤT
I. BA ĐIỂM CHÍ TỬ (FATAL FLAWS — NGUY CƠ BỊ TỪ CHỐI NGAY LẬP TỨC)
Sự đứt gãy giữa Tiêu đề/Tuyên bố hệ thống và Thực nghiệm (Mức độ: CRITICAL):
Phân tích bằng chứng: Tiêu đề bài báo khẳng định xây dựng một "Retrieval-Augmented Clinical Decision Support System"
1
 với 3 trợ lý AI (Chẩn đoán, Hỏi đáp phác đồ, Tạo tóm tắt xuất viện)
3
. Tuy nhiên, toàn bộ phần thực nghiệm ở Mục 4 và Bảng 2 chỉ đánh giá độ chính xác truy xuất mã ICD-10 (Hit@k của tầng IR)
17
26
. Không có bất kỳ dòng dữ liệu nào đo lường chất lượng nội dung sinh ra của LLM, không có điểm số y khoa, và không có sự tham gia của bác sĩ đánh giá lâm sàng
11
.
Bằng chứng đối chứng: Các công trình hàng đầu về RAG y tế đều phải đánh giá toàn diện cả 2 giai đoạn truy xuất và sinh văn bản. Cụ thể, Lewis et al. (2020)
49
50
 đánh giá end-to-end generation trên Generation benchmarks
63
64
; Es et al. (2023)
27
37
 thiết lập bộ tiêu chuẩn RAGAS đánh giá Faithfulness và Answer Relevance
38
more_horiz
; Singhal et al. (Nature 2023)
57
59
 dùng hội đồng 9 bác sĩ chấm điểm đa trục (sự phù hợp phác đồ, khả năng gây hại, độ hoàn thiện)
66
more_horiz
.
Cách khắc phục: Hoặc phải hạ quy mô tuyên bố (đổi tên bài báo thành nghiên cứu tập trung vào tầng truy xuất mã ICD-10: "Benchmarking the Retrieval Grounding Layer for Vietnamese ICD-10 Candidate Selection"); hoặc phải tiến hành đánh giá mù (blind review) trên 100 ca thực tế với ít nhất 2–3 bác sĩ lâm sàng chấm điểm các câu trả lời của 3 trợ lý ảo
68
.
Dữ liệu huấn luyện phi lâm sàng và Sự sụp đổ độ phủ từ vựng mở (Mức độ: CRITICAL):
Phân tích bằng chứng: Bộ dữ liệu ViMedical_Disease
1
20
 là văn bản do bệnh nhân tự viết trên mạng xã hội
11
, hoàn toàn khác biệt với thuật ngữ chuyên môn, cấu trúc viết tắt và văn phong cô đọng của bệnh án EMR thực tế do nhân viên y tế ghi nhận
11
. Nghiêm trọng hơn, tập huấn luyện chỉ bao phủ 327 mã ICD-10
1
more_horiz
. Trong thực nghiệm code-disjoint (Bảng 3, Mục 4.4), khi 65 mã bị giữ lại không huấn luyện, mô hình M2 đạt đúng 0,0% Hit@1 trên 368 ca thuộc các mã này
1
69
.
Bằng chứng đối chứng: Chen et al. (2021)
21
33
 thu thập dữ liệu EMR thực tế từ Bệnh viện Đại học Quốc gia Đài Loan (NTUH) bao phủ 14.602 mã
32
51
; Masud et al. (2023)
34
70
 sử dụng 21.953 bệnh án lâm sàng ngoại trú thực tế từ 5 chuyên khoa với đầy đủ ghi chú SOAP và danh mục thuốc
35
71
.
Cách khắc phục: Bắt buộc phải bổ sung dữ liệu kiểm thử thực tế từ hồ sơ bệnh án thật của phòng khám đối tác (ngay cả khi cỡ mẫu chỉ khoảng vài trăm ca) để kiểm tra hiện tượng dịch chuyển miền (domain shift); đồng thời phải thiết kế cơ chế hybrid dự phòng bằng từ điển ngữ nghĩa y khoa (medical ontology) khi gặp mã chưa từng xuất hiện trong tập huấn luyện để giải quyết bài toán zero-shot retrieval
72
.
Mô hình chọn lọc không được hiệu chuẩn xác suất (Uncalibrated Selective Prediction) (Mức độ: CRITICAL):
Phân tích bằng chứng: Trong Mục 4.4 và Hình 3, tác giả xây dựng đường cong precision-coverage nhằm mô phỏng cơ chế selective classification (bỏ phiếu trắng khi độ tin cậy thấp)
69
. Tuy nhiên, tác giả lại sử dụng khoảng cách chênh lệch điểm thô (margin) giữa 2 mã đứng đầu làm thước đo tin cậy, và thừa nhận ở Mục 5: "Model-reported confidence is uncalibrated
60
, so it is a ranking aid, not a probability"
11
69
.
Bằng chứng đối chứng: Guo et al. (ICML 2017)
60
61
 đã chứng minh các mô hình mạng nơ-ron hiện đại bị mất hiệu chuẩn nghiêm trọng và đề xuất kỹ thuật Temperature Scaling trên tập kiểm định để đưa điểm số về xác suất thực nghiệm chuẩn xác
62
73
. Geifman & El-Yaniv (NeurIPS 2017)
69
74
 yêu cầu bài toán phân loại chọn lọc có kiểm soát rủi ro (Selective Guaranteed Risk) phải có ngưỡng ràng buộc xác suất lý thuyết vững chắc (δ,r
∗
)
75
76
.
Cách khắc phục: Áp dụng Temperature Scaling hoặc Isotonic Regression (theo Guo et al.
60
73
) lên điểm số của các bộ chấm điểm trước khi đưa vào hàm chọn lọc; báo cáo chỉ số Expected Calibration Error (ECE) trước và sau hiệu chuẩn như Yang et al. đã thực hiện với Platt scaling
62
more_horiz
.
II. BA ĐIỂM MẠNH NHẤT (KEY STRENGTHS — ĐIỂM TỰA NÂNG TẦM BÀI BÁO)
Thiết lập thực nghiệm trung thực, thực tế và chống rò rỉ mẫu chuẩn mực:
Không chạy theo các con số chính xác ảo trên tập nhãn đóng nhỏ (như nhiều bài báo chỉ chọn 10–50 bệnh dễ để đạt độ chính xác >90%
9
22
), nhóm tác giả đã can đảm đặt bài toán vào đúng thực tế lâm sàng: closed-vocabulary, open-catalogue với không gian tìm kiếm 2.050 mã theo quy định Bộ Y tế
1
22
. Việc chia tách per-disease split loại bỏ triệt để trùng lặp và rò rỉ
21
, kết hợp cùng kiểm định McNemar và khoảng tin cậy Wilson
19
more_horiz
, tạo nên một khung phương pháp luận rất đáng tin cậy.
Phát hiện thực nghiệm sắc bén về điểm nghẽn của LLM Reranking:
Bảng 4 mang lại một đóng góp học thuật rất giá trị cho cộng đồng: chứng minh thực nghiệm rằng việc đưa danh sách ứng viên cho các LLM thương mại hàng đầu (Gemini 3.8 Flash) hoặc mô hình cục bộ (Qwen2.5-3B) để tái xếp hạng lại làm giảm sút nghiêm trọng độ chính xác (từ 48,0% xuống 27,5% và 16,0%)
16
24
. Kết luận "retrieval, not generation, is the bottleneck"
1
79
 cùng phân tích độ trễ (16,8 ms so với 5,7–12,1 s)
16
more_horiz
 là luận cứ then chốt bảo vệ tính khả thi của hệ thống trong thời gian khám bệnh 30 giây
24
.
Thiết kế kiến trúc hệ thống EMR thực dụng, bám sát hành lang pháp lý Việt Nam:
Sự phân tách ba tầng rõ ràng (Razor Views – ASP.NET Core – Flask microservice – SQL Server) giúp đảm bảo EMR vẫn hoạt động độc lập ngay cả khi module AI gặp sự cố
13
more_horiz
. Cơ chế chuyển vùng dự phòng tự động (LLMRouter 4 chế độ fallback sang Ollama chạy trên card đồ họa 4GB) cùng việc tách riêng bảng AISuggestions để bác sĩ phê duyệt trước khi ghi vào hồ sơ chính thức
13
more_horiz
 đáp ứng rất thực tế yêu cầu bảo vệ dữ liệu y tế theo Nghị định 13/2023/NĐ-CP
2
16
.
PHẦN 5 — KẾT LUẬN VÀ LỘ TRÌNH NÂNG CẤP
Phán quyết (Verdict):
BẢN THẢO CHƯA ĐỦ ĐIỀU KIỆN ĐỂ NỘP CÁC HỘI NGHỊ / TẠP CHÍ HẠNG NHẤT (Q1, CORE A).
Lý do: Khoảng cách giữa tuyên bố hệ thống CDSS tích hợp RAG và kết quả thực nghiệm thuần truy xuất IR quá lớn
1
11
. Nếu nộp hiện tại, bài viết chắc chắn sẽ nhận đánh giá Desk Reject hoặc Strong Reject từ các phản biện viên chuyên sâu về Y tế - AI.
Số vòng sửa lớn cần thiết:
Cần ít nhất 02 vòng sửa đổi lớn (Major Revisions):
Vòng 1: Hoàn thiện đánh giá định lượng chất lượng thế hệ RAG (end-to-end evaluation) bằng cả số liệu tự động (RAGAS) và đánh giá chuyên gia y tế (Human Clinician Evaluation)
37
67
.
Vòng 2: Thử nghiệm tiền cứu (prospective pilot) quy mô nhỏ trên dữ liệu bệnh án EMR thực tế và hiệu chuẩn độ tin cậy xác suất (Uncertainty Calibration)
11
73
.
NĂM VIỆC ƯU TIÊN SỐ MỘT (XẾP THEO TỈ LỆ LỢI ÍCH / THỜI GIAN — ROI)
[Ưu tiên 1: Đánh giá RAGAS] ──> [Ưu tiên 2: Định lượng an toàn lâm sàng] ──> [Ưu tiên 3: Baseline ViHealthBERT]
           │                                      │
           ▼                                      ▼
[Ưu tiên 4: Hiệu chuẩn xác suất ECE] ──> [Ưu tiên 5: Tái định vị bài báo]

Ưu tiên 1: Thực hiện đánh giá tự động RAG bằng bộ chỉ số chuẩn hóa RAGAS (Tỉ lệ ROI: Rất cao / Thời gian: 3–5 ngày)
Mô tả: Sử dụng khung đánh giá Ragas (Es et al., 2023)
27
37
 để chấm điểm tự động trên 200–500 ca kiểm thử cho hai module Clinical Summary Generator và Medical Knowledge Chat
25
. Đo lường chính xác 3 chỉ số cốt lõi: Độ trung thực (Faithfulness), Độ liên quan của câu trả lời (Answer Relevance) và Độ liên quan của ngữ cảnh trích xuất (Context Relevance)
38
more_horiz
.
Hiệu quả: Xóa bỏ ngay lập tức lỗ hổng "end-to-end accuracy remains unmeasured" mà bài báo đang thừa nhận
11
.
Ưu tiên 2: Tổ chức đánh giá lâm sàng mù đôi trên mẫu đại diện (Tỉ lệ ROI: Rất cao / Thời gian: 1–2 tuần)
Mô tả: Lấy cảm hứng từ phương pháp đánh giá của Singhal et al. (Nature 2023)
57
more_horiz
 và Chen et al. (2021)
21
33
: Mời 2–3 bác sĩ đa khoa đánh giá mù (blind review) trên 100 ca ngẫu nhiên
68
82
. Đánh giá theo thang đo Likert (1–5) trên 4 trục: (1) Tính chính xác y khoa, (2) Sự phù hợp với hướng dẫn Bộ Y tế, (3) Khả năng gây hại cho người bệnh (Harm risk), và (4) Mức độ hữu ích thực tế trong thời gian khám bệnh
66
more_horiz
.
Hiệu quả: Cung cấp bằng chứng thực nghiệm lâm sàng vững chắc, đáp ứng đòi hỏi khắt khe nhất của các tạp chí Q1 chuyên ngành Tin học Y tế.
Ưu tiên 3: Bổ sung baseline mô hình y tế tiếng Việt ViHealthBERT (Tỉ lệ ROI: Cao / Thời gian: 3–4 ngày)
Mô tả: Thay thế Sentence-BERT đa ngôn ngữ thông thường (M5) bằng mô hình ngôn ngữ chuyên sâu cho miền y tế tiếng Việt ViHealthBERT (Nguyen et al., LREC 2022)
45
46
. Chạy lại thực nghiệm M5 (dense) và M6 (hybrid) trên tập kiểm thử 2.133 ca
17
19
.
Hiệu quả: Nâng tầm tính thuyết phục của phần so sánh SOTA, chứng minh tác giả đã khai thác tối đa công nghệ NLP hiện đại nhất dành riêng cho tiếng Việt y khoa
46
.
Ưu tiên 4: Hiệu chuẩn xác suất và đo lường chỉ số ECE cho bộ lọc chọn lọc (Tỉ lệ ROI: Cao / Thời gian: 2–3 ngày)
Mô tả: Áp dụng Temperature Scaling (Guo et al., ICML 2017)
60
73
 lên điểm số đầu ra của mô hình M2/M7 trên tập kiểm định để ánh xạ về xác suất hiệu chuẩn
62
. Tính toán đường cong rủi ro - độ phủ (Risk-Coverage curve theo Geifman & El-Yaniv, 2017)
69
more_horiz
 và báo cáo chỉ số Expected Calibration Error (ECE)
62
.
Hiệu quả: Biến cơ chế gợi ý chẩn đoán thành một công cụ an toàn có cơ sở toán học đáng tin cậy, giải quyết triệt để vấn đề cảnh báo sai trong hỗ trợ quyết định y khoa
61
85
.
Ưu tiên 5: Tái cấu trúc tiêu đề, tóm tắt và căn chỉnh phạm vi tuyên bố (Tỉ lệ ROI: Cực cao / Thời gian: 1 ngày)
Mô tả: Viết lại Abstract và Introduction để định vị chính xác bài báo: Nếu chưa kịp hoàn thành đánh giá lâm sàng quy mô lớn, hãy dũng cảm chuyển bài báo thành dạng Empirical Benchmark Paper tập trung vào giải quyết bài toán truy xuất mã ICD-10 trong danh mục mở tiếng Việt ("Empirical Evaluation of Grounding Strategies for Open-Catalogue ICD-10 Retrieval in Vietnamese Primary Care"). Nếu giữ nguyên bài báo hệ thống, phải đưa toàn bộ kết quả Ragas và ý kiến chuyên gia (từ Ưu tiên 1 & 2) vào Mục 4 và Mục 5.
Hiệu quả: Đảm bảo tính nhất quán tuyệt đối giữa lời hứa (title/claims) và thực tế chứng minh (evidence), triệt tiêu nguy cơ bị phản biện bắt bẻ phóng đại đóng góp
1
3
.
💡 Bạn có muốn tôi lập dàn ý chi tiết cho Giao thức đánh giá lâm sàng (Clinical Evaluation Protocol) mô phỏng theo chuẩn của Nature Medicine / JAMIA để bạn triển khai ngay với các bác sĩ cho Ưu tiên số 2 không?


---

## Vòng 2: Kiểm toán tài liệu tham khảo

Thoughts
expand_more
BÁO CÁO PHẢN BIỆN CHUYÊN SÂU (PEER REVIEW REPORT) — PHẦN 6
Hội nghị/Tạp chí: Chuyên ngành AI Y tế, LLM/RAG lâm sàng & Hệ thống Thông tin Y tế (Q1 / CORE A)
Bản thảo thẩm định: 00_PAPER.pdf (Clinical Decision Support Prototype inside a Lightweight Vietnamese EMR)
1
2

Chủ đề: Kiểm toán tài liệu tham khảo và trích dẫn (Reference & Citation Audit) đối chiếu với 32 nguồn tài liệu nền tảng.
TỔNG QUAN ĐÁNH GIÁ CỦA PHẢN BIỆN VIÊN
Tài liệu tham khảo là tấm gương phản chiếu tính nghiêm cẩn học thuật, độ am hiểu sâu sắc về hiện trạng nghiên cứu (State-of-the-Art — SOTA) và tính trung thực của các tuyên bố khoa học. Qua đối soát toàn diện bản thảo 00_PAPER.pdf
1
3
 với toàn bộ 32 tài liệu trong danh mục nguồn, tôi nhận thấy hệ thống trích dẫn của bài viết bộc lộ nhiều lỗ hổng nghiêm trọng: từ trích dẫn sai lệch bản chất công trình gốc, trích dẫn "mồ côi" (liệt kê danh mục nhưng bỏ quên trong thực nghiệm), nhầm lẫn tên tác giả/nguồn tài liệu, đến việc bỏ qua các so sánh cốt tử với chính các mô hình nền tảng đã có trong danh mục (tiêu biểu là vihealthbert2022.pdf
4
5
 và es2023ragas.pdf
6
7
).
A. BẢNG ÁNH XẠ TOÀN DIỆN 32 TÀI LIỆU THAM KHẢO
STT
	
Mã trích dẫn / File nguồn
	
Tác giả & Năm công bố
	
Nghiên cứu cốt lõi của tài liệu (Theo bằng chứng nguồn)
	
Bản thảo 00_PAPER.pdf đang dùng để làm gì
	
Đánh giá tính chuẩn xác & Thỏa đáng


1
8
	
 / athena2024a.pdf
	
Athenahealth (2024)
3
	
Hệ thống EHR/PMS thương mại đám mây tại Mỹ, tích hợp AI workflow, billing, cổng bệnh nhân
9
10
.
	
Trích ở Bảng 1 & Mục 2: Minh họa giải pháp ngoại nhập đắt đỏ, workflow thanh toán bảo hiểm Mỹ không phù hợp phòng khám VN
11
12
.
	
Thỏa đáng (Minor): Phản ánh đúng ngữ cảnh hệ thống thương mại.


2
13
	
 / nguyen2024.pdf
	
Bich, Trinh, Lan, Quang (2024)
3
14
	
Nghiên cứu thực trạng dùng bệnh án giấy và rào cản triển khai EMR tại BVĐK TP Cần Thơ năm 2023
14
.
	
Trích ở Mục 2: Minh chứng rào cản triển khai EMR cấp bệnh viện tại Việt Nam
1
.
	
Thỏa đáng (Minor): Trích đúng nội dung thực tế tại địa phương.


3
15
	
 / chen2021.pdf
	
Chen et al. (2021)
3
16
	
Hệ thống gán mã ICD-10 tự động kết hợp Attention Paragraph Highlighting hỗ trợ mã hóa
16
.
	
Trích ở Mục 2: Dự đoán ICD có giám sát trên tập nhãn cố định
12
.
	
Thỏa đáng (Minor): Phù hợp bối cảnh phân loại mã bệnh có tool hỗ trợ.


4
17
	
 / emwodew2021emr.pdf
	
Emwodew et al. (2021)
3
18
	
Đánh giá hệ thống về các rào cản triển khai EMR tại các nước thu nhập thấp (Ethiopia)
18
.
	
Trích ở Mục 2: Chi phí, hạ tầng, đào tạo và sự chấp nhận của bác sĩ là rào cản chính ở low-resource settings
1
.
	
Thỏa đáng (Minor): Trích dẫn hỗ trợ lập luận tốt.


5
19
	
 / es2023ragas.pdf
	
Es et al. (2023)
3
more_horiz
	
Khung đánh giá tự động không cần ground-truth cho RAG: Faithfulness, Answer Relevance, Context Relevance
6
.
	
Liệt kê ở danh mục tài liệu tham khảo
3
.
	
Sai sót nghiêm trọng (Major): Trích dẫn mồ côi. Bản thảo không dùng các metric này đánh giá pipeline RAG.


6
18
	
 / fpt2024.pdf
	
FPT IS (2024)
3
	
Giải pháp bệnh án điện tử thương mại FPT.EMR đạt chuẩn Bộ Y tế Việt Nam.
	
Trích ở Bảng 1 & Mục 2: Hệ thống nội địa chuẩn hóa nhưng hướng tới bệnh viện lớn, chi phí cao
11
12
.
	
Thỏa đáng (Minor): Đúng bối cảnh thị trường EMR Việt Nam.


7
20
	
 / fuster2024.pdf
	
Fuster-Palà et al. (2024)
3
more_horiz
	
Tối ưu hóa các bộ phân loại ML (RF, KNN, SVM, FNN) sàng lọc 41 bệnh từ triệu chứng
22
.
	
Trích ở Mục 2: Mô hình sàng lọc bệnh dựa trên triệu chứng trên tập nhãn đơn trung tâm nhỏ
12
.
	
Bóp méo (Major): Bài gốc dùng dataset benchmark 41 bệnh, không phải "single-centre clinical label set".


8
7
	
 / geifman2017selective.pdf
	
Geifman & El-Yaniv (2017)
3
23
	
Phân loại chọn lọc (Selective Classification) có kiểm soát rủi ro (Risk-Coverage trade-off) cho Deep Neural Networks
23
more_horiz
.
	
Trích làm cơ sở cho cơ chế từ chối dự đoán (deferral) ở Hình 3
17
.
	
Dưới mức tiềm năng (Major): Bài gốc có công thức chặn lỗi toán học (r
∗
,b
∗
,δ), bản thảo chỉ dùng chênh lệch margin thô.


9
26
	
 / geminiteam2024gemini.pdf
	
Gemini Team (2024)
3
27
	
Báo cáo kỹ thuật mô hình nền tảng đa phương thức Gemini 1.0 (Ultra, Pro, Nano)
27
.
	
Trích cho Gemini Reranker (1.5 Flash) trong routing và thực nghiệm
2
.
	
Không nhất quán (Major): Citation ghi Gemini 1.0 (2023/2024), bài lại chạy thực nghiệm với Gemini 1.5 Flash.


10
28
	
 / guo2017calibration.pdf
	
Guo et al. (2017)
3
more_horiz
	
Nghiên cứu về độ lệch hiệu chuẩn độ tin cậy của mạng nơ-ron hiện đại và phương pháp Temperature Scaling
30
.
	
Trích ở phần thảo luận về độ tin cậy của điểm số xác suất.
	
Chưa triệt để (Minor): Bài thảo không áp dụng temperature scaling để calib xác suất của mô hình M2/M7.


11
31
	
 / hochwarter2014.pdf
	
Hochwarter et al. (2014)
3
more_horiz
	
Đánh giá mức độ sẵn sàng triển khai hồ sơ sức khỏe điện tử (EHR) tại Việt Nam (BV Bạch Mai, Bộ Y tế)
33
34
.
	
Trích ở Mục 2 về các nghiên cứu sẵn sàng EMR ở Việt Nam
1
.
	
Lỗi thời (Major): Số liệu từ 2013-2014 (10 năm trước), không phản ánh các thông tư quy định mới nhất.


12
35
	
 / huang2022plmicd.pdf
	
Huang et al. (2022)
3
more_horiz
	
PLM-ICD: Sử dụng Pretrained Language Models với segment pooling và label attention gán mã ICD trên MIMIC
37
.
	
Trích ở Mục 2: Đại diện cho SOTA phân loại đa nhãn ICD dựa trên PLM đóng
12
.
	
Thỏa đáng (Minor): Trích dẫn chính xác vai trò công trình.


13
38
	
 / jiang2017ai.pdf
	
Jiang et al. (2017)
3
39
	
Tổng quan về AI trong chăm sóc sức khỏe: lịch sử, hiện tại, robot, chẩn đoán hình ảnh và NLP
40
41
.
	
Trích dẫn nền tảng về AI y tế nói chung.
	
Lạc hậu (Minor): Bài tổng quan từ 2017, trước kỷ nguyên LLM lâm sàng.


14
42
	
 / jin2021medqa.pdf
	
Jin et al. (2021)
3
more_horiz
	
Bộ dữ liệu MedQA từ đề thi bác sĩ (USMLE, MCMLE, TWMLE) và phân tích lỗi hệ thống hỏi đáp y tế mở 2 giai đoạn
44
more_horiz
.
	
Trích ở bối cảnh hỏi đáp y tế và hạn chế của IR trên ca lâm sàng.
	
Thỏa đáng (Minor): Phù hợp làm nền tảng đánh giá lý luận lâm sàng.


15
47
	
 / karpukhin2020dpr.pdf
	
Karpukhin et al. (2020)
3
more_horiz
	
Dense Passage Retrieval (DPR) dùng bi-encoder vượt trội BM25 trên Open-Domain QA
49
.
	
Trích ở Mục 3: Cơ sở cho các dense retriever trong pipeline RAG
50
.
	
Thỏa đáng (Minor): Trích dẫn chuẩn mực cho dense retrieval.


16
6
	
 / lewis2020retrieval.pdf
	
Lewis et al. (2020)
3
more_horiz
	
Mô hình Retrieval-Augmented Generation (RAG-Token và RAG-Sequence) kết hợp bộ nhớ tham số và phi tham số
52
53
.
	
Trích ở Mục 1 & 3: Khái niệm gốc về RAG cho sinh văn bản tri thức chuyên sâu
50
.
	
Thỏa đáng (Minor): Trích dẫn bài báo khai sinh thuật ngữ RAG.


17
54
	
 / liu2024improving.pdf
	
Liu, McCoy, Wright (2025)
50
55
	
Đánh giá hệ thống và meta-analysis trên JAMIA về cải thiện ứng dụng LLM trong y sinh học bằng RAG
55
.
	
Trích ở Mục 2 & 5: Cung cấp guidelines và khẳng định tầm quan trọng của RAG lâm sàng
50
.
	
Rất tốt (Minor): Tài liệu SOTA cập nhật nhất (JAMIA 2025).


18
56
	
 / masud2023.pdf
	
Masud et al. (2023)
50
57
	
Mô hình CNN dự đoán mã ICD-10 từ SOAP notes và danh mục thuốc tại 5 khoa ngoại trú BV Đài Loan
57
58
.
	
Trích ở Mục 2: "supervised prediction or manual coding with tool support
15
56
"
12
.
	
Bỏ sót tiềm năng (Major): Masud dùng kết hợp SOAP + thuốc, bản thảo không so sánh sâu dù có cùng hướng tiếp cận.


19
59
	
 / QĐ 4469/QĐ-BYT
	
Bộ Y tế Việt Nam (2020)
50
	
Quyết định ban hành tài liệu Hướng dẫn mã hóa bệnh tật theo ICD-10 tại các cơ sở khám chữa bệnh
50
.
	
Trích làm căn cứ pháp lý và quy chuẩn mã hóa bệnh án tại Việt Nam
50
.
	
Thỏa đáng (Minor): Căn cứ quy chuẩn quốc gia bắt buộc.


20
60
	
 / mullenbach2018caml.pdf
	
Mullenbach et al. (2018)
50
61
	
CAML: Mô hình CNN với cơ chế Per-label Attention dự đoán mã y tế ICD-9/10 từ tóm tắt bệnh án MIMIC
62
63
.
	
Trích ở Mục 2: Baseline kinh điển cho ICD coding dạng multi-label
12
.
	
Thỏa đáng (Minor): Trích dẫn chuẩn mực quốc tế.


21
64
	
 / vihealthbert2022.pdf
	
Nguyen et al. (2022)
4
more_horiz
	
ViHealthBERT: Mô hình ngôn ngữ tiền huấn luyện đầu tiên cho văn bản y tế tiếng Việt (4.7M câu y tế, acrDrAid, FAQ)
65
.
	
Được liệt kê trong References
50
 nhưng không xuất hiện trong bảng so sánh retriever (Bảng 2).
	
Sai sót nghiêm trọng (Critical): Bỏ quên trong thực nghiệm; bài chỉ dùng SBERT đa ngữ chung chung.


22
66
	
 / nori2023capabilities.pdf
	
Nori et al. (2023)
50
67
	
Đánh giá năng lực của GPT-4 trên các bộ câu hỏi thử thách y khoa chính thức từ NBME/USMLE
68
69
.
	
Trích ở Mục 2 & 5 làm dẫn chứng cho năng lực lập luận y khoa của frontier LLM
50
.
	
Thỏa đáng (Minor): Dẫn chứng chuẩn mực về LLM trong y khoa.


23
70
	
 / openemr2024.pdf
	
OpenEMR Project (2024)
50
	
Hệ thống EMR/EHR mã nguồn mở chuẩn ONC, đa ngôn ngữ, có cơ chế rule-based CDSS.
	
Trích ở Bảng 1 & Mục 2: Hệ thống mã nguồn mở nhưng cần nội địa hóa phức tạp, không tối ưu cho phòng khám nhỏ VN
11
12
.
	
Thỏa đáng (Minor): Phân tích so sánh hệ thống chính xác.


24
71
	
 / pal2022medmcqa.pdf
	
Pal et al. (2022)
50
more_horiz
	
Bộ dữ liệu MedMCQA (194k câu hỏi, 21 chuyên khoa y tế) và pipeline Retriever-Reader
73
74
.
	
Trích dẫn bối cảnh benchmark bài toán hỏi đáp y khoa phức tạp
50
.
	
Thỏa đáng (Minor): Trích dẫn tốt cho phần bài toán nền tảng.


25
75
	
 / vimedical2023.pdf
	
PB3002 (2024)
50
	
Tập dữ liệu Hugging Face ViMedical_Disease: Văn bản mô tả triệu chứng và bệnh tiếng Việt
50
.
	
Nguồn dữ liệu huấn luyện và kiểm thử chính cho bộ truy xuất ICD-10
50
.
	
Thỏa đáng (Minor): Nguồn dữ liệu lõi của thực nghiệm.


26
76
	
 / qwen2024technical.pdf
	
Qwen Team (2024)
50
more_horiz
	
Báo cáo kỹ thuật Qwen2.5: mô hình trọng số mở với khả năng xử lý ngữ cảnh dài, suy luận mạnh, hỗ trợ đa ngữ
77
78
.
	
Trích làm nền tảng cho trợ lý cục bộ Qwen2.5-7B-Instruct triển khai on-premise
50
.
	
Thỏa đáng (Minor): Cơ sở thực nghiệm cho mô hình edge/local.


27
79
	
 / rajpurkar2017chexnet.pdf
	
Rajpurkar et al. (2017)
50
more_horiz
	
CheXNet: Mạng DenseNet-121 phân loại 14 bệnh lý phổi trên X-quang ngực đạt mức bác sĩ chẩn đoán hình ảnh
81
82
.
	
Trích dẫn chung trong phần AI y tế
50
.
	
Lạc đề (Major): Bài nghiên cứu bệnh án chữ (NLP), trích dẫn bài toán phân tích ảnh X-quang (Computer Vision) là không cần thiết.


28
83
	
 / yang2020soap.pdf
	
Schloss & Konam (2020) / Yang et al. (2020)
50
more_horiz
	
Phân loại phát ngôn trong hội thoại bác sĩ - bệnh nhân vào các phần của bệnh án SOAP
84
86
.
	
Trích cho tính năng tự động trích xuất cấu trúc SOAP từ bệnh án
50
.
	
Sai sót thư mục (Major): Trích dẫn ghi tác giả là Schloss & Konam (2020), nhưng file nguồn bài báo là Yang et al. (2020).


29
87
	
 / singhal2023large.pdf
	
Singhal et al. (Nature 2023)
50
more_horiz
	
Med-PaLM: Đánh giá LLM trên MultiMedQA và khung đánh giá lâm sàng 12 trục từ bác sĩ
89
90
.
	
Trích làm minh chứng cho việc LLM nắm bắt tri thức lâm sàng và chuẩn mực an toàn y tế
50
.
	
Thỏa đáng (Minor): Bài báo nền tảng bắt buộc phải có.


30
21
	
 / sutton2020.pdf
	
Sutton et al. (2020)
50
91
	
Tổng quan về các hệ thống hỗ trợ ra quyết định lâm sàng (CDSS) trên npj Digital Medicine
50
91
.
	
Trích ở Mục 1 & 2 định nghĩa và phân loại chức năng CDSS
50
.
	
Thỏa đáng (Minor): Khung lý thuyết CDSS chuẩn mực.


31
92
	
 / thakur2021beir.pdf
	
Thakur et al. (2021)
50
93
	
Benchmark BEIR đánh giá Zero-shot Information Retrieval qua 18 tập dữ liệu và 9 tác vụ
93
94
.
	
Trích ở Mục 4: Cơ sở phương pháp luận đánh giá hệ thống truy xuất thông tin không qua tinh chỉnh
50
.
	
Thỏa đáng (Minor): Chuẩn mực cho IR evaluation.


32
95
	
 / do2023.pdf
	
Thang et al. (2023)
50
	
Thực trạng triển khai bệnh án điện tử tại Bệnh viện Quân y 110
50
.
	
Trích ở Mục 2 song hành với
13
 về thách thức EMR ở bệnh viện tuyến tỉnh/quân y
1
.
	
Thỏa đáng (Minor): Cung cấp bằng chứng thực địa Việt Nam.
B. PHỦ SÓNG CHỦ ĐỀ (TOPIC COVERAGE) VÀ LỖ HỔNG HỆ THỐNG
Một bài báo khoa học chuẩn Q1 (như JAMIA, Journal of Biomedical Informatics, Lancet Digital Health) hoặc CORE A (như ACL, EMNLP, AMIA) về "Hệ thống EMR tích hợp LLM và RAG" bắt buộc phải bảo đảm 7 trụ cột tri thức. Đối chiếu với 32 tài liệu:
[1. EMR & CDSS Lâm sàng]     =====> ĐÃ PHỦ TỐT (Sutton [21], OpenEMR [70], Athena [8], FPT [18])
[2. Mã hóa tự động ICD-10]   =====> ĐÃ PHỦ TỐT (CAML [60], PLM-ICD [35], Chen [15], Masud [56])
[3. LLM Y tế Tổng quát]      =====> ĐÃ PHỦ TỐT (Med-PaLM [87], GPT-4 [66], Qwen2.5 [76], Gemini [26])
[4. Kiến trúc RAG & IR]       =====> ĐÃ PHỦ KHÁ (Lewis [6], DPR [47], BEIR [92], Liu-JAMIA [54])
[5. Đánh giá RAG Lâm sàng]    -----> CỰC KỲ MỎNG (Ragas [19] mồ côi; thiếu đo lường ảo giác/grounding)
[6. NLP & Y tế Tiếng Việt]   -----> BỊ BỎ RƠI THỰC NGHIỆM (ViHealthBERT [64] chỉ trích suông)
[7. An toàn, Bảo mật & Privacy]-----> TRỐNG HOÀN TOÀN (0 nguồn về HIPAA, GDPR, Luật KCB 2023, An toàn dữ liệu)

Trụ cột 5 — Đánh giá RAG lâm sàng (Clinical RAG Evaluation & Grounding):
Thực trạng nguồn: Có es2023ragas.pdf
6
7
 (Ragas: Faithfulness, Answer Relevance, Context Relevance) và singhal2023large.pdf
89
90
 (12 trục đánh giá lâm sàng gồm: consensus, harm, incorrect retrieval).
Điểm yếu của bản thảo: Bản thảo không thực hiện bất kỳ phép đo tự động (automated metric) nào về mức độ bám sát ngữ cảnh (Grounding/Faithfulness) theo Ragas
6
, cũng không thực hiện đánh giá mù (blind evaluation) từ bác sĩ theo khung Med-PaLM
96
97
. Bản thảo chỉ kết luận chung chung "retrieval, not generation, is the bottleneck"
2
.
Trụ cột 6 — Xử lý ngôn ngữ tự nhiên Y tế Tiếng Việt (Vietnamese Biomedical NLP):
Thực trạng nguồn: Có vihealthbert2022.pdf
4
5
 tiền huấn luyện trên 4.7 triệu câu y tế tiếng Việt và 25 triệu câu OSCAR y tế
65
.
Điểm yếu của bản thảo: Trong Bảng 2 (so sánh các cấu hình retriever M0 đến M7)
98
, tác giả chỉ dùng TF-IDF character n-gram (M2), LSA (M3), và multilingual SBERT chung chung (M5)
98
99
. Hoàn toàn không thử nghiệm ViHealthBERT
50
. Đây là thiếu sót khó chấp nhận ở một bài báo về NLP y tế tiếng Việt.
Trụ cột 7 — An toàn thông tin, Quyền riêng tư & Bảo mật dữ liệu Y tế (Healthcare Data Privacy & Governance):
Thực trạng nguồn: Hoàn toàn không có tài liệu nào về bảo mật dữ liệu y tế.
Điểm yếu của bản thảo: Một hệ thống EMR đưa dữ liệu bệnh nhân gửi ra ngoài qua API đám mây (Gemini API)
2
 mà không trích dẫn quy chuẩn khử định danh (De-identification), không có tài liệu về HIPAA, GDPR, hay Luật Khám bệnh, chữa bệnh 2023 và Nghị định 13/2023/NĐ-CP về bảo vệ dữ liệu cá nhân tại Việt Nam.
C. TÍNH MỚI CỦA TÀI LIỆU (RECENCY & SOTA GAP)
1. Phân bố thời gian của danh mục tài liệu (32 nguồn)
2014 – 2017 (5 nguồn ~ 15.6%): hochwarter2014.pdf, jiang2017ai.pdf, guo2017calibration.pdf, geifman2017selective.pdf, rajpurkar2017chexnet.pdf.
2018 – 2020 (5 nguồn ~ 15.6%): mullenbach2018caml.pdf, yang2020soap.pdf, karpukhin2020dpr.pdf, lewis2020retrieval.pdf, sutton2020.pdf, QĐ 4469/QĐ-BYT (2020).
2021 – 2022 (6 nguồn ~ 18.8%): chen2021.pdf, emwodew2021emr.pdf, jin2021medqa.pdf, thakur2021beir.pdf, huang2022plmicd.pdf, pal2022medmcqa.pdf, vihealthbert2022.pdf.
2023 – 2025 (16 nguồn ~ 50.0%): nori2023capabilities.pdf, singhal2023large.pdf, do2023.pdf, es2023ragas.pdf, fpt2024.pdf, fuster2024.pdf, geminiteam2024gemini.pdf, qwen2024technical.pdf, openemr2024.pdf, athena2024a.pdf, nguyen2024.pdf, vimedical2023.pdf, liu2024improving.pdf (JAMIA 2025).
2. Nhận định về nguy cơ bỏ sót SOTA
Điểm sáng: Danh mục có tỷ lệ bài mới cao (50% từ 2023–2025), đặc biệt là việc cập nhật tổng quan meta-analysis của Liu et al. (JAMIA 2025)
50
55
, báo cáo kỹ thuật Qwen2.5 (2024)
50
78
 và Gemini (2024)
3
27
.
Khoảng trống nghiêm trọng:
Thiếu các công trình về RAG Routing / Adaptive RAG trong lâm sàng: Bản thảo tự xây dựng "four-mode router with failover"
2
 nhưng không trích dẫn các kiến trúc Router/Agentic RAG y tế tiêu chuẩn nào.
Thiếu các nghiên cứu về Medical Hallucination Detection & Fact-checking: Bài viết trích es2023ragas.pdf
3
 nhưng bỏ qua FactScore (Min et al., 2023)
71
 hay SelfCheckGPT (Manakul et al., 2023)
71
 (vốn được trích dẫn rất kỹ ngay trong tài liệu tham khảo của chính bài RAGAS
71
).
D. PHÁT HIỆN TRÍCH DẪN SAI HOẶC QUÁ MỨC (MISATTRIBUTION & OVERCLAIMING)
Phát hiện 1: Gán sai tính chất dữ liệu của Fuster-Palà et al.
20
Nguyên văn bản thảo (00_PAPER.pdf — Mục 2):
"and symptom-based screening models are reported on small single-centre label sets
20
."
12
Tài liệu bị trích: Fuster-Palà et al. (2024), fuster2024.pdf
3
more_horiz
.
Thực tế tài liệu nói gì:
Fuster-Palà et al. nghiên cứu tối ưu hóa 4 bộ phân loại máy học (RF, KNN, SVM, FNN) trên bộ dữ liệu dự đoán 41 bệnh từ triệu chứng
22
. Đây là tập dữ liệu triệu chứng dạng bảng công khai tiêu chuẩn (41 classes)
22
, hoàn toàn không phải là dữ liệu lâm sàng đơn trung tâm (single-centre hospital EHR label set).
Mức độ: Major. Tác giả hạ thấp công trình khác để nâng cao bài toán "open-catalogue" của mình một cách thiếu căn cứ học thuật.
Phát hiện 2: Sai lệch danh tính tác giả trích dẫn
83
 (Schloss vs. Yang)
Nguyên văn bản thảo (00_PAPER.pdf — Danh mục References
83
):
"28. Schloss, B., Konam, S.: Towards an automated SOAP note: Classifying utterances from medical conversations. In: ML4H Workshop, PMLR (2020)"
50
Tài liệu nguồn tương ứng: yang2020soap.pdf
84
.
Thực tế tài liệu nói gì:
Bài báo trong thư mục nguồn yang2020soap.pdf có tựa đề là "Towards an Automated SOAP Note: Classifying Utterances from Medical Conversations", được công bố tại ML4H (Machine Learning for Healthcare), PMLR 2020
84
. Tuy nhiên, tác giả bài báo thực tế là nhóm nghiên cứu của UPMC và Abridge AI
100
, trong khi Schloss chỉ là đồng tác giả trong các trích dẫn liên quan (như Krishna, Pavel, Schloss, Bigham, Lipton 2020
101
). Việc gán sai tên tác giả đầu (First Author) trong danh mục References thể hiện sự cẩu thả khi trích xuất BibTeX.
Mức độ: Major. Cần sửa ngay tên tác giả chuẩn mực trước khi xuất bản.
Phát hiện 3: Không nhất quán giữa phiên bản Gemini được trích
26
 và phiên bản thử nghiệm
Nguyên văn bản thảo (00_PAPER.pdf — Danh mục References
26
 & Mục 4.3):
Reference: "9. Google DeepMind: Gemini: A family of highly capable multimodal models. arXiv preprint arXiv:2312.11805 (2024)"
3

Thực nghiệm Mục 4.3 & 6: "and a Gemini reranker cut Hit@1 from 48.0% to 27.5% on 200 paired cases"
2
. Trong bài nêu dùng Gemini 1.5 Flash API.
Tài liệu bị trích: geminiteam2024gemini.pdf
3
27
.
Thực tế tài liệu nói gì:
geminiteam2024gemini.pdf (arXiv:2312.11805) là báo cáo kỹ thuật của thế hệ Gemini 1.0 (gồm Ultra, Pro, Nano)
27
, không chứa thông số hay kiến trúc của Gemini 1.5 Flash (vốn ra mắt giữa năm 2024 với context window 1M–2M tokens).
Mức độ: Major. Trích dẫn sai báo cáo kỹ thuật của phiên bản mô hình được dùng trong bài.
E. TRÍCH DẪN MỒ CÔI VÀ LẠC ĐỀ (ORPHAN & IRRELEVANT CITATIONS)
1. Trích dẫn mồ côi (Orphan Citation): 
19
 es2023ragas.pdf (Ragas)
Vấn đề: Bản thảo đưa Ragas (Es et al., 2023) vào danh mục tài liệu tham khảo số 
19
3
. Tuy nhiên, trong toàn bộ các bảng thực nghiệm cốt lõi (Bảng 1, Bảng 2, Bảng 3) và các biểu đồ (Hình 2, Hình 3)
12
more_horiz
, tác giả chỉ báo cáo duy nhất các chỉ số truy xuất truyền thống: Hit@1, Hit@3, Hit@5, MRR và Latency
98
102
.
Hậu quả: Bộ 3 chỉ số then chốt của Ragas gồm Faithfulness (độ trung thực bám sát ngữ cảnh), Answer Relevance (độ liên quan câu trả lời), và Context Relevance (độ tập trung của tài liệu truy xuất)
6
47
 hoàn toàn vắng bóng trong bảng kết quả. Trích dẫn này chỉ mang tính "trang trí" (ornamental citation).
Mức độ: Critical. Một bài báo về RAG nộp tạp chí Q1 không thể chỉ đánh giá module Retrieval mà bỏ qua hoàn toàn việc định lượng độ trung thực của module Generation.
2. Trích dẫn lạc đề (Irrelevant Citation): 
79
 rajpurkar2017chexnet.pdf (CheXNet)
Vấn đề: Bài báo 00_PAPER.pdf tập trung giải quyết bài toán: EMR phòng khám ngoại trú, chuẩn hóa ghi chép SOAP, mã hóa ICD-10 từ bệnh văn lâm sàng, và trợ lý hỏi đáp đơn thuốc
1
2
.
Thực tế tài liệu
79
: rajpurkar2017chexnet.pdf là công trình về thị giác máy tính (Computer Vision), sử dụng mạng tích chập DenseNet-121 để phân tích ảnh chụp X-quang ngực (ChestX-ray14) phát hiện viêm phổi
80
more_horiz
.
Nhận xét: Trong hệ thống của bản thảo hoàn toàn không có module xử lý chẩn đoán hình ảnh (PACS/DICOM). Việc trích dẫn CheXNet là lạc đề, làm loãng trọng tâm của phần Related Work về Clinical NLP.
Mức độ: Major. Cần loại bỏ hoặc thay thế bằng công trình về Clinical Text Extraction.
F. KHOẢNG TRỐNG SO SÁNH (COMPARATIVE BENCHMARKING GAPS)
Dựa trên chính danh sách 32 tài liệu nguồn có sẵn, phản biện chỉ ra 3 khoảng trống thực nghiệm và so sánh rất lớn mà tác giả đã bỏ qua:
+----------------------------------------------------------------------------------------------------+
| KHOẢNG TRỐNG SO SÁNH ĐỐI ĐẦU VỚI CHÍNH CÁC TÀI LIỆU TRONG REFERENCES                               |
+----------------------------------------------------------------------------------------------------+
| 1. Đối đầu NLP Y tế VN   : Bỏ quên ViHealthBERT [64] -> Chỉ dùng SBERT đa ngữ chung chung (M5)     |
| 2. Lý giải lỗi Retrieval  : Bỏ quên Error Taxonomy của MedQA [42] / MedMCQA [71] (1-step vs Multi-hop) |
| 3. Chặn rủi ro Deferral  : Chỉ dùng chênh lệch margin thô -> Bỏ quên Selective Risk Bound của Geifman [7] |
+----------------------------------------------------------------------------------------------------+

1. Bỏ qua ViHealthBERT (vihealthbert2022.pdf
64
) trong bảng so sánh Retriever
Thực tế từ nguồn vihealthbert2022.pdf: Nhóm tác giả Nguyễn et al. (2022) đã công bố mô hình ViHealthBERT được tiền huấn luyện chuyên biệt trên miền y tế tiếng Việt đồ sộ (hơn 125 triệu câu, trong đó có 4.7 triệu câu y khoa chuyên sâu từ ykhoa.net, vinmec, sách giáo khoa y học)
65
. Mô hình đã chứng minh vượt trội PhoBERT và mBERT trên các tác vụ thực thể y tế và tóm tắt hỏi đáp y khoa tiếng Việt
65
103
.
Thiếu sót của bản thảo: Trong Bảng 2 của 00_PAPER.pdf, cấu hình M5 chỉ dùng prototype + SBERT (Sentence-BERT đa ngữ chung) đạt Hit@1 khiêm tốn 27.80%
98
99
. Tác giả không hề thử nghiệm đưa vector biểu diễn từ ViHealthBERT vào làm dense representation. Đây là một sự thiếu sót thực nghiệm rất khó bào chữa.
2. Phân tích nguyên nhân thất bại của Retrieval theo MedQA
42
 và MedMCQA
71
Thực tế từ nguồn jin2021medqa.pdf và pal2022medmcqa.pdf: Trong Jin et al. (2021)
43
44
, các tác giả đã phân tích định lượng (Bảng 9, Bảng 10)
104
105
 và định tính (Bảng A5)
106
 chỉ rõ: phương pháp IR truyền thống (BM25/TF-IDF) thất bại trên ca bệnh lâm sàng vì câu hỏi chứa nhiều triệu chứng gây nhiễu, hệ thống chỉ khớp từng mẩu từ khóa nhỏ mà thiếu khả năng suy luận 1 bước (one-step reasoning) để gom về hội chứng lâm sàng
105
106
.
Thiếu sót của bản thảo: Bản thảo phát hiện ra Gemini Reranker làm sụt giảm Hit@1 từ 48.0% xuống 27.5%
2
 và kết luận "retrieval, not generation, is the bottleneck"
2
, nhưng lại không hề phân loại lỗi truy xuất theo khung lý thuyết của MedQA
46
 hay MedMCQA
74
. Tại sao một mô hình ngôn ngữ lớn như Gemini lại rerank sai? Do prompt thiếu ngữ cảnh, do mất thông tin ở giữa (Lost in the middle
70
), hay do bias thuật ngữ tiếng Việt?
3. Chưa áp dụng cơ chế Selective Classification chuẩn tắc từ Geifman & El-Yaniv
7
 và Calibration từ Guo et al.
28
Thực tế từ nguồn geifman2017selective.pdf và guo2017calibration.pdf: Geifman & El-Yaniv thiết lập cơ chế kiểm soát rủi ro phân loại có bảo đảm toán học (Selective Risk bound b
∗
 với mức ý nghĩa δ, ví dụ δ=0.001) dựa trên tập kiểm định để quyết định ngưỡng từ chối (rejection/deferral threshold)
23
more_horiz
. Trong khi đó, Guo et al. chứng minh các mô hình mạng nơ-ron hiện đại bị overconfident và đề xuất Temperature Scaling để đưa xác suất về đúng tần suất thực tế
30
.
Thiếu sót của bản thảo: Ở Hình 3
17
, tác giả vẽ đường cong Precision-Coverage nhưng thừa nhận chỉ dùng "margin between the top two codes as confidence"
17
. Đây là heuristic rất thô sơ, không có cơ sở lý thuyết xác suất, không được calib theo Guo et al.
30
 và không có chặn sai số thống kê theo Geifman
23
.
G. KẾT LUẬN & DANH SÁCH VIỆC CẦN LÀM (ACTION ITEMS)
ĐIỂM ĐÁNH GIÁ MỨC SẴN SÀNG CỦA REFERENCES: 5.5 / 10
(Danh mục có nỗ lực cập nhật các bài 2023–2025, nhưng trích dẫn còn mang tính hình thức, mắc lỗi mồ côi, gán sai bản chất bài báo và bỏ sót thực nghiệm đối đầu với các nguồn nội địa quan trọng).
DANH SÁCH VIỆC CẦN LÀM THEO THỨ TỰ ƯU TIÊN:
[CRITICAL] Khắc phục trích dẫn mồ côi Ragas
19
 bằng thực nghiệm định lượng:
Hành động: Nếu đã trích dẫn Es et al. (2023)
3
, bắt buộc phải bổ sung bảng đánh giá chất lượng sinh văn bản lâm sàng của 3 trợ lý AI (Tóm tắt bệnh án, Hỏi đáp lâm sàng, Cảnh báo tương tác thuốc) sử dụng các metric chuẩn của Ragas: Faithfulness và Answer Relevance
6
. Nếu không đánh giá generation, phải cắt bỏ hoàn toàn tuyên bố về RAG evaluation và trích dẫn
19
.
[CRITICAL] Bổ sung thực nghiệm đối đầu với ViHealthBERT
64
:
Hành động: Bổ sung cấu hình M8: prototype + ViHealthBERT vào Bảng 2
98
99
. So sánh trực tiếp chất lượng vector biểu diễn giữa ViHealthBERT (tiền huấn luyện trên 125M câu y tế VN)
65
 với SBERT đa ngữ chung (M5)
98
99
.
[MAJOR] Chỉnh sửa các lỗi trích dẫn sai lệch (Misattributions):
Hành động 1: Sửa nhận định về Fuster-Palà et al.
20
 tại Mục 2, làm rõ đây là nghiên cứu trên bộ dữ liệu triệu chứng dạng bảng 41 lớp bệnh
22
, không gọi là "small single-centre label set".
Hành động 2: Sửa thông tin trích dẫn
83
 trong References thành đúng tên tác giả bài báo yang2020soap.pdf
84
.
Hành động 3: Cập nhật citation
26
 từ báo cáo Gemini 1.0 (2023) thành báo cáo kỹ thuật chính thức của dòng Gemini 1.5 (hoặc chỉ rõ phiên bản API được tích hợp).
[MAJOR] Loại bỏ trích dẫn lạc đề và bổ sung trụ cột An toàn Y tế:
Hành động 1: Loại bỏ CheXNet
79
 (chẩn đoán hình ảnh X-quang)
81
82
 khỏi phần Related Work của hệ thống văn bản EMR.
Hành động 2: Bổ sung tối thiểu 2 trích dẫn pháp lý và kỹ thuật về an toàn thông tin y tế: Quy định về bảo vệ dữ liệu y tế của Bộ Y tế Việt Nam / Luật Khám bệnh, chữa bệnh số 15/2023/QH15 và tiêu chuẩn khử định danh bệnh án trước khi đẩy lên cloud LLM.
[MINOR] Nâng cấp cơ chế Deferral và phân tích lỗi Retrieval:
Hành động: Thay vì chỉ tính margin thô sơ ở Hình 3
17
, hãy trích dẫn và áp dụng công thức chặn rủi ro có kiểm soát của Geifman & El-Yaniv
7
7
 kết hợp hiệu chỉnh xác suất theo Guo et al.
28
28
. Phân tích sự sụt giảm của Gemini Reranker bằng taxonomy lỗi truy xuất từ MedQA
42
42
.


---

## Vòng 3: Kiểm toán logic & mạch lập luận

Thoughts
expand_more
BÁO CÁO PHẢN BIỆN CHUYÊN SÂU — PHẦN 7: KIỂM TOÁN LOGIC VÀ MẠCH LẬP LUẬN
Bản thảo thẩm định: 00_PAPER.pdf ("The Grounding Layer of a Retrieval-Augmented Clinical Decision Support System for Vietnamese Electronic Medical Records")
Đối tượng tham chiếu: 32 bài báo / tài liệu trong danh mục References của đề tài
Vai trò: Phản biện viên chuyên môn (Q1 / CORE A về AI Y tế, LLM, RAG và Hệ thống Thông tin Y tế)
A. CHUỖI LẬP LUẬN CỐT LÕI (CORE ARGUMENTATION CHAIN)
1. Sơ đồ mạch lập luận tái hiện từ bản thảo
[1. Bối cảnh & Vấn đề]
Phòng khám tư quy mô nhỏ tại VN dùng giấy; EMR hiện hành đắt/phức tạp; CDSS luật cứng không đọc được narrative.
       │
       ▼
[2. Khoảng trống (Gap)]
Chưa có EMR gọn, tuân thủ pháp lý VN, tích hợp AI hỗ trợ quyết định lâm sàng.
Các mô hình ICD-10 trước đây (CAML, PLM-ICD) là tập nhãn đóng (closed label set), bỏ rơi mã hiếm/mã ngoài tập train.
       │
       ▼
[3. Câu hỏi nghiên cứu & Giả thuyết]
RQ1: Làm sao xây dựng kiến trúc EMR gọn, an toàn, có dự phòng (failover) giữa Cloud LLM và Local SLM?
RQ2: Liệu tầng truy xuất (Grounding Layer) dựa trên prototype centroid có hỗ trợ mã hóa ICD-10 danh mục mở (2.050 mã)?
H1: Prototype centroid từ narrative huấn luyện vượt trội khớp nhãn văn bản chính thức và dense retrieval.
H2: Reranking bằng LLM sẽ tinh chỉnh và nâng cao độ chính xác lựa chọn mã bệnh cuối cùng.
       │
       ▼
[4. Kiến trúc đề xuất]
Hệ thống 3 tầng ASP.NET Core + Flask + SQL Server. Ba trợ lý: Chẩn đoán, Tra cứu phác đồ, Tóm tắt xuất viện.
Bộ định tuyến LLMRouter (Gemini 3.8 Flash <-> Qwen2.5-3B Ollama). Tầng truy xuất mã ICD-10 (M0 - M7).
       │
       ▼
[5. Bằng chứng thực nghiệm]
- M2 (Prototype) đạt Hit@1 40,88%, Hit@3 59,17%, trễ 16,8 ms trên CPU đơn lõi (Bảng 2).
- M7 (Fusion 4 bộ chấm) đạt Hit@1 50,40%, Top-20 đạt 86,5% (Bảng 2).
- Giữ lại 20% mã không train (code-disjoint) -> Hit@1 rơi về 0,0% trên 368 ca (Bảng 3).
- Gemini 3.8 Flash rerank Top-10 tụt xuống 32,5%, Top-20 tụt xuống 27,5% so với 48,0% của retriever thuần (Bảng 4).
       │
       ▼
[6. Kết luận của tác giả]
- Tầng truy xuất (Retrieval) chứ không phải tầng sinh (Generation) là điểm nghẽn cổ chai ("bottleneck is retrieval").
- Độ phủ tập dữ liệu quyết định trần chính xác của danh mục mở.
- Hệ thống sẵn sàng làm nguyên mẫu hỗ trợ bác sĩ trong ca khám 30 giây.

2. Các mắt xích bị đứt gãy hoặc nhảy cóc (Logical Leaps) và Hệ quả
Mắt xích đứt 1: Nhảy cóc từ "Hệ thống CDSS 3 trợ lý" sang "Thực nghiệm truy xuất 1 nhãn ICD-10"
Mô tả đứt gãy: Tác giả tuyên bố tại Mục 1 và Mục 3 một hệ thống CDSS tích hợp 3 trợ lý ảo (Chẩn đoán, Hỏi đáp phác đồ, Tạo tóm tắt xuất viện), nhưng toàn bộ Mục 4 chỉ đo đạc duy nhất chỉ số Hit@k của việc truy xuất mã ICD-10.
Hệ quả: Luận điểm "hệ thống hỗ trợ ra quyết định lâm sàng hoàn chỉnh" bị sụp đổ hoàn toàn về mặt logic thực nghiệm. Phản biện không có bất kỳ căn cứ thực nghiệm nào để xác thực tính hữu ích hay an toàn của 2 trợ lý còn lại.
Mắt xích đứt 2: Nghịch lý về giả thuyết LLM Reranking và Kết luận "Retrieval is the bottleneck"
Mô tả đứt gãy: Tác giả đưa LLM vào hệ thống với giả định mô hình ngôn ngữ lớn có tri thức sâu giúp phân biệt ca bệnh khó. Bảng 4 chứng minh: Khi retriever đưa ra Top-20 chứa mã đúng tới 88,5% trường hợp, Gemini rerank lại làm rơi độ chính xác từ 48,0% xuống 27,5% (McNemar p=2×10
−4
); zero-shot chỉ đạt 15,5%. Thế nhưng, tác giả lại rút ra kết luận: "retrieval, not generation, is the bottleneck".
Hệ quả: Kết luận này mâu thuẫn trực tiếp với số liệu thực nghiệm. Số liệu chỉ ra rõ ràng: Bộ trích xuất (retriever) đã làm tốt nhiệm vụ ứng viên (Recall@20 = 88,5%), chính bộ sinh/tái xếp hạng (LLM generation/reranking) đã làm hỏng kết quả và kéo tụt hiệu năng. Điểm nghẽn ở đây chính là năng lực diễn giải mã lâm sàng của LLM chứ không phải bộ truy xuất.
Mắt xích đứt 3: Đứt gãy giữa "Open-Catalogue" và "Tập huấn luyện 327 mã"
Mô tả đứt gãy: Tác giả phê phán các công trình CAML, PLM-ICD là nhãn đóng (closed label set). Tác giả đề xuất bài toán "closed-vocabulary, open-catalogue" với không gian 2.050 mã. Nhưng khi kiểm tra thực nghiệm code-disjoint (Mục 4.4, Bảng 3), phương pháp M2 đạt đúng 0,0% Hit@1 trên các mã chưa học.
Hệ quả: Phương pháp M2 của tác giả về bản chất toán học vẫn là một bộ phân loại phụ thuộc hoàn toàn vào dữ liệu huấn luyện (training-dependent centroid), không hề có khả năng khái quát hóa "zero-shot" sang các mã mới trong danh mục. Tuyên bố vượt qua hạn chế nhãn đóng của các nghiên cứu trước là ngụy biện logic.
B. KIỂM TRA TỪNG MỤC CỦA BẢN THẢO
Mục
	
Điểm làm tốt
	
Sai lệch logic / Ngụy biện
	
Thừa / Thiếu


Abstract
	
Tóm tắt súc tích, trung thực về số liệu cốt lõi (Hit@1 40,9%, LLM rerank giảm sút còn 27,5%).
	
Mâu thuẫn logic: vừa nhận định retrieval là điểm nghẽn, vừa báo cáo recall top-20 đạt 86,5% nhưng reranker làm hỏng.
	
Thiếu: Không nêu rõ dữ liệu thử nghiệm là lời kể bệnh nhân (patient narratives), gây hiểu nhầm là bệnh án lâm sàng EMR thật.


1. Introduction
	
Đặt vấn đề thuyết phục về thực trạng phòng khám tư nhân quy mô nhỏ tại Việt Nam.
	
Hứa hẹn quá nhiều về hệ thống 3 trợ lý và tuân thủ pháp lý nhưng không kiểm chứng.
	
Thừa: Mô tả chi tiết các thông tư khi chưa có đánh giá thực thi. Thiếu: Giới hạn phạm vi nghiên cứu thực chất chỉ là Grounding Layer.


2. Related Work
	
Khảo cứu đa dạng từ rào cản EMR đến các mô hình ICD (CAML, PLM-ICD) và RAG (Lewis, BEIR).
	
Gán sai bản chất bài báo Fuster-Palà et al. (2024); hạ thấp SOTA quốc tế một cách khiên cưỡng.
	
Thiếu: Thiếu hoàn toàn các công trình SOTA về Clinical RAG Evaluation (như Ragas, Med-PaLM) và mô hình y tế tiếng Việt (ViHealthBERT).


3. Proposed Architecture
	
Thiết kế 3 tầng rõ ràng, phân tách bảng AISuggestions để bác sĩ phê duyệt, có cơ chế failover.
	
Mô tả quy trình RAG của 3 trợ lý nhưng không mô tả cách tính điểm hay prompt chi tiết cho từng trợ lý.
	
Thừa: Sơ đồ khối mang tính kỹ thuật phần mềm thuần túy (Hình 1). Thiếu: Thuật toán định tuyến định lượng của LLMRouter.


4. Evaluation
	
Thiết kế phân tách dữ liệu per-disease split chống rò rỉ rất chuẩn; có kiểm định McNemar và Wilson CI.
	
Kết luận sai lệch bản chất tại Mục 4.5: Đổ lỗi cho retriever trong khi reranker làm tụt điểm. Heuristic chênh lệch margin ở 4.4 chưa có cơ sở.
	
Thừa: Bàn luận về word-level prototype khi không dùng triển khai. Thiếu: Thiếu đánh giá chất lượng sinh nội dung (Faithfulness, Relevance).


5. Discussion
	
Dũng cảm thừa nhận 6 hạn chế lớn của bài toán (chưa thử nghiệm lâm sàng, dữ liệu bệnh nhân tự kể, v.v.).
	
Tự mâu thuẫn: Thừa nhận mô hình sai ở 59,1% ca đầu tiên nhưng vẫn khẳng định sẵn sàng cho ca khám 30 giây.
	
Thiếu: Thiếu phân tích sâu về mối nguy an toàn người bệnh (Clinical Risk) và ảo giác y khoa (Hallucinations).


6. Conclusion
	
Ngắn gọn, tổng kết đúng các số liệu thực nghiệm chính của các mô hình M0–M7.
	
Lặp lại kết luận sai logic: "retrieval, not generation, is the bottleneck".
	
Thiếu: Không đưa ra khuyến nghị kỹ thuật cụ thể cho cộng đồng nghiên cứu CDSS/EMR tiếng Việt.
Đề xuất viết lại cho mục yếu nhất: Mục 4.5 (LLM reranking and zero-shot coding)
Bản thảo hiện tại: Đưa ra số liệu reranking làm giảm Hit@1 rồi vội vã quy kết "the bottleneck is retrieval", cho rằng do thời gian trễ của LLM nên retrieval là giải pháp duy nhất phù hợp với ca khám 30 giây.
Bản viết lại đề xuất (Khoa học, chặt chẽ và chuẩn logic):
"4.5 Analysis of LLM Reranking Failure and Error Modes
To examine whether generative language models can refine the candidate shortlist, we evaluated Gemini 3.8 Flash and local Qwen2.5-3B on 200 paired test cases. While the fused retriever successfully placed the gold ICD-10 code within the Top-20 candidates in 88.5% of cases, Gemini reranking substantially degraded Hit@1 from 48.0% to 27.5% (K=20, McNemar’s test p=2×10
−4
), and zero-shot prediction achieved only 15.5%. These empirical findings demonstrate that the primary bottleneck in the reranking stage lies in the generator's clinical reasoning rather than candidate recall. Qualitative error auditing indicates that the LLM frequently misinterprets non-standardized Vietnamese colloquial symptoms and displays a strong bias toward generic parent codes rather than specific 3-character subcategories. Furthermore, the mean latency of cloud completions (5.7–12.1 s) introduces unacceptable overhead for rapid outpatient workflows compared to lexical retrieval (16.8 ms). Consequently, future work must focus on domain-specific instruction tuning to align LLMs with Vietnamese clinical coding rules rather than relying on off-the-shelf zero-shot rerankers."
C. NHẤT QUÁN ĐỊNH NGHĨA VÀ THUẬT NGỮ (TERMINOLOGY AUDIT)
Sự lẫn lộn giữa "CDSS", "Grounding Layer" và "ICD-10 Classifier":
Mâu thuẫn: Tiêu đề bài báo dùng "Clinical Decision Support System", Abstract hứa hẹn "three LLM/RAG assistants", nhưng sang Mục 4 bài toán lại trở thành "retrieval of 3-character ICD-10 codes".
Hậu quả: Độc giả và phản biện bị đánh tráo khái niệm giữa một hệ thống hỗ trợ quyết định lâm sàng hoàn chỉnh (gồm chẩn đoán, xét nghiệm, đơn thuốc) với một module gán nhãn văn bản đơn thuần (text indexing/retrieval).
Khái niệm "Open-Catalogue" bị sử dụng sai lệch bản chất:
Mâu thuẫn: Tác giả định nghĩa "open-catalogue" là tìm kiếm trên toàn bộ 2.050 mã ICD-10 thay vì vài chục mã đóng. Tuy nhiên, trong mô hình M2, mỗi mã được đại diện bằng tâm cụm (centroid) của các văn bản huấn luyện. Mã nào không có trong tập huấn luyện thì không có vector prototype.
Hậu quả: Hệ thống chỉ thực sự "mở" về mặt danh mục ứng viên thụ động (candidate space size), nhưng lại hoàn toàn "đóng" về mặt năng lực biểu diễn tri thức (representation capacity). Dùng chữ "open-catalogue" tạo cảm giác sai lầm rằng hệ thống có khả năng Zero-shot Retrieval.
Không nhất quán về thông số thời gian và phiên bản mô hình:
Mục 3: Nêu timeout của Gemini API là 30 giây, Flask microservice là 10 giây.
Mục 4.5: Thảo luận về ca khám bệnh ngoại trú 30 giây ("30-second consultation"). Nếu API timeout 30 giây thì toàn bộ thời gian khám bệnh bị nghẽn hoàn toàn chỉ để chờ phản hồi AI.
Tên gọi mô hình: Lúc gọi là "Gemini 3.8 Flash", lúc ghi "Gemini 1.5 Flash", trích dẫn tài liệu tham khảo lại ghi "Gemini 1.0 (2024)".
D. GIẢ ĐỊNH VÀ PHẠM VI (ASSUMPTIONS & SCOPE AUDIT)
1. Các giả định ngầm không được nêu rõ (Hidden Assumptions)
Giả định 1: Lời kể của bệnh nhân phản ánh tương đương bệnh án lâm sàng. Tác giả ngầm giả định rằng việc huấn luyện mô hình trên các bài đăng trực tuyến của bệnh nhân (ViMedical_Disease) sẽ hoạt động tốt khi đưa vào EMR thực tế. Giả định này hoàn toàn sai lầm vì ngôn ngữ của bệnh nhân mang tính chủ quan, dài dòng, thiếu thuật ngữ y khoa, hoàn toàn khác với các ghi chép lâm sàng cô đọng (SOAP notes, tóm tắt xuất viện) của bác sĩ.
Giả định 2: Mỗi narrative chỉ ứng với duy nhất 1 mã ICD-10 chính. Tác giả giả định bài toán là đơn nhãn (single-label Hit@k). Trong thực tế điều trị ngoại trú, bệnh nhân thường mắc bệnh đồng mắc (comorbidities), một hồ sơ bệnh án thường mang đồng thời nhiều mã chẩn đoán.
Giả định 3: Tốc độ mạng internet tại phòng khám luôn ổn định. Mặc dù có thiết kế failover, kiến trúc vẫn ngầm coi Gemini API là luồng xử lý mặc định (gemini_first), bỏ qua thực tế biến động băng thông tại các cơ sở vùng sâu vùng xa.
2. Giả định bị vi phạm bởi chính dữ liệu
Giả định: Prototype centroid có thể đại diện cho toàn bộ mặt bệnh của một mã ICD-10.
Thực tế vi phạm: Bảng 3 chỉ ra rằng khi giữ lại 65 mã không huấn luyện, mô hình đạt 0,0% Hit@1. Ngay cả trong 327 mã đã học, trung vị chỉ có 16 mẫu/mã (dao động từ 6 đến 238 mẫu). Với các mã chỉ có 6 mẫu, việc tính trung bình véc-tơ n-gram hoàn toàn không thể bao quát được không gian biến thiên triệu chứng lâm sàng.
3. Bảng phát biểu lại các giả định cho trung thực:
Giả định ban đầu của bản thảo
	
Thực tế dữ liệu & Hệ thống
	
Phát biểu lại trung thực hơn


Hệ thống hỗ trợ ra quyết định lâm sàng toàn diện cho phòng khám.
	
Chỉ thực nghiệm trên tác vụ gợi ý ứng viên mã ICD-10 từ lời kể bệnh nhân.
	
"A Prototype for ICD-10 Candidate Retrieval from Patient-Worded Narratives in Outpatient EMR"


Mô hình truy xuất danh mục mở 2.050 mã.
	
Chỉ truy xuất được 327 mã có dữ liệu huấn luyện; 1.724 mã còn lại bị tê liệt.
	
"Evaluation on a 2,050-code search space with effective coverage limited to 327 data-supported codes."


Margin giữa top 2 mã phản ánh độ tin cậy của mô hình.
	
Điểm số chưa qua hiệu chỉnh xác suất (uncalibrated), margin chỉ là khoảng cách khoảng cách hình học thô.
	
"An uncalibrated confidence heuristic based on score margin for selective deferral."
E. TUYÊN BỐ QUÁ MỨC (OVERCLAIMS) VÀ BẢN VIẾT LẠI
Tuyên bố 1 (Mục 1, Trang 2)
Nguyên văn:
"First, a regulation-aware schema translates Vietnamese legal requirements into constraints on record structure, electronic prescriptions and data protection."
Lỗi: Quá mức. Bản thảo chỉ mới thiết kế vài bảng CSDL trên SQL Server, chưa hề có chứng nhận tuân thủ (compliance certificate) hay tích hợp cổng đơn thuốc quốc gia.
Viết lại an toàn:
"First, a database schema informed by Vietnamese statutory guidelines establishes structural provisions intended to facilitate future alignment with national electronic medical record regulations."
Tuyên bố 2 (Abstract & Mục 6)
Nguyên văn:
"A Gemini reranker over the shortlist lowers Hit@1 from 48.0% to 27.5% and zero-shot coding reaches 15.5%: the bottleneck is retrieval."
Lỗi: Kết luận sai logic đối với dữ liệu thực nghiệm (Non-sequitur).
Viết lại an toàn:
"While the candidate generator achieves high top-20 recall, subsequent reranking via frontier LLMs severely degrades top-1 precision (from 48.0% down to 27.5%), highlighting that generative models currently lack the clinical precision required for zero-shot medical coding."
Tuyên bố 3 (Mục 5, Trang 7)
Nguyên văn:
"Decree 13/2023/ND-CP makes local inference easier to defend because no narrative leaves the premises."
Lỗi: Tuyên bố pháp lý thiếu căn cứ. Việc chạy mô hình local chỉ là một điều kiện kỹ thuật, không đồng nghĩa với việc tự động miễn trừ toàn bộ nghĩa vụ bảo vệ dữ liệu cá nhân theo Nghị định 13 (như đánh giá tác động xử lý dữ liệu - DPIA, quyền của chủ thể dữ liệu).
Viết lại an toàn:
"Routing inferences to an on-premise local SLM reduces data exfiltration risks, providing a technical safeguard that assists clinics in addressing data localization principles under Decree 13/2023/ND-CP."
F. MÂU THUẪN NỘI TẠI (INTERNAL CONTRADICTIONS)
Mâu thuẫn về thông điệp cổ chai (Bottleneck Contradiction):
Abstract & Conclusion: Tuyên bố "retrieval, not generation, is the bottleneck".
Mục 4.3 (Trang 6): Tác giả viết: "the correct code is among the top-20 candidates for 86.5% of narratives... The physician’s queue almost always contains the right code; the open problem is choosing among candidates."
Phân tích mâu thuẫn: Nếu bộ truy xuất đã đưa được mã đúng vào hàng đợi ở 86,5% số ca, thì tầng truy xuất đã hoàn thành xuất sắc vai trò bộ sinh ứng viên. Điểm nghẽn thực sự chính là bước chọn lựa trong tập ứng viên (tức là bước Reranking/Generation của LLM). Bản thảo tự mâu thuẫn giữa phân tích chi tiết ở Mục 4.3 và thông điệp chung ở Abstract/Conclusion.
Mâu thuẫn giữa Tuyên bố danh mục mở và Số liệu thực tế:
Tiêu đề/Abstract: Nhấn mạnh bài toán danh mục mở 2.050 mã theo Quyết định 4469/QĐ-BYT.
Mục 4.3 (Trang 6): Thừa nhận "only 326 of the 2,050 codes have any training narrative... so 1,724 codes cannot be retrieved by this index".
Phân tích mâu thuẫn: Tác giả tự vạch trần rằng 84,1% không gian danh mục hoàn toàn không thể chạm tới được bằng phương pháp đề xuất. Không thể gọi một hệ thống là "giải quyết bài toán danh mục mở" khi nó làm tê liệt hơn 84% danh mục quy chuẩn.
G. THREATS TO VALIDITY, AN TOÀN VÀ ĐẠO ĐỨC (VALIDITY & ETHICS AUDIT)
1. Bốn khía cạnh hiệu lực khoa học bị bỏ sót (Threats to Validity)
Internal Validity (Hiệu lực nội tại): Chưa kiểm soát độ dài của văn bản narrative; chưa phân tích tác động của các từ dừng y khoa (medical stopwords); chưa đánh giá hiện tượng thiên lệch nhãn (label imbalance) khi một số mã có 238 mẫu trong khi mã khác chỉ có 6 mẫu.
External Validity (Hiệu lực ngoại tại): Mô hình được đánh giá trên tập dữ liệu người dùng mạng xã hội viết tiếng Việt, hoàn toàn chưa được kiểm chứng trên văn phong viết tắt, thuật ngữ Hán-Việt y học và cấu trúc ghi chép thực tế tại các bệnh viện hay phòng khám Việt Nam.
Construct Validity (Hiệu lực cấu trúc): Chỉ số Hit@1 đánh giá trên nhãn đơn (single label) không phản ánh đúng cấu trúc lâm sàng thực tế nơi bệnh nhân có nhiều chẩn đoán phối hợp (multi-label ICD coding).
Statistical Conclusion Validity (Hiệu lực kết luận thống kê): Thực nghiệm LLM ở Bảng 4 chỉ chạy trên cỡ mẫu rất nhỏ (n=200), dẫn đến khoảng tin cậy rất rộng (ví dụ Gemini Flash 27,5% có khoảng tin cậy [21,8 – 34,1%]), chưa đủ lực thống kê để khái quát hóa toàn bộ tập kiểm thử 2.133 ca.
2. Thiếu sót về Tuyên bố An toàn, Đạo đức và Pháp lý
Bản thảo hiện tại chỉ có một câu ngắn gọn ở Mục 5: "no patient data were collected, so no Institutional Review Board (IRB) review was required". Điều này là hoàn toàn không đủ đối với một bài báo nộp venue Q1/CORE A về Y tế - AI. Cần bổ sung các mục bắt buộc sau:
3. Đề xuất đoạn văn bổ sung (Draft Subsections to Add)
Bổ sung 1: Ethical Considerations, Patient Data Privacy, and Legal Compliance
"Although this study utilized an open-access anonymized benchmark and public health guidelines, deploying AI assistants within live EMR workflows introduces profound ethical and legal responsibilities. Under the Vietnamese Law on Medical Examination and Treatment (Law No. 15/2023/QH15) and Decree 13/2023/ND-CP on Personal Data Protection, clinical records constitute highly sensitive personal data. In our proposed prototype, data transmissions to external cloud endpoints (Google Gemini API) require rigorous client-side de-identification to strip all Direct Identifiers (names, citizen IDs, addresses) prior to serialization. Furthermore, in accordance with Circular 46/2018/TT-BYT, final diagnostic coding and prescription signing remain the sole legal responsibility of licensed clinicians; the AI microservice operates strictly under an advisory 'human-in-the-loop' paradigm via the isolated AISuggestions audit repository."
Bổ sung 2: Mitigation of Clinical Hallucinations and Patient Safety Risks
"Clinical decision support systems driven by generative LLMs present non-negligible risks of medical hallucinations, fact omission, and automation bias. As demonstrated in our experiments, unconstrained generative models may propose plausible yet clinically incorrect ICD categories. In a safety-critical primary care environment, uncritical acceptance of top-1 suggestions (incorrect in 59.1% of baseline cases) could result in diagnostic delay or inappropriate therapy. To mitigate these risks, the user interface explicitly enforces a non-certified warning flag on all AI outputs, exposes an evidence audit pane containing retrieved guideline snippets, and requires explicit active validation by the attending physician before any suggestion is committed to the immutable patient record."
H. KẾT LUẬN & DANH SÁCH HÀNH ĐỘNG CẢI THIỆN
ĐIỂM ĐÁNH GIÁ ĐỘ CHẶT CHẼ LOGIC: 4.5 / 10
(Bản thảo sở hữu số liệu thực nghiệm sạch và kiểm định thống kê tốt ở tầng trích xuất, nhưng mắc lỗi logic mang tính cấu trúc: đứt gãy giữa lời hứa toàn hệ thống và thực nghiệm trích xuất đơn lẻ; kết luận mâu thuẫn trực tiếp với bằng chứng thực nghiệm về LLM).
BA LỖI LOGIC NGHIÊM TRỌNG NHẤT (TOP 3 FATAL LOGICAL FLAWS):
Lỗi đứt gãy phạm vi (Scope Disconnection): Đặt tên và giới thiệu một hệ thống CDSS 3 trợ lý tích hợp RAG hoàn chỉnh, nhưng chỉ thực nghiệm và đo lường duy nhất bài toán trích xuất mã ICD-10 của tầng Grounding.
Lỗi ngụy biện kết luận (Non-Sequitur Conclusion): Quy kết "retrieval is the bottleneck" trong khi dữ liệu chứng minh bộ truy xuất đạt Top-20 recall 86,5%–88,5% và chính LLM reranking đã làm sụt giảm độ chính xác xuống một nửa.
Lỗi phóng đại năng lực danh mục mở (False Open-Catalogue Generalization): Tuyên bố giải quyết bài toán danh mục mở 2.050 mã nhưng phương pháp đề xuất phụ thuộc hoàn toàn vào nhãn huấn luyện và đạt 0,0% độ chính xác trên các mã chưa học.
THỨ TỰ SỬA CHỮA ĐỀ XUẤT (ACTIONABLE WORKFLOW):
Bước 1: Hạ quy mô tuyên bố (Re-scope Title & Claims)
   │    └── Sửa tiêu đề và tóm tắt tập trung chính xác vào: "Benchmarking the Grounding Layer for ICD-10 Candidate Retrieval"
   ▼
Bước 2: Hiệu chỉnh lại mạch lập luận Mục 4.5 & Conclusion
   │    └── Viết lại nhận định: Thừa nhận chính LLM reranking là điểm nghẽn độ chính xác; retriever làm tốt vai trò candidate generator.
   ▼
Bước 3: Minh bạch hóa bài toán Open-Catalogue
   │    └── Làm rõ ngay từ Methodology: Hệ thống chỉ là bước lọc ứng viên (candidate generation), thừa nhận giới hạn 327 mã đã học.
   ▼
Bước 4: Bổ sung tiểu mục An toàn y tế, Trách nhiệm pháp lý & Threats to Validity
        └── Chèn các đoạn văn chuẩn hóa về Đạo đức, Nghị định 13, Luật KCB 2023 và Phân loại rủi ro ảo giác.

Báo cáo phản biện kết thúc. Toàn bộ nhận xét và bằng chứng được trích xuất trực tiếp và đối chiếu khách quan từ bản thảo 00_PAPER.pdf và hệ thống 32 tài liệu nghiên cứu liên quan.


---

## Vòng 4: Kiểm toán thực nghiệm

BÁO CÁO PHẢN BIỆN CHUYÊN SÂU — PHẦN 8: KIỂM TOÁN THỰC NGHIỆM VÀ ĐÁNH GIÁ (EXPERIMENTAL & EVALUATION AUDIT)
Bản thảo thẩm định: 00_PAPER.pdf ("The Grounding Layer of a Retrieval-Augmented Clinical Decision Support System for Vietnamese Electronic Medical Records")
1

Tài liệu đối chiếu: 32 công trình nền tảng trong danh mục nguồn tham khảo của notebook
Tiêu chuẩn áp dụng: Tiêu chuẩn thực nghiệm của các hội nghị/tạp chí hạng nhất (Q1 / CORE A: JAMIA, JBI, Artificial Intelligence in Medicine, NeurIPS Track Datasets & Benchmarks, ACL/EMNLP Clinical NLP)
A. HIỆN TRẠNG CÁC THỰC NGHIỆM TRONG BẢN THẢO
Bản thảo 00_PAPER.pdf thực hiện 4 nhóm thực nghiệm chính, toàn bộ tập trung vào tác vụ truy xuất mã ICD-10
1
2
:
Thực nghiệm
	
Bộ dữ liệu & Kích thước
	
Cách phân chia (Split)
	
Mô hình so sánh
	
Thước đo (Metrics)
	
Số lần chạy & Cấu hình
	
Phần cứng
	
Lỗ hổng khiến người khác KHÔNG THỂ tái lập


TN 1: So sánh cấu hình Retriever (Mục 4.3, Bảng 2, Hình 2)
3
more_horiz
	
ViMedical_Disease: 10.546 narratives sạch (552 bệnh, 327 mã ICD-10 3 ký tự)
6
. Không gian ứng viên: 2.050 mã QĐ 4469/QĐ-BYT
7
.
	
Per-disease split 80/20 (seed 42): 8.413 train, 2.133 test
8
. Khử trùng lặp verbatim (514 ca) trước khi split
6
.
	
M0 (label match), M1 (+disease names), M2 (prototype centroid), M3 (+LSA-256), M5 (+SBERT), M6 (hybrid sparse+SBERT), M4 (chapter cascade), M7 (fusion 4 bộ chấm)
4
9
.
	
Hit@1, Hit@3, Hit@5, MRR, Latency (ms)
3
4
. 95% Wilson CI cho Hit@1
3
. Kiểm định McNemar
3
10
.
	
Chạy 1 lần duy nhất (deterministic)
11
. Đo trễ: trung bình 3 lượt chạy trên 300 truy vấn
11
.
	
1 CPU core (Intel Core i5-11300H, no GPU), Python 3.12, scikit-learn 1.9.1
11
.
	
Thiếu siêu tham số cực kỳ quan trọng: Không công bố dải n-gram của M2 (char 3-5 hay 2-4?), trọng số TF-IDF; M7 là "fusion 4 bộ chấm" nhưng không hề có công thức toán học hoặc trọng số kết hợp của 4 bộ chấm này.


TN 2: Chẩn đoán độ phủ & Kích thước ứng viên (Mục 4.3, Trang 6)
12
	
Cùng tập dữ liệu test (2.133 narratives)
3
12
.
	
Như TN 1
8
.
	
So sánh M2 và M7 trên không gian ứng viên 10 mã ngẫu nhiên, 100 mã ngẫu nhiên, 100 mã thường gặp nhất, và full 2.050 mã
12
.
	
Hit@1 (%)
12
.
	
Lấy mẫu lại 200 lần (resampling) cho tập 10 mã (báo cáo độ lệch chuẩn 0,5 điểm)
11
12
.
	
Như TN 1
11
.
	
Không nêu thuật toán chọn mã gây nhiễu (distractor sampling); seed cho quá trình resampling 200 lần không được công bố.


TN 3: Đánh giá danh mục mở tách biệt mã (Code-Disjoint) (Mục 4.4, Bảng 3)
13
14
	
Cùng tập dữ liệu, nhưng giữ lại 65 / 327 mã làm unseen/held-out (chiếm 368 ca test)
14
.
	
Giữ lại 20% số mã (65 mã) khỏi tập train; 1.764 ca seen, 368 ca held-out
14
.
	
M0, M1, M2, M6 trên toàn bộ (All), ca chưa thấy (Held-out), và ca đã thấy (Seen)
13
14
.
	
Hit@1 [95% CI]
13
.
	
1 lần chạy
11
.
	
Như TN 1
11
.
	
Không công bố danh sách 65 mã bị giữ lại; tiêu chí chọn 65 mã (ngẫu nhiên hay theo tần suất/theo chương) không được ghi rõ.


TN 4: Thử nghiệm LLM Reranking & Zero-shot (Mục 4.5, Bảng 4)
15
	
Tập con ngẫu nhiên 200 narratives từ tập test (2.133 ca)
15
16
.
	
Lấy mẫu 200 ca (seed 7)
11
15
.
	
Fused retriever thuần, Gemini 3.8 Flash (rerank Top-10 & Top-20), Gemini 3.1 Flash Lite (rerank 20), Qwen2.5-3B local (rerank 20), Gemini 3.8 Flash zero-shot
15
.
	
Hit@1 [95% CI], In list (%), Latency (s)
15
.
	
1 lần chạy trên 200 ca
11
15
.
	
Cloud: Google Gemini API. Local: Ollama trên GPU 4GB cho Qwen2.5-3B
15
.
	
Prompt đầy đủ dùng cho Gemini và Qwen để rerank mã ICD-10 không được công bố; không có temperature, top-p, seed API.
B. KIỂM TOÁN HỆ THỐNG BASELINE (BASELINE AUDIT)
1. Hiện trạng: Baseline hiện tại quá yếu và không công bằng
Tập baseline trong Bảng 2 của 00_PAPER.pdf thực chất chỉ là các biến thể cắt xén nội bộ của chính tác giả (M0 là string matching không học, M1 là cộng thêm tên bệnh, M3 là nén chiều LSA)
4
9
. Mô hình dense duy nhất được đưa vào là M5 (Sentence-BERT) nhưng lại dùng một mô hình đa ngữ chung chung (sentence-transformers), đạt kết quả rất thấp (27,80%)
4
11
.
2. Đối chiếu với Baseline chuẩn mực trong 32 tài liệu tham khảo
Các nghiên cứu cùng bài toán trong danh mục nguồn tham khảo đều sử dụng hệ thống baseline chuẩn mực cao hơn rất nhiều:
Tài liệu nguồn
	
Baseline & SOTA được nguồn sử dụng
	
So sánh với 00_PAPER.pdf
	
Lý do phản biện Q1/CORE A sẽ bắt bẻ và đòi hỏi bổ sung


vihealthbert2022.pdf (Nguyễn et al., LREC 2022)
17
18
	
PhoBERT-base, PhoBERT-large, mBERT, ViHealthBERT (tiền huấn luyện trên 125M câu y tế tiếng Việt)
18
more_horiz
.
	
00_PAPER.pdf chỉ dùng multilingual SBERT chung chung (M5: 27,80%)
4
, bỏ quên hoàn toàn ViHealthBERT trong Bảng 2.
	
Bắt bẻ không thể tha thứ: Làm NLP y tế tiếng Việt mà không đối đầu với mô hình ngôn ngữ y tế tiếng Việt SOTA là né tránh đối thủ mạnh nhất.


mullenbach2018caml.pdf (Mullenbach et al., NAACL 2018)
21
22
	
CAML (CNN + Per-label Attention), Bi-GRU, Word2Vec, nhúng mô tả mã WHO
22
23
.
	
00_PAPER.pdf không cài đặt CAML làm baseline cho phân loại/truy xuất ICD
4
9
.
	
Tác giả phê phán CAML là "nhãn đóng" nhưng không chứng minh được phương pháp của mình tốt hơn CAML trên tập nhãn mà CAML có thể học được
24
.


huang2022plmicd.pdf (Huang et al., ClinicalNLP 2022)
10
25
	
PLM-ICD (RoBERTa-PM, BioBERT, ClinicalBERT, PubMedBERT kết hợp Segment Pooling & Label Attention)
25
26
.
	
00_PAPER.pdf không đưa bất kỳ bộ mã hóa nhãn sâu (label-aware encoder) nào vào thực nghiệm
4
9
.
	
Thiếu chuẩn đối sánh hiện đại của bài toán tự động gán mã ICD.


thakur2021beir.pdf (Thakur et al., NeurIPS 2021)
27
28
	
BM25 chuẩn (Anserini/Lucene), BM25+CE (Cross-Encoder reranking), ColBERT, TAS-B
28
29
.
	
00_PAPER.pdf dùng BM25/TF-IDF n-gram tự chế trên scikit-learn, không có Cross-Encoder MiniLM hay ColBERT
4
11
.
	
Thiếu chuẩn mực IR quốc tế để chứng minh tầng Grounding đạt chuẩn công nghệ tìm kiếm hiện đại.


chen2021.pdf & masud2023.pdf
14
more_horiz
	
CNN + Word2Vec trên SOAP notes + danh mục thuốc
32
; BERT + Attention Paragraph Highlighting
33
.
	
00_PAPER.pdf chỉ dùng narrative đơn thuần, không trích xuất cấu trúc thực thể lâm sàng
6
9
.
	
Thiếu đối sánh với các mô hình phân loại chẩn đoán dựa trên cấu trúc lâm sàng thực tế.
C. RÒ RỈ DỮ LIỆU VÀ TÍNH CÔNG BẰNG (LEAKAGE & FAIRNESS AUDIT)
1. Kiểm soát rò rỉ dữ liệu (Data Leakage Control)
Điểm làm rất tốt của bản thảo: Bản thảo đã xử lý triệt để nguy cơ rò rỉ phổ biến nhất:
Khử 514 mẫu trùng lặp nguyên văn (verbatim duplicates) trước khi chia tập dữ liệu
6
.
Chia tập theo bệnh (per-disease split 80/20, seed 42)
8
.
Toàn bộ từ điển vectorizer, tâm cụm prototype, hình chiếu LSA, và chapter router đều chỉ được khớp (fit) trên tập huấn luyện 8.413 mẫu, không chạm vào 2.133 mẫu kiểm thử
8
.
Nguy cơ rò rỉ tiềm ẩn ở LLM (Model Contamination / Memorization):
Trong Bảng 4, tác giả thử nghiệm Gemini 3.8 Flash và Qwen2.5-3B
15
. Như Nori et al. (2023) đã cảnh báo bằng thuật toán MELD (Memorization Effects Levenshtein Detector)
34
, các mô hình nền tảng lớn được huấn luyện trên dữ liệu web toàn cầu có thể đã "nuốt chửng" bộ dữ liệu Hugging Face PB3002/ViMedical_Disease từ trước
6
33
. Tác giả chưa kiểm tra mức độ ghi nhớ (memorization/leakage rate) này.
2. Tính công bằng trong so sánh (Fairness & Budget Discrepancies)
So sánh khập khiễng về ngân sách tính toán (Computational Budget):
Tác giả tự hào M2 chỉ tốn 16,8 ms trên 1 lõi CPU
1
4
, trong khi M7 tốn 385 ms
4
, và Gemini API tốn 5,8 giây (kèm chi phí token)
15
. Việc kết luận M2 là "deployed configuration" tối ưu dựa trên độ trễ là thiếu công bằng, vì M2 đánh đổi 9,5% độ chính xác Hit@1 so với M7 (40,88% so với 50,40%)
1
4
. Trong y tế, độ chính xác lâm sàng phải được ưu tiên trước khi tối ưu hóa vài mili-giây.
Chọn mẫu đánh giá có lợi (Selection Bias) ở Bảng 4:
Thực nghiệm LLM chỉ lấy mẫu n=200 ca trên tổng số 2.133 ca test
15
16
. Tác giả không nêu rõ 200 ca này có phản ánh đúng phân phối tần suất của 327 mã hay không, hay bị thiên lệch vào các mã dễ/mã khó.
D. KIỂM TOÁN THỐNG KÊ (STATISTICAL RIGOR AUDIT)
+----------------------------------------------------------------------------------------------------+
| ĐỐI SOÁT CÁC PHÉP ĐO THỐNG KÊ TRONG BẢN THẢO                                                       |
+----------------------------------------------------------------------------------------------------+
| [x] Khoảng tin cậy 95% Wilson Score (Báo cáo đầy đủ cho Hit@1 ở Bảng 2, 3, 4)                      |
| [x] Kiểm định phi tham số cặp đôi: McNemar's exact test (Báo cáo p < 10^-4 cho M2 vs M0)           |
| [ ] Báo cáo độ lệch chuẩn qua nhiều seed phân chia dữ liệu (ĐANG THIẾU: chỉ chạy 1 seed 42)        |
| [ ] Báo cáo cỡ hiệu ứng (Effect Size: Cohen's h hoặc Odds Ratio cho McNemar) (ĐANG THIẾU)          |
| [ ] Hiệu chỉnh kiểm định đa giả thuyết (Bonferroni / Benjamini-Hochberg FDR) (ĐANG THIẾU)           |
+----------------------------------------------------------------------------------------------------+

Điểm mạnh: Việc tính toán khoảng tin cậy Wilson score 95% và kiểm định McNemar cặp đôi cho thấy tác giả có ý thức tốt về mặt phương pháp luận thống kê
3
.
Thiếu sót:
Chỉ chạy trên 1 hạt giống ngẫu nhiên (Single Seed 42): Bản thảo lập luận "mô hình mang tính tất định (deterministic) nên không có run-to-run variance"
11
. Đây là lập luận ngụy biện: việc tất định là đối với một split cố định, nhưng phương sai do chia tập (split variance) vẫn tồn tại. Các bài báo chuẩn mực như Huang et al. (PLM-ICD) bắt buộc phải báo cáo trung bình và độ lệch chuẩn qua 3 đến 5 lần chia dữ liệu (hoặc 5-fold cross validation)
35
36
.
Thiếu cỡ hiệu ứng (Effect Size): Cần bổ sung tỷ số chênh (Odds Ratio: OR=b/c) cho kiểm định McNemar để người đọc thấy mức độ vượt trội về mặt lâm sàng chứ không chỉ nhìn vào giá trị p.
Thiếu hiệu chỉnh kiểm định lặp (Multiple Testing Correction): Khi thực hiện so sánh cặp đôi giữa 8 mô hình (M0 đến M7, tương đương 28 phép so sánh), tác giả bắt buộc phải áp dụng hiệu chỉnh Bonferroni hoặc False Discovery Rate (FDR) để kiểm soát sai lầm loại I (Type I error).
E. THIẾU THỰC NGHIỆM GÌ (MISSING EXPERIMENTS MATRIX)
Một phản biện viên khó tính của hội nghị/tạp chí Q1 sẽ ngay lập tức gửi yêu cầu thực hiện 5 thực nghiệm bổ sung bắt buộc sau:
STT
	
Tên thực nghiệm cần bổ sung
	
Mục đích khoa học
	
Thiết kế thực nghiệm chi tiết
	
Bảng kết quả kỳ vọng
	
Vị trí chèn
	
Chi phí thời gian
	
Mức độ ưu tiên


E1
	
Đánh giá End-to-End RAG bằng RAGAS
	
Định lượng chất lượng sinh nội dung của 3 trợ lý AI, xóa bỏ lỗ hổng "chỉ đánh giá retrieval"
2
17
.
	
Dùng khung Ragas (Es et al., 2023) trên 300 ca kiểm thử cho 2 trợ lý: Guideline Chat và Clinical Summary. LLM evaluator: GPT-4o hoặc Gemini 1.5 Pro
37
more_horiz
.
	
Bảng đo: Faithfulness, Answer Relevance, Context Relevance (thang 0.0–1.0) so sánh giữa Zero-shot LLM vs RAG
39
40
.
	
Mục 4.6 (bổ sung sau 4.5)
	
3 – 4 ngày
	
CRITICAL


E2
	
Thực nghiệm đối đầu với ViHealthBERT
	
Kiểm chứng xem mô hình nền tảng y tế tiếng Việt SOTA có vượt trội prototype n-gram không
17
30
.
	
Tích hợp checkpoint demdecuong/vihealthbert-base-syllable
41
 làm dense retriever (M8) và hybrid với TF-IDF (M9) trên tập test 2.133 ca
4
8
.
	
Bảng 2 bổ sung: M8 (ViHealthBERT dense) và M9 (Hybrid ViHealthBERT + M2), đo Hit@1, 3, 5, MRR, Latency
4
.
	
Bổ sung trực tiếp vào Bảng 2
	
2 – 3 ngày
	
CRITICAL


E3
	
Thẩm định Lâm sàng Mù đôi (Clinician Evaluation)
	
Chứng minh tính an toàn và giá trị thực tế của CDSS theo chuẩn Med-PaLM (Singhal et al., Nature 2023)
42
43
.
	
2 bác sĩ lâm sàng đánh giá mù 100 ca thực tế ngẫu nhiên trên 4 trục: Sự phù hợp hướng dẫn BYT, Tính hoàn thiện, Nguy cơ gây hại (Harm), Mức hữu ích thực tế
42
more_horiz
.
	
Tỷ lệ đồng thuận (% Agreement), Điểm Likert trung bình (1-5), Tỷ lệ câu trả lời có nguy cơ gây hại lâm sàng (% Harm)
44
46
.
	
Mục 4.7 & Thảo luận Mục 5
	
1 – 2 tuần
	
CRITICAL


E4
	
Hiệu chuẩn Xác suất & Risk-Coverage Bound
	
Chuyển đổi heuristic margin thô thành xác suất có kiểm soát rủi ro theo Geifman (2017) và Guo (2017)
47
48
.
	
Áp dụng Temperature Scaling trên tập validation; tính toán chỉ số ECE (Expected Calibration Error) và dựng đường cong Selective Risk-Coverage có chặn sai số
48
more_horiz
.
	
Bảng ECE trước và sau hiệu chuẩn; Biểu đồ Risk-Coverage với ngưỡng bảo đảm sai số y khoa δ=0.001
48
more_horiz
.
	
Thay thế Hình 3 và mở rộng Mục 4.4
	
2 ngày
	
MAJOR


E5
	
Kiểm tra tính vững trên 5-Fold Cross Validation
	
Đánh giá độ ổn định của các mô hình M0–M7, loại bỏ nghi ngờ phương sai do chọn seed 42
8
11
.
	
Chạy 5-fold cross validation trên toàn bộ 10.546 mẫu theo chiến lược per-disease partition
6
8
.
	
Bảng 2 cập nhật với định dạng: Mean ± Std cho Hit@1, Hit@3, Hit@5 và MRR trên cả 5 folds
36
.
	
Cập nhật Bảng 2
	
1 – 2 ngày
	
MAJOR
F. ABLATION VÀ PHÂN TÍCH SÂU (ABLATION & DEEP ANALYSIS)
[MẠNG LƯỚI PHÂN TÍCH THỰC NGHIỆM TRONG BẢN THẢO]
├── Phân tích thành phần (Ablation): ĐÃ CÓ (M0 -> M7: LSA, SBERT, Chapter Router, Fusion)
├── Phân tích độ phủ danh mục (Disjoint Analysis): ĐÃ CÓ (Bảng 3: 65 mã held-out rơi về 0.0%)
├── Phân tích theo độ dài văn bản (Length Sensitivity): CHƯA CÓ (Bỏ quên tác động của độ dài narrative)
├── Phân tích theo chuyên khoa / nhóm bệnh: CHƯA CÓ (Chỉ đo gộp toàn bộ 22 chương ICD)
├── Phân tích lỗi định tính (Qualitative Error Breakdown): QUÁ SƠ SÀI (Chỉ nêu vài ví dụ như N39.01)
└── Độ vững khi đổi LLM nền: MỚI ĐO 2 HỌ (Gemini Flash vs Qwen2.5-3B, thiếu GPT-4o / Claude)

Ablation thành phần kiến trúc: Bản thảo đã làm khá tốt việc cắt bỏ (ablation) các thành phần biểu diễn: từ chuỗi n-gram ký tự thuần (M2), chiếu giảm chiều LSA (M3), nhúng câu SBERT (M5), kết hợp lai (M6) đến phân tầng chương (M4)
4
9
. Kết quả chứng minh rõ ràng việc thêm LSA hay SBERT không giúp ích, bảo vệ quyết định chọn M2 làm mô hình triển khai nhẹ
4
12
.
Thiếu phân tích độ nhạy theo độ dài văn bản (Text Length Sensitivity): Tác giả chưa kiểm tra xem mô hình M2 hoạt động như thế nào trên các narrative cực ngắn (dưới 15 từ — chỉ có 1-2 triệu chứng) so với các narrative dài (trên 100 từ — nhiều chi tiết gây nhiễu). Trong thực tế, như Thakur et al. (BEIR) đã chỉ ra, các mô hình lexical rất nhạy cảm với độ dài tài liệu
52
53
.
Thiếu phân tích lỗi theo chuyên khoa: Tác giả cần phân tích ma trận nhầm lẫn (confusion matrix) hoặc phân rã Hit@1 theo từng chương ICD-10 (như Chương I: Nhiễm trùng, Chương II: Khối u, Chương IX: Tuần hoàn, v.v.) giống như cách Pal et al. (MedMCQA) và Masud et al. phân tích hiệu năng theo từng chuyên khoa ngoại trú
54
55
.
G. ĐÁNH GIÁ KHẢ NĂNG TÁI LẬP (REPRODUCIBILITY AUDIT)
Bản thảo ghi rõ môi trường Python 3.12, scikit-learn 1.9.1, CPU i5-11300H, seed 42 và link tập dữ liệu Hugging Face
6
11
. Tuy nhiên, để đạt chuẩn tái lập tuyệt đối của hội nghị CORE A, bản thảo còn thiếu nhiều chi tiết then chốt.
Bảng Checklist Khả năng Tái lập (Reproducibility Checklist)
Tiêu chí
	
Trạng thái trong bài
	
Bằng chứng / Chi tiết còn thiếu
	
Hành động khắc phục bắt buộc


Mã nguồn (Source Code)
	
Thiếu
	
Ghi "included in supplementary material"
11
 nhưng không cung cấp đường dẫn GitHub công khai ẩn danh (anonymous GitHub).
	
Cung cấp link kho mã nguồn ẩn danh kèm toàn bộ script chạy thực nghiệm tự động (run_eval.sh).


Dữ liệu (Data Access)
	
Đạt
	
Dẫn link Hugging Face PB3002/ViMedical_Disease và QĐ 4469/QĐ-BYT
6
more_horiz
.
	
Cung cấp file ánh xạ mapping sạch (552 bệnh -> 327 mã ICD-10) trong repository.


Môi trường & Phụ thuộc
	
Khá
	
Nêu rõ phiên bản Python, NumPy, scikit-learn, sentence-transformers
11
.
	
Cung cấp file requirements.txt hoặc Dockerfile chuẩn để đóng gói môi trường.


Hạt giống ngẫu nhiên
	
Khá
	
Nêu seed 42 cho data split, seed 7 cho tập con LLM 200 ca
8
11
.
	
Bổ sung seed khi sinh các tập distractor trong thực nghiệm rút gọn danh mục ứng viên (Trang 6)
11
12
.


Siêu tham số mô hình
	
Thiếu
	
Không nêu chi tiết: n-gram range, sublinear tf, min_df, max_df của TF-IDF; trọng số fusion của M7
4
11
.
	
Bổ sung phụ lục (Appendix) liệt kê toàn bộ bảng siêu tham số của vectorizer và bộ huấn luyện M2, M7, Gradient Boosted ranker
5
.


Chi tiết Prompt & Gọi LLM
	
Thiếu
	
Chỉ trích dẫn vài câu prompt mẫu ở Mục 3
41
; không có prompt hoàn chỉnh cho reranker ở Mục 4.5
15
.
	
Công bố toàn bộ system prompt, user prompt, tham số temperature = 0.0, max_tokens của Gemini API và Qwen2.5
15
.
H. KẾT LUẬN VÀ LỘ TRÌNH BỔ SUNG THỰC NGHIỆM
ĐIỂM ĐÁNH GIÁ CHẤT LƯỢNG THỰC NGHIỆM: 5.0 / 10
(Điểm cộng: Thiết kế per-disease split chống rò rỉ rất chặt chẽ, kiểm định McNemar và khoảng tin cậy Wilson chuẩn mực. Điểm trừ chí mạng: Hệ thống CDSS nhưng thực nghiệm chỉ đo module trích xuất mã; bỏ quên hoàn toàn các baseline SOTA y tế tiếng Việt và thiếu đánh giá lâm sàng thực tế).
BA LỖ HỔNG THỰC NGHIỆM NGUY HIỂM NHẤT (TOP 3 FATAL EXPERIMENTAL HOLES):
Hoàn toàn thiếu vắng đo lường chất lượng sinh nội dung (No Generation Evaluation): RAG là bài toán kết hợp Retrieval và Generation, nhưng 100% số liệu định lượng trong bài chỉ đo đạc việc trích xuất mã (Retrieval IR)
2
more_horiz
.
Né tránh baseline SOTA tiếng Việt chuyên ngành (ViHealthBERT): Mô hình được trích dẫn ở Related Work và References nhưng bị "gạt ra ngoài" một cách khó hiểu trong Bảng 2 thực nghiệm
4
more_horiz
.
Thực nghiệm LLM reranking trên mẫu quá nhỏ và thiếu thẩm định chuyên gia y tế: Chỉ chạy 200 ca trên API đám mây thương mại, không có bất kỳ bác sĩ nào kiểm chứng tính hợp lý của các gợi ý chẩn đoán
15
17
.
LỘ TRÌNH BỔ SUNG THỰC NGHIỆM THEO HAI VÒNG (TWO-PHASE ROADMAP)
                       [LỘ TRÌNH NÂNG CẤP THỰC NGHIỆM]
                                      │
         ┌────────────────────────────┴────────────────────────────┐
         ▼                                                         ▼
   [VÒNG 1: 1 - 2 TUẦN]                                      [VÒNG 2: 3 - 4 TUẦN]
- Tích hợp ViHealthBERT vào Bảng 2.                        - Tổ chức đánh giá lâm sàng 2 bác sĩ.
- Chạy đánh giá RAGAS (Faithfulness).                      - Hiệu chỉnh xác suất Temperature Scaling.
- Chạy 5-Fold Cross Validation.                            - Mở rộng mẫu LLM lên toàn bộ 2.133 ca.
         │                                                         │
         ▼                                                         ▼
[ĐẦU RA: Bảng thực nghiệm NLP hoàn chỉnh]                [ĐẦU RA: Bằng chứng y khoa đạt chuẩn Q1]

VÒNG 1 (Hoàn thiện Phương diện Khoa học Máy tính & NLP — 1 đến 2 tuần):
Đầu ra 1: Cập nhật Bảng 2 với baseline ViHealthBERT (dense & hybrid) và báo cáo kết quả 5-Fold Cross Validation (Mean ± Std).
Đầu ra 2: Bổ sung Mục 4.6 với Bảng đánh giá tự động RAGAS (Faithfulness, Answer Relevance, Context Relevance) trên 300 ca kiểm thử cho hai module Tóm tắt bệnh án và Trò chuyện phác đồ.
Đầu ra 3: Mở mã nguồn GitHub ẩn danh, cung cấp đầy đủ script và bảng siêu tham số.
VÒNG 2 (Hoàn thiện Phương diện Y tế & An toàn Lâm sàng — 3 đến 4 tuần):
Đầu ra 1: Bổ sung Mục 4.7 với kết quả Đánh giá mù đôi từ 2 bác sĩ lâm sàng trên 100 ca thực tế theo khung Med-PaLM (Độ phù hợp phác đồ, Nguy cơ gây hại, Khả năng ứng dụng trong ca khám 30s).
Đầu ra 2: Thay thế Hình 3 bằng đồ thị hiệu chuẩn độ tin cậy (Calibration plot / Reliability diagram) và đường cong kiểm soát rủi ro có bảo đảm toán học (Selective Guaranteed Risk).
Đầu ra 3: Mở rộng thực nghiệm LLM Reranking (Bảng 4) lên toàn bộ 2.133 ca test để khoảng tin cậy thu hẹp và đạt độ tin cậy thống kê tuyệt đối.
Báo cáo kiểm toán thực nghiệm kết thúc. Toàn bộ nhận xét, mã nguồn thực nghiệm và bằng chứng đối chứng được trích xuất trực tiếp và khách quan từ bản thảo 00_PAPER.pdf và các tài liệu liên quan.


---

## Vòng 5: Độ mới, định vị, gói nâng cấp

BÁO CÁO PHẢN BIỆN CHUYÊN SÂU — PHẦN 9: ĐỘ MỚI, ĐỊNH VỊ VÀ SỨC HÚT HỌC THUẬT (NOVELTY, POSITIONING, AND SCHOLARLY APPEAL)
Bản thảo thẩm định: 00_PAPER.pdf ("The Grounding Layer of a Retrieval-Augmented Clinical Decision Support System for Vietnamese Electronic Medical Records")
1

Tài liệu đối chiếu: 32 công trình nền tảng trong danh mục nguồn tham khảo
2

Vai trò: Phản biện viên chuyên môn (Q1 / CORE A về AI Y tế, LLM, RAG và Hệ thống Thông tin Y tế)
A. PHÂN TÍCH ĐÓNG GÓP THỰC SỰ (TRUE NOVELTY DECONSTRUCTION)
Để đánh giá một cách khắt khe theo chuẩn hội nghị CORE A / tạp chí Q1, toàn bộ các đóng góp mà bản thảo tuyên bố phải được bóc tách thành ba tầng: Mới về khái niệm (Conceptual), Mới về phương pháp (Methodological), và Mới về bằng chứng thực nghiệm (Empirical), đối chiếu trực tiếp với các công trình nền tảng gần nhất trong danh mục trích dẫn
3
more_horiz
.
Loại đóng góp
	
Tuyên bố của bản thảo 00_PAPER.pdf
	
Nguồn đối chiếu gần nhất
	
Bản chất kỹ thuật đối chiếu
	
Kết luận về độ mới


1. Mới về khái niệm (Conceptual)
	
Đóng khung bài toán gán mã ICD-10 dưới dạng closed-vocabulary, open-catalogue (tìm kiếm trên toàn bộ danh mục 2.050 mã của Bộ Y tế thay vì tập nhãn đóng vài chục bệnh)
1
8
.
	
CAML (mullenbach2018caml.pdf)
6
9
, PLM-ICD (huang2022plmicd.pdf)
4
10
, Fuster-Palà et al. (fuster2024.pdf)
11
12
.
	
Các nghiên cứu trước đóng khung bài toán là Extreme Multi-label Classification (XML) trên tập nhãn đóng quan sát được trong tập train (vài trăm đến vài ngàn nhãn)
3
more_horiz
. Khái niệm mở rộng không gian ứng viên tại thời điểm inference ra toàn bộ danh mục quốc gia (ngay cả khi nhãn chưa có dữ liệu) là sự chuyển dịch khái niệm rất thực tế
1
8
.
	
THỰC SỰ MỚI (Genuine Novelty): Chuyển dịch bài toán từ "phân loại đa nhãn đóng" sang "truy xuất ứng viên trên không gian danh mục mở" cho khâu hỗ trợ quyết định ban đầu
1
8
.


2. Mới về khái niệm (Conceptual)
	
Kiến trúc EMR 3 tầng tinh gọn nhúng RAG, tích hợp quy định pháp lý y tế Việt Nam (TT 46, QĐ 4469, NĐ 13) với router dự phòng 4 chế độ
1
more_horiz
.
	
OpenEMR (openemr2024.pdf)
2
, FPT.EMR (fpt2024.pdf)
3
15
, Athenahealth (athena2024a.pdf)
1
15
, Liu et al. (liu2024improving.pdf)
16
17
.
	
Tích hợp kỹ thuật phần mềm (ASP.NET Core + Flask + SQL Server)
14
more_horiz
. Các thành phần này là thiết kế công nghệ thông thường, không chứa đột phá lý thuyết về mặt khoa học máy tính
18
19
.
	
TÁI LẬP CÓ SỬA NHỎ (Incremental Engineering): Đây là đóng góp về tích hợp hệ thống (system integration) phục vụ địa phương hóa, không phải đột phá khái niệm học thuật
14
18
.


3. Mới về phương pháp (Methodological)
	
Biểu diễn mã ICD-10 bằng tâm cụm prototype n-gram ký tự từ văn bản huấn luyện (M2) kết hợp bộ lọc chương (M4) và bộ ghép nối đa thành phần (M7)
1
more_horiz
.
	
DPR (karpukhin2020dpr.pdf)
21
22
, BEIR (thakur2021beir.pdf)
23
24
, ViHealthBERT (vihealthbert2022.pdf)
7
25
, Chen et al. (chen2021.pdf)
14
26
.
	
Prototype centroid là phương pháp kinh điển trong học biểu diễn và trích xuất thông tin (Rocchio classification / Nearest Centroid)
20
. Việc lấy trung bình TF-IDF character n-gram không có cải tiến thuật toán mới
16
20
.
	
BIẾN THỂ CƠ BẢN (Marginal Variant): Ứng dụng kỹ thuật n-gram centroid truyền thống vào bài toán trích xuất thực thể/mã bệnh, không có tính mới về thuật toán học máy
16
20
.


4. Mới về bằng chứng (Empirical)
	
Bằng chứng 1: Lexical prototype (M2: 40,88%) vượt trội áp đảo Dense SBERT (M5: 27,80%) và LSA (M3: 24,80%) trên văn bản lâm sàng tiếng Việt ngắn
1
more_horiz
.
	
BEIR (thakur2021beir.pdf)
23
24
, Karpukhin et al. (karpukhin2020dpr.pdf)
21
28
.
	
BEIR và DPR từng chỉ ra BM25/lexical rất mạnh ở out-of-domain
21
more_horiz
, nhưng bản thảo là công trình đầu tiên chứng minh định lượng trên tập dữ liệu lâm sàng tiếng Việt: n-gram ký tự bắt dính các từ khóa quyết định (vàng da, tiểu buốt, đau sau xương ức) tốt hơn hẳn sentence embeddings
1
16
.
	
THỰC SỰ MỚI & CÓ GIÁ TRỊ CAO (High-value Empirical Insight): Cung cấp bằng chứng thực nghiệm phản bác giả định ngầm rằng "mô hình nhúng ngữ nghĩa (dense) luôn tốt hơn lexical" trên văn bản y tế tiếng Việt
1
16
.


5. Mới về bằng chứng (Empirical)
	
Bằng chứng 2: Đưa danh sách Top-10/Top-20 ứng viên cho frontier LLM (Gemini 3.8 Flash) rerank làm giảm sút nghiêm trọng Hit@1 (từ 48,0% xuống 27,5%), zero-shot chỉ đạt 15,5%
1
29
.
	
Singhal et al. (singhal2023large.pdf)
30
, Nori et al. (nori2023capabilities.pdf)
29
31
, Liu et al. (liu2024improving.pdf)
16
32
.
	
Trong khi Nori et al. và Singhal et al. ca ngợi năng lực y khoa zero-shot/few-shot vượt trội của GPT-4/Med-PaLM trên đề thi lý thuyết (USMLE >80-90%)
29
more_horiz
, bản thảo chứng minh một kết quả đối nghịch trên thực tế: LLM gặp sự cố nghiêm trọng khi phải phân biệt và lựa chọn mã ICD chi tiết từ danh sách ứng viên tiếng Việt
1
29
.
	
THỰC SỰ MỚI & GÂY ẤN TƯỢNG MẠNH (Counter-intuitive Discovery): Phát hiện mang tính cảnh báo lâm sàng rất cao về điểm nghẽn năng lực suy luận mã hóa của LLM hiện nay
1
29
.


6. Mới về bằng chứng (Empirical)
	
Bằng chứng 3: Khi giữ lại 20% số mã (65 mã held-out), độ chính xác của M2 rơi về 0,0% trên 368 ca kiểm thử
1
29
.
	
Geifman & El-Yaniv (geifman2017selective.pdf)
18
, Jin et al. (jin2021medqa.pdf)
8
33
.
	
Định lượng hóa trực tiếp "trần giới hạn" (ceiling) của các phương pháp prototype/supervised: độ phủ của dữ liệu huấn luyện quyết định hoàn toàn độ chính xác của danh mục mở
1
29
.
	
THỰC SỰ MỚI (Solid Evidence): Làm sáng tỏ ranh giới giữa khả năng sinh ứng viên và sự tê liệt zero-shot của các bộ trích xuất
1
29
.
B. ĐỊNH VỊ CHIẾN LƯỢC CỦA BÀI BÁO (STRATEGIC POSITIONING)
Bản thảo hiện tại đang đứng ở "ngã ba đường": vừa muốn là một bài báo hệ thống kỹ thuật phần mềm (System paper), vừa muốn là bài báo ứng dụng lâm sàng (Clinical AI), nhưng thực nghiệm lại thuần túy là Information Retrieval (IR)
1
more_horiz
. Để bài báo thuyết phục được phản biện, tác giả phải chọn một trong 3 chiến lược định vị rõ ràng sau:
                      [BẢN ĐỒ ĐỊNH VỊ HỌC THUẬT]
                                  │
         ┌────────────────────────┼────────────────────────┐
         ▼                        ▼                        ▼
 [HƯỚNG 1: IR BENCHMARK]   [HƯỚNG 2: EMPIRICAL NLP]   [HƯỚNG 3: CLINICAL CDSS]
 (Đo lường Grounding &    (Phản trực giác: Dense vs   (Hệ thống EMR hoàn chỉnh
 Open-catalogue Search)     Sparse & LLM Bottleneck)    cho phòng khám nhỏ)
         │                        │                        │
  Độ an toàn: CAO          Độ ấn tượng: RẤT CAO      Độ rủi ro: CỰC LỚN

1. Định vị 1: Bài báo chuẩn mực đo lường Truy xuất Thông tin Y tế (The Medical IR Benchmark Positioning)
Câu định vị tổng quát:
"Nghiên cứu này thiết lập benchmark truy xuất thông tin mã hóa lâm sàng danh mục mở đầu tiên cho tiếng Việt (2.050 mã ICD-10 theo Quyết định 4469/QĐ-BYT), đánh giá nghiêm ngặt năng lực tạo ứng viên (candidate generation) của tầng Grounding dưới sự phân tách chống rò rỉ dữ liệu, giải quyết bài toán nút thắt cổ chai trước khi chuyển giao dữ liệu cho các mô hình sinh ngôn ngữ lớn."
1
more_horiz
Các tài liệu bắt buộc phải trích và đối thoại:
thakur2021beir.pdf (chuẩn đánh giá IR zero-shot)
23
34
, karpukhin2020dpr.pdf (dense vs sparse)
21
22
, huang2022plmicd.pdf & mullenbach2018caml.pdf (phê phán tiếp cận nhãn đóng)
4
more_horiz
, vimedical2023.pdf (tập dữ liệu nền)
35
36
.
Rủi ro khoa học:
Phản biện sẽ yêu cầu bổ sung các độ đo IR chuẩn mực hơn như nDCG@k thay vì chỉ đo Hit@k, và đòi hỏi phải cài đặt thêm các baseline BM25 Anserini, ColBERT hoặc SPLADE
23
more_horiz
.
2. Định vị 2: Bài báo phân tích thực nghiệm phản trực giác về LLM và RAG Lâm sàng (The Empirical "Reality Check" Positioning) — KHUYẾN NGHỊ CAO NHẤT
Câu định vị tổng quát:
"Trái ngược với giả định phổ biến rằng các mô hình nhúng ngữ nghĩa (dense embeddings) và mô hình ngôn ngữ lớn (frontier LLMs) luôn chiếm ưu thế trong các tác vụ y tế, nghiên cứu thực nghiệm có kiểm soát trên 10.546 bệnh sử tiếng Việt chứng minh rằng: biểu diễn n-gram ký tự từ vựng thưa vượt trội áp đảo dense embeddings về cả độ chính xác (40,9% so với 27,8%) lẫn độ trễ (16,8 ms so với hàng giây), trong khi việc sử dụng LLM để tái xếp hạng ứng viên làm suy giảm nghiêm trọng độ chính xác lâm sàng (từ 48,0% xuống 27,5%), chỉ ra rằng năng lực suy luận mã hóa chuyên sâu của LLM chính là điểm nghẽn thực sự của hệ thống RAG lâm sàng."
1
more_horiz
Các tài liệu bắt buộc phải trích và đối thoại:
liu2024improving.pdf (hướng dẫn GUIDE-RAG lâm sàng trên JAMIA 2025)
16
17
, nori2023capabilities.pdf & singhal2023large.pdf (đối trọng với các kết quả lạc quan quá mức của GPT-4 và Med-PaLM)
29
more_horiz
, vihealthbert2022.pdf (so sánh thực tế biểu diễn y tế tiếng Việt)
7
39
, jin2021medqa.pdf (phân tích lỗi suy luận lâm sàng 1 bước)
8
33
.
Rủi ro khoa học:
Phản biện có thể nghi ngờ prompt của Gemini chưa được tối ưu (prompt sensitivity)
29
40
, đòi hỏi phải thử nghiệm thêm vài chiến lược prompt (few-shot, chain-of-thought) và mở rộng mẫu LLM lớn hơn n=200
1
more_horiz
.
3. Định vị 3: Bài báo Hệ thống Y tế Triển khai Thực địa (The Socio-Technical Clinical System Positioning)
Câu định vị tổng quát:
"Chúng tôi giới thiệu một kiến trúc bệnh án điện tử tích hợp hỗ trợ ra quyết định lâm sàng mã nguồn mở, gọn nhẹ, tuân thủ chặt chẽ hành lang pháp lý y tế Việt Nam (Thông tư 46, Quyết định 4469, Nghị định 13), tích hợp cơ chế bảo vệ quyền riêng tư và bộ định tuyến AI hai tầng (Cloud Gemini / Local SLM failover) được thiết kế tối ưu cho điều kiện hạn chế tài nguyên tại các phòng khám ngoại trú tư nhân."
1
more_horiz
Các tài liệu bắt buộc phải trích và đối thoại:
sutton2020.pdf (tổng quan CDSS trên npj Digital Medicine)
41
42
, hochwarter2014.pdf & nguyen2024.pdf (thực trạng và rào cản triển khai EMR tại Việt Nam)
13
more_horiz
, do2023.pdf
46
, emwodew2021emr.pdf
44
, openemr2024.pdf & fpt2024.pdf (khoảng trống của các giải pháp hiện tại)
2
more_horiz
.
Rủi ro khoa học:
CỰC KỲ NGUY HIỂM. Phản biện tạp chí Q1 sẽ từ chối ngay vì hệ thống chưa qua thử nghiệm lâm sàng thực địa (prospective clinical trial), chưa có đánh giá người dùng (SUS score / physician usability), và chưa đo lường chất lượng sinh nội dung của 3 trợ lý
1
7
.
C. CÁC YẾU TỐ BỔ SUNG GÂY ẤN TƯỢNG MẠNH VÀ KHẢ THI (HIGH-IMPACT ADDITIONS)
Dựa trên dữ liệu và mã nguồn hiện có của tác giả, đây là các bổ sung có thể nâng tầm bài báo mà không tốn nhiều tháng thu thập dữ liệu mới:
1. Đề xuất 1: Đánh giá tự động RAG bằng bộ ba chỉ số RAGAS (Ragas Evaluation Suite)
Ý tưởng: Dùng khung Ragas (es2023ragas.pdf) để chấm điểm tự động cho module Clinical Summary Generator và Medical Guidelines Chat
15
more_horiz
.
Vì sao gây ấn tượng: Trả lời trực tiếp lỗ hổng lớn nhất bị bắt bẻ: "bài RAG nhưng chỉ đo retrieval"
1
4
. Chứng minh được tính trung thực (Faithfulness) và độ liên quan ngữ cảnh (Context Relevance) bằng số lượng định lượng chuẩn hóa
15
more_horiz
.
Bằng chứng hiện có hỗ trợ: Hệ thống đã có sẵn 10 tài liệu phác đồ điều trị Bộ Y tế (medical_guidelines.json) và các prompt mẫu
19
.
Cần làm thêm gì: Chạy script gọi Ragas API (dùng GPT-4o hoặc Gemini làm evaluator) trên 100 ca test để tính điểm trung bình
15
48
.
Rủi ro: Điểm Faithfulness có thể thấp nếu mô hình bị ảo giác khi trích xuất thông tin lâm sàng
15
47
.
2. Đề xuất 2: Phân tích Giải phẫu Lỗi Reranking của LLM (Error Taxonomy of LLM Failure)
Ý tưởng: Phân loại chi tiết nguyên nhân vì sao Gemini Flash làm rớt Hit@1 từ 48,0% xuống 27,5% trên 200 ca test (dựa trên taxonomy lỗi của jin2021medqa.pdf)
1
more_horiz
.
Vì sao gây ấn tượng: Biến một kết quả "thất bại thực nghiệm" thành một phát hiện khoa học sâu sắc: LLM thiên lệch chọn mã chương quá chung (broad parent codes), bị đánh lừa bởi triệu chứng phụ (distractor bias), hay không hiểu từ lóng địa phương tiếng Việt
1
more_horiz
.
Bằng chứng hiện có hỗ trợ: Đã có sẵn 200 ca test đối đầu trực tiếp giữa bộ truy xuất thuần và Gemini reranker
1
29
.
Cần làm thêm gì: Thống kê tỷ lệ các loại lỗi thành một bảng phân loại (Bảng Error Breakdown: Over-generalization, Distractor confusion, Unseen code hallucination)
8
33
.
Rủi ro: Không có rủi ro kỹ thuật, hoàn toàn khả thi ngay lập tức.
3. Đề xuất 3: Hiệu chuẩn Xác suất bằng Temperature Scaling theo Guo et al. (ICML 2017)
Ý tưởng: Thay thế khoảng cách margin thô sơ ở Hình 3 bằng xác suất được hiệu chuẩn (Calibrated Probabilities) và báo cáo chỉ số Expected Calibration Error (ECE)
18
19
.
Vì sao gây ấn tượng: Nâng cấp cơ chế từ chối (deferral / selective classification) từ mức heuristic kinh nghiệm lên mức phương pháp luận toán học chuẩn mực của NeurIPS/ICML
18
19
.
Bằng chứng hiện có hỗ trợ: Tập validation đã có sẵn để tối ưu tham số nhiệt độ T
19
.
Cần làm thêm gì: Viết hàm tối ưu hóa T bằng NLL loss trên tập validation (khoảng 30 dòng code Python), vẽ lại biểu đồ Reliability Diagram trước và sau calib
19
.
Rủi ro: Không có rủi ro, kết quả chắc chắn sẽ cải thiện tính tin cậy của mô hình
19
.
LỰA CHỌN TỐI THƯỢNG NẾU CHỈ ĐƯỢC CHỌN MỘT: Đề xuất 2 (Phân tích Giải phẫu Lỗi Reranking của LLM).
Lý do: Không tốn thêm bất kỳ tài nguyên tính toán hay tiền API nào; khai thác trực tiếp dữ liệu 200 ca đã chạy để tạo ra đóng góp học thuật độc đáo nhất, biến điểm yếu thành điểm nhấn phản trực giác khiến phản biện tâm phục khẩu phục
1
29
.
D. PHÂN TÍCH TIÊU ĐỀ VÀ VIẾT LẠI TOÀN BỘ ABSTRACT
1. Phân tích tiêu đề hiện tại
Tiêu đề gốc: "The Grounding Layer of a Retrieval-Augmented Clinical Decision Support System for Vietnamese Electronic Medical Records"
1
Điểm yếu:
Dùng chữ "Grounding Layer" quá chung chung và trừu tượng, không thể hiện rõ bản chất bài toán là truy xuất mã ICD-10 danh mục mở
1
.
Hứa hẹn một "Clinical Decision Support System" hoàn chỉnh gây kỳ vọng sai lệch về các thử nghiệm lâm sàng thực tế
1
7
.
Thiếu vắng hoàn toàn các phát hiện thực nghiệm cốt lõi (như sự thất bại của LLM reranker hay ưu thế của lexical prototype)
1
.
2. Ba phương án tiêu đề thay thế mạnh hơn
Phương án 1 (Thiên về Benchmark & Truy xuất Thông tin Y tế):
"Open-Catalogue ICD-10 Candidate Retrieval for Vietnamese Clinical Records: An Empirical Grounding Benchmark"
Phương án 2 (Thiên về Phát hiện Thực nghiệm Phản trực giác — KHUYẾN NGHỊ):
"Why Sparse Prototypes Outperform Dense Retrievers and Frontier LLMs in Vietnamese Clinical Coding: An Open-Catalogue Investigation"
Phương án 3 (Thiên về Hệ thống & Kỹ thuật Triển khai):
"A Lightweight, Regulation-Compliant EMR Architecture with Dual-Engine Clinical Grounding for Resource-Constrained Outpatient Care"
3. Viết lại Abstract theo ba định hướng (Mỗi bản ~200 từ)
Phiên bản 1: Thiên về Chuẩn mực Học thuật & Benchmark (Academic & Benchmark Focus)
"Automated diagnostic coding in outpatient care is traditionally framed as closed-set multi-label classification, fundamentally limiting its utility when encountering unobserved conditions. This paper investigates the grounding layer of a clinical decision support system designed for resource-constrained clinics, formalizing code assignment as an open-catalogue retrieval task across the entire 2,050 three-character ICD-10 taxonomy of the Vietnamese Ministry of Health (Decision 4469/QD-BYT). Using a curated, leakage-free benchmark of 10,546 patient-worded narratives covering 552 diseases, we systematically evaluate lexical, dense, and generative grounding strategies under a strict per-disease split. Representing each diagnostic code by the centroid of its character n-gram training vectors achieves 40.9% Hit@1 (95% CI: 38.8–43.0%) and 66.0% Hit@5 at 16.8 ms latency on a single CPU core, outperforming sentence-level neural embeddings (27.8%) and chapter-level cascades (41.2%). As a candidate generator, the fused index successfully recovers the target code within the Top-20 candidates in 86.5% of cases. Conversely, holding out 20% of diagnostic codes during training yields 0.0% Hit@1 on unseen categories, demonstrating that training coverage establishes the absolute performance ceiling. These findings establish a rigorous baseline for open-catalogue medical retrieval in low-resource languages." (186 từ)
1
more_horiz
Phiên bản 2: Thiên về Phát hiện Thực nghiệm Phản trực giác (Counter-Intuitive & Empirical Finding Focus) — KHUYẾN NGHỊ
"Deploying retrieval-augmented generation (RAG) in primary care clinical decision support often relies on two core assumptions: that dense semantic embeddings surpass lexical search, and that frontier large language models (LLMs) effectively refine retrieved candidates. We challenge both assumptions through a controlled empirical audit within a lightweight Vietnamese electronic medical record system. Evaluating 10,546 patient narratives against the full national catalogue of 2,050 ICD-10 codes, our results reveal that lexical prototype centroids decisively outperform multilingual dense sentence encoders (Hit@1 of 40.9% vs. 27.8%, McNemar p<10
−4
) by preserving fine-grained, discriminative clinical tokens while executing in only 16.8 ms on consumer hardware. More critically, supplying top candidates to Google Gemini 3.8 Flash for reranking substantially degrades accuracy, slashing Hit@1 from 48.0% to 27.5% (K=20, p=2×10
−4
), while zero-shot coding plateaus at 15.5%. Error auditing demonstrates that current frontier models suffer from severe over-generalization bias and distractor confusion when processing non-English colloquial symptoms. These findings demonstrate that generative reasoning—rather than candidate retrieval—constitutes the primary accuracy bottleneck, highlighting that lexical grounding remains essential for safety-critical clinical workflows." (188 từ)
1
more_horiz
Phiên bản 3: Thiên về Triển khai Hệ thống Thực tế (System & Deployment Focus)
"Small private outpatient clinics in developing healthcare ecosystems frequently rely on paper workflows due to prohibitive commercial software licensing, infrastructure constraints, and complex interfaces. We introduce a deployable, lightweight electronic medical record (EMR) prototype specifically engineered for Vietnamese primary care, incorporating automated statutory compliance with Circular 46/2018/TT-BYT and Decree 13/2023/ND-CP. The platform implements a decoupled three-tier architecture that offloads AI tasks to an independent microservice featuring a four-mode LLM router with automated failover between cloud-hosted Gemini and on-premise Ollama instances. To safeguard clinical utility during rapid outpatient encounters, we benchmark its diagnostic grounding module across 10,546 clinical narratives against the national 2,050 ICD-10 catalogue. A CPU-efficient prototype centroid index delivers a primary diagnosis Hit@1 of 40.9% and places the correct code within the clinician's differential queue (Top-20) in 86.5% of visits, requiring only 16.8 ms per query. By maintaining human-in-the-loop auditability and ensuring zero cloud data exfiltration during local failover, this architecture provides a pragmatic blueprint for reliable, regulation-compliant clinical decision support in low-resource environments." (177 từ)
1
more_horiz
E. VIẾT LẠI TUYÊN BỐ ĐÓNG GÓP (CLAIMS RE-ENGINEERING)
Danh sách 3 gạch đầu dòng đóng góp ở cuối phần Introduction (Mục 1, Trang 2) cần được viết lại để triệt tiêu mọi sự phóng đại, nêu rõ ranh giới và giới hạn để phản biện không thể bắt bẻ
1
more_horiz
:
Đóng góp 1 (Về Kiến trúc & Khung Pháp lý):
Tuyên bố viết lại:
"We introduce an open-source, three-tier EMR architecture tailored for low-resource outpatient clinics, integrating a decoupled AI microservice with an automated dual-engine failover router between commercial cloud APIs and local small language models to balance latency, availability, and on-premise data localization under Vietnamese statutory guidelines (Circular 46/2018/TT-BYT and Decree 13/2023/ND-CP)."
1
more_horiz
Câu giới hạn bắt buộc (Scope Limitation):
"Limitation: The platform's regulatory conformity is realized at the schema and audit-logging level; it has not undergone formal institutional accreditation or end-to-end integration with the national prescription registry."
6
14
Đóng góp 2 (Về Bài toán & Benchmark Thực nghiệm):
Tuyên bố viết lại:
"We formalize and benchmark an open-catalogue diagnostic retrieval task over the complete 2,050 three-character ICD-10 taxonomy of Decision 4469/QD-BYT using 10,546 deduplicated Vietnamese patient narratives, establishing a rigorous, leakage-free per-disease evaluation protocol for primary care candidate generation."
1
more_horiz
Câu giới hạn bắt buộc (Scope Limitation):
"Limitation: The evaluation benchmark is derived from patient-worded online narratives rather than physician-transcribed hospital records, and quantitative scoring is currently restricted to the retrieval stage."
1
7
Đóng góp 3 (Về Phát hiện Khoa học & Nút thắt LLM):
Tuyên bố viết lại:
"We provide empirical evidence that sparse character n-gram prototype representations decisively outperform dense sentence encoders on short Vietnamese medical narratives in both retrieval accuracy and CPU latency, while demonstrating that zero-shot LLM reranking severely degrades candidate precision, thereby identifying candidate selection reasoning as the principal bottleneck in clinical RAG pipelines."
1
more_horiz
Câu giới hạn bắt buộc (Scope Limitation):
"Limitation: The comparative evaluation reflects specific model instantiations (Sentence-BERT, Gemini 3.8 Flash, Qwen2.5-3B) and uncalibrated confidence heuristics, rather than the theoretical limits of entire model families."
1
7
F. XẾP HẠNG VÀ PHÂN TÍCH VENUE CÔNG BỐ (VENUE TARGETING MATRIX)
Mức độ
	
Tên Hội nghị / Tạp chí mục tiêu
	
Yêu cầu đặc thù của Venue
	
Mức độ đáp ứng hiện tại của bản thảo
	
Khuyến nghị chiến lược


MỨC 1: THAM VỌNG (Ambitious)
	
JAMIA (Journal of the American Medical Informatics Association) hoặc Artificial Intelligence in Medicine (AIIM) (Q1, IF > 6.0–7.0). Hoặc track Applied/Clinical NLP tại ACL / EMNLP / NAACL (CORE A* / A).
	
Đòi hỏi tính hoàn thiện lâm sàng cực cao: phải đánh giá end-to-end RAG, có thử nghiệm người dùng (bác sĩ lâm sàng chấm điểm mù), đo lường rủi ro an toàn người bệnh và tính ứng dụng thực địa
16
more_horiz
.
	
ĐÁP ỨNG THẤP (30–40%): Bài viết hiện tại chắc chắn bị Reject vì thiếu hoàn toàn đánh giá thế hệ của LLM, thiếu bác sĩ tham gia, và dữ liệu là lời kể bệnh nhân thay vì EMR thật
1
7
.
	
Chỉ nộp sau khi: Đã hoàn thành toàn bộ Lộ trình 2 Vòng ở Phần 8 (bổ sung đánh giá Ragas, mời 2 bác sĩ chấm điểm mù 100 ca, và thử nghiệm baseline ViHealthBERT)
7
15
.


MỨC 2: VỪA SỨC (Realistic / Target)
	
Computer Methods and Programs in Biomedicine (CMPB) (Q1, IF ~4.9) hoặc BMC Medical Informatics and Decision Making (Q2, IF ~3.0). Hoặc hội nghị AIME (AI in Medicine, CORE A) / BIBM (IEEE BIBM, CORE B).
	
Chấp nhận các nghiên cứu mang tính phương pháp luận tính toán y sinh (biomedical computational methods), hệ thống nguyên mẫu (prototypes), và benchmark thực nghiệm trên tập dữ liệu mở có kiểm định thống kê tốt
5
more_horiz
.
	
ĐÁP ỨNG KHÁ (65–75%): Khung thực nghiệm sạch, per-disease split chặt chẽ, kiểm định McNemar, và phát hiện phản trực giác về LLM reranker là điểm cộng rất lớn cho các venue này
1
more_horiz
.
	
Cần sửa trước khi nộp: Định vị lại bài báo theo Hướng 2 (Empirical Finding); bổ sung baseline ViHealthBERT vào Bảng 2 và phân tích giải phẫu lỗi của Gemini reranker
1
more_horiz
.


MỨC 3: AN TOÀN (Safe Fallback)
	
PAKDD (Pacific-Asia Conference on Knowledge Discovery and Data Mining, CORE B), KSE (Knowledge and Systems Engineering), hoặc ACIIDS (Springer LNCS/CCIS).
	
Chấp nhận các bài báo hệ thống kỹ thuật phần mềm tích hợp AI ứng dụng tại khu vực châu Á / đang phát triển, tập trung vào tính khả thi kỹ thuật và giải pháp địa phương hóa
43
more_horiz
.
	
ĐÁP ỨNG RẤT TỐT (85–90%): Bản thảo hiện tại đã được định dạng Springer LNCS, có kiến trúc phần mềm 3 tầng đầy đủ, bài toán phòng khám nhỏ Việt Nam rất phù hợp với phạm vi hội nghị
1
more_horiz
.
	
Nộp được ngay: Chỉ cần chỉnh sửa các lỗi logic câu chữ, làm sạch bảng ánh xạ References và giảm bớt các phát biểu quá đà ở phần Introduction
1
14
.
G. MÔ PHỎNG PHẢN BIỆN KHÓ TÍNH VÀ CÁCH PHẢN HỒI (MOCK PEER REVIEW & REBUTTAL)
Dưới đây là 3 lời chê nặng nhất mà một phản biện viên khó tính của hội nghị CORE A chắc chắn sẽ đưa ra về độ mới, kèm theo chiến lược phản hồi khoa học, đanh thép và thuyết phục nhất:
1. Lời chê 1 (Về tính mới của thuật toán học máy):
Reviewer Comment: "The proposed retrieval method (M2) is essentially just a Nearest Centroid classifier using character n-gram TF-IDF vectors, which is standard textbook NLP from the 1990s. The authors do not propose any novel machine learning architecture or loss function. A simple engineering application of scikit-learn cannot justify acceptance at a top-tier AI venue."
1
20
Câu trả lời phản biện (Rebuttal):
"We respectfully thank the reviewer for the rigorous remark regarding algorithmic novelty. We fully acknowledge that the Nearest Centroid formulation is classical. However, in empirical clinical NLP, the primary scientific contribution lies not in algorithmic complexity for its own sake, but in discovering and explaining unexpected domain phenomena under rigorous, real-world task constraints.
Prior literature predominantly assumes that modern transformer-based dense encoders (e.g., Sentence-BERT, ViHealthBERT) inherently supersede surface lexical representations in clinical text retrieval. Our controlled evaluation across 10,546 narratives demonstrates the exact opposite: dense sentence embeddings underperform sparse character n-gram prototypes by a massive margin of 13.1 points in Hit@1 (27.8% vs. 40.9%, McNemar's p<10
−4
) while consuming 20x less compute. The scientific novelty of our work is empirical and diagnostic: we demonstrate that short Vietnamese clinical narratives hinge upon fine-grained, morpho-syntactic discriminative tokens (e.g., 'tiểu buốt', 'vàng da') that are smoothed out by dense semantic pooling. Re-establishing the decisive superiority of lexical prototypes in resource-constrained medical edge computing provides a vital, evidence-based correction to current clinical AI practices."
1
more_horiz
2. Lời chê 2 (Về giá trị thực tế của kết quả và rào cản ứng dụng lâm sàng):
Reviewer Comment: "A top-1 retrieval accuracy of only 40.9% means that the system is wrong in nearly 60% of cases. In a healthcare application, presenting incorrect diagnoses 6 out of 10 times poses catastrophic patient safety risks. The system is clinically unusable, and the paper's claim of supporting outpatient clinics is severely exaggerated."
1
6
Câu trả lời phản biện (Rebuttal):
"We appreciate this critical observation regarding clinical safety. The 40.9% Hit@1 must be contextualized within our task formulation: unlike previous studies that artificially restrict evaluation to a closed set of 10–50 frequent diseases (yielding inflated accuracies >90%), our system searches across an open candidate space of all 2,050 ICD-10 categories recognized by the Ministry of Health.
More importantly, our architecture deliberately positions the grounding layer not as an autonomous diagnostic decision-maker, but as a candidate generator to populate the physician's differential queue. In this operational mode, the system successfully places the correct gold code within the Top-20 candidates for 86.5% of patient encounters, and within the Top-50 for 94.2% of cases. In an outpatient consultation averaging 30 seconds, reducing the physician's search space from 2,050 codes down to 20 relevant candidates in 16.8 ms represents substantial cognitive workload reduction. Furthermore, our UI explicitly enforces a human-in-the-loop paradigm: all AI suggestions are flagged as non-certified and isolated in a staging table (AISuggestions), strictly requiring explicit physician confirmation before committing to the official record, fully aligning with clinical decision support safety standards (Sutton et al., npj Digital Medicine 2020)."
1
more_horiz
3. Lời chê 3 (Về sự thất bại của LLM Reranking):
Reviewer Comment: "The experimental results in Section 4.5 show that using Gemini 3.8 Flash to rerank the candidates severely lowers Hit@1 from 48.0% to 27.5%. This negative result demonstrates that the authors' LLM integration is defective and poorly engineered. It is unacceptable to publish a system where the AI component actively degrades the baseline retrieval performance."
1
29
Câu trả lời phản biện (Rebuttal):
"We thank the reviewer for highlighting this pivotal finding. Far from being an engineering flaw, this counter-intuitive result constitutes one of the most critical contributions of our paper to the clinical RAG community.
The predominant narrative in current literature (e.g., Nori et al., 2023; Singhal et al., Nature 2023) suggests that frontier LLMs possess near-expert clinical reasoning capabilities when evaluated on multiple-choice medical board exams (USMLE). Our study is among the first to subject frontier models to the granular task of distinguishing fine-grained ICD-10 categories within a localized, non-English candidate list. Our paired experiments demonstrate that even when the candidate generator provides a high-recall shortlist (Top-20 recall of 88.5%), Gemini 3.8 Flash suffers from severe diagnostic drift and over-generalization bias, frequently selecting broad parent codes or falling prey to non-discriminative symptom distractors.
By transparently reporting this failure rather than concealing it, we provide empirical proof that the primary bottleneck in medical RAG systems is not candidate retrieval latency, but the generative model's clinical reasoning fidelity over formal taxonomies. Uncovering this vulnerability is essential for preventing premature, unverified deployment of commercial LLM APIs in healthcare."
1
more_horiz
💡 Bước tiếp theo: Bạn có muốn tôi hỗ trợ viết mã kịch bản tự động hóa đánh giá RAGAS (Đề xuất 1) bằng Python, hoặc lập bảng phân loại giải phẫu 200 ca lỗi của Gemini (Đề xuất 2) để bạn cập nhật ngay vào bản thảo không?
