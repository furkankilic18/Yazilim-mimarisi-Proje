using System;
using System.Collections.Generic;
using System.Text;

namespace Model.Entities
{
    public class Odunc
    {
        public int OduncID { get; set; }

        public int UyeID { get; set; }
        public int KitapID { get; set; }

        public DateTime OduncTarihi { get; set; }
        public DateTime? IadeTarihi { get; set; }
        public bool IadeEdildiMi { get; set; }

        // Navigation
        public Uye Uye { get; set; }
        public Kitap Kitap { get; set; }
    }
}
