using System;
using System.Collections.Generic;
using System.Text;

namespace Model.ViewModels
{
    public class Odunc_VM
    {
        public int OduncID { get; set; }

        public string UyeAdi { get; set; }
        public string KitapAdi { get; set; }
        public int KitapID { get; set; } 
        public int UyeID { get; set; }

        public DateTime OduncTarihi { get; set; }
        public DateTime? IadeTarihi { get; set; }
        public bool IadeEdildiMi { get; set; }
    }
}
