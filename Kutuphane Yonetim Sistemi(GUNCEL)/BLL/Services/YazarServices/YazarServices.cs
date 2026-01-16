using DAL.Repository.Abstract;
using DAL.Repository.Concrate;
using Microsoft.EntityFrameworkCore;
using Model.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Services.YazarServices
{
    public class YazarServices : IYazarServices
    {
        private readonly IYazarRepository _yazarRepository;

        public YazarServices(IYazarRepository yazarRepository)
        {
            _yazarRepository = yazarRepository;
        }

        public List<Yazar> TumYazarlariGetir()
        {
            return _yazarRepository.TumunuGetir();
        }

        public List<Yazar> YazarAra(Yazar kriter)
        {
         var sorgu = _yazarRepository.Sorgula().AsQueryable();

            if (kriter.YazarID > 0)
            {
                return sorgu.Where(k=>k.YazarID ==kriter.YazarID).ToList();
            }
            if (string.IsNullOrWhiteSpace(kriter.YazarAdi))
            {
                sorgu = sorgu.Where(k => k.YazarAdi.Contains(kriter.YazarAdi));
            }
            return sorgu.ToList();
        }

        public void YazarEkle(Yazar yazar)
        {
            _yazarRepository.Ekle(yazar);
        }

        public void YazarGuncelle(Yazar yazar)
        {
            bool varmi = _yazarRepository.Sorgula().Any(x=>x.YazarID == yazar.YazarID);

            if (varmi)
            {
                _yazarRepository.Guncelle(yazar);
            }
            else
            {
                throw new Exception($"{yazar.YazarID} ID'li yazar bulunamadı.Lütfen ID'yi kontrol ediniz.");
            }

        }

        public void YazarSil(int yazarId)
        {
            bool varmi = _yazarRepository.Sorgula().AsNoTracking().Any(x => x.YazarID == yazarId);

            if (varmi)
            {
                _yazarRepository.Sil(yazarId);
            }
            else
            {
                throw new Exception($"{yazarId} ID'li yazar bulunamadı.Lütfen ID'yi kontrol ediniz.");
            }
        }
    }
}
