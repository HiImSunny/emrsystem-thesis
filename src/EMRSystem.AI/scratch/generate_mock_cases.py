import json
import os
import random

# Seed for reproducibility
random.seed(42)

# Define templates for the 10 diseases
DISEASE_TEMPLATES = {
    "A90": {
        "name": "Dengue fever",
        "name_vi": "Sốt xuất huyết Dengue",
        "specialty": "Infectious Disease",
        "expected_diagnoses": ["A90 - Sốt xuất huyết Dengue", "B34.9 - Nhiễm siêu vi"],
        "expected_tests": ["Công thức máu (HCT, Tiểu cầu, Bạch cầu)", "Test nhanh NS1 Dengue", "Kháng thể IgM/IgG Dengue"],
        "chief_complaint": [
            "Sốt cao đột ngột kèm đau đầu và phát ban ngày thứ {day}",
            "Sốt cao liên tục {day} ngày nay kèm đau hốc mắt và mỏi cơ khớp",
            "Mệt mỏi nhiều, sốt cao ngày thứ {day} kèm nổi chấm xuất huyết dưới da"
        ],
        "symptoms": ["Sốt", "Đau đầu", "Đau mỏi cơ", "Đau khớp", "Phát ban", "Buồn nôn", "Chảy máu chân răng"],
        "vitals_base": {"temp_min": 38.5, "temp_max": 40.2, "bp_sys_min": 100, "bp_sys_max": 115, "bp_dia_min": 60, "bp_dia_max": 75, "hr_min": 90, "hr_max": 110, "rr_min": 18, "rr_max": 22},
        "hpi": "Bệnh nhân {gender} {age} tuổi, đột ngột sốt cao {temp} độ C vào {day} ngày trước. Đã uống paracetamol nhưng chỉ hạ sốt nhẹ rồi sốt cao trở lại, kèm theo nhức mỏi cơ toàn thân, đau hốc mắt và xuất hiện chấm đỏ xuất huyết rải rác vùng cẳng chân.",
        "pe": "Tỉnh táo, tiếp xúc tốt. Da niêm mạc hồng, có chấm xuất huyết rải rác ở hai cẳng chân. Nghiệm pháp dây thắt dương tính. Tim đều, phổi không ran. Bụng mềm, không chướng."
    },
    "I10": {
        "name": "Essential hypertension",
        "name_vi": "Tăng huyết áp vô căn",
        "specialty": "Cardiology",
        "expected_diagnoses": ["I10 - Tăng huyết áp vô căn", "I11.9 - Bệnh tim do tăng huyết áp"],
        "expected_tests": ["Đo huyết áp tư thế nằm và đứng", "Điện tâm đồ (ECG)", "Sinh hóa máu (Creatinine, Lipid máu)", "Phân tích nước tiểu"],
        "chief_complaint": [
            "Đau đầu vùng sau chẩm kèm chóng mặt và hồi hộp đánh trống ngực",
            "Đau đầu vùng sau gáy, chóng mặt khi thay đổi tư thế",
            "Kiểm tra sức khỏe phát hiện huyết áp tăng cao kèm đau đầu nhẹ"
        ],
        "symptoms": ["Đau đầu", "Chóng mặt", "Hoa mắt", "Hồi hộp", "Mệt mỏi", "Đau vai gáy"],
        "vitals_base": {"temp_min": 36.4, "temp_max": 37.0, "bp_sys_min": 140, "bp_sys_max": 165, "bp_dia_min": 90, "bp_dia_max": 105, "hr_min": 72, "hr_max": 95, "rr_min": 16, "rr_max": 19},
        "hpi": "Bệnh nhân {gender} {age} tuổi, thường xuyên bị đau đầu vùng chẩm, chóng mặt tăng lên khi làm việc căng thẳng {day} ngày nay. Tự đo huyết áp tại nhà thấy cao nhất {bp_sys}/{bp_dia} mmHg nên đến viện khám.",
        "pe": "Tỉnh táo, tiếp xúc tốt. Thể trạng trung bình. Huyết áp đo tại phòng khám là {bp}. Tim đều, tiếng T1 T2 rõ. Phổi rì rào phế nang êm dịu, không ran. Các cơ quan khác chưa phát hiện bất thường."
    },
    "E11": {
        "name": "Type 2 diabetes mellitus",
        "name_vi": "Đái tháo đường týp 2",
        "specialty": "Endocrinology",
        "expected_diagnoses": ["E11 - Đái tháo đường týp 2", "E14 - Đái tháo đường không xác định"],
        "expected_tests": ["Glucose máu đói", "HbA1c", "Chức năng thận (eGFR, Creatinine)", "Lipid máu toàn phần"],
        "chief_complaint": [
            "Uống nước nhiều, tiểu nhiều lần kèm sụt cân trong 1 tháng nay",
            "Khát nước liên tục, tiểu đêm nhiều lần và mệt mỏi nhiều",
            "Tê bì hai bàn chân kèm sụt cân nhanh không rõ nguyên nhân"
        ],
        "symptoms": ["Ăn nhiều", "Uống nhiều", "Tiểu nhiều", "Sụt cân", "Tê bì chân", "Mệt mỏi", "Nhìn mờ"],
        "vitals_base": {"temp_min": 36.5, "temp_max": 37.1, "bp_sys_min": 115, "bp_sys_max": 135, "bp_dia_min": 70, "bp_dia_max": 85, "hr_min": 70, "hr_max": 88, "rr_min": 16, "rr_max": 18},
        "hpi": "Bệnh nhân {gender} {age} tuổi, trong khoảng {day} ngày gần đây xuất hiện khát nước nhiều, uống khoảng 3-4 lít nước mỗi ngày, đi tiểu nhiều lần đặc biệt là tiểu đêm. Cân nặng giảm khoảng {weight_loss} kg trong 1 tháng kèm theo mệt mỏi kéo dài.",
        "pe": "Tỉnh táo, tiếp xúc tốt. Da niêm mạc hồng nhạt. Tim đều, phổi không ran. Không có dấu hiệu phù. Phản xạ gân xương bình thường. Bàn chân ấm, mạch mu chân rõ."
    },
    "J06": {
        "name": "Upper respiratory infection",
        "name_vi": "Nhiễm khuẩn đường hô hấp trên cấp tính",
        "specialty": "General Medicine",
        "expected_diagnoses": ["J06 - Nhiễm khuẩn hô hấp trên cấp tính", "J02.9 - Viêm họng cấp"],
        "expected_tests": ["Công thức máu", "CRP", "X-quang ngực thẳng (loại trừ viêm phổi)", "Cấy dịch họng"],
        "chief_complaint": [
            "Ho khan kèm rát họng, sổ mũi và sốt nhẹ 4 ngày nay",
            "Đau họng, nuốt vướng kèm chảy nước mũi và ho có đờm",
            "Sốt nhẹ kèm ho khan và nghẹt mũi tăng dần"
        ],
        "symptoms": ["Ho", "Đau họng", "Sổ mũi", "Sốt nhẹ", "Nghẹt mũi", "Đau đầu nhẹ", "Nuốt vướng"],
        "vitals_base": {"temp_min": 37.3, "temp_max": 38.2, "bp_sys_min": 110, "bp_sys_max": 130, "bp_dia_min": 70, "bp_dia_max": 80, "hr_min": 80, "hr_max": 96, "rr_min": 17, "rr_max": 20},
        "hpi": "Bệnh nhân {gender} {age} tuổi, khởi phát bệnh {day} ngày trước với biểu hiện đau rát họng, chảy nước mũi trong, sau đó xuất hiện ho khan và sốt nhẹ về chiều. Đã tự dùng thuốc ngậm họng nhưng không đỡ.",
        "pe": "Tỉnh táo, niêm mạc họng đỏ xung huyết, amidan không sưng to, không có giả mạc. Hạch cổ không sờ thấy. Tim đều, phổi rì rào phế nang êm dịu, không ran."
    },
    "G43": {
        "name": "Migraine",
        "name_vi": "Cơn đau nửa đầu Migraine",
        "specialty": "Neurology",
        "expected_diagnoses": ["G43 - Đau nửa đầu Migraine", "G44.2 - Đau đầu do căng thẳng"],
        "expected_tests": ["Khám lâm sàng thần kinh", "Chụp cộng hưởng từ (MRI) sọ não", "Chụp cắt lớp vi tính (CT) sọ não"],
        "chief_complaint": [
            "Đau đầu nửa bên kiểu mạch đập dữ dội kèm buồn nôn",
            "Cơn đau đầu một bên nhói buốt dữ dội kéo dài 1 ngày nay",
            "Đau đầu vùng thái dương bên phải kèm sợ ánh sáng và tiếng động"
        ],
        "symptoms": ["Đau đầu nửa bên", "Đau kiểu mạch đập", "Buồn nôn", "Sợ ánh sáng", "Sợ tiếng động", "Nhìn thấy hào quang"],
        "vitals_base": {"temp_min": 36.5, "temp_max": 37.0, "bp_sys_min": 110, "bp_sys_max": 125, "bp_dia_min": 70, "bp_dia_max": 80, "hr_min": 75, "hr_max": 90, "rr_min": 16, "rr_max": 18},
        "hpi": "Bệnh nhân {gender} {age} tuổi, có tiền sử đau đầu từng cơn. Cơn đau lần này xuất hiện {day} ngày trước, đau dữ dội vùng thái dương bên {side}, cảm giác giật nhói theo nhịp mạch, kèm buồn nôn nhiều và rất nhạy cảm với ánh sáng.",
        "pe": "Tỉnh táo, tiếp xúc tốt. Khám thần kinh khu trú: Đồng tử hai bên đều, phản xạ ánh sáng dương tính, không có dấu hiệu thần kinh khu trú, không có hội chứng màng não."
    },
    # New 5
    "K29": {
        "name": "Gastritis",
        "name_vi": "Viêm dạ dày",
        "specialty": "Gastroenterology",
        "expected_diagnoses": ["K29 - Viêm dạ dày", "K25 - Loét dạ dày"],
        "expected_tests": ["Nội soi dạ dày tá tràng", "Test tìm vi khuẩn Helicobacter pylori (HP)", "Siêu âm ổ bụng tổng quát"],
        "chief_complaint": [
            "Đau tức vùng thượng vị kèm ợ chua và đầy bụng khó tiêu",
            "Đau nóng rát thượng vị tăng sau ăn kèm buồn nôn nhẹ",
            "Ợ hơi, ợ chua nhiều kèm nóng rát sau xương ức và đau bụng thượng vị"
        ],
        "symptoms": ["Đau thượng vị", "Ợ hơi", "Ợ chua", "Buồn nôn", "Đầy bụng", "Nóng rát thượng vị", "Chán ăn"],
        "vitals_base": {"temp_min": 36.5, "temp_max": 37.1, "bp_sys_min": 110, "bp_sys_max": 130, "bp_dia_min": 70, "bp_dia_max": 80, "hr_min": 72, "hr_max": 88, "rr_min": 16, "rr_max": 18},
        "hpi": "Bệnh nhân {gender} {age} tuổi, xuất hiện đau âm ỉ vùng thượng vị cách đây {day} ngày. Đau có cảm giác nóng rát, tăng lên sau khi ăn đồ chua cay, kèm theo ợ hơi, ợ chua nhiều và đầy bụng khó tiêu.",
        "pe": "Tỉnh táo, thể trạng trung bình. Ấn đau nhẹ vùng thượng vị, bụng mềm, không chướng, gan lách không to. Tiếng tim đều, phổi trong không ran."
    },
    "N39": {
        "name": "Urinary tract infection",
        "name_vi": "Nhiễm trùng đường tiết niệu",
        "specialty": "Urology",
        "expected_diagnoses": ["N39.0 - Nhiễm trùng đường tiết niệu", "N30 - Viêm bàng quang"],
        "expected_tests": ["Phân tích nước tiểu (10 thông số)", "Cấy nước tiểu tìm vi khuẩn", "Siêu âm hệ tiết niệu (Thận, Bàng quang)"],
        "chief_complaint": [
            "Tiểu buốt, tiểu rắt nhiều lần kèm nước tiểu đục màu",
            "Đi tiểu nhiều lần, tiểu đau buốt cuối bãi và đau tức hạ vị",
            "Đau quặn hông lưng nhẹ kèm tiểu buốt và sốt nhẹ"
        ],
        "symptoms": ["Tiểu buốt", "Tiểu rắt", "Tiểu nhiều lần", "Nước tiểu đục", "Đau hạ vị", "Sốt nhẹ", "Tiểu gấp"],
        "vitals_base": {"temp_min": 37.2, "temp_max": 38.3, "bp_sys_min": 110, "bp_sys_max": 128, "bp_dia_min": 70, "bp_dia_max": 80, "hr_min": 80, "hr_max": 96, "rr_min": 17, "rr_max": 20},
        "hpi": "Bệnh nhân {gender} {age} tuổi, xuất hiện tiểu buốt, tiểu rắt từng chút một cách đây {day} ngày. Đi tiểu liên tục nhiều lần trong ngày, nước tiểu có màu đục sẫm kèm đau tức nhẹ vùng hạ vị.",
        "pe": "Tỉnh táo, tiếp xúc tốt. Ấn đau tức vùng hạ vị. Chạm thận (-), bập bềnh thận (-). Các điểm niệu quản ấn không đau. Họng sạch, tim phổi bình thường."
    },
    "M54": {
        "name": "Low back pain",
        "name_vi": "Đau lưng dưới",
        "specialty": "Orthopedics",
        "expected_diagnoses": ["M54.5 - Đau lưng dưới", "M51.2 - Thoát vị đĩa đệm cột sống thắt lưng"],
        "expected_tests": ["Chụp X-quang cột sống thắt lưng thẳng nghiêng", "Chụp cộng hưởng từ (MRI) cột sống thắt lưng", "Khám phản xạ và cảm giác chi dưới"],
        "chief_complaint": [
            "Đau mỏi vùng thắt lưng dữ dội sau khi mang vác vật nặng",
            "Đau thắt lưng âm ỉ tăng khi cúi người hoặc vận động mạnh",
            "Đau mỏi lưng dưới kéo dài ảnh hưởng đến sinh hoạt vận động"
        ],
        "symptoms": ["Đau thắt lưng", "Hạn chế cúi ngửa", "Mỏi lưng", "Co cứng cơ cạnh sống", "Đau tăng khi đứng lâu"],
        "vitals_base": {"temp_min": 36.4, "temp_max": 36.9, "bp_sys_min": 110, "bp_sys_max": 135, "bp_dia_min": 70, "bp_dia_max": 85, "hr_min": 68, "hr_max": 84, "rr_min": 16, "rr_max": 18},
        "hpi": "Bệnh nhân {gender} {age} tuổi, đau thắt lưng xuất hiện {day} ngày trước sau khi cố gắng cúi xuống bê vật nặng. Đau ê ẩm vùng lưng dưới, đau tăng rõ khi đứng lâu hoặc cúi người, nằm nghỉ trên giường cứng thấy đỡ đau.",
        "pe": "Tỉnh táo, tiếp xúc tốt. Cột sống thắt lưng thẳng, không vẹo. Ấn đau cơ cạnh sống hai bên cột sống thắt lưng. Nghiệm pháp Lasègue (-) hai bên. Cảm giác và phản xạ chi dưới bình thường."
    },
    "J18": {
        "name": "Pneumonia",
        "name_vi": "Viêm phổi",
        "specialty": "Pulmonology",
        "expected_diagnoses": ["J18.9 - Viêm phổi không xác định", "J15.9 - Viêm phổi do vi khuẩn"],
        "expected_tests": ["X-quang phổi thẳng", "Công thức máu", "Xét nghiệm đờm (nhuộm Gram, cấy đờm)", "CRP sinh hóa"],
        "chief_complaint": [
            "Ho nhiều có đờm đục kèm sốt cao rét run và khó thở nhẹ",
            "Sốt cao kèm ho có đờm màu rỉ sắt và đau ngực khi hít sâu",
            "Ho khạc đờm vàng đục kèm sốt cao kéo dài 5 ngày nay"
        ],
        "symptoms": ["Ho có đờm", "Sốt cao", "Khó thở", "Đau ngực", "Mệt mỏi nhiều", "Đờm màu rỉ sắt", "Nghe phổi ran ẩm"],
        "vitals_base": {"temp_min": 38.6, "temp_max": 39.9, "bp_sys_min": 105, "bp_sys_max": 120, "bp_dia_min": 65, "bp_dia_max": 78, "hr_min": 92, "hr_max": 115, "rr_min": 20, "rr_max": 24},
        "hpi": "Bệnh nhân {gender} {age} tuổi, bị ho và sốt nhẹ cách đây {day} ngày, tự uống thuốc cảm thông thường nhưng không bớt. Hai ngày nay sốt cao liên tục kèm rét run, ho nhiều khạc đờm màu {sputum} và đau ngực tăng khi ho.",
        "pe": "Tỉnh táo, mệt mỏi, môi khô lưỡi bẩn. Nhịp thở nhanh {rr} lần/phút. Nghe phổi có ran ẩm rải rác vùng đáy phổi {side}. Tim đều, bụng mềm."
    },
    "F32": {
        "name": "Depressive episode",
        "name_vi": "Giai đoạn trầm cảm",
        "specialty": "Psychiatry",
        "expected_diagnoses": ["F32 - Giai đoạn trầm cảm", "F41.1 - Rối loạn lo âu lan tỏa"],
        "expected_tests": ["Đánh giá thang điểm trầm cảm Beck hoặc HAM-D", "Khám lâm sàng tâm thần", "Xét nghiệm chức năng tuyến giáp (loại trừ suy giáp)"],
        "chief_complaint": [
            "Mất ngủ kéo dài, buồn bã chán nản mệt mỏi trong 1 tháng nay",
            "Khí sắc trầm buồn, mất mọi hứng thú sở thích và chán ăn kéo dài",
            "Thường xuyên mệt mỏi mệt mỏi, khó tập trung công việc và mất ngủ tự ti"
        ],
        "symptoms": ["Mất ngủ", "Khí sắc trầm buồn", "Mất hứng thú", "Mệt mỏi", "Khó tập trung", "Chán ăn", "Tự ti"],
        "vitals_base": {"temp_min": 36.4, "temp_max": 36.9, "bp_sys_min": 110, "bp_sys_max": 130, "bp_dia_min": 70, "bp_dia_max": 80, "hr_min": 72, "hr_max": 88, "rr_min": 16, "rr_max": 18},
        "hpi": "Bệnh nhân {gender} {age} tuổi, cảm thấy tinh thần chán nản buồn bã liên tục hơn {day} ngày nay. Mất ngủ triền miên đêm ngủ chập chờn, mệt mỏi không muốn làm việc, sụt cân do chán ăn và cảm thấy bản thân tự ti, bất lực.",
        "pe": "Tỉnh táo, tiếp xúc chậm, nét mặt buồn chán. Khám lâm sàng không ghi nhận tổn thương thực thể thần kinh hay cơ quan khác. Nhịp tim phổi bình thường."
    }
}

