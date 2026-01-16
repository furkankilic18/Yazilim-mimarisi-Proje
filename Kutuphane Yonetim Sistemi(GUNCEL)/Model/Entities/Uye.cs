using System;
using System.Collections.Generic;
using System.Text;

namespace Model.Entities
{
    public class Uye
    {
        public int UyeId { get; set; }
        public string AdSoyad { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }

        // Navigation
        public ICollection<Odunc> Oduncler { get; set; }
    }
}
