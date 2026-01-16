
using BLL.Services.KategoriServices;
using DAL.Repository.Abstract;
using Microsoft.EntityFrameworkCore;
using Model.Entities;
using Model.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;



namespace BLL.Services.KitapServices
{
    public class KitapServices : IKitapServices
    {
        private readonly IKitapRepository _kitapRepository;

        public KitapServices(IKitapRepository kitapRepository)
        {
            _kitapRepository = kitapRepository;
        }

        

        public List<Kitap_VM> JoinTumKitaplarıGetir()
        {
            return _kitapRepository.JoınTumunuGetir();
        }

        public void KitapEkle(Kitap kitap)
        {
            _kitapRepository.Ekle(kitap);
        }

        public void KitapGuncelle(Kitap kitap)
        {
            bool varmi = _kitapRepository.Sorgula().Any(k => k.KitapID == kitap.KitapID);

            if (varmi)
            {
                _kitapRepository.Guncelle(kitap);
            }
            else
            {
                throw new Exception($"{kitap.KitapID} ID'li bir uye bulunamadı'");
            }
        }

        public void KitapSil(int kitapId)
        {
            bool varmi = _kitapRepository.Sorgula().AsNoTracking().Any(k => k.KitapID == kitapId);

            if (varmi)
            {
                _kitapRepository.Sil(kitapId);
            }
            else
            {
                throw new Exception($"{kitapId} ID'li bir uye bulunamadı'");
            }
        }

        public List<Kitap> KİtapAra(Kitap kriter)
        {
            var sorgu = _kitapRepository.Sorgula().AsNoTracking().AsQueryable();

            if (kriter.KitapID > 0)
            {
                return sorgu.Where(k => k.KitapID == kriter.KitapID).ToList();
            }

            if (!string.IsNullOrWhiteSpace(kriter.KitapAdi))
            {
                sorgu = sorgu.Where(k =>k.KitapAdi.Contains(kriter.KitapAdi));
            }

            if (!string.IsNullOrWhiteSpace(kriter.ISBN))
            {
                sorgu = sorgu.Where(k => k.ISBN.Contains(kriter.ISBN));
            }

            if (kriter.BasimYili > 0)
            {
                sorgu = sorgu.Where(k => k.BasimYili == kriter.BasimYili);
            }

            if (kriter.Stok > 0)
            {
                sorgu = sorgu.Where(k => k.Stok >= kriter.Stok);
            }

            if (kriter.KategoriID > 0)
            {
                sorgu = sorgu.Where(k => k.KategoriID == kriter.KategoriID);
            }

            if (kriter.YazarID > 0)
            {
                sorgu = sorgu.Where(k => k.YazarID == kriter.YazarID);
            }

        return sorgu.ToList();
        }

        public List<Kitap> TumKitaplarıGetir()
        {
            return _kitapRepository.TumunuGetir();
        }
    }
}
