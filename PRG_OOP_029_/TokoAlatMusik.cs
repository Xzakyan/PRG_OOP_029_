using System;
using System.Collections.Generic;

// ==============================
// 1. Class & Object
// ==============================
class AlatMusik
{
    private string nama;
    private double harga;

    // 2. Constructor
    public AlatMusik(string nama, double harga)
    {
        this.nama = nama;
        this.harga = harga;
    }

    // Encapsulation (Property)
    public string Nama { get { return nama; } }
    public double Harga { get { return harga; } }

    // Polymorphism (Overriding)
    public virtual void Info()
    {
        Console.WriteLine($"- {nama} | Rp{harga:N0}");
    }

    // Polymorphism (Overloading)
    public void Info(string pembeli)
    {
        Console.WriteLine($"{pembeli} membeli {nama} seharga Rp{harga:N0}");
    }
}

// ==============================
// 4. Inheritance (Pewarisan)
// ==============================
class Gitar : AlatMusik
{
    public Gitar(string nama, double harga) : base(nama, harga) { }

    public override void Info()
    {
        Console.WriteLine($"- [Gitar] {Nama} | Rp{Harga:N0}");
    }
}

class Bass : AlatMusik
{
    public Bass(string nama, double harga) : base(nama, harga) { }

    public override void Info()
    {
        Console.WriteLine($"- [Bass] {Nama} | Rp{Harga:N0}");
    }
}

class Drum : AlatMusik
{
    public Drum(string nama, double harga) : base(nama, harga) { }

    public override void Info()
    {
        Console.WriteLine($"- [Drum] {Nama} | Rp{Harga:N0}");
    }
}

// ==============================
// 6. Komposisi (Toko punya banyak AlatMusik)
// ==============================
class TokoMusik
{
    private List<AlatMusik> daftarAlat = new List<AlatMusik>();

    public void TambahAlat(AlatMusik alat)
    {
        daftarAlat.Add(alat);
    }

    public void TampilkanAlat()
    {
        Console.WriteLine("=== Daftar Alat Musik di Toko ===");
        int no = 1;
        foreach (var i in daftarAlat)
        {
            Console.Write($"{no}. ");
            i.Info();
            no++;
        }
        Console.WriteLine("=================================\n");
    }
}

// ==============================
// Program Utama
// ==============================
class Program
{
    static void Main()
    {
        // Buat beberapa alat musik
        Gitar gitar1 = new Gitar("Yamaha F310", 1500000);
        Bass bass1 = new Bass("Fender Jazz", 3500000);
        Drum drum1 = new Drum("Pearl Roadshow", 7000000);

        // Buat toko
        TokoMusik toko = new TokoMusik();
        toko.TambahAlat(gitar1);
        toko.TambahAlat(bass1);
        toko.TambahAlat(drum1);

        // Tampilkan daftar alat musik
        toko.TampilkanAlat();

        // Contoh pembelian (Overloading)
        Console.WriteLine("Transaksi Pembelian:");
        gitar1.Info("Andi");
        drum1.Info("Budi");

        Console.WriteLine("\nTerima kasih sudah berbelanja!\n");
    }
}
