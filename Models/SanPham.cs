using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DoNhatTruong_2001207208_Tuan5.Models
{
    public class SanPham
    {
        public int maSP {  get; set; }
        public string tenSP { get; set; }
        public string duongDan { get; set; }
        public float gia {  get; set; }
        public string moTa { get; set; }
        public int  maLoai { get; set; }
    }
}