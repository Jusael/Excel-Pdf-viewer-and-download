# Excel-Pdf-viewer-and-download
# Document Preview & Download (WinForms + DevExpress)

DB에 저장된 Excel/PDF 바이너리를 목록으로 보여주고,
행 선택 → 미리보기
더블클릭 → 저장(다운로드) 를 수행하는 간단한 뷰어입니다.

# 주요 기능
검색 조건 입력 → 목록 조회
선택 시 형식(Excel/PDF)에 따라 자동 미리보기
더블클릭 시 SaveFileDialog로 파일 저장


# 사용 흐름
상단에서 품목/배치/리비전 또는 주문번호 등 검색값 입력
[검색] 클릭 → 그리드에 결과 표시
그리드 행 선택 → 미리보기(Excel Viewer / PDF Viewer)
그리드 행 더블클릭 → 파일 저장

# 의존성

.NET WinForms
DevExpress Spreadsheet / DevExpress PDF Viewer
