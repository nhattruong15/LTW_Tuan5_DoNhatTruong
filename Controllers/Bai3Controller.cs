using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DoNhatTruong_2001207208_Tuan5.Models;
namespace DoNhatTruong_2001207208_Tuan5.Controllers
{
    public class Bai3Controller : Controller
    {
        ConnectDBSanPham cn = new ConnectDBSanPham();
        // GET: Bai3
        public ActionResult Index()
        {
            List<Loai> sp = cn.ListLoai;
            return View(sp);
        }
        public ActionResult SanPham()
        {

            List<SanPham> sanpham = cn.ListSP;
            return View(sanpham);
        }
        public ActionResult SanPhamTheoLoai(int id)
        {
            var sanpham = cn.ListSP.Where(x =>x.maLoai == id).ToList();
            var loai = cn.ListLoai.FirstOrDefault(x =>x.maLoai == id);
            return View(sanpham);
        }
        public ActionResult TimKiemSanPham(string searchString)
        {

            var sanpham = cn.ListSP;

            if (!String.IsNullOrEmpty(searchString))
            {
                sanpham = sanpham
                    .Where(sp => sp.tenSP.ToLower().Contains(searchString.ToLower()))
                    .ToList();
            }

            return View(sanpham);
        }


    }
}