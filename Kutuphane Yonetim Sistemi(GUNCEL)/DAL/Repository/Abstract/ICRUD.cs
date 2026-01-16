using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repository.Abstract
{
    public interface ICRUD<TEntity> where TEntity : class
    {
        void Ekle(TEntity entity);
        void Guncelle(TEntity entity);
        void Sil(int id);

        List<TEntity> TumunuGetir();
        TEntity IdyeGoreGetir(int id);

        IQueryable<TEntity> Sorgula();
    }
}
