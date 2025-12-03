using MVC_CV_Proje.Models.Entity;
using MVC_CV_Proje.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MVC_CV_Proje.Controllers
{
    public class DeneyimController : Controller
    {
        // GET: Deneyim
        DeneyimRepository repo = new DeneyimRepository();
        //listeleme
        public ActionResult Index()
        {
            var deneyimler = repo.list();
            return View(deneyimler);
        }
        //ekleme
        [HttpGet]
        public ActionResult DeneyimEkle()
        {
            return View();
        }
        [HttpPost]
        public ActionResult DeneyimEkle(TblDeneyimler p)
        {
            repo.TAdd(p);
            return RedirectToAction("Index");
        }
        //deneyim silme
        public ActionResult DeneyimSil(int id)
        {
            TblDeneyimler t = repo.bul(x=>x.ID==id);
            repo.TDelete(t);
            return RedirectToAction("Index");
        }
        //deneyim güncelle
        [HttpGet]
        public ActionResult DeneyimGetir(int id)
        {
            TblDeneyimler t = repo.bul(x => x.ID == id);
            return View(t);
        }
        [HttpPost]
        public ActionResult DeneyimGetir(TblDeneyimler p)
        {
            TblDeneyimler t = repo.bul(x => x.ID == p.ID);
            t.Baslik = p.Baslik;
            t.AltBaslik = p.AltBaslik;
            t.Aciklama = p.Aciklama;
            t.Tarih=p.Tarih;
            repo.TUpdate(t);
            return RedirectToAction("Index");
        }
    }
}