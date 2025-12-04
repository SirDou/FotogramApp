using FotogramApp.Filters;
using FotogramApp.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace FotogramApp.Controllers
{
    public class YorumController : Controller
    {
        FotogramDbEntities db = new FotogramDbEntities();

        [AuthFilter]
        public ActionResult YorumListe(int? id)
        {
            var yorumlar = db.Yorum.Where(m => m.FotografId == id).OrderBy(x => x.Zamani).ToList();
            return PartialView("_PartialYorumlarModal", yorumlar);
        }

        [HttpPost, AuthFilter]
        public ActionResult YorumGuncelle(int? id, string text)
        {
            var yorum = db.Yorum.Find(id);
            if(yorum != null)
            {
                yorum.İcerik = text;
                yorum.Zamani = DateTime.Now;
                //db.SaveChanges();
                if (db.SaveChanges() > 0)
                {
                    return Json(new { result = true }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { result = false }, JsonRequestBehavior.AllowGet);

            }

            return View();
        }

        [AuthFilter]
        public ActionResult YorumSil(int? id)
        {
            var user = Session["user"] as Kullanici;
            var yorum = db.Yorum.Find(id);
            if(yorum.Kullanici.Id == user.Id)
            {
                if (yorum != null)
                {
                    db.Yorum.Remove(yorum);
                    if (db.SaveChanges() > 0)
                    {
                        return Json(new { result = true }, JsonRequestBehavior.AllowGet);
                    }

                    return Json(new { result = false }, JsonRequestBehavior.AllowGet);
                }
            }
            
            return View("NotFound");
        }

        [HttpPost, AuthFilter]
        public ActionResult YorumEkle(string text, int? fotoid)
        {
            var user = Session["user"] as Kullanici;
            if(fotoid != null)
            {
                Yorum yeniYorum = new Yorum();
                yeniYorum.İcerik = text;
                yeniYorum.FotografId = fotoid;
                yeniYorum.KullaniciId = user.Id;
                yeniYorum.Zamani = DateTime.Now;
                db.Yorum.Add(yeniYorum);
                //db.SaveChanges();
                if (db.SaveChanges() > 0)
                {
                    return Json(new { result = true }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { result = false }, JsonRequestBehavior.AllowGet);
            }
            return View();
        }
    }
}