using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Transactions;
using System.Windows.Forms;
using System.Xml;
using Newtonsoft.Json;
using NLog;
using SubSonic;
using VMS.API.Binding;
using VNS.HIS.DAL;
using VNS.Libs;
using VNS.Properties;

namespace VNS.HIS.BusRule.Class
{
    public class KCB_BHYT
    {
        public delegate void AddLog(string logText, Color sActionColor);

        private const string _sNewline = "\r\n";
        private bool _bHasloaded;
        private DataSet _dtXml = new DataSet();
        private DataTable _mDtTimKiem = new DataTable();
        private string _macskcb = "27025";
        private string _sFileName;
        private string _sLocalFilePath;
        private string _sLocalPath = Application.StartupPath + "XML";
        private XmlWriter _xmlWriter917;
        private XmlWriterSettings _xmlWriterSettings;
        private Logger log;
        
        public  bool ProcessCreateTemp(string maluotkham, long idBenhnhan)
        {
            try
            {

                using (var sp = new TransactionScope())
                {
                    using (var sh = new SharedDbConnectionScope())
                    {
                        SPs.SpXmlThongTuBHYT917(maluotkham, idBenhnhan).Execute();
                        sh.Dispose();
                    }
                    sp.Complete();
                    return true;
                }
            }
            catch (Exception ex)
            {
                log.Trace("Lỗi:" + ex.Message);
                return false;
            }
        }
        private bool CreateXml130(string maluotKham, string path, bool guicong, ref  string eMessga)
        {
            try
            {
                DataSet dsXml = SPs.SpXmlThongTuBHYT130GetData(maluotKham).GetDataSet();
                dsXml.WriteXml(Application.StartupPath + @"\\Xml4Reports\\" + "data.xml");
                _sLocalPath = path;
                if (!Directory.Exists(_sLocalPath)) Directory.CreateDirectory(_sLocalPath);
                _xmlWriterSettings = new XmlWriterSettings
                {
                    Encoding = Encoding.UTF8,
                    Indent = true,
                    IndentChars = "\t",
                    OmitXmlDeclaration = true
                };
                _dtXml = dsXml;
                if (_dtXml.Tables[0].Rows.Count <= 0)
                {
                    Utility.ShowMsg("Không có dữ liệu để chuyển!");
                    return false;
                }

                #region Ghi File XML1

                if (_dtXml.Tables[0].Rows.Count <= 0) return true;
                // Ghi file XML1 
                _sFileName = Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_CSKCB"]) + "_" +
                             Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_LK"]) + "_" +
                             Utility.sDbnull(_dtXml.Tables[0].Rows[0]["ma_the_bhyt"]) + ".xml";
                string sDirectoryxml1 = _sLocalPath;
                if (!Directory.Exists(sDirectoryxml1)) Directory.CreateDirectory(sDirectoryxml1);
                _sLocalFilePath = _sLocalPath + "\\" + _sFileName;

                var sbXml1 = new StringBuilder();
                var sbWithEncoding = new StringWriterWithEncoding(sbXml1, Encoding.UTF8);
                using (XmlWriter xmlWriter917Xml1 = XmlWriter.Create(sbWithEncoding, _xmlWriterSettings))
                {
                    xmlWriter917Xml1.WriteProcessingInstruction("xml", string.Format("version={0}1.0{0}", ((char)34)));
                    //Nội dung File XML số 1 
                    xmlWriter917Xml1.WriteStartElement("TONG_HOP");
                    foreach (DataColumn column in _dtXml.Tables[0].Columns)
                    {
                        if (column.ColumnName.ToUpper().Contains("HO_TEN") || column.ColumnName.ToUpper().Contains("DIA_CHI") || column.ColumnName.ToUpper().Contains("DIA_CHI"))
                        {
                            xmlWriter917Xml1.WriteStartElement(column.ColumnName.ToUpper());
                            xmlWriter917Xml1.WriteCData(Utility.sDbnull(_dtXml.Tables[0].Rows[0][column.ColumnName.ToUpper()]));
                            xmlWriter917Xml1.WriteEndElement();
                        }
                        else
                        {
                            xmlWriter917Xml1.WriteElementString(column.ColumnName.ToUpper(), Utility.sDbnull(_dtXml.Tables[0].Rows[0][column.ColumnName.ToUpper()]));
                        }
                    }
                    xmlWriter917Xml1.WriteEndElement(); // dong the TONG_HOP
                    xmlWriter917Xml1.Flush();
                }
                string sXML1 = Convert.ToBase64String(Encoding.UTF8.GetBytes(sbXml1.ToString()));
                // File.WriteAllText(_sLocalFilePath, s);

                #endregion

                // Ghi File XML2 

                #region Ghi File XML2
                string sXml2 = "";
                if (_dtXml.Tables[1].Rows.Count > 0)
                {
                    var sbXml2 = new StringBuilder();
                    var sbWithEncoding2 = new StringWriterWithEncoding(sbXml2, Encoding.UTF8);
                    using (XmlWriter xmlWriter917Xml2 = XmlWriter.Create(sbWithEncoding2, _xmlWriterSettings))
                    {
                        xmlWriter917Xml2.WriteStartElement("CHITIEU_CHITIET_THUOC");
                        xmlWriter917Xml2.WriteStartElement("DSACH_CHI_TIET_THUOC");
                        foreach (DataRow row in _dtXml.Tables[1].Rows)
                        {
                            xmlWriter917Xml2.WriteStartElement("CHI_TIET_THUOC");
                            foreach (DataColumn column in _dtXml.Tables[1].Columns)
                            {
                                if (column.ColumnName.ToUpper().Contains("LIEU_DUNG") || column.ColumnName.ToUpper().Contains("TEN_THUOC") || column.ColumnName.ToUpper().Contains("HAM_LUONG"))
                                {
                                    xmlWriter917Xml2.WriteStartElement(column.ColumnName.ToUpper());
                                    xmlWriter917Xml2.WriteCData(Utility.sDbnull(row[column.ColumnName.ToUpper()]));
                                    xmlWriter917Xml2.WriteEndElement();
                                }
                                else
                                {
                                    xmlWriter917Xml2.WriteElementString(column.ColumnName.ToUpper(), Utility.sDbnull(row[column.ColumnName.ToUpper()]));
                                }
                            }
                            xmlWriter917Xml2.WriteEndElement(); // dong the CHI_TIET_THUOC
                        }
                        xmlWriter917Xml2.WriteEndElement(); // dong the DSACH_CHI_TIET_THUOC
                        xmlWriter917Xml2.WriteEndElement(); // dong the CHITIEU_CHITIET_THUOC
                        xmlWriter917Xml2.Flush();
                    }
                    sXml2 = Convert.ToBase64String(Encoding.UTF8.GetBytes(sbXml2.ToString()));
                }

                #endregion

                // Ghi File XML 3 
                string sXml3 = "";
                #region Ghi File XML 3


                if (_dtXml.Tables[2].Rows.Count > 0)
                {
                    var sbXml3 = new StringBuilder();
                    var sbWithEncoding3 = new StringWriterWithEncoding(sbXml3, Encoding.UTF8);
                    using (XmlWriter xmlWriter917Xml3 = XmlWriter.Create(sbWithEncoding3, _xmlWriterSettings))
                    {
                        xmlWriter917Xml3.WriteStartElement("CHITIEU_CHITIET_DVKT_VTYT");
                        xmlWriter917Xml3.WriteStartElement("DSACH_CHI_TIET_DVKT");
                        foreach (DataRow row in _dtXml.Tables[2].Rows)
                        {
                            xmlWriter917Xml3.WriteStartElement("CHI_TIET_DVKT");
                            foreach (DataColumn column in _dtXml.Tables[2].Columns)
                            {
                                if (column.ColumnName.ToUpper().Contains("TEN_VAT_TU") || column.ColumnName.ToUpper().Contains("TEN_DICH_VU"))
                                {
                                    xmlWriter917Xml3.WriteStartElement(column.ColumnName.ToUpper());
                                    xmlWriter917Xml3.WriteCData(Utility.sDbnull(row[column.ColumnName.ToUpper()]));
                                    xmlWriter917Xml3.WriteEndElement();
                                }
                                else
                                {
                                    xmlWriter917Xml3.WriteElementString(column.ColumnName.ToUpper(), Utility.sDbnull(row[column.ColumnName.ToUpper()]));
                                }
                            }
                            xmlWriter917Xml3.WriteEndElement(); // dong the CHI_TIET_DVKT
                        }
                        xmlWriter917Xml3.WriteEndElement(); // dong the DSACH_CHI_TIET_DVKT
                        xmlWriter917Xml3.WriteEndElement(); // dong the CHITIEU_CHITIET_DVKT_VTYT
                        xmlWriter917Xml3.Flush();
                    }
                    sXml3 = Convert.ToBase64String(Encoding.UTF8.GetBytes(sbXml3.ToString()));
                    // File.WriteAllText(_sLocalFilePath, s);
                }

                #endregion
                string sXml4 = "";
                #region Ghi File XML 4

                if (_dtXml.Tables.Contains("Table3") && _dtXml.Tables[3].Rows.Count > 0)
                {
                    var sbXml4 = new StringBuilder();
                    var sbWithEncoding4 = new StringWriterWithEncoding(sbXml4, Encoding.UTF8);
                    using (XmlWriter xmlWriter917Xml4 = XmlWriter.Create(sbWithEncoding4, _xmlWriterSettings))
                    {
                        xmlWriter917Xml4.WriteStartElement("CHITIEU_CHITIET_DICHVUCANLAMSANG");
                        xmlWriter917Xml4.WriteStartElement("DSACH_CHI_TIET_CLS");
                        foreach (DataRow row in _dtXml.Tables[3].Rows)
                        {
                            xmlWriter917Xml4.WriteStartElement("CHI_TIET_CLS");
                            foreach (DataColumn column in _dtXml.Tables[3].Columns)
                            {
                                if (column.ColumnName.ToUpper().Contains("TEN_CHI_SO") || column.ColumnName.ToUpper().Contains("KET_LUAN") || column.ColumnName.ToUpper().Contains("GIA_TRI") || column.ColumnName.ToUpper().Contains("MO_TA"))
                                {
                                    xmlWriter917Xml4.WriteStartElement(column.ColumnName.ToUpper().ToUpper());
                                    xmlWriter917Xml4.WriteCData(Utility.sDbnull(row[column.ColumnName.ToUpper()]));
                                    xmlWriter917Xml4.WriteEndElement();
                                }
                                else
                                {
                                    xmlWriter917Xml4.WriteElementString(column.ColumnName.ToUpper(), Utility.sDbnull(row[column.ColumnName.ToUpper()]));
                                }
                            }
                            xmlWriter917Xml4.WriteEndElement(); // dong the CHI_TIET_CLS

                        }
                        xmlWriter917Xml4.WriteEndElement(); // dong the DSACH_CHI_TIET_CLS
                        xmlWriter917Xml4.WriteEndElement(); // dong the CHITIEU_CHITIET_DICHVUCANLAMSANG
                        xmlWriter917Xml4.Flush();
                    }

                    sXml4 = Convert.ToBase64String(Encoding.UTF8.GetBytes(sbXml4.ToString()));
                }

                #endregion
                string sXml5 = "";
                #region Ghi File XML 5
                if (_dtXml.Tables.Contains("Table4") && _dtXml.Tables[4].Rows.Count > 0)
                {
                    var sbXml5 = new StringBuilder();
                    var sbWithEncoding5 = new StringWriterWithEncoding(sbXml5, Encoding.UTF8);
                    using (XmlWriter xmlWriter917Xml5 = XmlWriter.Create(sbWithEncoding5, _xmlWriterSettings))
                    {
                        xmlWriter917Xml5.WriteStartElement("CHITIEU_CHITIET_DIENBIENLAMSANG");
                        xmlWriter917Xml5.WriteStartElement("DSACH_CHI_TIET_DIEN_BIEN_BENH");
                        foreach (DataRow row in _dtXml.Tables[4].Rows)
                        {
                            xmlWriter917Xml5.WriteStartElement("CHI_TIET_DIEN_BIEN_BENH");
                            foreach (DataColumn column in _dtXml.Tables[4].Columns)
                            {
                                if (column.ColumnName.ToUpper().Contains("HOI_CHAN") || column.ColumnName.ToUpper().Contains("PHAU_THUAT") || column.ColumnName.ToUpper().Contains("DIEN_BIEN"))
                                {
                                    xmlWriter917Xml5.WriteStartElement(column.ColumnName.ToUpper());
                                    xmlWriter917Xml5.WriteCData(Utility.sDbnull(row[column.ColumnName.ToUpper()]));
                                    xmlWriter917Xml5.WriteEndElement();
                                }
                                else
                                {
                                    xmlWriter917Xml5.WriteElementString(column.ColumnName.ToUpper(), Utility.sDbnull(row[column.ColumnName.ToUpper()]));
                                }

                            }
                            xmlWriter917Xml5.WriteEndElement(); // dong the CHI_TIET_DIEN_BIEN_BENH
                        }
                        xmlWriter917Xml5.WriteEndElement(); // dong the DSACH_CHI_TIET_DIEN_BIEN_BENH
                        xmlWriter917Xml5.WriteEndElement(); // dong the CHITIEU_CHITIET_DIENBIENLAMSANG
                        xmlWriter917Xml5.Flush();
                    }
                    sXml5 = Convert.ToBase64String(Encoding.UTF8.GetBytes(sbXml5.ToString()));
                }

                #endregion

                string sXml6 = "";
                #region 
                if (_dtXml.Tables.Contains("Table5") && _dtXml.Tables[5].Rows.Count > 0)
                {
                    var sbXml6 = new StringBuilder();
                    var sbWithEncoding6 = new StringWriterWithEncoding(sbXml6, Encoding.UTF8);
                    using (XmlWriter xmlWriter917Xml = XmlWriter.Create(sbWithEncoding6, _xmlWriterSettings))
                    {
                        xmlWriter917Xml.WriteStartElement("CHI_TIEU_HO_SO_BENH_AN_CHAM_SOC_VA_DIEU_TRI_HIV_AIDS");
                        xmlWriter917Xml.WriteStartElement("DSACH_HO_SO_BENH_AN_CHAM_SOC_VA_DIEU_TRI_HIV_AIDS");
                        foreach (DataRow row in _dtXml.Tables[5].Rows)
                        {
                            xmlWriter917Xml.WriteStartElement("HO_SO_BENH_AN_CHAM_SOC_VA_DIEU_TRI_HIV_AIDS");
                            foreach (DataColumn column in _dtXml.Tables[5].Columns)
                            {
                                xmlWriter917Xml.WriteElementString(column.ColumnName.ToUpper(), Utility.sDbnull(row[column.ColumnName.ToUpper()]));
                            }
                            xmlWriter917Xml.WriteEndElement(); // dong the HO_SO_BENH_AN_CHAM_SOC_VA_DIEU_TRI_HIV_AIDS
                        }
                        xmlWriter917Xml.WriteEndElement(); // dong the DSACH_HO_SO_BENH_AN_CHAM_SOC_VA_DIEU_TRI_HIV_AIDS
                        xmlWriter917Xml.WriteEndElement(); // dong the CHI_TIEU_HO_SO_BENH_AN_CHAM_SOC_VA_DIEU_TRI_HIV_AIDS
                        xmlWriter917Xml.Flush();
                    }
                    sXml6 = Convert.ToBase64String(Encoding.UTF8.GetBytes(sbXml6.ToString()));
                }
                #endregion
                string sXml7 = "";
                #region
                if (_dtXml.Tables.Contains("Table6") && _dtXml.Tables[6].Rows.Count > 0)
                {
                    var sbXml7 = new StringBuilder();
                    var sbWithEncoding7 = new StringWriterWithEncoding(sbXml7, Encoding.UTF8);
                    using (XmlWriter xmlWriter917Xml = XmlWriter.Create(sbWithEncoding7, _xmlWriterSettings))
                    {
                        xmlWriter917Xml.WriteStartElement("CHI_TIEU_DU_LIEU_GIAY_RA_VIEN");
                        foreach (DataRow row in _dtXml.Tables[6].Rows)
                        {
                            foreach (DataColumn column in _dtXml.Tables[6].Columns)
                            {
                                xmlWriter917Xml.WriteElementString(column.ColumnName.ToUpper(), Utility.sDbnull(row[column.ColumnName.ToUpper()]));
                            }
                        }
                        xmlWriter917Xml.WriteEndElement(); // dong the CHI_TIEU_DU_LIEU_GIAY_RA_VIEN
                        xmlWriter917Xml.Flush();
                    }
                    sXml7 = Convert.ToBase64String(Encoding.UTF8.GetBytes(sbXml7.ToString()));
                }
                #endregion

                string sXml8 = "";
                #region
                if (_dtXml.Tables.Contains("Table7") && _dtXml.Tables[7].Rows.Count > 0)
                {
                    var sbXml8 = new StringBuilder();
                    var sbWithEncoding8 = new StringWriterWithEncoding(sbXml8, Encoding.UTF8);
                    using (XmlWriter xmlWriter917Xml = XmlWriter.Create(sbWithEncoding8, _xmlWriterSettings))
                    {
                        xmlWriter917Xml.WriteStartElement("CHI_TIEU_DU_LIEU_TOM_TAT_HO_SO_BENH_AN");
                        foreach (DataRow row in _dtXml.Tables[7].Rows)
                        {
                            foreach (DataColumn column in _dtXml.Tables[7].Columns)
                            {
                                xmlWriter917Xml.WriteElementString(column.ColumnName.ToUpper(), Utility.sDbnull(row[column.ColumnName.ToUpper()]));
                            }
                        }
                        xmlWriter917Xml.WriteEndElement();  // dong the CHI_TIEU_DU_LIEU_TOM_TAT_HO_SO_BENH_AN
                        xmlWriter917Xml.Flush();
                    }
                    sXml8 = Convert.ToBase64String(Encoding.UTF8.GetBytes(sbXml8.ToString()));
                }
                #endregion


                string sXml9 = "";
                #region
                if (_dtXml.Tables.Contains("Table8") && _dtXml.Tables[8].Rows.Count > 0)
                {
                    var sbXml9 = new StringBuilder();
                    var sbWithEncoding9 = new StringWriterWithEncoding(sbXml9, Encoding.UTF8);
                    using (XmlWriter xmlWriter917Xml = XmlWriter.Create(sbWithEncoding9, _xmlWriterSettings))
                    {
                        xmlWriter917Xml.WriteStartElement("CHI_TIEU_DU_LIEU_GIAY_CHUNG_SINH");
                        xmlWriter917Xml.WriteStartElement("DSACH_GIAYCHUNGSINH");
                        foreach (DataRow row in _dtXml.Tables[8].Rows)
                        {
                            xmlWriter917Xml.WriteStartElement("DU_LIEU_GIAY_CHUNG_SINH");
                            foreach (DataColumn column in _dtXml.Tables[8].Columns)
                            {
                                xmlWriter917Xml.WriteElementString(column.ColumnName.ToUpper(), Utility.sDbnull(row[column.ColumnName.ToUpper()]));
                            }
                            xmlWriter917Xml.WriteEndElement(); // dong the DU_LIEU_GIAY_CHUNG_SINH
                        }
                        xmlWriter917Xml.WriteEndElement();   // dong the DSACH_GIAYCHUNGSINH
                        xmlWriter917Xml.WriteEndElement(); // dong the CHI_TIEU_DU_LIEU_GIAY_CHUNG_SINH
                        xmlWriter917Xml.Flush();
                    }
                    sXml9 = Convert.ToBase64String(Encoding.UTF8.GetBytes(sbXml9.ToString()));
                }
                #endregion

                string sXml10 = "";
                #region
                if (_dtXml.Tables.Contains("Table9") && _dtXml.Tables[9].Rows.Count > 0)
                {
                    var sbXml10 = new StringBuilder();
                    var sbWithEncoding10 = new StringWriterWithEncoding(sbXml10, Encoding.UTF8);
                    using (XmlWriter xmlWriter917Xml = XmlWriter.Create(sbWithEncoding10, _xmlWriterSettings))
                    {
                        xmlWriter917Xml.WriteStartElement("CHI_TIEU_DU_LIEU_GIAY_NGHI_DUONG_THAI");
                        foreach (DataRow row in _dtXml.Tables[9].Rows)
                        {
                            foreach (DataColumn column in _dtXml.Tables[9].Columns)
                            {
                                xmlWriter917Xml.WriteElementString(column.ColumnName.ToUpper(), Utility.sDbnull(row[column.ColumnName.ToUpper()]));
                            }
                        }
                        xmlWriter917Xml.WriteEndElement(); // dong the CHI_TIEU_DU_LIEU_GIAY_NGHI_DUONG_THAI
                        xmlWriter917Xml.Flush();
                    }
                    sXml10 = Convert.ToBase64String(Encoding.UTF8.GetBytes(sbXml10.ToString()));
                }
                #endregion


                string sXml11 = "";
                #region
                if (_dtXml.Tables.Contains("Table10") && _dtXml.Tables[10].Rows.Count > 0)
                {
                    var sbXml11 = new StringBuilder();
                    var sbWithEncoding11 = new StringWriterWithEncoding(sbXml11, Encoding.UTF8);
                    using (XmlWriter xmlWriter917Xml = XmlWriter.Create(sbWithEncoding11, _xmlWriterSettings))
                    {
                        xmlWriter917Xml.WriteStartElement("CHI_TIEU_DU_LIEU_GIAY_CHUNG_NHAN_NGHI_VIEC_HUONG_BAO_HIEM_XA_HOI");
                        foreach (DataRow row in _dtXml.Tables[10].Rows)
                        {
                            foreach (DataColumn column in _dtXml.Tables[10].Columns)
                            {
                                xmlWriter917Xml.WriteElementString(column.ColumnName.ToUpper(), Utility.sDbnull(row[column.ColumnName.ToUpper()]));
                            }
                        }
                        xmlWriter917Xml.WriteEndElement();  // dong the CHI_TIEU_DU_LIEU_GIAY_CHUNG_NHAN_NGHI_VIEC_HUONG_BAO_HIEM_XA_HOI
                        xmlWriter917Xml.Flush();
                    }
                    sXml11 = Convert.ToBase64String(Encoding.UTF8.GetBytes(sbXml11.ToString()));
                }
                #endregion


                string sXml12 = "";
                #region
                if (_dtXml.Tables.Contains("Table11") && _dtXml.Tables[11].Rows.Count > 0)
                {
                    var sbXml12 = new StringBuilder();
                    var sbWithEncoding12 = new StringWriterWithEncoding(sbXml12, Encoding.UTF8);
                    using (XmlWriter xmlWriter917Xml = XmlWriter.Create(sbWithEncoding12, _xmlWriterSettings))
                    {
                        xmlWriter917Xml.WriteStartElement("CHI_TIEU_GIAM_DINH_YKHOA");
                        xmlWriter917Xml.WriteStartElement("DSACH_GIAM_DINH_YKHOA");
                        foreach (DataRow row in _dtXml.Tables[10].Rows)
                        {
                            xmlWriter917Xml.WriteStartElement("GIAM_DINH_YKHOA");
                            foreach (DataColumn column in _dtXml.Tables[10].Columns)
                            {
                                xmlWriter917Xml.WriteElementString(column.ColumnName.ToUpper(), Utility.sDbnull(row[column.ColumnName.ToUpper()]));
                            }
                            xmlWriter917Xml.WriteEndElement(); // dong the GIAM_DINH_YKHOA
                        }
                        xmlWriter917Xml.WriteEndElement(); // dong the DSACH_GIAM_DINH_YKHOA
                        xmlWriter917Xml.WriteEndElement();// dong the CHI_TIEU_GIAM_DINH_YKHOA
                        xmlWriter917Xml.Flush();
                    }
                    sXml12 = Convert.ToBase64String(Encoding.UTF8.GetBytes(sbXml12.ToString()));
                }
                #endregion

                using (XmlWriter xmlWriter917 = XmlWriter.Create(_sLocalFilePath, _xmlWriterSettings))
                {
                    //  _macskcb = globalVariables.gv_strNoicapBHYT + globalVariables.gv_strNoiDKKCBBD;

                    //_xmlWriter917.WriteProcessingInstruction("xml", string.Format("version={0}1.0{0}", ((char)34)));
                    xmlWriter917.WriteStartElement("GIAMDINHHS");
                    xmlWriter917.WriteAttributeString("xmlns", "xsd", null, "http://www.w3.org/2001/XMLSchema");
                    xmlWriter917.WriteAttributeString("xmlns", "xsi", null, "http://www.w3.org/2001/XMLSchema-instance");
                    xmlWriter917.WriteStartElement("THONGTINDONVI");
                    xmlWriter917.WriteElementString("MACSKCB", Utility.sDbnull(globalVariables.gv_strNoicapBHYT + globalVariables.gv_strNoiDKKCBBD));
                    xmlWriter917.WriteEndElement();

                    xmlWriter917.WriteStartElement("THONGTINHOSO");
                    xmlWriter917.WriteElementString("NGAYLAP", Utility.sDbnull(DateTime.Now.ToString("yyyyMMdd")));
                    xmlWriter917.WriteElementString("SOLUONGHOSO", Utility.sDbnull(1));


                    xmlWriter917.WriteStartElement("DANHSACHHOSO");
                    xmlWriter917.WriteStartElement("HOSO");
                    if (sXML1 != "")
                    {
                        xmlWriter917.WriteStartElement("FILEHOSO");
                        xmlWriter917.WriteElementString("LOAIHOSO", Utility.sDbnull("XML1"));
                        xmlWriter917.WriteElementString("NOIDUNGFILE", sXML1);
                        xmlWriter917.WriteEndElement();
                    }

                    if (sXml2 != "")
                    {
                        xmlWriter917.WriteStartElement("FILEHOSO");
                        xmlWriter917.WriteElementString("LOAIHOSO", Utility.sDbnull("XML2"));
                        xmlWriter917.WriteElementString("NOIDUNGFILE", sXml2);
                        xmlWriter917.WriteEndElement();
                    }
                    if (sXml3 != "")
                    {
                        xmlWriter917.WriteStartElement("FILEHOSO");
                        xmlWriter917.WriteElementString("LOAIHOSO", Utility.sDbnull("XML3"));
                        xmlWriter917.WriteElementString("NOIDUNGFILE", sXml3);
                        xmlWriter917.WriteEndElement();
                    }

                    if (sXml4 != "")
                    {
                        xmlWriter917.WriteStartElement("FILEHOSO");
                        xmlWriter917.WriteElementString("LOAIHOSO", Utility.sDbnull("XML4"));
                        xmlWriter917.WriteElementString("NOIDUNGFILE", sXml4);
                        xmlWriter917.WriteEndElement();
                    }
                    if (sXml5 != "")
                    {
                        xmlWriter917.WriteStartElement("FILEHOSO");
                        xmlWriter917.WriteElementString("LOAIHOSO", Utility.sDbnull("XML5"));
                        xmlWriter917.WriteElementString("NOIDUNGFILE", sXml5);
                        xmlWriter917.WriteEndElement();
                    }
                    if (sXml6 != "")
                    {
                        xmlWriter917.WriteStartElement("FILEHOSO");
                        xmlWriter917.WriteElementString("LOAIHOSO", Utility.sDbnull("XML6"));
                        xmlWriter917.WriteElementString("NOIDUNGFILE", sXml6);
                        xmlWriter917.WriteEndElement();
                    }
                    if (sXml7 != "")
                    {
                        xmlWriter917.WriteStartElement("FILEHOSO");
                        xmlWriter917.WriteElementString("LOAIHOSO", Utility.sDbnull("XML7"));
                        xmlWriter917.WriteElementString("NOIDUNGFILE", sXml7);
                        xmlWriter917.WriteEndElement();
                    }

                    if (sXml8 != "")
                    {
                        xmlWriter917.WriteStartElement("FILEHOSO");
                        xmlWriter917.WriteElementString("LOAIHOSO", Utility.sDbnull("XML8"));
                        xmlWriter917.WriteElementString("NOIDUNGFILE", sXml8);
                        xmlWriter917.WriteEndElement();
                    }
                    if (sXml9 != "")
                    {
                        xmlWriter917.WriteStartElement("FILEHOSO");
                        xmlWriter917.WriteElementString("LOAIHOSO", Utility.sDbnull("XML9"));
                        xmlWriter917.WriteElementString("NOIDUNGFILE", sXml9);
                        xmlWriter917.WriteEndElement();
                    }
                    if (sXml10 != "")
                    {
                        xmlWriter917.WriteStartElement("FILEHOSO");
                        xmlWriter917.WriteElementString("LOAIHOSO", Utility.sDbnull("XML10"));
                        xmlWriter917.WriteElementString("NOIDUNGFILE", sXml10);
                        xmlWriter917.WriteEndElement();
                    } 
                    if (sXml11 != "")
                    {
                        xmlWriter917.WriteStartElement("FILEHOSO");
                        xmlWriter917.WriteElementString("LOAIHOSO", Utility.sDbnull("XML11"));
                        xmlWriter917.WriteElementString("NOIDUNGFILE", sXml11);
                        xmlWriter917.WriteEndElement();
                    }
                    if (sXml12 != "")
                    {
                        xmlWriter917.WriteStartElement("FILEHOSO");
                        xmlWriter917.WriteElementString("LOAIHOSO", Utility.sDbnull("XML12"));
                        xmlWriter917.WriteElementString("NOIDUNGFILE", sXml12);
                        xmlWriter917.WriteEndElement();
                    }

                    xmlWriter917.WriteEndElement(); // Đóng hồ sơ
                    xmlWriter917.WriteEndElement(); // Đóng Danh sách hồ sơ
                    xmlWriter917.WriteEndElement(); // Đóng thông tin hồ sơ
                    xmlWriter917.Flush();
                }
                if (guicong)
                {
                    byte[] data = File.ReadAllBytes(_sLocalFilePath);
                    var objLieuHoSo = new DuLieuHoSo();
                    objLieuHoSo.fileHS = data;
                    objLieuHoSo.maThe = Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_THE"]);
                    objLieuHoSo.hoTen = Utility.sDbnull(_dtXml.Tables[0].Rows[0]["HO_TEN"]);
                    objLieuHoSo.maLK = Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_LK"]);
                    string jsondata = JsonConvert.SerializeObject(objLieuHoSo);
                    string contentType = "application/json";
                    string apiLink = globalVariables.BhxhWebPath + "/api/BHXH/GuiGiamDinh4210";
                    const string meThod = "POST";
                    string result = CreateRequest.WebRequest(apiLink, jsondata, "", meThod, contentType);
                    if (!string.IsNullOrEmpty(result))
                    {
                        var objketqua = JsonConvert.DeserializeObject<KQGiamDinh4210>(result);
                        if (objketqua != null && objketqua.maKetQua == "200")
                        {
                            eMessga = Utility.sDbnull(objketqua.maGiaoDich);
                            new Update(KcbPhieuDct.Schema).Set(KcbPhieuDct.Columns.TrangthaiXml)
                                     .EqualTo(2).Where(KcbPhieuDct.Columns.MaLuotkham).IsEqualTo(maluotKham).Execute();
                            return true;
                        }
                    }
                    else
                    {
                        eMessga = "Lỗi trong quá trình gửi cổng giám định";
                        return false;
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                eMessga = ex.Message;
                log.Trace("Lỗi:" + ex.Message);
                return false;
            }
        }
        private bool CreateXml4210(string maluotKham, string path, bool guicong, ref  string eMessga)
        {
            _sLocalPath = path;
            if (!Directory.Exists(_sLocalPath)) Directory.CreateDirectory(_sLocalPath);
            _xmlWriterSettings = new XmlWriterSettings
            {
                Encoding = Encoding.UTF8,
                Indent = true,
                IndentChars = "\t",
                OmitXmlDeclaration = true
            };
            _dtXml = SPs.SpXmlThongTuBHYT917GetData(Utility.sDbnull(maluotKham)).GetDataSet();
            if (_dtXml.Tables[0].Rows.Count <= 0)
            {
                Utility.ShowMsg("Không có dữ liệu để chuyển!");
                return false;
            }

            #region Ghi File XML1

            if (_dtXml.Tables[0].Rows.Count <= 0) return true;
            // Ghi file XML1 

            string name = Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_THE"]).Length > 0
                ? Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_THE"])
                : Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_LK"]);

            _sFileName = Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_CSKCB"]) + "_" +
                         Utility.sDbnull(_dtXml.Tables[0].Rows[0]["NGAY_VAO"]) + "_" +
                         name + "_CheckOut.xml";
            string sDirectoryxml1 = _sLocalPath;
            if (!Directory.Exists(sDirectoryxml1)) Directory.CreateDirectory(sDirectoryxml1);
            _sLocalFilePath = _sLocalPath + "\\" + _sFileName;

            var sbXml1 = new StringBuilder();
            StringWriterWithEncoding sbWithEncoding1 = new StringWriterWithEncoding(sbXml1, Encoding.UTF8);
            using (XmlWriter xmlWriter917Xml1 = XmlWriter.Create(sbWithEncoding1, _xmlWriterSettings))
            {
                xmlWriter917Xml1.WriteProcessingInstruction("xml", string.Format("version={0}1.0{0}", ((char)34)));
                //Nội dung File XML số 1 
                xmlWriter917Xml1.WriteStartElement("TONG_HOP");
                xmlWriter917Xml1.WriteElementString("MA_LK", Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_LK"]));
                xmlWriter917Xml1.WriteElementString("STT", Utility.sDbnull(_dtXml.Tables[0].Rows[0]["STT"]));
                xmlWriter917Xml1.WriteElementString("MA_BN", Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_BN"]));
                xmlWriter917Xml1.WriteStartElement("HO_TEN");
                xmlWriter917Xml1.WriteCData(Utility.sDbnull(_dtXml.Tables[0].Rows[0]["HO_TEN"]));
                xmlWriter917Xml1.WriteEndElement();
                //xmlWriter917Xml1.WriteElementString("HO_TEN", string.Format("<![CDATA[{0}]]>",
                //                        Utility.sDbnull(_dtXml.Tables[0].Rows[0]["HO_TEN"])));
                xmlWriter917Xml1.WriteElementString("NGAY_SINH",
                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["NGAY_SINH"]));
                xmlWriter917Xml1.WriteElementString("GIOI_TINH",
                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["GIOI_TINH"]));
                xmlWriter917Xml1.WriteStartElement("DIA_CHI");
                xmlWriter917Xml1.WriteCData(Utility.sDbnull(_dtXml.Tables[0].Rows[0]["DIA_CHI"]));
                xmlWriter917Xml1.WriteEndElement();
                //xmlWriter917Xml1.WriteElementString("DIA_CHI",
                //  string.Format("<![CDATA[{0}]]>",
                //                        Utility.sDbnull(_dtXml.Tables[0].Rows[0]["DIA_CHI"])));
                xmlWriter917Xml1.WriteElementString("MA_THE", Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_THE"]));
                xmlWriter917Xml1.WriteElementString("MA_DKBD",Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_DKBD"]));
                xmlWriter917Xml1.WriteElementString("GT_THE_TU",
                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["GT_THE_TU"]));
                xmlWriter917Xml1.WriteElementString("GT_THE_DEN", Utility.sDbnull(_dtXml.Tables[0].Rows[0]["GT_THE_DEN"]));
                xmlWriter917Xml1.WriteElementString("MIEN_CUNG_CT", Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MIEN_CUNG_CT"]));
                xmlWriter917Xml1.WriteElementString("MA_BENH",
                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_BENH"]));
                xmlWriter917Xml1.WriteElementString("MA_BENHKHAC",
                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_BENHKHAC"]));
                xmlWriter917Xml1.WriteStartElement("TEN_BENH");
                xmlWriter917Xml1.WriteCData(Utility.sDbnull(_dtXml.Tables[0].Rows[0]["TEN_BENH"]));
                xmlWriter917Xml1.WriteEndElement();
                //xmlWriter917Xml1.WriteElementString("TEN_BENH",
                //    string.Format("<![CDATA[{0}]]>",
                //                        Utility.sDbnull(_dtXml.Tables[0].Rows[0]["TEN_BENH"])));
                xmlWriter917Xml1.WriteElementString("MA_LYDO_VVIEN",
                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_LYDO_VVIEN"]));
                xmlWriter917Xml1.WriteElementString("MA_NOI_CHUYEN",
                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_NOI_CHUYEN"]));
                xmlWriter917Xml1.WriteElementString("MA_TAI_NAN",
                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_TAI_NAN"]));
                xmlWriter917Xml1.WriteElementString("NGAY_VAO",
                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["NGAY_VAO"]));
                xmlWriter917Xml1.WriteElementString("NGAY_RA",
                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["NGAY_RA"]));
                xmlWriter917Xml1.WriteElementString("SO_NGAY_DTRI",
                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["SO_NGAY_DTRI"]));
                xmlWriter917Xml1.WriteElementString("KET_QUA_DTRI",
                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["KET_QUA_DTRI"]));
                xmlWriter917Xml1.WriteElementString("TINH_TRANG_RV",
                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["TINH_TRANG_RV"]));
                xmlWriter917Xml1.WriteElementString("NGAY_TTOAN",
                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["NGAY_TTOAN"]));
                //    xmlWriter917Xml1.WriteElementString("MUC_HUONG", Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MUC_HUONG"]));
                xmlWriter917Xml1.WriteElementString("T_THUOC", Utility.sDbnull(_dtXml.Tables[0].Rows[0]["T_THUOC"]));
                xmlWriter917Xml1.WriteElementString("T_VTYT", Utility.sDbnull(_dtXml.Tables[0].Rows[0]["T_VTYT"]));
                xmlWriter917Xml1.WriteElementString("T_TONGCHI", Utility.sDbnull(_dtXml.Tables[0].Rows[0]["T_TONGCHI"]));
                xmlWriter917Xml1.WriteElementString("T_BNCCT", Utility.sDbnull(_dtXml.Tables[0].Rows[0]["T_BNCCT"]));
                xmlWriter917Xml1.WriteElementString("T_BNTT", Utility.sDbnull(_dtXml.Tables[0].Rows[0]["T_BNTT"]));
                xmlWriter917Xml1.WriteElementString("T_BHTT", Utility.sDbnull(_dtXml.Tables[0].Rows[0]["T_BHTT"]));
                xmlWriter917Xml1.WriteElementString("T_NGUONKHAC",
                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["T_NGUONKHAC"]));
                xmlWriter917Xml1.WriteElementString("T_NGOAIDS",
                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["T_NGOAIDS"]));
                xmlWriter917Xml1.WriteElementString("NAM_QT", Utility.sDbnull(_dtXml.Tables[0].Rows[0]["NAM_QT"]));
                xmlWriter917Xml1.WriteElementString("THANG_QT",
                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["THANG_QT"]));
                xmlWriter917Xml1.WriteElementString("MA_LOAI_KCB",
                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_LOAI_KCB"]));
                xmlWriter917Xml1.WriteElementString("MA_KHOA",
                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_KHOA"]));
                xmlWriter917Xml1.WriteElementString("MA_CSKCB",
                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_CSKCB"]));
                xmlWriter917Xml1.WriteElementString("MA_KHUVUC", Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_KHUVUC"], ""));
                xmlWriter917Xml1.WriteElementString("MA_PTTT_QT", Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_PTTT_QT"], ""));
                xmlWriter917Xml1.WriteElementString("CAN_NANG",
                    Utility.sDbnull(_dtXml.Tables[0].Rows[0]["CAN_NANG"]));
                xmlWriter917Xml1.WriteEndElement();
                xmlWriter917Xml1.Flush();
            }
            string sXml1 = Convert.ToBase64String(Encoding.UTF8.GetBytes(sbXml1.ToString()));
            // File.WriteAllText(_sLocalFilePath, s);

            #endregion

            // Ghi File XML2 

            #region Ghi File XML2

            string sXml2 = "";
            if (_dtXml.Tables[1].Rows.Count > 0)
            {
                var sbXml2 = new StringBuilder();
                StringWriterWithEncoding sbWithEncoding2 = new StringWriterWithEncoding(sbXml2, Encoding.UTF8);
                using (XmlWriter xmlWriter917Xml2 = XmlWriter.Create(sbWithEncoding2, _xmlWriterSettings))
                {
                    xmlWriter917Xml2.WriteStartElement("DSACH_CHI_TIET_THUOC");
                    foreach (DataRow row in _dtXml.Tables[1].Rows)
                    {
                        xmlWriter917Xml2.WriteStartElement("CHI_TIET_THUOC");
                        xmlWriter917Xml2.WriteElementString("MA_LK", Utility.sDbnull(row["MA_LK"]));
                        xmlWriter917Xml2.WriteElementString("STT", Utility.sDbnull(row["STT"]));
                        xmlWriter917Xml2.WriteElementString("MA_THUOC", Utility.sDbnull(row["MA_THUOC"]));
                        xmlWriter917Xml2.WriteElementString("MA_NHOM", Utility.sDbnull(row["MA_NHOM"]));
                        xmlWriter917Xml2.WriteStartElement("TEN_THUOC");
                        xmlWriter917Xml2.WriteCData(Utility.sDbnull(row["TEN_THUOC"]));
                        xmlWriter917Xml2.WriteEndElement();
                        //xmlWriter917Xml2.WriteElementString("TEN_THUOC", string.Format("<![CDATA[{0}]]>",
                        //                Utility.sDbnull(row["TEN_THUOC"])));
                        xmlWriter917Xml2.WriteElementString("DON_VI_TINH", Utility.sDbnull(row["DON_VI_TINH"]));
                        xmlWriter917Xml2.WriteStartElement("HAM_LUONG");
                        xmlWriter917Xml2.WriteCData(Utility.sDbnull(row["HAM_LUONG"]));
                        xmlWriter917Xml2.WriteEndElement();
                        //xmlWriter917Xml2.WriteElementString("HAM_LUONG", string.Format("<![CDATA[{0}]]>",
                        //                Utility.sDbnull(row["HAM_LUONG"])));
                        xmlWriter917Xml2.WriteElementString("DUONG_DUNG", Utility.sDbnull(row["DUONG_DUNG"]));
                        xmlWriter917Xml2.WriteStartElement("LIEU_DUNG");
                        xmlWriter917Xml2.WriteCData(Utility.sDbnull(row["LIEU_DUNG"]));
                        xmlWriter917Xml2.WriteEndElement();
                        //xmlWriter917Xml2.WriteElementString("LIEU_DUNG", string.Format("<![CDATA[{0}]]>",
                        //                Utility.sDbnull(row["LIEU_DUNG"])));
                        xmlWriter917Xml2.WriteElementString("SO_DANG_KY", Utility.sDbnull(row["SO_DANG_KY"]));
                        xmlWriter917Xml2.WriteElementString("TT_THAU", Utility.sDbnull(row["TT_THAU"]));
                        xmlWriter917Xml2.WriteElementString("PHAM_VI", Utility.sDbnull(row["PHAM_VI"]));
                        xmlWriter917Xml2.WriteElementString("SO_LUONG", Utility.sDbnull(row["SO_LUONG"]));
                        xmlWriter917Xml2.WriteElementString("DON_GIA", Utility.sDbnull(row["DON_GIA"]));
                        xmlWriter917Xml2.WriteElementString("TYLE_TT", Utility.sDbnull(row["TYLE_TT"]));
                        xmlWriter917Xml2.WriteElementString("THANH_TIEN", Utility.sDbnull(row["THANH_TIEN"]));
                        xmlWriter917Xml2.WriteElementString("MUC_HUONG", Utility.sDbnull(row["MUC_HUONG"]));
                        xmlWriter917Xml2.WriteElementString("T_NGUONKHAC", Utility.sDbnull(row["T_NGUONKHAC"]));
                        xmlWriter917Xml2.WriteElementString("T_BNTT", Utility.sDbnull(row["T_BNTT"]));
                        xmlWriter917Xml2.WriteElementString("T_BHTT", Utility.sDbnull(row["T_BHTT"]));
                        xmlWriter917Xml2.WriteElementString("T_BNCCT", Utility.sDbnull(row["T_BNCCT"]));
                        xmlWriter917Xml2.WriteElementString("T_NGOAIDS", Utility.sDbnull(row["T_NGOAIDS"]));
                        xmlWriter917Xml2.WriteElementString("MA_KHOA", Utility.sDbnull(row["MA_KHOA"]));
                        xmlWriter917Xml2.WriteElementString("MA_BAC_SI", Utility.sDbnull(row["MA_BAC_SI"]));
                        xmlWriter917Xml2.WriteElementString("MA_BENH", Utility.sDbnull(row["MA_BENH"]));
                        xmlWriter917Xml2.WriteElementString("NGAY_YL", Utility.sDbnull(row["NGAY_YL"]));
                        xmlWriter917Xml2.WriteElementString("MA_PTTT", Utility.sDbnull(row["MA_PTTT"]));

                        xmlWriter917Xml2.WriteEndElement();
                    }
                    xmlWriter917Xml2.WriteEndElement();
                    xmlWriter917Xml2.Flush();
                }
                sXml2 = Convert.ToBase64String(Encoding.UTF8.GetBytes(sbXml2.ToString()));
            }

            #endregion

            // Ghi File XML 3 

            #region Ghi File XML 3

            string sXml3 = "";
            if (_dtXml.Tables[2].Rows.Count > 0)
            {
                var sbXml3 = new StringBuilder();
                StringWriterWithEncoding sbWithEncoding3 = new StringWriterWithEncoding(sbXml3, Encoding.UTF8);
                using (XmlWriter xmlWriter917Xml3 = XmlWriter.Create(sbWithEncoding3, _xmlWriterSettings))
                {
                    xmlWriter917Xml3.WriteStartElement("DSACH_CHI_TIET_DVKT");
                    foreach (DataRow row in _dtXml.Tables[2].Rows)
                    {
                        xmlWriter917Xml3.WriteStartElement("CHI_TIET_DVKT");
                        xmlWriter917Xml3.WriteElementString("MA_LK", Utility.sDbnull(row["MA_LK"]));
                        xmlWriter917Xml3.WriteElementString("STT", Utility.sDbnull(row["STT"]));
                        xmlWriter917Xml3.WriteElementString("MA_DICH_VU", Utility.sDbnull(row["MA_DICH_VU"]));
                        xmlWriter917Xml3.WriteElementString("MA_VAT_TU", Utility.sDbnull(row["MA_VAT_TU"]));
                        xmlWriter917Xml3.WriteElementString("MA_NHOM", Utility.sDbnull(row["MA_NHOM"]));
                        xmlWriter917Xml3.WriteElementString("GOI_VTYT", Utility.sDbnull(row["GOI_VTYT"]));
                        xmlWriter917Xml3.WriteStartElement("TEN_VAT_TU");
                        xmlWriter917Xml3.WriteCData(Utility.sDbnull(row["TEN_VAT_TU"]));
                        xmlWriter917Xml3.WriteEndElement();
                        xmlWriter917Xml3.WriteStartElement("TEN_DICH_VU");
                        xmlWriter917Xml3.WriteCData(Utility.sDbnull(row["TEN_DICH_VU"]));
                        xmlWriter917Xml3.WriteEndElement();
                        xmlWriter917Xml3.WriteElementString("DON_VI_TINH", Utility.sDbnull(row["DON_VI_TINH"]));
                        xmlWriter917Xml3.WriteElementString("PHAM_VI", Utility.sDbnull(row["PHAM_VI"]));
                        xmlWriter917Xml3.WriteElementString("SO_LUONG", Utility.sDbnull(row["SO_LUONG"]));
                        xmlWriter917Xml3.WriteElementString("DON_GIA", Utility.sDbnull(row["DON_GIA"]));
                        xmlWriter917Xml3.WriteElementString("TT_THAU", Utility.sDbnull(row["TT_THAU"]));
                        xmlWriter917Xml3.WriteElementString("TYLE_TT", Utility.sDbnull(row["TYLE_TT"]));
                        xmlWriter917Xml3.WriteElementString("THANH_TIEN", Utility.sDbnull(row["THANH_TIEN"]));
                        xmlWriter917Xml3.WriteElementString("T_TRANTT", Utility.sDbnull(row["T_TRANTT"]));
                        xmlWriter917Xml3.WriteElementString("MUC_HUONG", Utility.sDbnull(row["MUC_HUONG"]));
                        xmlWriter917Xml3.WriteElementString("T_NGUONKHAC", Utility.sDbnull(row["T_NGUONKHAC"]));
                        xmlWriter917Xml3.WriteElementString("T_BNTT", Utility.sDbnull(row["T_BNTT"]));
                        xmlWriter917Xml3.WriteElementString("T_BHTT", Utility.sDbnull(row["T_BHTT"]));
                        xmlWriter917Xml3.WriteElementString("T_BNCCT", Utility.sDbnull(row["T_BNCCT"]));
                        xmlWriter917Xml3.WriteElementString("T_NGOAIDS", Utility.sDbnull(row["T_NGOAIDS"]));
                        xmlWriter917Xml3.WriteElementString("MA_KHOA", Utility.sDbnull(row["MA_KHOA"]));
                        xmlWriter917Xml3.WriteElementString("MA_GIUONG", Utility.sDbnull(row["MA_GIUONG"]));
                        xmlWriter917Xml3.WriteElementString("MA_BAC_SI", Utility.sDbnull(row["MA_BAC_SI"]));
                        xmlWriter917Xml3.WriteElementString("MA_BENH", Utility.sDbnull(row["MA_BENH"]));
                        xmlWriter917Xml3.WriteElementString("NGAY_YL", Utility.sDbnull(row["NGAY_YL"]));
                        xmlWriter917Xml3.WriteElementString("NGAY_KQ", Utility.sDbnull(row["NGAY_KQ"]));
                        xmlWriter917Xml3.WriteElementString("MA_PTTT", Utility.sDbnull(row["MA_PTTT"]));
                        xmlWriter917Xml3.WriteEndElement();
                    }
                    xmlWriter917Xml3.WriteEndElement();
                    xmlWriter917Xml3.Flush();
                }
                sXml3 = Convert.ToBase64String(Encoding.UTF8.GetBytes(sbXml3.ToString()));
            }

            #endregion


            #region Ghi File XML4 , XML5
            string sXml4 = "";
            string sXml5 = "";
            if (PropertyLib._xmlproperties.Isxml4andxml5)
            {

                if (_dtXml.Tables.Contains("Table3") && _dtXml.Tables[3].Rows.Count > 0)
                {
                    var sbXml4 = new StringBuilder();
                    var sbWithEncoding4 = new StringWriterWithEncoding(sbXml4, Encoding.UTF8);
                    using (XmlWriter xmlWriter917Xml4 = XmlWriter.Create(sbWithEncoding4, _xmlWriterSettings))
                    {
                        xmlWriter917Xml4.WriteStartElement("DSACH_CHI_TIET_CLS");
                        foreach (DataRow row in _dtXml.Tables[3].Rows)
                        {
                            xmlWriter917Xml4.WriteStartElement("CHI_TIET_CLS");
                            xmlWriter917Xml4.WriteElementString("MA_LK", Utility.sDbnull(row["MA_LK"]));
                            xmlWriter917Xml4.WriteElementString("STT", Utility.sDbnull(row["STT"]));
                            xmlWriter917Xml4.WriteElementString("MA_DICH_VU", Utility.sDbnull(row["MA_DICH_VU"]));
                            xmlWriter917Xml4.WriteElementString("MA_CHI_SO", Utility.sDbnull(row["MA_CHI_SO"]));
                            xmlWriter917Xml4.WriteStartElement("TEN_CHI_SO");
                            xmlWriter917Xml4.WriteCData(Utility.sDbnull(row["TEN_CHI_SO"]));
                            xmlWriter917Xml4.WriteEndElement();
                            xmlWriter917Xml4.WriteStartElement("GIA_TRI");
                            xmlWriter917Xml4.WriteCData(Utility.sDbnull(row["GIA_TRI"]));
                            xmlWriter917Xml4.WriteEndElement();
                            xmlWriter917Xml4.WriteElementString("MA_MAY", Utility.sDbnull(row["MA_MAY"]));
                            xmlWriter917Xml4.WriteStartElement("MO_TA");
                            xmlWriter917Xml4.WriteCData(Utility.sDbnull(row["MO_TA"]));
                            xmlWriter917Xml4.WriteEndElement();
                            xmlWriter917Xml4.WriteStartElement("KET_LUAN");
                            xmlWriter917Xml4.WriteCData(Utility.sDbnull(row["KET_LUAN"]));
                            xmlWriter917Xml4.WriteEndElement();
                            xmlWriter917Xml4.WriteElementString("NGAY_KQ", Utility.sDbnull(row["NGAY_KQ"]));
                            xmlWriter917Xml4.WriteEndElement();
                        }
                        xmlWriter917Xml4.WriteEndElement();
                        xmlWriter917Xml4.Flush();
                    }

                    sXml4 = Convert.ToBase64String(Encoding.UTF8.GetBytes(sbXml4.ToString()));
                    // File.WriteAllText(_sLocalFilePath, s);
                }
                #region Ghi File XML 5


                if (_dtXml.Tables.Contains("Table4") && _dtXml.Tables[4].Rows.Count > 0)
                {
                    var sbXml5 = new StringBuilder();
                    var sbWithEncoding5 = new StringWriterWithEncoding(sbXml5, Encoding.UTF8);
                    using (XmlWriter xmlWriter917Xml5 = XmlWriter.Create(sbWithEncoding5, _xmlWriterSettings))
                    {
                        xmlWriter917Xml5.WriteStartElement("DSACH_CHI_TIET_DIEN_BIEN_BENH");
                        foreach (DataRow row in _dtXml.Tables[4].Rows)
                        {
                            xmlWriter917Xml5.WriteStartElement("CHI_TIET_DIEN_BIEN_BENH");
                            xmlWriter917Xml5.WriteElementString("MA_LK", Utility.sDbnull(row["MA_LK"]));
                            xmlWriter917Xml5.WriteElementString("STT", Utility.sDbnull(row["STT"]));
                            xmlWriter917Xml5.WriteStartElement("DIEN_BIEN");
                            xmlWriter917Xml5.WriteCData(Utility.sDbnull(row["DIEN_BIEN"]));
                            xmlWriter917Xml5.WriteEndElement();
                            xmlWriter917Xml5.WriteStartElement("HOI_CHAN");
                            xmlWriter917Xml5.WriteCData(Utility.sDbnull(row["HOI_CHAN"]));
                            xmlWriter917Xml5.WriteEndElement();
                            xmlWriter917Xml5.WriteStartElement("PHAU_THUAT");
                            xmlWriter917Xml5.WriteCData(Utility.sDbnull(row["PHAU_THUAT"]));
                            xmlWriter917Xml5.WriteEndElement();
                            xmlWriter917Xml5.WriteElementString("NGAY_YL", Utility.sDbnull(row["NGAY_YL"]));
                            xmlWriter917Xml5.WriteEndElement();
                        }
                        xmlWriter917Xml5.WriteEndElement();
                        xmlWriter917Xml5.Flush();
                    }
                    sXml5 = Convert.ToBase64String(Encoding.UTF8.GetBytes(sbXml5.ToString()));
                }

                #endregion
            }
            #endregion



            using (XmlWriter _xmlWriter917 = XmlWriter.Create(_sLocalFilePath, _xmlWriterSettings))
            {
                _macskcb = globalVariables.gv_strNoicapBHYT + globalVariables.gv_strNoiDKKCBBD;
                _xmlWriter917.WriteStartElement("GIAMDINHHS");
                _xmlWriter917.WriteAttributeString("xmlns", "xsd", null, "http://www.w3.org/2001/XMLSchema");
                _xmlWriter917.WriteAttributeString("xmlns", "xsi", null, "http://www.w3.org/2001/XMLSchema-instance");
                _xmlWriter917.WriteStartElement("THONGTINDONVI");
                _xmlWriter917.WriteElementString("MACSKCB", Utility.sDbnull(_macskcb));
                _xmlWriter917.WriteEndElement();

                _xmlWriter917.WriteStartElement("THONGTINHOSO");
                _xmlWriter917.WriteElementString("NGAYLAP", Utility.sDbnull(DateTime.Now.ToString("yyyyMMdd")));
                _xmlWriter917.WriteElementString("SOLUONGHOSO", Utility.sDbnull(1));
                _xmlWriter917.WriteStartElement("DANHSACHHOSO");
                _xmlWriter917.WriteStartElement("HOSO");
                if (sXml1 != "")
                {
                    _xmlWriter917.WriteStartElement("FILEHOSO");
                    _xmlWriter917.WriteElementString("LOAIHOSO", Utility.sDbnull("XML1"));
                    _xmlWriter917.WriteElementString("NOIDUNGFILE", sXml1);
                    _xmlWriter917.WriteEndElement();
                }

                if (sXml2 != "")
                {
                    _xmlWriter917.WriteStartElement("FILEHOSO");
                    _xmlWriter917.WriteElementString("LOAIHOSO", Utility.sDbnull("XML2"));
                    _xmlWriter917.WriteElementString("NOIDUNGFILE", sXml2);
                    _xmlWriter917.WriteEndElement();
                }
                if (sXml3 != "")
                {
                    _xmlWriter917.WriteStartElement("FILEHOSO");
                    _xmlWriter917.WriteElementString("LOAIHOSO", Utility.sDbnull("XML3"));
                    _xmlWriter917.WriteElementString("NOIDUNGFILE", sXml3);
                    _xmlWriter917.WriteEndElement();
                }
                if (PropertyLib._xmlproperties.Isxml4andxml5)
                {

                    if (sXml4 != "")
                    {
                        _xmlWriter917.WriteStartElement("FILEHOSO");
                        _xmlWriter917.WriteElementString("LOAIHOSO", Utility.sDbnull("XML4"));
                        _xmlWriter917.WriteElementString("NOIDUNGFILE", sXml4);
                        _xmlWriter917.WriteEndElement();
                    }
                    if (sXml5 != "")
                    {
                        _xmlWriter917.WriteStartElement("FILEHOSO");
                        _xmlWriter917.WriteElementString("LOAIHOSO", Utility.sDbnull("XML5"));
                        _xmlWriter917.WriteElementString("NOIDUNGFILE", sXml5);
                        _xmlWriter917.WriteEndElement();
                    }
                }
                _xmlWriter917.WriteEndElement(); // Đóng hồ sơ
                _xmlWriter917.WriteEndElement(); // Đóng Danh sách hồ sơ

                _xmlWriter917.WriteEndElement(); // Đóng thông tin hồ sơ
                _xmlWriter917.Flush();
                if (guicong)
                {
                    byte[] data = File.ReadAllBytes(_sLocalFilePath);
                    var objLieuHoSo = new DuLieuHoSo();
                    objLieuHoSo.fileHS = data;
                    objLieuHoSo.maThe = Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_THE"]);
                    objLieuHoSo.hoTen = Utility.sDbnull(_dtXml.Tables[0].Rows[0]["HO_TEN"]);
                    objLieuHoSo.maLK = Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_LK"]);
                    string jsondata = JsonConvert.SerializeObject(objLieuHoSo);
                    string contentType = "application/json";
                    string apiLink = globalVariables.BhxhWebPath + "/api/BHXH/GuiGiamDinh4210";
                    const string meThod = "POST";
                    string result = CreateRequest.WebRequest(apiLink, jsondata, "", meThod, contentType);
                    if (!string.IsNullOrEmpty(result))
                    {
                        var objketqua = JsonConvert.DeserializeObject<KQGiamDinh4210>(result);
                        if (objketqua != null && objketqua.maKetQua == "200")
                        {
                             eMessga = Utility.sDbnull(objketqua.maGiaoDich);
                            new Update(KcbPhieuDct.Schema).Set(KcbPhieuDct.Columns.TrangthaiXml)
                                     .EqualTo(2).Where(KcbPhieuDct.Columns.MaLuotkham).IsEqualTo(maluotKham).Execute();
                            return true;
                        }
                    }
                    else
                    {
                        eMessga = "Lỗi trong quá trình gửi cổng giám định";
                        return false;
                    }
                }
                //decimal saitongtien = 0;
                //string text = "";
                //List<string> list = new ProcessXML().CheckXml(_sLocalFilePath, ref text, saitongtien, 0m);
                //if (list.Count > 0)
                //{
                //    log.Trace("Lỗi:" + string.Join("\r\n",list));
                //    return false;
                //}
                //else
                //{
                //    return true;
                //}
            }
            return true;
        }
        //private bool ProcessCreateXml917(string maluotKham, string _path)
        //{
        //    _sLocalPath = _path;
        //    if (!Directory.Exists(_sLocalPath)) Directory.CreateDirectory(_sLocalPath);
        //    _xmlWriterSettings = new XmlWriterSettings
        //    {
        //        Encoding = new UnicodeEncoding(false, false),
        //        Indent = true,
        //        IndentChars = "\t",
        //        OmitXmlDeclaration = true
        //    };
        //    _dtXml = SPs.SpXmlThongTuBHYT917GetData(Utility.sDbnull(maluotKham)).GetDataSet();
        //    if (_dtXml.Tables[0].Rows.Count <= 0)
        //    {
        //        Utility.ShowMsg("Không có dữ liệu để chuyển!");
        //        return false;
        //    }

        //    #region Ghi File XML1


        //    if (_dtXml.Tables[0].Rows.Count <= 0) return true;
        //    // Ghi file XML1 
        //    _sFileName = Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_CSKCB"]) + "_" +
        //                 Utility.sDbnull(_dtXml.Tables[0].Rows[0]["NGAY_VAO"]) + "_" +
        //                 Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_THE"]) + "_CheckOut.xml";
        //    string sDirectoryxml1 = _sLocalPath;
        //    if (!Directory.Exists(sDirectoryxml1)) Directory.CreateDirectory(sDirectoryxml1);
        //    _sLocalFilePath = _sLocalPath + "\\" + _sFileName;

        //    var sbXml1 = new StringBuilder();
        //    using (XmlWriter xmlWriter917Xml1 = XmlWriter.Create(sbXml1, _xmlWriterSettings))
        //    {
        //        xmlWriter917Xml1.WriteProcessingInstruction("xml", string.Format("version={0}1.0{0}", ((char)34)));
        //        //Nội dung File XML số 1 
        //        xmlWriter917Xml1.WriteStartElement("TONG_HOP");
        //        xmlWriter917Xml1.WriteElementString("MA_LK", Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_LK"]));
        //        xmlWriter917Xml1.WriteElementString("STT", Utility.sDbnull(_dtXml.Tables[0].Rows[0]["STT"]));
        //        xmlWriter917Xml1.WriteElementString("MA_BN", Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_BN"]));
        //        xmlWriter917Xml1.WriteStartElement("HO_TEN");
        //        xmlWriter917Xml1.WriteCData(Utility.sDbnull(_dtXml.Tables[0].Rows[0]["HO_TEN"]));
        //        xmlWriter917Xml1.WriteEndElement();
        //        //xmlWriter917Xml1.WriteElementString("HO_TEN", string.Format("<![CDATA[{0}]]>",
        //        //                        Utility.sDbnull(_dtXml.Tables[0].Rows[0]["HO_TEN"])));
        //        xmlWriter917Xml1.WriteElementString("NGAY_SINH",
        //            Utility.sDbnull(_dtXml.Tables[0].Rows[0]["NGAY_SINH"]));
        //        xmlWriter917Xml1.WriteElementString("GIOI_TINH",
        //            Utility.sDbnull(_dtXml.Tables[0].Rows[0]["GIOI_TINH"]));
        //        xmlWriter917Xml1.WriteStartElement("DIA_CHI");
        //        xmlWriter917Xml1.WriteCData(Utility.sDbnull(_dtXml.Tables[0].Rows[0]["DIA_CHI"]));
        //        xmlWriter917Xml1.WriteEndElement();
        //        //xmlWriter917Xml1.WriteElementString("DIA_CHI",
        //        //  string.Format("<![CDATA[{0}]]>",
        //        //                        Utility.sDbnull(_dtXml.Tables[0].Rows[0]["DIA_CHI"])));
        //        xmlWriter917Xml1.WriteElementString("MA_THE", Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_THE"]));
        //        xmlWriter917Xml1.WriteElementString("MA_DKBD",
        //            Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_DKBD"]));
        //        xmlWriter917Xml1.WriteElementString("GT_THE_TU",
        //            Utility.sDbnull(_dtXml.Tables[0].Rows[0]["GT_THE_TU"]));
        //        xmlWriter917Xml1.WriteElementString("GT_THE_DEN",
        //            Utility.sDbnull(_dtXml.Tables[0].Rows[0]["GT_THE_DEN"]));
        //        xmlWriter917Xml1.WriteElementString("MA_BENH",
        //            Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_BENH"]));
        //        xmlWriter917Xml1.WriteElementString("MA_BENHKHAC",
        //            Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_BENHKHAC"]));
        //        xmlWriter917Xml1.WriteStartElement("TEN_BENH");
        //        xmlWriter917Xml1.WriteCData(Utility.sDbnull(_dtXml.Tables[0].Rows[0]["TEN_BENH"]));
        //        xmlWriter917Xml1.WriteEndElement();
        //        //xmlWriter917Xml1.WriteElementString("TEN_BENH",
        //        //    string.Format("<![CDATA[{0}]]>",
        //        //                        Utility.sDbnull(_dtXml.Tables[0].Rows[0]["TEN_BENH"])));
        //        xmlWriter917Xml1.WriteElementString("MA_LYDO_VVIEN",
        //            Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_LYDO_VVIEN"]));
        //        xmlWriter917Xml1.WriteElementString("MA_NOI_CHUYEN",
        //            Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_NOI_CHUYEN"]));
        //        xmlWriter917Xml1.WriteElementString("MA_TAI_NAN",
        //            Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_TAI_NAN"]));
        //        xmlWriter917Xml1.WriteElementString("NGAY_VAO",
        //            Utility.sDbnull(_dtXml.Tables[0].Rows[0]["NGAY_VAO"]));
        //        xmlWriter917Xml1.WriteElementString("NGAY_RA",
        //            Utility.sDbnull(_dtXml.Tables[0].Rows[0]["NGAY_RA"]));
        //        xmlWriter917Xml1.WriteElementString("SO_NGAY_DTRI",
        //            Utility.sDbnull(_dtXml.Tables[0].Rows[0]["SO_NGAY_DTRI"]));
        //        xmlWriter917Xml1.WriteElementString("KET_QUA_DTRI",
        //            Utility.sDbnull(_dtXml.Tables[0].Rows[0]["KET_QUA_DTRI"]));
        //        xmlWriter917Xml1.WriteElementString("TINH_TRANG_RV",
        //            Utility.sDbnull(_dtXml.Tables[0].Rows[0]["TINH_TRANG_RV"]));
        //        xmlWriter917Xml1.WriteElementString("NGAY_TTOAN",
        //            Utility.sDbnull(_dtXml.Tables[0].Rows[0]["NGAY_TTOAN"]));
        //        xmlWriter917Xml1.WriteElementString("MUC_HUONG",
        //            Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MUC_HUONG"]));
        //        xmlWriter917Xml1.WriteElementString("T_THUOC",
        //            Utility.sDbnull(_dtXml.Tables[0].Rows[0]["T_THUOC"]));
        //        xmlWriter917Xml1.WriteElementString("T_VTYT", Utility.sDbnull(_dtXml.Tables[0].Rows[0]["T_VTYT"]));
        //        xmlWriter917Xml1.WriteElementString("T_TONGCHI",
        //            Utility.sDbnull(_dtXml.Tables[0].Rows[0]["T_TONGCHI"]));
        //        xmlWriter917Xml1.WriteElementString("T_BNTT", Utility.sDbnull(_dtXml.Tables[0].Rows[0]["T_BNTT"]));
        //        xmlWriter917Xml1.WriteElementString("T_BHTT", Utility.sDbnull(_dtXml.Tables[0].Rows[0]["T_BHTT"]));
        //        xmlWriter917Xml1.WriteElementString("T_NGUONKHAC",
        //            Utility.sDbnull(_dtXml.Tables[0].Rows[0]["T_NGUONKHAC"]));
        //        xmlWriter917Xml1.WriteElementString("T_NGOAIDS",
        //            Utility.sDbnull(_dtXml.Tables[0].Rows[0]["T_NGOAIDS"]));
        //        xmlWriter917Xml1.WriteElementString("NAM_QT", Utility.sDbnull(_dtXml.Tables[0].Rows[0]["NAM_QT"]));
        //        xmlWriter917Xml1.WriteElementString("THANG_QT",
        //            Utility.sDbnull(_dtXml.Tables[0].Rows[0]["THANG_QT"]));
        //        xmlWriter917Xml1.WriteElementString("MA_LOAI_KCB",
        //            Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_LOAI_KCB"]));
        //        xmlWriter917Xml1.WriteElementString("MA_KHOA",
        //            Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_KHOA"]));
        //        xmlWriter917Xml1.WriteElementString("MA_CSKCB",
        //            Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_CSKCB"]));
        //        xmlWriter917Xml1.WriteElementString("MA_KHUVUC",
        //            Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_KHUVUC"], "_"));
        //        xmlWriter917Xml1.WriteElementString("MA_PTTT_QT",
        //            Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_PTTT_QT"], "_"));
        //        xmlWriter917Xml1.WriteElementString("CAN_NANG",
        //            Utility.sDbnull(_dtXml.Tables[0].Rows[0]["CAN_NANG"]));
        //        xmlWriter917Xml1.WriteEndElement();
        //        xmlWriter917Xml1.Flush();
        //    }
        //    var encodingXML1 = new UnicodeEncoding();
        //    string sXML1 = Convert.ToBase64String(encodingXML1.GetBytes(sbXml1.ToString()));
        //    // File.WriteAllText(_sLocalFilePath, s);
        //    #endregion

        //    // Ghi File XML2 

        //    #region Ghi File XML2

        //    var encodingXml2 = new UnicodeEncoding();
        //    string sXml2 = "";
        //    if (_dtXml.Tables[1].Rows.Count > 0)
        //    {

        //        var sbXml2 = new StringBuilder();
        //        using (XmlWriter xmlWriter917Xml2 = XmlWriter.Create(sbXml2, _xmlWriterSettings))
        //        {
        //            xmlWriter917Xml2.WriteStartElement("DSACH_CHI_TIET_THUOC");
        //            foreach (DataRow row in _dtXml.Tables[1].Rows)
        //            {
        //                xmlWriter917Xml2.WriteStartElement("CHI_TIET_THUOC");
        //                xmlWriter917Xml2.WriteElementString("MA_LK", Utility.sDbnull(row["MA_LK"]));
        //                xmlWriter917Xml2.WriteElementString("STT", Utility.sDbnull(row["STT"]));
        //                xmlWriter917Xml2.WriteElementString("MA_THUOC", Utility.sDbnull(row["MA_THUOC"]));
        //                xmlWriter917Xml2.WriteElementString("MA_NHOM", Utility.sDbnull(row["MA_NHOM"]));
        //                xmlWriter917Xml2.WriteStartElement("TEN_THUOC");
        //                xmlWriter917Xml2.WriteCData(Utility.sDbnull(row["TEN_THUOC"]));
        //                xmlWriter917Xml2.WriteEndElement();
        //                //xmlWriter917Xml2.WriteElementString("TEN_THUOC", string.Format("<![CDATA[{0}]]>",
        //                //                Utility.sDbnull(row["TEN_THUOC"])));
        //                xmlWriter917Xml2.WriteElementString("DON_VI_TINH", Utility.sDbnull(row["DON_VI_TINH"]));
        //                xmlWriter917Xml2.WriteStartElement("HAM_LUONG");
        //                xmlWriter917Xml2.WriteCData(Utility.sDbnull(row["HAM_LUONG"]));
        //                xmlWriter917Xml2.WriteEndElement();
        //                //xmlWriter917Xml2.WriteElementString("HAM_LUONG", string.Format("<![CDATA[{0}]]>",
        //                //                Utility.sDbnull(row["HAM_LUONG"])));
        //                xmlWriter917Xml2.WriteElementString("DUONG_DUNG", Utility.sDbnull(row["DUONG_DUNG"]));
        //                xmlWriter917Xml2.WriteStartElement("LIEU_DUNG");
        //                xmlWriter917Xml2.WriteCData(Utility.sDbnull(row["LIEU_DUNG"]));
        //                xmlWriter917Xml2.WriteEndElement();
        //                //xmlWriter917Xml2.WriteElementString("LIEU_DUNG", string.Format("<![CDATA[{0}]]>",
        //                //                Utility.sDbnull(row["LIEU_DUNG"])));
        //                xmlWriter917Xml2.WriteElementString("SO_DANG_KY", Utility.sDbnull(row["SO_DANG_KY"]));
        //                xmlWriter917Xml2.WriteElementString("SO_LUONG", Utility.sDbnull(row["SO_LUONG"]));
        //                xmlWriter917Xml2.WriteElementString("DON_GIA", Utility.sDbnull(row["DON_GIA"]));
        //                xmlWriter917Xml2.WriteElementString("TYLE_TT", Utility.sDbnull(row["TYLE_TT"]));
        //                xmlWriter917Xml2.WriteElementString("THANH_TIEN", Utility.sDbnull(row["THANH_TIEN"]));
        //                xmlWriter917Xml2.WriteElementString("MA_KHOA", Utility.sDbnull(row["MA_KHOA"]));
        //                xmlWriter917Xml2.WriteElementString("MA_BAC_SI", Utility.sDbnull(row["MA_BAC_SI"]));
        //                xmlWriter917Xml2.WriteElementString("MA_BENH", Utility.sDbnull(row["MA_BENH"]));
        //                xmlWriter917Xml2.WriteElementString("NGAY_YL", Utility.sDbnull(row["NGAY_YL"]));
        //                xmlWriter917Xml2.WriteElementString("MA_PTTT", Utility.sDbnull(row["MA_PTTT"]));

        //                xmlWriter917Xml2.WriteEndElement();
        //            }
        //            xmlWriter917Xml2.WriteEndElement();
        //            xmlWriter917Xml2.Flush();
        //        }
        //        sXml2 = Convert.ToBase64String(encodingXml2.GetBytes(sbXml2.ToString()));
        //    }

        //    #endregion

        //    // Ghi File XML 3 

        //    #region Ghi File XML 3

        //    var encodingXml3 = new UnicodeEncoding();
        //    string sXml3 = "";
        //    if (_dtXml.Tables[2].Rows.Count > 0)
        //    {
        //        //_sFileName = Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_CSKCB"]) + "_" +
        //        //     Utility.sDbnull(_dtXml.Tables[0].Rows[0]["NGAY_VAO"]) + "_" +
        //        //      Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_THE"]) + "_XML3.xml";
        //        //string sDirectoryxml3 = _sLocalPath;
        //        //if (!Directory.Exists(sDirectoryxml3)) Directory.CreateDirectory(sDirectoryxml3);
        //        //_sLocalFilePath = _sLocalPath + "\\" + _sFileName;

        //        //_xmlWriter917 = XmlWriter.Create(_sLocalFilePath, xmlWriterSettings);
        //        //_xmlWriter917.WriteProcessingInstruction("xml", string.Format("version={0}1.0{0}", ((char)34)));
        //        var sbXml3 = new StringBuilder();
        //        using (XmlWriter xmlWriter917Xml3 = XmlWriter.Create(sbXml3, _xmlWriterSettings))
        //        {
        //            xmlWriter917Xml3.WriteStartElement("DSACH_CHI_TIET_DVKT");
        //            foreach (DataRow row in _dtXml.Tables[2].Rows)
        //            {
        //                xmlWriter917Xml3.WriteStartElement("CHI_TIET_DVKT");
        //                xmlWriter917Xml3.WriteElementString("MA_LK", Utility.sDbnull(row["MA_LK"]));
        //                xmlWriter917Xml3.WriteElementString("STT", Utility.sDbnull(row["STT"]));
        //                xmlWriter917Xml3.WriteElementString("MA_DICH_VU", Utility.sDbnull(row["MA_DICH_VU"]));
        //                xmlWriter917Xml3.WriteElementString("MA_VAT_TU", Utility.sDbnull(row["MA_VAT_TU"]));
        //                xmlWriter917Xml3.WriteElementString("MA_NHOM", Utility.sDbnull(row["MA_NHOM"]));
        //                xmlWriter917Xml3.WriteStartElement("TEN_DICH_VU");
        //                xmlWriter917Xml3.WriteCData(Utility.sDbnull(row["TEN_DICH_VU"]));
        //                xmlWriter917Xml3.WriteEndElement();
        //                //xmlWriter917Xml3.WriteElementString("TEN_DICH_VU", string.Format("<![CDATA[{0}]]>",
        //                //                Utility.sDbnull(row["TEN_DICH_VU"])));
        //                xmlWriter917Xml3.WriteElementString("DON_VI_TINH", Utility.sDbnull(row["DON_VI_TINH"]));
        //                xmlWriter917Xml3.WriteElementString("SO_LUONG", Utility.sDbnull(row["SO_LUONG"]));
        //                xmlWriter917Xml3.WriteElementString("DON_GIA", Utility.sDbnull(row["DON_GIA"]));
        //                xmlWriter917Xml3.WriteElementString("TYLE_TT", Utility.sDbnull(row["TYLE_TT"]));
        //                xmlWriter917Xml3.WriteElementString("THANH_TIEN", Utility.sDbnull(row["THANH_TIEN"]));
        //                xmlWriter917Xml3.WriteElementString("MA_KHOA", Utility.sDbnull(row["MA_KHOA"]));
        //                xmlWriter917Xml3.WriteElementString("MA_BAC_SI", Utility.sDbnull(row["MA_BAC_SI"]));
        //                xmlWriter917Xml3.WriteElementString("MA_BENH", Utility.sDbnull(row["MA_BENH"]));
        //                xmlWriter917Xml3.WriteElementString("NGAY_YL", Utility.sDbnull(row["NGAY_YL"]));
        //                xmlWriter917Xml3.WriteElementString("NGAY_KQ", Utility.sDbnull(row["NGAY_KQ"]));
        //                xmlWriter917Xml3.WriteElementString("MA_PTTT", Utility.sDbnull(row["MA_PTTT"]));
        //                xmlWriter917Xml3.WriteEndElement();
        //            }
        //            xmlWriter917Xml3.WriteEndElement();
        //            xmlWriter917Xml3.Flush();
        //        }

        //        sXml3 = Convert.ToBase64String(encodingXml3.GetBytes(sbXml3.ToString()));
        //        // File.WriteAllText(_sLocalFilePath, s);
        //    }

        //    #endregion

        //    using (XmlWriter _xmlWriter917 = XmlWriter.Create(_sLocalFilePath, _xmlWriterSettings))
        //    {
        //        _macskcb = globalVariables.gv_strNoicapBHYT + globalVariables.gv_strNoiDKKCBBD;
        //        _xmlWriter917.WriteProcessingInstruction("xml", string.Format("version={0}1.0{0}", ((char)34)));
        //        _xmlWriter917.WriteStartElement("GIAMDINHHS");
        //        _xmlWriter917.WriteStartElement("THONGTINDONVI");
        //        _xmlWriter917.WriteElementString("MACSKCB", Utility.sDbnull(_macskcb));
        //        _xmlWriter917.WriteEndElement();

        //        _xmlWriter917.WriteStartElement("THONGTINHOSO");
        //        _xmlWriter917.WriteElementString("NGAYLAP", Utility.sDbnull(DateTime.Now.ToString("yyyyMMdd")));
        //        _xmlWriter917.WriteElementString("SOLUONGHOSO", Utility.sDbnull(1));


        //        _xmlWriter917.WriteStartElement("DANHSACHHOSO");
        //        _xmlWriter917.WriteStartElement("HOSO");
        //        if (sXML1 != "")
        //        {
        //            _xmlWriter917.WriteStartElement("FILEHOSO");
        //            _xmlWriter917.WriteElementString("LOAIHOSO", Utility.sDbnull("XML1"));
        //            _xmlWriter917.WriteElementString("NOIDUNGFILE", sXML1);
        //            _xmlWriter917.WriteEndElement();
        //        }

        //        if (sXml2 != "")
        //        {
        //            _xmlWriter917.WriteStartElement("FILEHOSO");
        //            _xmlWriter917.WriteElementString("LOAIHOSO", Utility.sDbnull("XML2"));
        //            _xmlWriter917.WriteElementString("NOIDUNGFILE", sXml2);
        //            _xmlWriter917.WriteEndElement();
        //        }
        //        if (sXml3 != "")
        //        {
        //            _xmlWriter917.WriteStartElement("FILEHOSO");
        //            _xmlWriter917.WriteElementString("LOAIHOSO", Utility.sDbnull("XML3"));
        //            _xmlWriter917.WriteElementString("NOIDUNGFILE", sXml3);
        //            _xmlWriter917.WriteEndElement();
        //        }
        //        _xmlWriter917.WriteEndElement(); // Đóng hồ sơ
        //        _xmlWriter917.WriteEndElement(); // Đóng Danh sách hồ sơ

        //        _xmlWriter917.WriteEndElement(); // Đóng thông tin hồ sơ
        //        _xmlWriter917.Flush();
        //    }
        //    return true;
        //} 
        public bool ProcessCreateXml130(string maluotKham, string path, bool guicong, ref string eMessga)
        {
            try
            {
                bool kt = CreateXml130(maluotKham, path, guicong, ref eMessga);
                return kt;
            }
            catch (Exception ex)
            {
                log.Trace("Lỗi:" + ex.Message);
                return false;
            }
        }
        public bool ProcessCreateXml130_Checkin(string maluotKham, string path, bool guicong, ref string eMessga)
        {
            try
            {
                bool kt = CreateXml130_Checkin(maluotKham, path, guicong, ref eMessga);
                return kt;
            }
            catch (Exception ex)
            {
                log.Trace("Lỗi:" + ex.Message);
                return false;
            }
        }
        private bool CreateXml130_Checkin(string maluotKham, string path, bool guicong, ref string eMessga)
        {
            try
            {
                DataSet dsXml = SPs.SpXmlThongTuBHYT130GetDataCheckin(maluotKham).GetDataSet();
                dsXml.WriteXml(Application.StartupPath + @"\\Xml4Reports\\" + "data.xml");
                _sLocalPath = path;
                if (!Directory.Exists(_sLocalPath)) Directory.CreateDirectory(_sLocalPath);
                _xmlWriterSettings = new XmlWriterSettings
                {
                    Encoding = Encoding.UTF8,
                    Indent = true,
                    IndentChars = "\t",
                    OmitXmlDeclaration = true
                };
                _dtXml = dsXml;
                if (_dtXml.Tables[0].Rows.Count <= 0)
                {
                    Utility.ShowMsg("Không có dữ liệu để chuyển!");
                    return false;
                }

                

                if (_dtXml.Tables[0].Rows.Count <= 0) return true;
                _sFileName = Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_CSKCB"]) + "_" +
                             Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_LK"]) + "_" +
                             Utility.sDbnull(_dtXml.Tables[0].Rows[0]["ma_the_bhyt"]) + ".xml";
                string sDirectoryxml1 = _sLocalPath;
                if (!Directory.Exists(sDirectoryxml1)) Directory.CreateDirectory(sDirectoryxml1);
                _sLocalFilePath = _sLocalPath + "\\" + _sFileName;

                var sbXml1 = new StringBuilder();
                var sbWithEncoding = new StringWriterWithEncoding(sbXml1, Encoding.UTF8);
                using (XmlWriter xmlWriter917Xml = XmlWriter.Create(_sLocalFilePath, _xmlWriterSettings))
                {
                    xmlWriter917Xml.WriteProcessingInstruction("xml", string.Format("version={0}1.0{0}", ((char)34)));
                    //Nội dung File XML số 0 
                    xmlWriter917Xml.WriteStartElement("CHI_TIEU_TRANG_THAI_KCB");
                    xmlWriter917Xml.WriteStartElement("DSACH_TRANG_THAI_KCB");
                    xmlWriter917Xml.WriteStartElement("TRANG_THAI_KCB");
                    foreach (DataColumn column in _dtXml.Tables[0].Columns)
                    {
                        if (column.ColumnName.ToUpper().Contains("HO_TEN") || column.ColumnName.ToUpper().Contains("DIA_CHI") || column.ColumnName.ToUpper().Contains("DIA_CHI"))
                        {
                            xmlWriter917Xml.WriteStartElement(column.ColumnName.ToUpper());
                            xmlWriter917Xml.WriteCData(Utility.sDbnull(_dtXml.Tables[0].Rows[0][column.ColumnName.ToUpper()]));
                            xmlWriter917Xml.WriteEndElement();
                        }
                        else
                        {
                            xmlWriter917Xml.WriteElementString(column.ColumnName.ToUpper(), Utility.sDbnull(_dtXml.Tables[0].Rows[0][column.ColumnName.ToUpper()]));
                        }
                    }
                    xmlWriter917Xml.WriteEndElement(); // dong the TRANG_THAI_KCB
                    xmlWriter917Xml.WriteEndElement(); // dong the DSACH_TRANG_THAI_KCB
                    xmlWriter917Xml.WriteElementString("CHUKYDONVI", "");
                    xmlWriter917Xml.WriteEndElement(); // dong the CHI_TIEU_TRANG_THAI_KCB
                    xmlWriter917Xml.Flush();
                }

                if (guicong)
                {
                    byte[] data = File.ReadAllBytes(_sLocalFilePath);
                    var objLieuHoSo = new DuLieuHoSo();
                    objLieuHoSo.fileHS = data;
                    objLieuHoSo.maThe = Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_THE"]);
                    objLieuHoSo.hoTen = Utility.sDbnull(_dtXml.Tables[0].Rows[0]["HO_TEN"]);
                    objLieuHoSo.maLK = Utility.sDbnull(_dtXml.Tables[0].Rows[0]["MA_LK"]);
                    string jsondata = JsonConvert.SerializeObject(objLieuHoSo);
                    string contentType = "application/json";
                    string apiLink = globalVariables.BhxhWebPath + "/api/BHXH/GuiGiamDinh4210";
                    const string meThod = "POST";
                    string result = CreateRequest.WebRequest(apiLink, jsondata, "", meThod, contentType);
                    if (!string.IsNullOrEmpty(result))
                    {
                        var objketqua = JsonConvert.DeserializeObject<KQGiamDinh4210>(result);
                        if (objketqua != null && objketqua.maKetQua == "200")
                        {
                            eMessga = Utility.sDbnull(objketqua.maGiaoDich);
                            new Update(KcbPhieuDct.Schema).Set(KcbPhieuDct.Columns.TrangthaiXml)
                                     .EqualTo(2).Where(KcbPhieuDct.Columns.MaLuotkham).IsEqualTo(maluotKham).Execute();
                            return true;
                        }
                    }
                    else
                    {
                        eMessga = "Lỗi trong quá trình gửi cổng giám định";
                        return false;
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                eMessga = ex.Message;
                log.Trace("Lỗi:" + ex.Message);
                return false;
            }
        }
        public bool ProcessCreateXml4210(string maluotKham, string path, bool guicong, ref string eMessga)
        {
            try
            {
                bool kt = CreateXml4210(maluotKham, path, guicong, ref eMessga);
                return kt;
            }
            catch (Exception ex)
            {
                log.Trace("Lỗi:" + ex.Message);
                return false;
            }
        }
    }
    public class DuLieuHoSo
    {
        public byte[] fileHS { get; set; }
        public string maThe { get; set; }
        public string hoTen { get; set; }
        public string maLK { get; set; }

    }
    public class KQGiamDinh4210
    {
        public string maKetQua { get; set; }
        public string maGiaoDich { get; set; }
    } 
    public class StringWriterWithEncoding : StringWriter
    {
        public StringWriterWithEncoding(StringBuilder sb, Encoding encoding)
            : base(sb)
        {
            this.m_Encoding = encoding;
        }

        private readonly Encoding m_Encoding;

        public override Encoding Encoding
        {
            get
            {
                return this.m_Encoding;
            }
        }
    }

}