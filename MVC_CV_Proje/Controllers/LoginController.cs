using MVC_CV_Proje.Models.Entity;
using MVC_CV_Proje.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;

namespace MVC_CV_Proje.Controllers
{
    [AllowAnonymous]
    public class LoginController : Controller
    {
        GenericRepository<TblAdmin> repo = new GenericRepository<TblAdmin>();
        // GET: Login
        [HttpGet]
        public ActionResult Index()
        {
            return View();
        }
        MVC_CVEntities db = new MVC_CVEntities();
        [HttpPost]
        public ActionResult Index(TblAdmin p)
        {
            
            var deger = db.TblAdmin.FirstOrDefault(x=>x.KullaniciAdi==p.KullaniciAdi && x.Sifre==p.Sifre);
            if (deger != null)
            {
                FormsAuthentication.SetAuthCookie(deger.KullaniciAdi, false);
                Session["KullaniciAdi"] = deger.KullaniciAdi.ToString();
                return RedirectToAction("Index", "Hakkimda");
            }
            else
            {
                ViewBag.Hata = "Kullanıcı adı veya şifre hatalı!";
                return View();
            }
        }
        public ActionResult LogOut()
        {
            FormsAuthentication.SignOut();
            Session.Abandon();//terk etmek anlamında
            return RedirectToAction("Index", "Login");
        }
    }
}