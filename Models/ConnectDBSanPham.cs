using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using DoNhatTruong_2001207208_Tuan5.Models;

namespace DoNhatTruong_2001207208_Tuan5.Models
{
    public class ConnectDBSanPham
    {
        static string conn = "Data Source=DESKTOP-6PB1IU4;database=QL_DTDDL1; User ID = sa; Password = 123";
        SqlConnection conn2 = new SqlConnection(conn);

        public List<Loai> ListLoai = new List<Loai>();
        public List<SanPham> ListSP = new List<SanPham>();
        public  ConnectDBSanPham()
        {
            XuatSanPham();
            XuatLoai();
        }
        public void XuatLoai()
        {
            SqlDataAdapter da = new SqlDataAdapter("select * from Loai",conn2);
            DataTable dataTable = new DataTable();
            da.Fill(dataTable);
            foreach (DataRow dr in dataTable.Rows)
            {
                Loai loai = new Loai();
                loai.maLoai = int.Parse(dr["MaLoai"].ToString());
                loai.tenLoai = dr["TenLoai"].ToString();
                ListLoai.Add(loai);
            }
        }
        public void XuatSanPham()
        {
            SqlDataAdapter da = new SqlDataAdapter("select * from SanPham", conn2);
            DataTable dataTable = new DataTable();
            da.Fill(dataTable);
            foreach(DataRow dr in dataTable.Rows)
            {
                SanPham s = new SanPham();
                s.maSP = int.Parse(dr["MaSP"].ToString());
                s.tenSP = dr["TenSP"].ToString();
                s.duongDan = dr["Duongdan"].ToString();
                s.gia = float.Parse(dr["Gia"].ToString());
                s.moTa = dr["Mota"].ToString();
                s.maLoai = int.Parse(dr["Maloai"].ToString());
                ListSP.Add(s);
            }
        }
    }
}