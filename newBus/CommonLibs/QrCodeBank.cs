using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using NLog;
using  VNS.Libs;

namespace VNS.Libs
{
    public class QrCodeBank
    { 
        private static string _valueKhoiTao14 = "";
        private static string _taikhoanthuhuong = "";
        private static  Logger _log;
        public QrCodeBank()
        {
            _log = LogManager.GetCurrentClassLogger();
           
            
        }

        public static string  QrCodeString(string sotien, string noidung)
        {
           
            try
            {
                if (string.IsNullOrEmpty(_valueKhoiTao14))
                {
                    _valueKhoiTao14 = THU_VIEN_CHUNG.Laygiatrithamsohethong("BANK_GIATRI_KHOITAO", false); // Bao gồm 14 ký tự
                }
                if (string.IsNullOrEmpty(_taikhoanthuhuong))
                {
                    _taikhoanthuhuong = THU_VIEN_CHUNG.Laygiatrithamsohethong("BANK_TAIKHOAN_THUHUONG", false);
                }
                var qrstring = "";
                qrstring =  string.Concat(qrstring, _valueKhoiTao14); // giá trị khởi tạo 
                qrstring = string.Concat(qrstring, "38");  // ID thông tin tk thụ hưởng
                qrstring = string.Concat(qrstring, _taikhoanthuhuong.Length > 9 ? _taikhoanthuhuong.Length.ToString("####") :  "0" +_taikhoanthuhuong.Length.ToString("####"));
                qrstring = string.Concat(qrstring, _taikhoanthuhuong);  // ID thông tin tk thụ hưởng
                qrstring = string.Concat(qrstring, "5303704");  // ID thông tin tk thụ hưởng 
                qrstring = string.Concat(qrstring, "54");  // ID thông tin tk thụ hưởng
                qrstring = string.Concat(qrstring, sotien.Length > 9 ? sotien.Length.ToString("####") : "0" + sotien.Length.ToString("####"));  // ID thông tin tk thụ hưởng
                qrstring = string.Concat(qrstring, sotien);  // ID thông tin tk thụ hưởng
                qrstring = string.Concat(qrstring, "5802VN");  // ID thông tin tk thụ hưởng
                qrstring = string.Concat(qrstring, "62");  // ID thông tin tk thụ hưởng 
                qrstring = string.Concat(qrstring, noidung.Length + 4 > 9 ? (noidung.Length + 4).ToString("####") : "0" +( noidung.Length + 4).ToString("####"));  // ID thông tin tk thụ hưởng 
                qrstring = string.Concat(qrstring, "08");  // ID thông tin tk thụ hưởng
                qrstring = string.Concat(qrstring, noidung.Length > 9 ? noidung.Length.ToString("####") : "0" + noidung.Length.ToString("####"));  // ID thông tin tk thụ hưởng
                qrstring = string.Concat(qrstring, noidung);  // ID thông tin tk thụ hưởng
                qrstring = string.Concat(qrstring, "6304");  // ID thông tin tk thụ hưởng
                ushort crCushort = Crc16Ccitt(qrstring.ToString());
                string CRC = crCushort.ToString("X2");
                if (CRC.Length < 4)
                {
                    CRC = string.Format("0{0}", CRC);
                }
                qrstring = string.Concat(qrstring, CRC);  // ID thông tin tk thụ hưởng

                //qrstring.Append(_taikhoanthuhuong.Length.ToString("####"));
                //qrstring.Append(_taikhoanthuhuong);
                //qrstring.Append("5303704");  // ID:53 + Độ dài:03 + Tiente:704 
                //qrstring.Append("54"); // ID số tiền
                //qrstring.Append(sotien.Length.ToString("####")); // ID số tiền 
                //qrstring.Append(sotien); // Số tiền phải nộp 
                //qrstring.Append("5802VN"); // Thông tin quốc gia 
                //qrstring.Append("621608"); // thông tin bổ sung  
                //qrstring.Append(noidung.Length.ToString("####")); // độ dài nội dung 
                //qrstring.Append(noidung); // nội dung chuyển tiền 
                //qrstring.Append("6304"); // ID của CRC  
                return qrstring;
            }
            catch (Exception ex)
            {
                _log.Trace(ex.Message); 
                return null;
            }
        }
        private static ushort Crc16Ccitt(string strInput)
        {
            byte[] bytes = Encoding.ASCII.GetBytes(strInput);
            const ushort poly = 4129;
            ushort[] table = new ushort[256];
            const ushort initialValue = 0xffff;
            ushort temp, a;
            ushort crc = initialValue;
            for (int i = 0; i < table.Length; ++i)
            {
                temp = 0;
                a = (ushort)(i << 8);
                for (int j = 0; j < 8; ++j)
                {
                    if (((temp ^ a) & 0x8000) != 0)
                        temp = (ushort)((temp << 1) ^ poly);
                    else
                        temp <<= 1;
                    a <<= 1;
                }
                table[i] = temp;
            }
            for (int i = 0; i < bytes.Length; ++i)
            {
                crc = (ushort)((crc << 8) ^ table[((crc >> 8) ^ (0xff & bytes[i]))]);
            }
            return crc;
        }
    }
}
