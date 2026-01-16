using DAL.Repository.Abstract;
using Microsoft.EntityFrameworkCore;
using Model.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;

namespace BLL.Services.KategoriServices
{
    public class KategoriServices : IKategoriServices
    {
        private readonly IKategoriRepository _kategoriRepository;

        public KategoriServices(IKategoriRepository kategoriRepository)
        {
            _kategoriRepository = kategoriRepository;
        }

        public List<Kategori> KategoriAra(Kategori kriter)
        {
            // Veritabanı takibi olmadan sorgu başlatılır ve isim bazlı filtreleme yapılır
            var sorgu = _kategoriRepository.Sorgula().AsNoTracking().AsQueryable();

            if (kriter.KategoriID>0)
            {
                return sorgu.Where(k => k.KategoriID == kriter.KategoriID).ToList();
            }
            if (!string.IsNullOrWhiteSpace(kriter.KategoriAdi))
            {
                sorgu = sorgu.Where(k => k.KategoriAdi.Contains(kriter.KategoriAdi));
            }

            return sorgu.ToList();
        }

        public void KategoriEkle(Kategori kategori)
        {
            // Yeni kategori nesnesi veritabanına kaydedilir
            _kategoriRepository.Ekle(kategori);
        }

        public void KategoriGuncelle(Kategori kategori)
        {
            // Kayıt varlığı kontrol edilerek çakışma hatasını önlemek için takip edilmeden sorgulanır
            bool varMi = _kategoriRepository.Sorgula().AsNoTracking().Any(x => x.KategoriID == kategori.KategoriID);

            if (varMi)
            {
                _kategoriRepository.Guncelle(kategori);
            }
            else
            {
                throw new Exception($"{kategori.KategoriID} ID'li kategori bulunamadı. Lütfen ID'yi kontrol ediniz.");
            }
        }

        public void KategoriSil(int kategoriId)
        {
            // Silme işlemi öncesi ID kontrolü yapılarak geçersiz işlem hataları engellenir
            bool varMi = _kategoriRepository.Sorgula().AsNoTracking().Any(x => x.KategoriID == kategoriId);

            if (varMi)
            {
                _kategoriRepository.Sil(kategoriId);
            }
            else
            {
                throw new Exception($"{kategoriId} ID'li kategori bulunamadı.");
            }
        }

        public List<Kategori> TumKategorileriGetir()
        {
            // Sistemdeki tüm aktif kategori kayıtları liste olarak döndürülür
            return _kategoriRepository.TumunuGetir();
        }
    }
}