using DAL.Repository.Abstract;
using DAL.Repository.Concrate;
using Microsoft.EntityFrameworkCore;
using Model.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Services.UyeServices
{
    public class UyeServices : IUyeServices
    {
        private readonly IUyeRepository _uyeRepository;

        public UyeServices(IUyeRepository uyeRepository)
        {
            _uyeRepository = uyeRepository;
        }

        public List<Uye> TümUyeleriGetir()
        {
            return _uyeRepository.TumunuGetir();
        }

        public List<Uye> UyeAra(Uye uye)
        {
            // Sorguyu başlatıyoruz
            var sorgu = _uyeRepository.Sorgula().AsNoTracking().AsQueryable();

            // 1. Kriter: ID (Eğer ID varsa sorguya ekle ama metodu hemen bitirme)
            if (uye.UyeId > 0)
            {
                return sorgu.Where(k => k.UyeId == uye.UyeId).ToList();
            }

            // 2. Kriter: Ad Soyad (Boş değilse ve sadece boşluktan oluşmuyorsa)
            if (!string.IsNullOrWhiteSpace(uye.AdSoyad))
            {
                sorgu = sorgu.Where(k => k.AdSoyad.Contains(uye.AdSoyad.Trim()));
            }

            // 3. Kriter: Telefon
            if (!string.IsNullOrWhiteSpace(uye.Telefon))
            {
                sorgu = sorgu.Where(k => k.Telefon.Contains(uye.Telefon.Trim()));
            }

            // 4. Kriter: Email
            if (!string.IsNullOrWhiteSpace(uye.Email))
            {
                sorgu = sorgu.Where(k => k.Email.Contains(uye.Email.Trim()));
            }

            // MANTIK: Eğer hiçbir kutu dolu değilse, sorgu saf haliyle kalır
            // ve ToList() dediğimizde veritabanındaki TÜM kayıtlar döner.
            return sorgu.ToList();
        }

        public void UyeEkle(Uye uye)
        {
            _uyeRepository.Ekle(uye);
        }

        public void UyeGuncelle(Uye uye)
        {
            bool varmi = _uyeRepository.Sorgula().AsNoTracking().Any(x => x.UyeId == uye.UyeId);

            if (varmi)
            {
                _uyeRepository.Guncelle(uye);
            }
            else
            {
                throw new Exception($"{uye.UyeId} ID'li  uye bulunamadı. Lütfen ID'yi kontrol edin");
            }
        }

        public void UyeSil(int uyeId)
        {
            bool varmi = _uyeRepository.Sorgula().Any(x => x.UyeId == uyeId);

            if (varmi)
            {
                _uyeRepository.Sil(uyeId);
            }
            else
            {
                throw new Exception($"{uyeId} ID'li  uye bulunamadı. Lütfen ID'yi kontrol edin");
            }
        }

        
    }
}
