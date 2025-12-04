using FotogramApp.Filters;
using FotogramApp.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace FotogramApp.Controllers
{
    public class BegeniController : Controller
    {
        FotogramDbEntities db = new FotogramDbEntities();

        [AuthFilter]
        public ActionResult BegeniListe(int? id)
        {
            var begeniler = db.Begeni.Where(m => m.FotografId == id).OrderByDescending(x => x.Id).ToList();
            return PartialView("_PartialBegenenlerModal", begeniler);
        }


        [HttpPost, AuthFilter]
        public ActionResult BegenileriGetir(int?[] ids)
        {
            try
            {
                var user = Session["user"] as Kullanici;
                List<int> likedFotoIds = db.Begeni.Where(x => x.KullaniciId == user.Id && ids.Contains(x.Fotograf.Id)).Select(
                    x => x.Fotograf.Id).ToList();
                return Json(new { result = likedFotoIds });
            }
            catch(Exception ex)
            {
                return View("Anasayfa");
            }

            
        }

        [HttpPost, AuthFilter]
        public ActionResult BegenmeyiAyarla(int fotoid, bool liked)
        {
            int res = 0;
            var user = Session["user"] as Kullanici;
            var begeni = db.Begeni.FirstOrDefault(x => x.Kullanici.Id == user.Id && x.Fotograf.Id == fotoid);
            var foto = db.Fotograf.Find(fotoid);

            if(begeni != null && liked == false)
            {
                db.Begeni.Remove(begeni);
                res = db.SaveChanges();
            }
            else if(begeni == null && liked == true)
            {
                Begeni yeniBegeni = new Begeni();
                yeniBegeni.KullaniciId = user.Id;
                yeniBegeni.FotografId = foto.Id;
                db.Begeni.Add(yeniBegeni);
                res = db.SaveChanges();
            }

            return Json(new { hasError = false, errorMessage = string.Empty, result = string.Empty });
        }
    }
}