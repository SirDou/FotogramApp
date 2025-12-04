using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using FotogramApp.Filters;
using FotogramApp.Models;
using FotogramApp.Models.Entity;
using FotogramApp.ViewModels;

namespace FotogramApp.Controllers
{
    public class KullaniciController : Controller
    {

        FotogramDbEntities db = new FotogramDbEntities();

        [HttpGet]
        public ActionResult KayitOl()
        {
            Session.Clear();
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult KayitOl(Kullanici kullanici)
        {
            var user = db.Kullanici.FirstOrDefault(x => x.Username == kullanici.Username);
            if(user == null)
            {
                var kllnc = kullanici;

                kllnc.PpPath = "~/Image/pp190740786.png";

                db.Kullanici.Add(kllnc);
                db.SaveChanges();
                return RedirectToAction("GirisYap");
            }
            else
            {
                ViewBag.RegisterError = "Bu kullanıcı adı kullanılıyor.";
                return View(kullanici);
            }
            
        }

        [HttpGet]
        public ActionResult GirisYap()
        {
            Session.Clear();
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult GirisYap(Kullanici kullanici)
        {
            var user = db.Kullanici.FirstOrDefault(x => x.Username == kullanici.Username && x.Sifre == kullanici.Sifre);
            Session["user"] = user;
            if (user != null)
            {
                return RedirectToAction("Anasayfa", "Home");
            }
            else
            {
                ViewBag.LoginError = "Kullanıcı adı veya şifre hatalı!";
                return View(kullanici);
            }
            
        }

        [AuthFilter]
        public ActionResult CikisYap()
        {
            Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        [HttpGet, AuthFilter]
        public ActionResult ProfilDuzenle()
        {
            var user = Session["user"] as Kullanici;
            return View(user);
        }

        [HttpPost, ValidateAntiForgeryToken, AuthFilter]
        public ActionResult ProfilDuzenle(Kullanici kullanici)
        {
            var userr = Session["user"] as Kullanici;
            var kullaniliyorMu = db.Kullanici.FirstOrDefault(x => x.Username == kullanici.Username);
            if (kullaniliyorMu == null)
            {
                var user = db.Kullanici.Find(kullanici.Id);

                if (Session["user"] != null)
                {
                    user.Username = kullanici.Username;
                    user.Sifre = kullanici.Sifre;
                    user.Ad = kullanici.Ad;
                    user.Soyad = kullanici.Soyad;
                    user.Bio = kullanici.Bio;
                    string dosyaAdi = null;

                    try
                    {
                        dosyaAdi = kullanici.ImageFile.FileName;
                        string fileName = Path.GetFileNameWithoutExtension(kullanici.ImageFile.FileName);
                        string extension = Path.GetExtension(kullanici.ImageFile.FileName);
                        fileName = fileName + DateTime.Now.ToString("yymmssfff") + extension;
                        user.PpPath = "~/Image/" + fileName;
                        fileName = Path.Combine(Server.MapPath("~/Image/"), fileName);
                        kullanici.ImageFile.SaveAs(fileName);
                    }
                    catch (Exception ex)
                    {
                        if (dosyaAdi != null)
                        {
                            string fileName = Path.GetFileNameWithoutExtension(kullanici.ImageFile.FileName);
                            string extension = Path.GetExtension(kullanici.ImageFile.FileName);
                            fileName = fileName + DateTime.Now.ToString("yymmssfff") + extension;
                            user.PpPath = "~/Image/" + fileName;
                            fileName = Path.Combine(Server.MapPath("~/Image/"), fileName);
                            kullanici.ImageFile.SaveAs(fileName);
                        }
                    }

                    //string fileName = Path.GetFileNameWithoutExtension(kullanici.ImageFile.FileName);
                    //string extension = Path.GetExtension(kullanici.ImageFile.FileName);
                    //fileName = fileName + DateTime.Now.ToString("yymmssfff") + extension;
                    //user.PpPath = "~/Image/" + fileName;
                    //fileName = Path.Combine(Server.MapPath("~/Image/"), fileName);
                    //kullanici.ImageFile.SaveAs(fileName);


                    db.SaveChanges();
                    ModelState.Clear();
                    Session.Clear();
                    Session["user"] = user;
                    return RedirectToAction("Profil");
                }
                else
                {
                    return View(kullanici);
                }
            }
            else if(kullaniliyorMu.Id == userr.Id)
            {
                var user = db.Kullanici.Find(kullanici.Id);

                if (Session["user"] != null)
                {
                    user.Username = kullanici.Username;
                    user.Sifre = kullanici.Sifre;
                    user.Ad = kullanici.Ad;
                    user.Soyad = kullanici.Soyad;
                    user.Bio = kullanici.Bio;
                    string dosyaAdi = null;

                    try
                    {
                        dosyaAdi = kullanici.ImageFile.FileName;
                        string fileName = Path.GetFileNameWithoutExtension(kullanici.ImageFile.FileName);
                        string extension = Path.GetExtension(kullanici.ImageFile.FileName);
                        fileName = fileName + DateTime.Now.ToString("yymmssfff") + extension;
                        user.PpPath = "~/Image/" + fileName;
                        fileName = Path.Combine(Server.MapPath("~/Image/"), fileName);
                        kullanici.ImageFile.SaveAs(fileName);
                    }
                    catch (Exception ex)
                    {
                        if (dosyaAdi != null)
                        {
                            string fileName = Path.GetFileNameWithoutExtension(kullanici.ImageFile.FileName);
                            string extension = Path.GetExtension(kullanici.ImageFile.FileName);
                            fileName = fileName + DateTime.Now.ToString("yymmssfff") + extension;
                            user.PpPath = "~/Image/" + fileName;
                            fileName = Path.Combine(Server.MapPath("~/Image/"), fileName);
                            kullanici.ImageFile.SaveAs(fileName);
                        }
                    }

                    //string fileName = Path.GetFileNameWithoutExtension(kullanici.ImageFile.FileName);
                    //string extension = Path.GetExtension(kullanici.ImageFile.FileName);
                    //fileName = fileName + DateTime.Now.ToString("yymmssfff") + extension;
                    //user.PpPath = "~/Image/" + fileName;
                    //fileName = Path.Combine(Server.MapPath("~/Image/"), fileName);
                    //kullanici.ImageFile.SaveAs(fileName);


                    db.SaveChanges();
                    ModelState.Clear();
                    Session.Clear();
                    Session["user"] = user;
                    return RedirectToAction("Profil");
                }
                else
                {
                    return View(kullanici);
                }
            }
            else
            {
                TempData["usernameError"] = "Bu Kullanıcı Adı Kullanılıyor.";
                return RedirectToAction("ProfilDuzenle");
            }
            
            
        }

        [AuthFilter]
        public ActionResult Profil()
        {
            AnasayfaViewModel model = new AnasayfaViewModel();
            var user = Session["user"] as Kullanici;
            List<Fotograf> fotograflar = new List<Fotograf>();
            var fotolar = db.Fotograf.Where(x => x.Kullanici.Id == user.Id).OrderByDescending(x => x.Zamani).ToList();
            foreach (var foto in fotolar)
            {

                fotograflar.Add(foto);
            }
            //List<Yorum> yorumlar = new List<Yorum>();
            //List<Begeni> begeniler = new List<Begeni>();
            //foreach (var foto in fotograflar)
            //{
            //    //fotoğraf yüklemede açıklama alanı zorunlu olacak ve fotoğrafın yorumu olarak kaydedilecek.

            //    yorumlar.Add(db.Yorum.First(x => x.FotografId == foto.Id));
            //    begeniler.Add(db.Begeni.FirstOrDefault(x => x.FotografId == foto.Id));
            //}

            model.Fotograflar = fotograflar;
            //model.Yorumlar = yorumlar;
            //model.Begeniler = begeniler;

            return View(model);
        }

        [HttpGet, AuthFilter]
        public ActionResult FotografYukle()
        {
            return View();
        }

        [HttpPost, ValidateAntiForgeryToken, AuthFilter]
        public ActionResult FotografYukle(Fotograf fotograf)
        {
            var user = Session["user"] as Kullanici;
            fotograf.KullaniciId = user.Id;
            fotograf.Zamani = DateTime.Now;

            string fileName = Path.GetFileNameWithoutExtension(fotograf.ImageFile.FileName);
            string extension = Path.GetExtension(fotograf.ImageFile.FileName);
            fileName = fileName + DateTime.Now.ToString("yymmssfff") + extension;
            fotograf.FotoPath = "~/Image/" + fileName;
            fileName = Path.Combine(Server.MapPath("~/Image/"), fileName);
            fotograf.ImageFile.SaveAs(fileName);

            db.Fotograf.Add(fotograf);
            db.SaveChanges();
            ModelState.Clear();
            return RedirectToAction("Profil");
        }

        [AuthFilter]
        public ActionResult Takip(int? id)
        {
            var model = db.Takip.Where(m => m.TakipEdenKullaniciId == id).OrderByDescending(x => x.Id).ToList();
            List<Kullanici> takipEdilenler = new List<Kullanici>();
            foreach(var takibimiz in model)
            {
                var kull = db.Kullanici.FirstOrDefault(m => m.Id == takibimiz.TakipEdilenKullaniciId);
                takipEdilenler.Add(kull);
            }
            return PartialView("_PartialTakipModal", takipEdilenler);
        }

        [AuthFilter]
        public ActionResult Takipci(int? id)
        {
            var model = db.Takip.Where(m => m.TakipEdilenKullaniciId == id).OrderByDescending(x => x.Id).ToList();
            List<Kullanici> takipEdenler = new List<Kullanici>();
            foreach(var takipler in model)
            {
                var kull = db.Kullanici.FirstOrDefault(m => m.Id == takipler.TakipEdenKullaniciId);
                takipEdenler.Add(kull);
            }
            return PartialView("_PartialTakipciModal", takipEdenler);
        }


        [AuthFilter]
        public ActionResult ProfileGit(int? id)
        {
            var user = Session["user"] as Kullanici;
            if(user.Id == id)
            {
                return RedirectToAction("Profil");
            }
            else
            {
                AnasayfaViewModel model = new AnasayfaViewModel();
                List<Fotograf> fotograflar = new List<Fotograf>();
                var fotolar = db.Fotograf.Where(x => x.Kullanici.Id == id).OrderByDescending(x => x.Zamani).ToList();
                var kulln = db.Kullanici.Find(id);
                foreach (var foto in fotolar)
                {
                    fotograflar.Add(foto);
                }
                model.Fotograflar = fotograflar;
                model.Kullanici = kulln;
                return View(model);
            }
        }

        [AuthFilter]
        public ActionResult TakipEt(int? id)
        {
            var user = Session["user"] as Kullanici;
            if(id != user.Id)
            {
                Takip takip = new Takip();
                takip.TakipEdenKullaniciId = user.Id;
                takip.TakipEdilenKullaniciId = id;
                var kull = db.Kullanici.Find(id);
                db.Takip.Add(takip);
                db.SaveChanges();
                return RedirectToAction("ProfileGit", kull);
            }
            else
            {
                return View("NotFound");
            }
            
        }

        [AuthFilter]
        public ActionResult TakibiBirak(int? id)
        {
            var user = Session["user"] as Kullanici;
            if(id != user.Id)
            {
                var takip = db.Takip.FirstOrDefault(x => x.TakipEdenKullaniciId == user.Id && x.TakipEdilenKullaniciId == id);
                var kull = db.Kullanici.Find(id);
                db.Takip.Remove(takip);
                db.SaveChanges();
                return RedirectToAction("ProfileGit", kull);
            }
            else
            {
                return View("NotFound");
            }
            
        }


        
        //public JsonResult KullaniciAra(string term)
        //{

        //    var result = db.Kullanici.Where(x => x.Username.Contains(term))
        //        .Select(s => new UserAutoComplete { Name = s.Username, Value = s.Username })
        //        .Union(db.Kullanici.Where(x => x.Ad.Contains(term))
        //        .Select(s => new UserAutoComplete { Name = s.Ad, Value = s.Ad }))
        //        .ToList();

        //    return Json(result, JsonRequestBehavior.AllowGet);

        //    IEnumerable<Kullanici> list = db.Kullanici.Where(x => x.Username.StartsWith(term));
        //    var autoSearchList = from c in list
        //                         select new
        //                         {
        //                             id = c.Id,
        //                             value = c.Username
        //                         };
        //    return Json(autoSearchList, JsonRequestBehavior.AllowGet);
        //}

        
        [AuthFilter]
        public ActionResult KullaniciAra(string search)
        {
            List<Kullanici> kullanicilar = new List<Kullanici>();
            if(search == "")
            {
                return PartialView("_PartialAramaModal", kullanicilar);
            }
            else
            {
                kullanicilar = db.Kullanici.Where(x => x.Username.Contains(search) || x.Ad.Contains(search) || x.Soyad.Contains(search)).ToList();
                //var kullanicilar = db.Kullanici.Where(x => x.Username.Contains(search)).ToList();
                return PartialView("_PartialAramaModal", kullanicilar);
            }
            
        }

        [AuthFilter]
        public ActionResult HesabiSil(int? id)
        {
            FotogramDbEntities db = new FotogramDbEntities();
            var silinecekKisi = db.Kullanici.Find(id);
            var silinecekBegeniler = db.Begeni.Where(x => x.Kullanici.Id == silinecekKisi.Id).ToList();
            var silinecekYorumlar = db.Yorum.Where(x => x.Kullanici.Id == silinecekKisi.Id).ToList();
            var silinecekFotolar = db.Fotograf.Where(x => x.Kullanici.Id == silinecekKisi.Id).ToList();
            var silinecekTakip = db.Takip.Where(x => x.TakipEdenKullaniciId == silinecekKisi.Id).ToList();
            var silinecekTakipci = db.Takip.Where(x => x.TakipEdilenKullaniciId == silinecekKisi.Id).ToList();
            foreach(var begeni in silinecekBegeniler)
            {
                db.Begeni.Remove(begeni);
            }
            foreach(var yorum in silinecekYorumlar)
            {
                db.Yorum.Remove(yorum);
            }
            foreach(var foto in silinecekFotolar)
            {
                db.Fotograf.Remove(foto);
            }
            foreach(var takip in silinecekTakip)
            {
                db.Takip.Remove(takip);
            }
            foreach(var takipci in silinecekTakipci)
            {
                db.Takip.Remove(takipci);
            }
            db.Kullanici.Remove(silinecekKisi);
            db.SaveChanges();
            Session.Clear();
            return RedirectToAction("Index", "Home");
        }

    }
}