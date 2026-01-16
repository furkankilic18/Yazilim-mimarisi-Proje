using DAL.Repository.Abstract;
using Microsoft.EntityFrameworkCore;
using Model.Entities;
using Model.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repository.Concrate
{
    public class KitapRepository : JenerikRepo<Kitap>, IKitapRepository
    {
        public KitapRepository(DbContext context) : base(context)
        {

        }

        public List<Kitap_VM> JoınTumunuGetir()
        {
            return _tablo
                .Include(k => k.Yazar)     // Kitap sınıfında Yazar navigation property olmalı
                .Include(k => k.Kategori)  // Kitap sınıfında Kategori navigation property olmalı
                .Select(k => new Kitap_VM
                {
                    KitapID = k.KitapID,
                    KitapAdi = k.KitapAdi,
                    KategoriID = k.KategoriID,
                    YazarID = k.YazarID,
                    ISBN = k.ISBN,
                    BasimYili = k.BasimYili,
                    Stok = k.Stok,
                    KategoriAdi = k.Kategori.KategoriAdi,
                    YazarAdi = k.Yazar.YazarAdi
                    // BURAYA ASLA UyeAdi EKLEMEYE ÇALIŞMA (Kitap tablosunda üye yoktur)
                }).ToList();
        }
    }
}
