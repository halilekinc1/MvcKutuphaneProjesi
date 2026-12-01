using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MvcKutuphane.Models.Entity;

namespace MvcKutuphane.Controllers
{
    [Authorize(Roles = "Admin")]
    public class istatistikController : Controller
    {
        // GET: istatistik
        DB_LIBRARYEntities db = new DB_LIBRARYEntities();
        public ActionResult Index()
        {
            var deger1 = db.TBLUYELER.Count();
            var deger2 = db.TBLKITAP.Count();
            var deger3 = db.TBLKITAP.Where(x => x.DURUM == false).Count();
            var deger4 = db.TBLCEZALAR.Sum(x => x.PARA);
            ViewBag.dgr1 = deger1;
            ViewBag.dgr2 = deger2;
            ViewBag.dgr3 = deger3;
            ViewBag.dgr4 = deger4;
            return View();
        }
        public ActionResult Hava()
        {
            return View();
        }
        public ActionResult HavaKart()
        {
            return View();
        }
        public ActionResult Galeri()
        {
            return View();
        }
        private static readonly Dictionary<string, string[]> AllowedImages = new Dictionary<string, string[]>
        {
            { ".jpg", new[] { "image/jpeg" } },
            { ".jpeg", new[] { "image/jpeg" } },
            { ".png", new[] { "image/png" } },
            { ".gif", new[] { "image/gif" } }
        };
        private const int MaxUploadBytes = 2 * 1024 * 1024;

        private static bool HasValidImageSignature(Stream s, string ext)
        {
            var h = new byte[8];
            int n = s.Read(h, 0, h.Length);
            s.Position = 0;
            if (n < 4) return false;
            if (ext == ".png") return h[0] == 0x89 && h[1] == 0x50 && h[2] == 0x4E && h[3] == 0x47;
            if (ext == ".gif") return h[0] == 0x47 && h[1] == 0x49 && h[2] == 0x46 && h[3] == 0x38;
            return h[0] == 0xFF && h[1] == 0xD8 && h[2] == 0xFF;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult resimyukle(HttpPostedFileBase dosya)
        {
            if (dosya == null || dosya.ContentLength <= 0 || dosya.ContentLength > MaxUploadBytes)
                return new HttpStatusCodeResult(400, "Invalid file size (max 2 MB).");

            string ext = Path.GetExtension(dosya.FileName ?? "").ToLowerInvariant();
            string[] mimes;
            if (!AllowedImages.TryGetValue(ext, out mimes) || !mimes.Contains(dosya.ContentType) || !HasValidImageSignature(dosya.InputStream, ext))
                return new HttpStatusCodeResult(400, "Only JPG, PNG and GIF images are allowed.");

            string dosyayolu = Path.Combine(Server.MapPath("~/web2/resimler/"), Guid.NewGuid().ToString("N") + ext);
            dosya.SaveAs(dosyayolu);
            return RedirectToAction("Galeri");
        }
        public ActionResult LinqKart()
        {
            var deger1 = db.TBLKITAP.Count();
            var deger2 = db.TBLUYELER.Count();
            var deger3 = db.TBLCEZALAR.Sum(x => x.PARA);
            var deger4 = db.TBLKITAP.Where(x => x.DURUM == false).Count();
            var deger5 = db.TBLKATEGORI.Count();
            //var deger8 = db.EnFazlaKitapYazar().FirstOrDefault();
            var deger9 = db.TBLKITAP.GroupBy(x => x.YAYINEVI).OrderByDescending(z => z.Count()).Select(y => new { y.Key }).FirstOrDefault();
            var deger11 = db.TBLILETISIM.Count();

            ViewBag.dgr1 = deger1;
            ViewBag.dgr2 = deger2;
            ViewBag.dgr3 = deger3;
            ViewBag.dgr4 = deger4;
            ViewBag.dgr5 = deger5;
            //ViewBag.dgr8 = deger8;
            ViewBag.dgr9 = deger9;
            ViewBag.dgr11 = deger11;

            return View();
        }
    }
}
