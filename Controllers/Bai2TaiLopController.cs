using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DoNhatTruong_2001207208_Tuan5.Models;
namespace DoNhatTruong_2001207208_Tuan5.Controllers
{
    public class Bai2TaiLopController : Controller
    {
        ConnectDB cn = new ConnectDB();
        // GET: Bai2TaiLop
        public ActionResult Index()
        {
            List<PhongBan> list = cn.phongBanList;
            
            return View(list);
        }
        public ActionResult GetID(int id)
        {
            PhongBan pb = cn.phongBanList.FirstOrDefault(x =>x.maPB == id);
            ViewBag.SoluongNV = cn.CountNV(id);
            return View(pb);
        }
        public ActionResult ListNhanVien()
        {
            List<NhanVien> listnv = cn.nhanVienList;
            return View(listnv);
        }
    }
}