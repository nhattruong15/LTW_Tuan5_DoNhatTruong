using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using DoNhatTruong_2001207208_Tuan5.Models;
using System.Data.SqlClient;

namespace DoNhatTruong_2001207208_Tuan5.Models
{
    public class ConnectDB
    {
        static string conn = "Data Source=DESKTOP-6PB1IU4;database=CongTy; User ID = sa; Password = 123";
        SqlConnection conn2 = new SqlConnection(conn);

        public List<PhongBan> phongBanList = new List<PhongBan>();
        public List<NhanVien> nhanVienList = new List<NhanVien>();

        public ConnectDB()
        {
            XuatDSNhanVien();
            XuatDSPhongBan();
        }
        public void XuatDSPhongBan()
        {
            SqlDataAdapter da = new SqlDataAdapter("select * from PhongBan",conn2);
            DataTable dt = new DataTable();
            da.Fill(dt);
            foreach (DataRow dr in dt.Rows)
            {
                var phong = new PhongBan();
                phong.maPB = int.Parse(dr["MaPB"].ToString());
                phong.tenPB = dr["TenPB"].ToString();
                phongBanList.Add(phong);
            }
        }
        public int CountNV(int id)
        {
            SqlDataAdapter da = new SqlDataAdapter("select count(*) AS SOLUONG from NhanVien where MaPB=" + id, conn2);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                return Convert.ToInt32(dt.Rows[0]["SoLuong"]);
            }
            return 0;
        }
        public void XuatDSNhanVien()
        {
            SqlDataAdapter da = new SqlDataAdapter("select * from NhanVien", conn2);
            DataTable dt = new DataTable();
            da.Fill(dt);
            foreach (DataRow dr in dt.Rows)
            {
                var nv = new NhanVien();
                nv.id = int.Parse(dr["MaNV"].ToString());
                nv.hoTen= dr["HoTen"].ToString();
                nv.gioiTinh = dr["GioiTinh"].ToString();
                nv.thanhPho = dr["ThanhPho"].ToString();
                nhanVienList.Add(nv);
            }
        }
    }
}