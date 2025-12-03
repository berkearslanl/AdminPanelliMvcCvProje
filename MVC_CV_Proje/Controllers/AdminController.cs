using MVC_CV_Proje.Models.Entity;
using MVC_CV_Proje.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MVC_CV_Proje.Controllers
{
    public class AdminController : Controller
    {
        // GET: Admin
        GenericRepository<TblAdmin> repo = new GenericRepository<TblAdmin>();
        public ActionResult Index()
        {
            var deger = repo.list();
            return View(deger);
        }

        [HttpGet]
        public ActionResult KullaniciEkle()
        {
            return View();
        }
        [HttpPost]
        public ActionResult KullaniciEkle(TblAdmin p)
        {
            repo.TAdd(p);
            return RedirectToAction("Index");
        }
        //deneyim silme
        public ActionResult KullaniciSil(int id)
        {
            TblAdmin t = repo.bul(x => x.ID == id);
            repo.TDelete(t);
            return RedirectToAction("Index");
        }
        //deneyim güncelle
        [HttpGet]
        public ActionResult KullaniciDuzenle(int id)
        {
            TblAdmin t = repo.bul(x => x.ID == id);
            return View(t);
        }
        [HttpPost]
        public ActionResult KullaniciDuzenle(TblAdmin p)
        {
            TblAdmin t = repo.bul(x => x.ID == p.ID);
            t.KullaniciAdi = p.KullaniciAdi;
            t.Sifre = p.Sifre;
            repo.TUpdate(t);
            return RedirectToAction("Index");
        }
    }

}