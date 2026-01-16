using Model.Entities;
using Model.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repository.Abstract
{
    public interface IKitapRepository : ICRUD<Kitap>
    {
        public List<Kitap_VM> JoınTumunuGetir();

    }
}
