using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using TX1_1.Models;
namespace TX1_1.Controllers
{
    public class QuanlyNhanvienController : Controller
    {
        List<Nhanvien> danhsach = new List<Nhanvien>();
        public QuanlyNhanvienController()
        {
            danhsach.Add(new Nhanvien { manv = "Nv01", hoten = "Nguyen Van Anh", diachi = "Ha Noi", songaylam = 15, luongngay = 200_000 });
            danhsach.Add(new Nhanvien { manv = "Nv02", hoten = "Le Thu Ha", diachi = "Hai Phong", songaylam = 27, luongngay = 250_000 });
            danhsach.Add(new Nhanvien { manv = "Nv03", hoten = "Nguyen Van Hoang", diachi = "Ha Noi", songaylam = 18, luongngay = 250_000 });
            danhsach.Add(new Nhanvien { manv = "Nv04", hoten = "Tran Thu Huong", diachi = "Hai Phong", songaylam = 25, luongngay = 190_000 });
            danhsach.Add(new Nhanvien { manv = "Nv05", hoten = "Ngo Phuong Thao", diachi = "Quang Ninh", songaylam = 20, luongngay = 180_000 });
        }
     

        // GET: QuanlyNhanvien
        public ActionResult Index()
        {
            var ds1 = danhsach.Where(x => x.songaylam < 20).ToList();
            var ds2 = danhsach.Where(x => x.luongngay > 190_000).ToList();

            // gửi 2 danh sách sang view bằng viewbag
            ViewBag.DS1 = ds1;
            ViewBag.DS2 = ds2;

            return View();
        }

        [HttpGet]
        public ActionResult Nhap()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Nhap(Nhanvien nv)
        {
            return View("Xuat", nv);
        }

    }
}