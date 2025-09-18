using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TokoSepatuApp
{
    class Sepatu
    {
        public string Nama { get; set; }
        public int Ukuran { get; set; }
        public double Harga { get; set; }

        public Sepatu(string nama, int ukuran, double harga)
        {
            Nama = nama;
            Ukuran = ukuran;
            Harga = harga;
        }

        public void TampilkanInfo()
        {
            Console.WriteLine($"{Nama} (Uk {Ukuran}) - Rp {Harga}");
        }
    }
}
