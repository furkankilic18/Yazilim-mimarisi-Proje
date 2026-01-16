using Model.Entities;
using Model.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Services.OduncServices
{
    public interface IOduncServices
    {
        void OduncVer(Odunc odunc);
        void IadeEt(Odunc odunc);
        void Guncelle(Odunc odunc);
        void Sil(int id);
        List<Odunc> Ara(Odunc kriter);
        List<Odunc> TumOduncleriGetir();
        List<Odunc_VM> JoinTumduncleriGetir();
    }
}
