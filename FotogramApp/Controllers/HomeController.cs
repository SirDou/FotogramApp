using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using FotogramApp.Filters;
using FotogramApp.Models.Entity;
using FotogramApp.ViewModels;

namespace FotogramApp.Controllers
{
    public class HomeController : Controller
    {
        FotogramDbEntities db = new FotogramDbEntities();

        public ActionResult Index()
        {
            Session.Clear();
            return View();
        }

        [AuthFilter]
        public ActionResult Anasayfa()
        {
            AnasayfaViewModel model = new AnasayfaViewModel();
            var user = Session["user"] as Kullanici;
            var followers = db.Takip.Where(x => x.TakipEdenKullaniciId == user.Id).ToList();
            List<Fotograf> fotograflar = new List<Fotograf>();

            foreach (var follow in followers)
            {
                var takipci = db.Fotograf.Where(x => x.KullaniciId == follow.TakipEdilenKullaniciId).OrderByDescending(m => m.Zamani).ToList();
                foreach (var takip in takipci)
                {
                    fotograflar.Add(takip);
                }

            }
            var fotolarim = db.Fotograf.Where(x => x.Kullanici.Id == user.Id).OrderByDescending(x => x.Zamani).ToList();
            foreach(var fotom in fotolarim)
            {
                fotograflar.Add(fotom);
            }

            model.Fotograflar = fotograflar;

            return View(model);
        }

        public ActionResult NotFound()
        {
            return View();
        }

        [AuthFilter]
        public ActionResult Hakkimizda()
        {
            return View();
        }

        [AuthFilter]
        public ActionResult Kesfet()
        {

            var user = Session["user"] as Kullanici;
            var followers = db.Takip.Where(x => x.TakipEdenKullaniciId == user.Id).ToList();
            List<Fotograf> fotograflar = new List<Fotograf>();
            List<Fotograf> kesfetFoto = new List<Fotograf>();
            foreach (var follow in followers)
            {
                var takipci = db.Fotograf.Where(x => x.KullaniciId == follow.TakipEdilenKullaniciId).OrderByDescending(m => m.Zamani).ToList();
                foreach (var takip in takipci)
                {
                    fotograflar.Add(takip);
                }
                var fotolarim = db.Fotograf.Where(x => x.Kullanici.Id == user.Id).ToList();
                foreach(var fotom in fotolarim)
                {
                    fotograflar.Add(fotom);
                }
                List<int> fotolarId = fotograflar.Select(x => x.Id).ToList();
                var takipEdilmeyenlerinFotolari = db.Fotograf.Where(x => !fotolarId.Contains(x.Id));
                kesfetFoto = takipEdilmeyenlerinFotolari.ToList();
            }
            if(kesfetFoto.Count == 0)
            {
                List<int> fotolarimId = db.Fotograf.Where(x => x.Kullanici.Id == user.Id).Select(x => x.Id).ToList();
                var butunFotolar = db.Fotograf.Where(x => !fotolarimId.Contains(x.Id)).ToList();
                return View(butunFotolar);
            }
            else
            {
                return View(kesfetFoto);
            }
            

        }
    }
}