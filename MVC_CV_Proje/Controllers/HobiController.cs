using MVC_CV_Proje.Models.Entity;
using MVC_CV_Proje.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MVC_CV_Proje.Controllers
{
    public class HobiController : Controller
    {
        // GET: Hobi
        GenericRepository<TblHobiler> repo = new GenericRepository<TblHobiler>();
        [HttpGet]
        public ActionResult Index()
        {
            var deger = repo.list();
            return View(deger);
        }
        [HttpPost]
        public ActionResult Index(TblHobiler p)
        {
            var deger = repo.bul(x => x.ID == 1);
            deger.Aciklama1 = p.Aciklama1;
            deger.Aciklama2 = p.Aciklama2;
            repo.TUpdate(deger);
            return RedirectToAction("Index");
        }

    }
}