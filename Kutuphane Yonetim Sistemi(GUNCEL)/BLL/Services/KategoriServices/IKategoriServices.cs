using Model.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Services.KategoriServices
{
    public  interface IKategoriServices
    {
        void KategoriEkle(Kategori kategori);
        void KategoriGuncelle(Kategori kategori);
        void KategoriSil(int kategoriId);

        List<Kategori> TumKategorileriGetir();
        List<Kategori> KategoriAra(Kategori kriter);
    }
}
