using MVC_CV_Proje.Models.Entity;
using MVC_CV_Proje.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MVC_CV_Proje.Controllers
{
    public class iletisimController : Controller
    {
        // GET: iletisim
        GenericRepository<Tbliletisim> repo = new GenericRepository<Tbliletisim>();
        public ActionResult Index()
        {
            var deger = repo.list();
            return View(deger);
        }
        public ActionResult MesajSil(int id)
        {
            var deger = repo.bul(x => x.ID == id);
            repo.TDelete(deger);
            return RedirectToAction("Index");
        }
    }
}