def generate_300_cases():
    cases = []
    case_id = 1
    
    # We want 30 cases per disease for 10 diseases = 300 total
    for code, temp in DISEASE_TEMPLATES.items():
        for i in range(30):
            # Generate random variables for variations
            age = random.randint(18, 75)
            gender_val = random.choice(["Nam", "Nữ"])
            day = random.randint(3, 10)
            
            # Select complaint
            complaint_tpl = random.choice(temp["chief_complaint"])
            chief_complaint = complaint_tpl.format(day=day)
            
            # Select symptoms (sample 3 to 5)
            symptoms_subset = random.sample(temp["symptoms"], k=random.randint(3, min(5, len(temp["symptoms"]))))
            if temp["symptoms"][0] not in symptoms_subset:
                symptoms_subset.insert(0, temp["symptoms"][0]) # ensure primary symptom is in there
                
            # Vitals
            vb = temp["vitals_base"]
            temperature = round(random.uniform(vb["temp_min"], vb["temp_max"]), 1)
            bp_sys = random.randint(vb["bp_sys_min"], vb["bp_sys_max"])
            bp_dia = random.randint(vb["bp_dia_min"], vb["bp_dia_max"])
            blood_pressure = f"{bp_sys}/{bp_dia}"
            heart_rate = random.randint(vb["hr_min"], vb["hr_max"])
            respiratory_rate = random.randint(vb["rr_min"], vb["rr_max"])
            weight = random.randint(50, 85)
            height = random.randint(155, 178)
            
            vitals = {
                "temperature": temperature,
                "blood_pressure": blood_pressure,
                "heart_rate": heart_rate,
                "respiratory_rate": respiratory_rate,
                "weight": weight,
                "height": height
            }
            
            # Context-specific variables for HPI
            weight_loss = random.randint(2, 6)
            side = random.choice(["trái", "phải"])
            sputum = random.choice(["rỉ sắt", "vàng đục", "xanh đục"])
            
            hpi = temp["hpi"].format(
                gender="nam" if gender_val == "Nam" else "nữ",
                age=age,
                temp=temperature,
                day=day,
                bp_sys=bp_sys,
                bp_dia=bp_dia,
                weight_loss=weight_loss,
                side=side,
                sputum=sputum
            )
            
            pe = temp["pe"].format(
                bp=blood_pressure,
                rr=respiratory_rate,
                side=side
            )
            
            case_obj = {
                "case_id": case_id,
                "icd10_code": code,
                "disease_name": temp["name"],
                "specialty": temp["specialty"],
                "chief_complaint": chief_complaint,
                "symptoms": symptoms_subset,
                "vitals": vitals,
                "history_of_present_illness": hpi,
                "physical_examination": pe,
                "expected_diagnoses": temp["expected_diagnoses"],
                "expected_tests": temp["expected_tests"]
            }
            cases.append(case_obj)
            case_id += 1
            
    return cases

def main():
    base_dir = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
    output_path = os.path.join(base_dir, "data", "test_cases_300.json")
    
    print("Programmatically generating 300 clinical test cases...")
    cases = generate_300_cases()
    
    with open(output_path, "w", encoding="utf-8") as f:
        json.dump(cases, f, ensure_ascii=False, indent=2)
        
    print(f"Successfully generated {len(cases)} cases and wrote to {output_path}")

if __name__ == "__main__":
    main()
