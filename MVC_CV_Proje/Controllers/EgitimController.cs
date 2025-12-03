using MVC_CV_Proje.Models.Entity;
using MVC_CV_Proje.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MVC_CV_Proje.Controllers
{
    public class EgitimController : Controller
    {
        // GET: Egitim
        GenericRepository<TblEgitimler> repo = new GenericRepository<TblEgitimler>();
        public ActionResult Index()
        {
            var egitim = repo.list();
            return View(egitim);
        }
        [HttpGet]
        public ActionResult EgitimEkle()
        {
            return View();
        }
        [HttpPost]
        public ActionResult EgitimEkle(TblEgitimler p)
        {
            if (!ModelState.IsValid)
            {
                return View("EgitimEkle");
            }
            repo.TAdd(p);
            return RedirectToAction("Index");
        }
        public ActionResult EgitimSil(int id)
        {
            var deger = repo.bul(x=>x.ID==id);
            repo.TDelete(deger);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public ActionResult EgitimDuzenle(int id)
        {
            var deger = repo.bul(x => x.ID == id);
            return View(deger);
        }
        [HttpPost]
        public ActionResult EgitimDuzenle(TblEgitimler p)
        {
            if (!ModelState.IsValid)
            {
                return View("EgitimDuzenle");
            }
            var deger = repo.bul(x => x.ID == p.ID);
            deger.Baslik = p.Baslik;
            deger.AltBaslik1 = p.AltBaslik1;
            deger.AltBaslik2 = p.AltBaslik2;
            deger.Tarih = p.Tarih;
            deger.GNO = p.GNO;
            repo.TUpdate(deger);
            return RedirectToAction("Index");
        }
    }
}