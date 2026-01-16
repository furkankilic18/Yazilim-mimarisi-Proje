using DAL.Repository.Abstract;
using Microsoft.EntityFrameworkCore;
using Model.Entities;
using Model.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Services.OduncServices
{
    public class OduncServices : IOduncServices
    {
        private readonly IOduncRepository _oduncRepository;
        private readonly IKitapRepository _kitapRepository;

        public OduncServices(IOduncRepository oduncRepository, IKitapRepository kitapRepository)
        {
            _oduncRepository = oduncRepository;
            _kitapRepository = kitapRepository;
        }

        public void OduncVer(Odunc odunc)
        {
            // 1. Kitabı veritabanından getir ve stok kontrolü yap
            var kitap = _kitapRepository.IdyeGoreGetir(odunc.KitapID);
            if (kitap == null || kitap.Stok <= 0)
            {
                throw new Exception("Seçilen kitabın stoğu tükenmiş veya kitap bulunamadı!");
            }

            // 2. İSTEDİĞİN MANTIK: IadeTarihi null ise iade edilmedi sayılır
            if (odunc.IadeTarihi == null)
            {
                // Kutucuk işaretlenmediği için iade tarihi yok, kitap hala üyede demektir.
                odunc.IadeEdildiMi = false;

                // Yeni bir ödünç verme işlemi olduğu için stok 1 azaltılır.
                kitap.Stok--;
                _kitapRepository.Guncelle(kitap);
            }
            else
            {
                // Eğer kullanıcı bir iade tarihi seçmişse (geçmişe dönük kayıt girişi)
                odunc.IadeEdildiMi = true;
            }

            // Alış tarihi seçilmemişse varsayılan olarak şu anı ata
            if (odunc.OduncTarihi == default)
            {
                odunc.OduncTarihi = DateTime.Now;
            }

            // 3. Kaydı veritabanına ekle
            _oduncRepository.Ekle(odunc);
        }

        public void IadeEt(Odunc odunc)
        {
            // Veritabanındaki orijinal kaydı getiriyoruz (Tracking için önemli)
            var tempOdunc = _oduncRepository.IdyeGoreGetir(odunc.OduncID);

            if (tempOdunc != null && tempOdunc.IadeEdildiMi == false)
            {
                var kitap = _kitapRepository.IdyeGoreGetir(tempOdunc.KitapID);

                tempOdunc.IadeEdildiMi = true;
                tempOdunc.IadeTarihi = odunc.IadeTarihi ?? DateTime.Now;

                _oduncRepository.Guncelle(tempOdunc);

                if (kitap != null)
                {
                    kitap.Stok++;
                    _kitapRepository.Guncelle(kitap);
                }
            }
            else
            {
                throw new Exception("Kitap zaten iade edilmiş veya kayıt bulunamadı.");
            }
        }

        public void Guncelle(Odunc odunc)
        {
            var tempOdunc = _oduncRepository.IdyeGoreGetir(odunc.OduncID);
            if (tempOdunc == null) throw new Exception("Kayıt bulunamadı.");

            // Manuel mapping yaparak tracking hatalarını önlüyoruz
            tempOdunc.KitapID = odunc.KitapID;
            tempOdunc.UyeID = odunc.UyeID;
            tempOdunc.OduncTarihi = odunc.OduncTarihi;
            tempOdunc.IadeTarihi = odunc.IadeTarihi;
            tempOdunc.IadeEdildiMi = (odunc.IadeTarihi != null);

            _oduncRepository.Guncelle(tempOdunc);
        }

        public void Sil(int id)
        {
            var tempOdunc = _oduncRepository.IdyeGoreGetir(id);
            if (tempOdunc != null)
            {
                // Eğer iade edilmemiş bir kayıt siliniyorsa stok iade edilmeli
                if (tempOdunc.IadeEdildiMi == false)
                {
                    var tempKitap = _kitapRepository.IdyeGoreGetir(tempOdunc.KitapID);
                    if (tempKitap != null)
                    {
                        tempKitap.Stok++;
                        _kitapRepository.Guncelle(tempKitap);
                    }
                }
                _oduncRepository.Sil(id);
            }
            else { throw new Exception("Kayıt bulunamadı."); }
        }

        public List<Odunc> Ara(Odunc kriter)
        {
            // Veritabanından sorgulanabilir listeyi alıyoruz
            var sorgu = _oduncRepository.Sorgula().AsNoTracking().AsQueryable();

            // KRİTER KONTROLÜ: Eğer her şey boş gelmişse sorguyu kısıtlamadan direkt döndürür
            if (kriter.OduncID == 0 && kriter.UyeID == 0 && kriter.KitapID == 0 && kriter.OduncTarihi == default)
            {
                return sorgu.ToList();
            }

            // ID'ye göre öncelikli ara
            if (kriter.OduncID > 0)
                return sorgu.Where(k => k.OduncID == kriter.OduncID).ToList();

            // Dinamik filtreleme
            if (kriter.UyeID > 0)
                sorgu = sorgu.Where(k => k.UyeID == kriter.UyeID);

            if (kriter.KitapID > 0)
                sorgu = sorgu.Where(k => k.KitapID == kriter.KitapID);

            if (kriter.OduncTarihi != default)
                sorgu = sorgu.Where(k => k.OduncTarihi.Date == kriter.OduncTarihi.Date);

            return sorgu.ToList();
        }

        public List<Odunc> TumOduncleriGetir()
        {
            return _oduncRepository.TumunuGetir();
        }

        public List<Odunc_VM> JoinTumduncleriGetir()
        {
            return _oduncRepository.JoınTumunuGetir();
        }
    }
}