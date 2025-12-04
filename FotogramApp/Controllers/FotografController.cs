using FotogramApp.Filters;
using FotogramApp.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace FotogramApp.Controllers
{
    public class FotografController : Controller
    {

        FotogramDbEntities db = new FotogramDbEntities();

        [AuthFilter]
        public ActionResult FotoGoster(int? id)
        {
            var foto = db.Fotograf.Find(id);
            return PartialView("_PartialFotoViewer", foto);
        }

        [HttpGet, AuthFilter]
        public ActionResult FotografDuzenle(int id)
        {
            var user = Session["user"] as Kullanici;
            var fotograf = db.Fotograf.Find(id);
            if(fotograf.Kullanici.Id == user.Id)
            {
                return View(fotograf);
            }
            else
            {
                return View("NotFound");
            }
            
        }

        [HttpPost, ValidateAntiForgeryToken, AuthFilter]
        public ActionResult FotografDuzenle(Fotograf duzenlenmisFoto)
        {
            var duzenlenecek = db.Fotograf.Find(duzenlenmisFoto.Id);
            duzenlenecek.Aciklamasi = duzenlenmisFoto.Aciklamasi;
            duzenlenecek.Yeri = duzenlenmisFoto.Yeri;

            db.SaveChanges();
            return RedirectToAction("Profil", "Kullanici");
        }

        [AuthFilter]
        public ActionResult FotografSil(int id)
        {
            var user = Session["user"] as Kullanici;
            var silinecek = db.Fotograf.Find(id);
            if(silinecek.Kullanici.Id == user.Id)
            {
                var silinecekBegeniler = db.Begeni.Where(x => x.FotografId == silinecek.Id);
                var silinecekYorumlar = db.Yorum.Where(x => x.FotografId == silinecek.Id);
                foreach (var begeniler in silinecekBegeniler)
                {
                    db.Begeni.Remove(begeniler);
                }
                foreach (var yorumlar in silinecekYorumlar)
                {
                    db.Yorum.Remove(yorumlar);
                }
                db.Fotograf.Remove(silinecek);
                db.SaveChanges();
                return RedirectToAction("Profil", "Kullanici");
            }
            else
            {
                return View("NotFound");
            }
            
        }

        [AuthFilter]
        public ActionResult Begendiklerim()
        {
            var user = Session["user"] as Kullanici;
            var begendiklerim = db.Begeni.Where(x => x.Kullanici.Id == user.Id).ToList();
            List<Fotograf> begenilerim = new List<Fotograf>();
            foreach(var fotos in begendiklerim)
            {
                var foto = db.Fotograf.Where(x => x.Id == fotos.Fotograf.Id).OrderByDescending(x => x.Zamani).ToList();
                foreach(var photo in foto)
                {
                    begenilerim.Add(photo);
                }
                    
            }

            return View(begenilerim);
        }
    }
}