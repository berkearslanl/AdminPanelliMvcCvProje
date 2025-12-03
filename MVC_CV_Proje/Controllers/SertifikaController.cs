using MVC_CV_Proje.Models.Entity;
using MVC_CV_Proje.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MVC_CV_Proje.Controllers
{
    public class SertifikaController : Controller
    {
        // GET: Sertifika
        GenericRepository<TblSertifikalar> repo = new GenericRepository<TblSertifikalar>();
        public ActionResult Index()
        {
            var deger = repo.list();
            return View(deger);
        }
        [HttpGet]
        public ActionResult SertifikaGetir(int id)
        {
            var deger = repo.bul(x => x.ID == id);
            return View(deger);
        }
        [HttpPost]
        public ActionResult SertifikaGetir(TblSertifikalar p)
        {
            var deger = repo.bul(x => x.ID == p.ID);
            deger.Aciklama=p.Aciklama;
            deger.Tarih=p.Tarih;
            repo.TUpdate(deger);
            return RedirectToAction("Index");
        }
        public ActionResult SertifikaSil(int id)
        {
            var deger = repo.bul(x => x.ID == id);
            repo.TDelete(deger);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public ActionResult SertifikaEkle()
        {
            return View();
        }
        [HttpPost]
        public ActionResult SertifikaEkle(TblSertifikalar p)
        {
            repo.TAdd(p);
            return RedirectToAction("Index");
        }
    }
}