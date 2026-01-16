using DAL.Repository.Abstract;
using Microsoft.EntityFrameworkCore;
using Model.Entities;
using Model.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repository.Concrate
{
    public class OduncRepository : JenerikRepo<Odunc>, IOduncRepository
    {
        public OduncRepository(DbContext context) : base(context) { }

        public List<Odunc_VM> JoınTumunuGetir()
        {
            return _tablo.Include(k => k.Uye)
                         .Include(k => k.Kitap)
                        .Select(k => new Odunc_VM
                        {
                            OduncID = k.OduncID,
                            UyeAdi = k.Uye.AdSoyad,
                            KitapAdi = k.Kitap.KitapAdi,

                            // BU İKİ SATIR OLMAZSA UI TARAFINDA COMBOBOX SEÇİM YAPAMAZ
                            KitapID = k.KitapID,
                            UyeID = k.UyeID,

                            OduncTarihi = k.OduncTarihi,
                            IadeTarihi = k.IadeTarihi,
                            IadeEdildiMi = k.IadeEdildiMi
                        }).ToList();
        }
    }
    }

