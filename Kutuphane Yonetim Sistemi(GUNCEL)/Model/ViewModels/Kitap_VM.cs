using System;
using System.Collections.Generic;
using System.Text;

namespace Model.ViewModels
{
    public class Kitap_VM
    {
        public int KitapID { get; set; }
        public string KitapAdi { get; set; }
        public string ISBN { get; set; }
        public int BasimYili { get; set; }
        public int Stok { get; set; }

        public string KategoriAdi { get; set; } 
        public string YazarAdi { get; set; }    

        
        public int KategoriID { get; set; }
        public int YazarID { get; set; }
    }
}
