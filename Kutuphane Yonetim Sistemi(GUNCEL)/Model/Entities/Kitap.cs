using System;
using System.Collections.Generic;
using System.Text;

namespace Model.Entities
{
    public class Kitap
    {
        public int KitapID { get; set; }
        public string KitapAdi { get; set; }
        public string ISBN { get; set; }
        public int BasimYili { get; set; }
        public int Stok { get; set; }

        // Foreign Keys
        public int KategoriID { get; set; }
        public int YazarID { get; set; }

        // Navigation
        public Kategori Kategori { get; set; }
        public Yazar Yazar { get; set; }
        public ICollection<Odunc> Oduncler { get; set; }
    }
}
