using System;
using System.Collections.Generic;
using System.Text;

namespace Model.Entities
{
    public class Kategori
    {
        public int KategoriID { get; set; }
        public string KategoriAdi { get; set; }

        // Navigation
        public ICollection<Kitap> Kitaplar { get; set; }
    }
}
