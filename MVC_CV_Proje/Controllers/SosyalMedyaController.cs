using MVC_CV_Proje.Models.Entity;
using MVC_CV_Proje.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MVC_CV_Proje.Controllers
{
    public class SosyalMedyaController : Controller
    {
        // GET: SosyalMedya
        GenericRepository<TblSosyalMedya> repo = new GenericRepository<TblSosyalMedya> ();
        public ActionResult Index()
        {
            var deger = repo.list();
            return View(deger);
        }
        [HttpGet]
        public ActionResult Ekle()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Ekle(TblSosyalMedya p)
        {
            repo.TAdd(p);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public ActionResult SosyalGetir(int id)
        {
            var deger = repo.bul(x => x.ID == id);
            return View(deger);
        }
        [HttpPost]
        public ActionResult SosyalGetir(TblSosyalMedya p)
        {
            var deger = repo.bul(x => x.ID == p.ID);
            deger.Ad=p.Ad;
            deger.Link=p.Link;
            deger.ikon=p.ikon;
            deger.Durum = true;
            repo.TUpdate(deger);
            return RedirectToAction("Index");
        }
        public ActionResult Sil(int id)
        {
            var deger = repo.bul(x=>x.ID==id);
            deger.Durum = false;
            repo.TUpdate(deger);
            return RedirectToAction("Index");
        }
    }
}