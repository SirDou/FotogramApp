using FotogramApp.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FotogramApp.ViewModels
{
    public class AnasayfaViewModel
    {
        public List<Begeni> Begeniler { get; set; }
        public List<Yorum> Yorumlar { get; set; }
        public List<Fotograf> Fotograflar { get; set; }
        //public List<Kullanici> Kullanicilar { get; set; }
        public Kullanici Kullanici { get; set; }
        public List<Takip> Takipler { get; set; }
    }
}