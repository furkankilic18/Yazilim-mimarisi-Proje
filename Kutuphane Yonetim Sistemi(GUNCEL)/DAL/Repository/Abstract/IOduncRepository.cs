using Model.Entities;
using Model.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repository.Abstract
{
    public interface IOduncRepository : ICRUD<Odunc>
    {
        public List<Odunc_VM> JoınTumunuGetir();
    }
}
