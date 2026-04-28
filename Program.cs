class Produk
{
    public string Nama { get; set; }
    public int Harga { get; set; }

    public Produk(string nama, int harga)
    {
        Nama = nama;
        Harga = harga;
    }

    public virtual string Kategori()
    {
        return "Umum";
    }
}

// Subclass dengan override Kategori()
class Laptop : Produk
{
    public Laptop(string nama, int harga) : base(nama, harga) { }
    public override string Kategori() => "Elektronik -> Laptop";
}

class HP : Produk
{
    public HP(string nama, int harga) : base(nama, harga) { }
    public override string Kategori() => "Elektronik -> HP";
}

class Snack : Produk
{
    public Snack(string nama, int harga) : base(nama, harga) { }
    public override string Kategori() => "Makanan -> Snack";
}

class Minuman : Produk
{
    public Minuman(string nama, int harga) : base(nama, harga) { }
    public override string Kategori() => "Makanan -> Minuman";
}

class Toko
{
    private List<Produk> daftarProduk = new List<Produk>();

    public void TambahProduk(Produk p)
    {
        daftarProduk.Add(p);
        Console.WriteLine($"[INFO] {p.Nama} berhasil ditambahkan ke rak toko.");
    }

    public List<Produk> GetProduk() => daftarProduk;
}

class Program
{
    static void CetakTengah(string teks)
    {
        int lebar = Console.WindowWidth;
        int posisi = (lebar - teks.Length) / 2;
        if (posisi < 0) posisi = 0;
        Console.WriteLine(new string(' ', posisi) + teks);
    }

    static void CetakTabelProduk(List<Produk> daftar)
    {
        Console.WriteLine("\n");
        CetakTengah("================ DAFTAR PRODUK TOKO ================");

        string header = $"| {"Nama Produk",-20} | {"Harga",-12} | {"Kategori",-25} |";
        string garis = new string('-', header.Length);

        CetakTengah(garis);
        CetakTengah(header);
        CetakTengah(garis);

        foreach (var p in daftar)
        {
            string row = $"| {p.Nama,-20} | Rp{p.Harga,-10} | {p.Kategori(),-25} |";
            CetakTengah(row);
        }

        CetakTengah(garis);
        CetakTengah("====================================================");
    }

    static void CetakTabelElektronik(List<Produk> daftar)
    {
        Console.WriteLine("\n");
        CetakTengah("================ TABEL ELEKTRONIK =================");

        string header = $"| {"Nama Produk",-20} | {"Harga",-12} | {"Garansi",-10} | {"Kategori",-15} |";
        string garis = new string('-', header.Length);

        CetakTengah(garis);
        CetakTengah(header);
        CetakTengah(garis);

        foreach (var p in daftar)
        {
            if (p.Kategori().StartsWith("Elektronik"))
            {
                string garansi = (p is Laptop) ? "24 bln" : "12 bln";
                string row = $"| {p.Nama,-20} | Rp{p.Harga,-10} | {garansi,-10} | {p.Kategori().Split('>')[1],-15} |";
                CetakTengah(row);
            }
        }

        CetakTengah(garis);
        CetakTengah("====================================================");
    }

    static void CetakTabelMakanan(List<Produk> daftar)
    {
        Console.WriteLine("\n");
        CetakTengah("================ TABEL MAKANAN =================");

        string header = $"| {"Nama Produk",-20} | {"Harga",-12} | {"Kadaluarsa",-12} | {"Kategori",-15} |";
        string garis = new string('-', header.Length);

        CetakTengah(garis);
        CetakTengah(header);
        CetakTengah(garis);

        foreach (var p in daftar)
        {
            if (p.Kategori().StartsWith("Makanan"))
            {
                string kadaluarsa = (p is Snack) ? "12/04/2032" : "10/06/2030";
                string row = $"| {p.Nama,-20} | Rp{p.Harga,-10} | {kadaluarsa,-12} | {p.Kategori().Split('>')[1],-15} |";
                CetakTengah(row);
            }
        }

        CetakTengah(garis);
        CetakTengah("====================================================");
    }

    static void CetakTabelSubclass(Produk p, string judul, string aksi)
    {
        Console.WriteLine("\n");
        CetakTengah("================ " + judul + " =================");

        string header = $"| {"Nama Produk",-20} | {"Harga",-12} | {"Kategori",-25} |";
        string garis = new string('-', header.Length);

        CetakTengah(garis);
        CetakTengah(header);
        CetakTengah(garis);

        string row = $"| {p.Nama,-20} | Rp{p.Harga,-10} | {p.Kategori(),-25} |";
        CetakTengah(row);

        CetakTengah(garis);
        CetakTengah("[Sistem] " + aksi + " " + p.Nama);
        CetakTengah(garis);
    }

    static void Main(string[] args)
    {
        Toko toko = new Toko();

        // Tambah produk ke rak toko
        toko.TambahProduk(new Laptop("Laptop Acer Nitro V15", 12000000));
        toko.TambahProduk(new HP("iPhone 17 Pro Max", 23000000));
        toko.TambahProduk(new Snack("Japota Kentang", 5000));
        toko.TambahProduk(new Minuman("Teh Sosro", 3000));

        // Cetak tabel produk (overview)
        CetakTabelProduk(toko.GetProduk());

        // Cetak tabel detail Elektronik & Makanan
        CetakTabelElektronik(toko.GetProduk());
        CetakTabelMakanan(toko.GetProduk());

        // Cetak tabel subclass dengan aksi spesifik
        CetakTabelSubclass(toko.GetProduk()[0], "TABEL LAPTOP", "Menginstall software pada");
        CetakTabelSubclass(toko.GetProduk()[1], "TABEL HP", "Melakukan panggilan telepon dari");
        CetakTabelSubclass(toko.GetProduk()[2], "TABEL SNACK", "Membuka dan memakan snack");
        CetakTabelSubclass(toko.GetProduk()[3], "TABEL MINUMAN", "Memasukkan minuman ke dalam kulkas.");
    }
}
