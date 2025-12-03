using MVC_CV_Proje.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MVC_CV_Proje.Repositories;

namespace MVC_CV_Proje.Controllers
{
    public class YetenekController : Controller
    {
        // GET: Yetenek
        GenericRepository<TblYetenekler> repo = new GenericRepository<TblYetenekler>();
        public ActionResult Index()
        {
            var yetenekler = repo.list();
            return View(yetenekler);
        }
        [HttpGet]
        public ActionResult YetenekEkle()
        {
            return View();
        }
        [HttpPost]
        public ActionResult YetenekEkle(TblYetenekler p)
        {
            repo.TAdd(p);
            return RedirectToAction("Index");
        }
        public ActionResult YetenekSil(int id)
        {
            var deger = repo.bul(x => x.ID == id);
            repo.TDelete(deger);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public ActionResult YetenekDuzenle(int id)
        {
            var deger = repo.bul(x => x.ID == id);
            return View(deger);
        }
        [HttpPost]
        public ActionResult YetenekDuzenle(TblYetenekler p)
        {
            var deger = repo.bul(x => x.ID == p.ID);
            deger.Yetenek = p.Yetenek;
            deger.Derece=p.Derece;
            repo.TUpdate(deger);
            return RedirectToAction("Index");
        }
    }
}