using MVC_CV_Proje.Models.Entity;
using MVC_CV_Proje.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MVC_CV_Proje.Controllers
{
    public class HakkimdaController : Controller
    {
        // GET: Hakkimda
        GenericRepository<TblHakkimda> repo = new GenericRepository<TblHakkimda>();
        [HttpGet]
        public ActionResult Index()
        {
            var deger = repo.list();
            return View(deger);
        }
        [HttpPost]
        public ActionResult Index(TblHakkimda p)
        {
            var deger = repo.bul(x => x.ID == 1);
            deger.Ad = p.Ad;
            deger.Soyad = p.Soyad;
            deger.Adres = p.Adres;
            deger.Telefon = p.Telefon;
            deger.Mail = p.Mail;
            deger.Aciklama = p.Aciklama;
            deger.Resim = p.Resim;
            repo.TUpdate(deger);
            return RedirectToAction("Index");
        }
    }
}