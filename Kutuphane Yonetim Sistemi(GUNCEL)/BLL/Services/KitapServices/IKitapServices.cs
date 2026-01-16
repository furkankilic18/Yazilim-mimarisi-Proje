using Model.Entities;
using Model.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Services.KitapServices
{
    public interface IKitapServices
    {
        void KitapEkle(Kitap kitap);
        void KitapGuncelle(Kitap kitap);
        void KitapSil(int kitapId);
        List<Kitap> KİtapAra(Kitap kriter);
        List<Kitap> TumKitaplarıGetir();
        List<Kitap_VM> JoinTumKitaplarıGetir();
        
    }
}
