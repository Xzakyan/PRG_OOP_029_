using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;
using System.Collections.Generic;

namespace TokoSepatuApp
{
    class Toko
    {
        private List<Sepatu> daftarSepatu = new List<Sepatu>();

        public void TambahSepatu(Sepatu sepatu)
        {
            daftarSepatu.Add(sepatu);
        }

        public void TampilkanSepatu()
        {
            Console.WriteLine("===== Daftar Sepatu di Toko =====");
            foreach (var sepatu in daftarSepatu)
            {
                sepatu.TampilkanInfo();
            }
        }

        public Sepatu CariSepatu(string nama)
        {
            return daftarSepatu.Find(s => s.Nama == nama);
        }
    }
}
