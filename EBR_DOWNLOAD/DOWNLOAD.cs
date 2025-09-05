using DevExpress.Spreadsheet;
using DevExpress.Spreadsheet.Export;
using DevExpress.Pdf;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace EBR_DOWNLOAD
{
    public partial class DOWNLOAD : ExtendForm
    {
        private MBR_STATUSTABLE _mbr_statusTable = MBR_STATUSTABLE.ORIGINTABLE;
        private EBR_STATUSTABLE _ebr_statusTable = EBR_STATUSTABLE.ORIGINTABLE;

        public DOWNLOAD()
        {
            InitializeComponent();

            tEdit_ItemNm_Search.LostFocus += TEdit_ItemNm_Search_LostFocus;
            btnMbrSearch.Click += BtnMbrSearch_Click;
            btnEbrSearch.Click += BtnEbrSearch_Click;
            gView_item_mbr_process.FocusedRowChanged += GView_item_process_FocusedRowChanged;
            gView_item_ebr_process.FocusedRowChanged += GView_item_ebr_process_FocusedRowChanged;
            gView_item_mbr_process.DoubleClick += GView_DoubleClick;
            gView_item_ebr_process.DoubleClick += GView_DoubleClick;

            cboTargetMbrTable.EditValueChanged += (s, e) =>
             {
                 if (cboTargetMbrTable.EditValue.ToString() == "MBR_제조기록서원본")
                 {
                     _mbr_statusTable = MBR_STATUSTABLE.ORIGINTABLE;
                 }
                 else if (cboTargetMbrTable.EditValue.ToString() == "MBR_제조기록서원본_AUDIT")
                 {
                     _mbr_statusTable = MBR_STATUSTABLE.AUDITTABLE;
                 }
             };

            cboTargetEbrTable.EditValueChanged += (s, e) =>
            {
                if (cboTargetEbrTable.EditValue.ToString() == "EBR_제조기록서원본")
                {
                    _ebr_statusTable = EBR_STATUSTABLE.ORIGINTABLE;
                }
                else if (cboTargetEbrTable.EditValue.ToString() == "EBR_제조기록서원본_AUDIT")
                {
                    _ebr_statusTable = EBR_STATUSTABLE.AUDITTABLE;
                }
            };

        }


        #region - Event -

        private void TEdit_ItemNm_Search_LostFocus(object sender, EventArgs e)
        {
            try
            {
                Dictionary<string, object> gd = new Dictionary<string, object>();

                gd.Add("plant_cd", PLANT_CD);
                gd.Add("item_cd", tEdit_ItemNm_Search.Text);

                DataTable dt = exeCuteSql.SearchData("SEARCH_BATCH_SIZE", gd);

                this.FillComboBox(cmbEdit_Batch_Size, dt, "batch_size");

                gd.Clear();
                dt.Clear();
                gd.Add("plant_cd", PLANT_CD);
                gd.Add("item_cd", tEdit_ItemNm_Search.Text);

                dt = exeCuteSql.SearchData("SEARCH_REVISION_NO", gd);

                this.FillComboBox(cmbEdit_Revision_No, dt, "revision_no");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void BtnMbrSearch_Click(object sender, EventArgs e)
        {
            try
            {
                Dictionary<string, object> gd = new Dictionary<string, object>();

                gd.Add("plant_cd", PLANT_CD);
                gd.Add("item_cd", tEdit_ItemNm_Search.Text);
                gd.Add("batch_size", cmbEdit_Batch_Size.Text);
                gd.Add("revison_no", cmbEdit_Revision_No.Text);

                DataTable dt = new DataTable();

                if (_mbr_statusTable == MBR_STATUSTABLE.ORIGINTABLE)
                {
                    dt = exeCuteSql.SearchData("SEARCH_MBR_PROCESS", gd);
                    this.SetControlVisible(string.Empty, "Mbr_OriginTable");
                }
                else if (_mbr_statusTable == MBR_STATUSTABLE.AUDITTABLE)
                {
                    dt = exeCuteSql.SearchData("SEARCH_MBR_PROCESS_AUDIT", gd);
                    this.SetControlVisible(string.Empty, "Mbr_AuditTable");
                }

                gCtl_item_mbr_process.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void BtnEbrSearch_Click(object sender, EventArgs e)
        {
            try
            {
                Dictionary<string, object> gd = new Dictionary<string, object>();

                gd.Add("plant_cd", PLANT_CD);
                gd.Add("ordeR_no", txtorder_no.Text);

                DataTable dt = new DataTable();

                if (_ebr_statusTable == EBR_STATUSTABLE.ORIGINTABLE)
                {
                    dt = exeCuteSql.SearchData("SEARCH_EBR_PROCESS", gd);
                    this.SetControlVisible(string.Empty, "Ebr_OriginTable");
                }
                else if (_ebr_statusTable == EBR_STATUSTABLE.AUDITTABLE)
                {
                    dt = exeCuteSql.SearchData("SEARCH_EBR_PROCESS_AUDIT", gd);
                    this.SetControlVisible(string.Empty, "Ebr_AuditTable");
                }

                gCtl_item_ebr_process.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void GView_item_process_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            try
            {
                if (gView_item_mbr_process.GetFocusedRowCellValue(gCol_worksheet_id) == null)
                {
                    return;
                }

                string fileFormat = gView_item_mbr_process.GetFocusedRowCellValue(gCol_file_format).ToString();

                this.SetControlVisible(fileFormat, "Mbr_Viewer");

                Dictionary<string, object> gd = new Dictionary<string, object>();
                DataTable dt = new DataTable();

                gd.Add("plant_cd", PLANT_CD);
                gd.Add("worksheet_id", gView_item_mbr_process.GetFocusedRowCellValue(gCol_worksheet_id));

                if (_mbr_statusTable == MBR_STATUSTABLE.ORIGINTABLE)
                {
                    dt = exeCuteSql.SearchData("SEARCH_MBR", gd);
                }
                else if (_mbr_statusTable == MBR_STATUSTABLE.AUDITTABLE)
                {
                    gd.Add("audit_gubun", gView_item_mbr_process.GetFocusedRowCellValue(gCol_audit_gubun));
                    gd.Add("audit_emp_cd", gView_item_mbr_process.GetFocusedRowCellValue(gCol_audit_emp_cd));
                    gd.Add("audit_timestamp", Convert.ToDateTime(gView_item_mbr_process.GetFocusedRowCellValue(gCol_audit_timestemp)).ToString("yyyy-MM-dd HH:mm:ss.fff"));
                    gd.Add("audittrail_id", gView_item_mbr_process.GetFocusedRowCellValue(gCol_audit_id));

                    dt = exeCuteSql.SearchData("SEARCH_MBR_AUDIT", gd);
                }

                if (dt != null && dt.Rows.Count > 0)
                {
                    byte[] attchFile = dt.Rows[0]["file_stream"] as byte[];

                    if (fileFormat == "EXCEL")
                    {

                        ExcelMbrView.LoadDocument(attchFile, DocumentFormat.Xlsx);

                    }
                    else
                    {
                        MemoryStream pdfAttchFile = new MemoryStream(attchFile);
                        pdfMbrView.LoadDocument(pdfAttchFile);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void GView_item_ebr_process_FocusedRowChanged(object sender, DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs e)
        {
            try
            {
                if (gView_item_ebr_process.GetFocusedRowCellValue(gCol_ebr_ebrworksheet_id) == null)
                {
                    return;
                }

                string fileFormat = gView_item_ebr_process.GetFocusedRowCellValue(gCol_ebr_file_format).ToString();

                this.SetControlVisible(fileFormat, "Ebr_Viewer");

                Dictionary<string, object> gd = new Dictionary<string, object>();

                gd.Add("plant_cd", PLANT_CD);
                gd.Add("ebr_worksheet_id", gView_item_ebr_process.GetFocusedRowCellValue(gCol_ebr_ebrworksheet_id));

                DataTable dt = new DataTable();

                if (_ebr_statusTable == EBR_STATUSTABLE.ORIGINTABLE)
                {
                    dt = exeCuteSql.SearchData("SEARCH_EBR", gd);
                }
                else if (_ebr_statusTable == EBR_STATUSTABLE.AUDITTABLE)
                {
                    gd.Add("audit_gubun", gView_item_ebr_process.GetFocusedRowCellValue(gCol_audit_gubun));
                    gd.Add("audit_emp_cd", gView_item_ebr_process.GetFocusedRowCellValue(gCol_audit_emp_cd));
                    gd.Add("audit_timestamp", Convert.ToDateTime(gView_item_ebr_process.GetFocusedRowCellValue(gCol_audit_timestemp)).ToString("yyyy-MM-dd HH:mm:ss.fff"));
                    gd.Add("audittrail_id", gView_item_ebr_process.GetFocusedRowCellValue(gCol_ebr_audit_id));

                    dt = exeCuteSql.SearchData("SEARCH_EBR_AUDIT", gd);
                }

                if (dt != null && dt.Rows.Count > 0)
                {
                    byte[] attchFile = dt.Rows[0]["file_stream"] as byte[];

                    if (fileFormat == "EXCEL")
                    {
                        ExceEbrlView.LoadDocument(attchFile, DocumentFormat.Xlsx);
                    }
                    else
                    {
                        MemoryStream pdfAttchFile = new MemoryStream(attchFile);
                        pdfEbrView.LoadDocument(pdfAttchFile);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }


        private void GView_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                DevExpress.XtraGrid.Views.Grid.GridView gv = sender as DevExpress.XtraGrid.Views.Grid.GridView;

                Dictionary<string, object> gd = new Dictionary<string, object>();
                DataTable dt = new DataTable();

                if (gv.Tag.ToString() == "MBR")
                {
                    if (gv.GetFocusedRowCellValue(gCol_worksheet_id) == null)
                    {
                        return;
                    }

                    gd.Add("plant_cd", PLANT_CD);
                    gd.Add("worksheet_id", gv.GetFocusedRowCellValue(gCol_worksheet_id));

                    if (_mbr_statusTable == MBR_STATUSTABLE.ORIGINTABLE)
                    {
                        dt = exeCuteSql.SearchData("SEARCH_MBR", gd);
                    }
                    else if (_mbr_statusTable == MBR_STATUSTABLE.AUDITTABLE)
                    {
                        gd.Add("audit_gubun", gv.GetFocusedRowCellValue(gCol_audit_gubun));
                        gd.Add("audit_emp_cd", gv.GetFocusedRowCellValue(gCol_audit_emp_cd));
                        gd.Add("audit_timestamp", Convert.ToDateTime(gv.GetFocusedRowCellValue(gCol_audit_timestemp)).ToString("yyyy-MM-dd HH:mm:ss.fff"));

                        dt = exeCuteSql.SearchData("SEARCH_MBR_AUDIT", gd);
                    }

                }
                else if (gv.Tag.ToString() == "EBR")
                {
                    if (gv.GetFocusedRowCellValue(gCol_ebr_ebrworksheet_id) == null)
                    {
                        return;
                    }

                    gd.Add("plant_cd", PLANT_CD);
                    gd.Add("ebr_worksheet_id", gv.GetFocusedRowCellValue(gCol_ebr_ebrworksheet_id));

                    if (_ebr_statusTable == EBR_STATUSTABLE.ORIGINTABLE)
                    {
                        dt = exeCuteSql.SearchData("SEARCH_EBR", gd);
                    }
                    else if (_ebr_statusTable == EBR_STATUSTABLE.AUDITTABLE)
                    {
                        gd.Add("audit_gubun", gv.GetFocusedRowCellValue(gCol_ebr_audit_gubun));
                        gd.Add("audit_emp_cd", gv.GetFocusedRowCellValue(gCol_ebr_audit_emp_cd));
                        gd.Add("audit_timestamp", Convert.ToDateTime(gv.GetFocusedRowCellValue(gCol_ebr_audit_timestemp)).ToString("yyyy-MM-dd HH:mm:ss.fff"));
                        gd.Add("audittrail_id", gv.GetFocusedRowCellValue(gCol_ebr_audit_id));

                        dt = exeCuteSql.SearchData("SEARCH_EBR_AUDIT", gd);
                    }
                }

                if (dt != null && dt.Rows.Count > 0)
                {
                    byte[] binaryData = dt.Rows[0]["FILE_STREAM"] as byte[];
                    SaveFileDialog digSaveFileDialog = new SaveFileDialog();

                    if (gv.Tag.ToString() == "MBR")
                    {
                        digSaveFileDialog.FileName = gv.GetFocusedRowCellValue(gCol_origin_file_name).ToString();
                    }
                    else if (gv.Tag.ToString() == "EBR")
                    {
                        digSaveFileDialog.FileName = gv.GetFocusedRowCellValue(gCol_ebr_origin_file_name).ToString();
                    }

                    if (gv.GetFocusedRowCellValue(gCol_file_format).ToString() == "EXCEL")
                    {
                        digSaveFileDialog.Filter = "Excel 파일 (*.xlsx)|*.xlsx";
                    }
                    else
                    {
                        digSaveFileDialog.Filter = "PDF 파일(*.pdf) | *.pdf";
                    }


                    if (digSaveFileDialog.ShowDialog() == DialogResult.OK)
                    {
                        string filePath = digSaveFileDialog.FileName;
                        File.WriteAllBytes(filePath, binaryData);


                        MessageBox.Show("다운로드가 완료되었습니다.");

                        //IWorkbook workbook = ExceEbrlView.Document;
                        //Worksheet sheet = workbook.Worksheets.ActiveWorksheet;

                        //fncDocumentSettingBeforeExport("ETC", workbook);

                        //workbook.LoadDocument(binaryData, DocumentFormat.Xlsx);
                        //MemoryStream pdfStreamProcess = new MemoryStream();
                        //workbook.ExportToPdf(pdfStreamProcess);

                        //File.WriteAllBytes(filePath, pdfStreamProcess.ToArray());

                        // processPdf.LoadDocument(pdfStreamProcess);

                        //attachPdf.LoadDocument(pdfStreamEtc);

                        //PdfDocumentProcessor pdfProcessor = new PdfDocumentProcessor();


                        //using (MemoryStream ms = new MemoryStream(binaryData))
                        //{
                        //    pdfProcessor.LoadDocument(ms, pdf);
                        //}
                    }
                }
                else
                {
                    MessageBox.Show("다운로드가 실패 하였습니다.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void fncDocumentSettingBeforeExport(string mbr_type, IWorkbook pWorkbook)
        {
            // Access page margins.
            pWorkbook.BeginUpdate();

            // Access page margins.
            Margins pageMargins = pWorkbook.Worksheets[0].ActiveView.Margins;

            if (mbr_type == "PROCESS")
            {
                pWorkbook.Unit = DevExpress.Office.DocumentUnit.Document;

                pWorkbook.Worksheets.ActiveWorksheet.Columns["D"].Width = 881.25;
                pWorkbook.Worksheets.ActiveWorksheet.Columns["D"].WidthInCharacters = 39.619998931884766F;
                pWorkbook.Worksheets.ActiveWorksheet.PrintOptions.Scale = 100;
            }
            else
            {
                pWorkbook.Worksheets.ActiveWorksheet.PrintOptions.FitToPage = true;
                pWorkbook.Worksheets.ActiveWorksheet.PrintOptions.FitToWidth = 1;
                pWorkbook.Worksheets.ActiveWorksheet.PrintOptions.FitToHeight = 0;
                pWorkbook.Worksheets.ActiveWorksheet.PrintOptions.Scale = 100;
            }

            pWorkbook.Unit = DevExpress.Office.DocumentUnit.Inch;

            // Specify page margins.
            pageMargins.Left = 0.25F;
            pageMargins.Top = 0.60F;
            pageMargins.Right = 0.25F;
            pageMargins.Bottom = 0.60F;

            pageMargins.Header = 0.3F;
            pageMargins.Footer = 0.3F;

            pWorkbook.EndUpdate();
        }

        //private void GView_EBR_DoubleClick(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        if (gView_item_ebr_process.GetFocusedRowCellValue(gCol_ebr_ebrworksheet_id) == null)
        //        {
        //            return;
        //        }

        //        Dictionary<string, object> gd = new Dictionary<string, object>();
        //        DataTable dt = new DataTable();

        //        gd.Add("plant_cd", PLANT_CD);
        //        gd.Add("ebr_worksheet_id", gView_item_ebr_process.GetFocusedRowCellValue(gCol_ebr_ebrworksheet_id));

        //        if (_ebr_statusTable == EBR_STATUSTABLE.ORIGINTABLE)
        //        {
        //            dt = exeCuteSql.SearchData("SEARCH_EBR", gd);
        //        }
        //        else if (_ebr_statusTable == EBR_STATUSTABLE.AUDITTABLE)
        //        {

        //            gd.Add("audit_gubun", gView_item_ebr_process.GetFocusedRowCellValue(gCol_ebr_audit_gubun));
        //            gd.Add("audit_emp_cd", gView_item_ebr_process.GetFocusedRowCellValue(gCol_ebr_audit_emp_cd));
        //            gd.Add("audit_timestamp", Convert.ToDateTime(gView_item_ebr_process.GetFocusedRowCellValue(gCol_ebr_audit_timestemp)).ToString("yyyy-MM-dd HH:mm:ss.fff"));
        //            gd.Add("audittrail_id", gView_item_ebr_process.GetFocusedRowCellValue(gCol_ebr_audit_id));

        //            dt = exeCuteSql.SearchData("SEARCH_EBR_AUDIT", gd);
        //        }

        //        if (dt != null && dt.Rows.Count > 0)
        //        {
        //            byte[] binaryData = dt.Rows[0]["FILE_STREAM"] as byte[];
        //            SaveFileDialog digSaveFileDialog = new SaveFileDialog();
        //            digSaveFileDialog.FileName = gView_item_ebr_process.GetFocusedRowCellValue(gCol_ebr_origin_file_name).ToString();

        //            if (gView_item_ebr_process.GetFocusedRowCellValue(gCol_ebr_file_format).ToString() == "EXCEL")
        //            {
        //                digSaveFileDialog.Filter = "Excel 파일 (*.xlsx)|*.xlsx";
        //            }
        //            else
        //            {
        //                digSaveFileDialog.Filter = "PDF 파일(*.pdf) | *.pdf";
        //            }


        //            if (digSaveFileDialog.ShowDialog() == DialogResult.OK)
        //            {
        //                string filePath = digSaveFileDialog.FileName;
        //                File.WriteAllBytes(filePath, binaryData);

        //                //PJH 다시 수정해 이렇게 PDF는 저장이 이렇게됨
        //                //pdfEbrView.SaveDocument(filePath);

        //                MessageBox.Show("다운로드가 완료되었습니다.");
        //            }
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.Message);
        //    }

        //}

        #endregion

        #region - Function -

        /// <summary>
        /// 콤보 박스 할당
        /// </summary>
        /// <param name="cbo"></param>
        /// <param name="dt"></param>
        /// <param name="fieldName"></param>
        private void FillComboBox(DevExpress.XtraEditors.ComboBoxEdit cbo, DataTable dt, string fieldName)
        {
            cbo.Properties.Items.Clear();

            foreach (DataRow dr in dt.Rows)
            {
                cbo.Properties.Items.Add(dr[fieldName]);
            }
        }

        /// <summary>
        /// Control visible 설정
        /// </summary>
        /// <param name="cbo"></param>
        /// <param name="dt"></param>
        /// <param name="fieldName"></param>
        private void SetControlVisible(string file_format, string ctrlGubun)
        {
            if (ctrlGubun == "Mbr_Viewer")
            {
                if (file_format == "EXCEL")
                {
                    ExcelMbrView.Visible = true;
                    pdfMbrView.Visible = false;
                }
                else if (file_format == "PDF")
                {
                    ExcelMbrView.Visible = false;
                    pdfMbrView.Visible = true;
                }
            }
            else if (ctrlGubun == "Ebr_Viewer")
            {
                if (file_format == "EXCEL")
                {
                    ExceEbrlView.Visible = true;
                    pdfEbrView.Visible = false;
                }
                else if (file_format == "PDF")
                {
                    ExceEbrlView.Visible = false;
                    pdfEbrView.Visible = true;
                }
            }

            if (ctrlGubun == "Mbr_OriginTable")
            {
                gCol_audit_gubun.Visible = false;
                gCol_audit_timestemp.Visible = false;
            }
            else if (ctrlGubun == "Mbr_AuditTable")
            {
                gCol_audit_gubun.Visible = true;
                gCol_audit_timestemp.Visible = true;
            }

            if (ctrlGubun == "Ebr_OriginTable")
            {
                gCol_ebr_audit_gubun.Visible = false;
                gCol_ebr_audit_timestemp.Visible = false;
            }
            else if (ctrlGubun == "Ebr_AuditTable")
            {
                gCol_ebr_audit_gubun.Visible = true;
                gCol_ebr_audit_timestemp.Visible = true;
            }

        }
    }
}
#endregion

