using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repository.Abstract
{
    public abstract class JenerikRepo<TEntity> : ICRUD<TEntity>
        where TEntity : class
    {
        protected DbContext _context;
        protected DbSet<TEntity> _tablo;

        protected JenerikRepo(DbContext context)
        {
            _context = context;
            _tablo = _context.Set<TEntity>();
        }

        public void Ekle(TEntity entity)
        {
            _tablo.Add(entity);
            _context.SaveChanges();
        }

        public void Guncelle(TEntity entity)
        {
            _tablo.Update(entity);
            _context.SaveChanges();
        }

        public void Sil(int id)
        {
            var entity = _tablo.Find(id);
            if (entity != null)
            {
                _tablo.Remove(entity);
                _context.SaveChanges();
            }
        }

        public List<TEntity> TumunuGetir()
        {
            return _tablo.AsNoTracking().ToList();
        }

        public TEntity IdyeGoreGetir(int id)
        {
            return _tablo.Find(id);
        }

        public IQueryable<TEntity> Sorgula()
        {
            
            return _context.Set<TEntity>().AsNoTracking().AsQueryable();
        }
    }
}
