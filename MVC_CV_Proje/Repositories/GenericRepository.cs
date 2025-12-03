using MVC_CV_Proje.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Web;

namespace MVC_CV_Proje.Repositories
{
    public class GenericRepository<T> where T : class,new()
    {
        MVC_CVEntities db = new MVC_CVEntities();

        //Listeleme
        public List<T> list()
        {
            return db.Set<T>().ToList();
        }
        //Ekleme
        public void TAdd(T p)
        {
            db.Set<T>().Add(p);
            db.SaveChanges();
        }
        //Silme
        public void TDelete(T p)
        {
            db.Set<T>().Remove(p);
            db.SaveChanges();
        }
        //id'ye göre getirme
        public T TGet (int id)
        {
            return db.Set<T>().Find(id);
        }
        //Güncelleme
        public void TUpdate (T p)
        {
            db.SaveChanges();
        }
        //silinecek değeri bulma
        public T bul(Expression<Func<T,bool>> filter)
        {
            return db.Set<T>().FirstOrDefault(filter);
        }
    }
}