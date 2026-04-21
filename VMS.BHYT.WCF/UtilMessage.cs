using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace VMS.BHYT.WCF
{
    public class UtilMessage
    {
        public static Dictionary<string, string> DictCode1900 = new Dictionary<string, string>();
        static UtilMessage()
        {
           
            DictCode1900.Add("00", "Thông tin thẻ chính xác !");
            DictCode1900.Add("01", "Thẻ hết giá trị sử dụng!");
            DictCode1900.Add("02", "Khám chữa bệnh khi chưa đến hạn!");
            DictCode1900.Add("03", "Số tiền thanh toán không hợp lệ");
            DictCode1900.Add("04", "Hết hạn thẻ khi chưa ra viện!");
            DictCode1900.Add("05", "Mã thẻ không có trong dữ liệu thẻ!");
            DictCode1900.Add("06", "Thẻ sai họ tên!");
            DictCode1900.Add("07", "Thẻ sai ngày sinh!");
            DictCode1900.Add("08", "Thẻ sai giới tính");
            DictCode1900.Add("09", "Thẻ sai nơi đăng ký KCB ban đầu!");
            DictCode1900.Add("401", "Lỗi không xác thực!");
            DictCode1900.Add("500", "An unexpectec error occurred");
           
        }
        public static bool ExistsResponseCode1900(string keycode)
        {
            var query = from node in DictCode1900.AsEnumerable()
                where keycode.Equals(node.Key)
                select node;
            return query.Any();
        }
    }

    public class UtilMessage595
    {
        public static Dictionary<string, string> Member595 = new Dictionary<string, string>();
        static UtilMessage595()
        {
            Member595.Add("000", "Thông tin thẻ chính xác");
            Member595.Add("001", "Thẻ do BHXH Bộ Quốc Phòng quản lý, đề nghị kiểm tra thẻ và thông tin giấy tờ tùy thân");
            Member595.Add("002", "Thẻ do BHXH Bộ Công An quản lý, đề nghị kiểm tra thẻ và thông tin giấy tờ tùy thân");
            Member595.Add("010", "Thẻ hết giá trị sử dụng");
            Member595.Add("051", "Mã thẻ không đúng");
            Member595.Add("052", "Mã tỉnh cấp thẻ(kí tự thứ 4, 5 của mã thẻ) không đúng");
            Member595.Add("053", "Mã quyền lợi thẻ(kí tự thứ 3 của mã thẻ) không đúng");
            Member595.Add("050", "Không thấy thông tin thẻ BHYT");
            Member595.Add("060", "Thẻ sai họ tên");
            Member595.Add("061", "Thẻ sai họ tên(đúng kí tự đầu)");
            Member595.Add("070", "Thẻ sai ngày sinh");
            Member595.Add("080", "Thẻ sai giới tính");
            Member595.Add("090", "Thẻ sai nơi đăng ký KCB ban đầu");
            Member595.Add("100", "Lỗi khi lấy dữ liệu sổ thẻ");
            Member595.Add("101", "Lỗi server");
            Member595.Add("110", "Thẻ đã thu hồi");
            Member595.Add("120", "Thẻ đã báo giảm");
            Member595.Add("121", "Thẻ đã báo giảm. Giảm chuyển ngoại tỉnh");
            Member595.Add("122", "Thẻ đã báo giảm. Giảm chuyển nội tỉnh");
            Member595.Add("123", "Thẻ đã báo giảm. Thu hồi do tăng lại cùng đơn vị");
            Member595.Add("124", "Thẻ đã báo giảm. Ngừng tham gia");
            Member595.Add("130", "Trẻ em không xuất trình thẻ");
        }
        public static bool ExistsResponseCodeMember595(string keycode)
        {
            var query = from node in Member595.AsEnumerable()
                        where keycode.Equals(node.Key)
                        select node;
            return query.Any();
        }
    }
}