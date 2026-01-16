using System;
using System.Collections.Generic;
using System.Text;

namespace Model.Entities
{
    public class Yazar
    {
        public int YazarID { get; set; }
        public string YazarAdi { get; set; }

        // Navigation
        public ICollection<Kitap> Kitaplar { get; set; }
    }
}
