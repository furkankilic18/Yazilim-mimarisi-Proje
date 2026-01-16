using Model.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Services.YazarServices
{
    public interface IYazarServices
    {
        void YazarEkle(Yazar yazar);
        void YazarGuncelle(Yazar yazar);
        void YazarSil(int yazarId);

        List<Yazar> TumYazarlariGetir();
        List<Yazar> YazarAra(Yazar kriter);
    }
}
