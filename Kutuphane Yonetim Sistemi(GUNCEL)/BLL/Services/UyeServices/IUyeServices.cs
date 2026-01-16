using Model.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Services.UyeServices
{
    public interface IUyeServices
    {
        void UyeEkle(Uye uye);
        void UyeGuncelle(Uye uye);
        void UyeSil(int uyeId);
        List<Uye> UyeAra(Uye uye);
        List<Uye> TümUyeleriGetir();
    }
}
