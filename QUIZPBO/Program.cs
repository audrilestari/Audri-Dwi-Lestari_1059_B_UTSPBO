abstract class PesananKopi
{
    private string namaPelanggan;
    private string nomorAntrian;
    private string menuKopi;

    public string NamaPelanggan {
        get {  return namaPelanggan;} 
        set {  namaPelanggan = value;}
    }

    public string NomorAntrian
    {
        get { return nomorAntrian; }
        set { nomorAntrian = value; }
    }

    public string MenuKopi
    {
        get { return menuKopi; }
        set { menuKopi = value; }

    }

    public PesananKopi(string NamaPelanggan, string NomorAntrian, string MenuKopi, int HargaPerCup)
    {
        namaPelanggan = NamaPelanggan;
        nomorAntrian = NomorAntrian;
        menuKopi = MenuKopi;
    }

    public PesananKopi(string NamaPelanggan, string NomorAntrian, string MenuKopi, int HargaPerCup, int BiayaKemasan)
    {
        namaPelanggan = NamaPelanggan;
        nomorAntrian = NomorAntrian;
        menuKopi = MenuKopi;
    }
    public abstract void tampilInfo();

    public abstract void hitungTotalBiaya(int x, int y, int z);
}

class PesananDineIn : PesananKopi
{
    public int hargaPerCup;

    public PesananDineIn(string NamaPelanggan, string NomorAntrian, string MenuKopi, int HargaPerCup)
        : base(NamaPelanggan, NomorAntrian, MenuKopi, HargaPerCup)
    {
        hargaPerCup = HargaPerCup;
    }

    public override void tampilInfo()
    {
        Console.WriteLine($"Nama: {NamaPelanggan} | No: {NomorAntrian} | Menu: {MenuKopi} /nTotal: Rp{hitungTotalBiaya}");
    }

    public override void hitungTotalBiaya(int jumlahCup, int hargaPerCup, int biayaPerCup)
    {
        Console.WriteLine($"Harga: {jumlahCup * hargaPerCup}");
    }
}

class PesananTakeAway : PesananKopi
{
    public int hargaPerCup;
    public int biayaKemasan;

    public PesananTakeAway(string NamaPelanggan, string NomorAntrian, string MenuKopi, int HargaPerCup, int BiayaKemasan)
        : base(NamaPelanggan, NomorAntrian, MenuKopi, HargaPerCup, BiayaKemasan)
    {
        hargaPerCup = HargaPerCup;
    }
    public override void tampilInfo()
    {
        Console.WriteLine($"Nama: {NamaPelanggan} | No: {NomorAntrian} | Menu: {MenuKopi}");
    }
    public override void hitungTotalBiaya(int jumlahCup, int hargaPerCup, int biayaKemasan)
    {
        Console.WriteLine($"Total: Rp{(jumlahCup * hargaPerCup) + biayaKemasan}");
    }
}

class RiwayatTransaksi
{
    public string jenisPesanan;
    public int jumlahCup;
    public string tanggalBeli;


}

class Program
{
    static void Main() {
        PesananTakeAway pt = new PesananTakeAway("Siti", "A01", "Latte", 25000, 3000);
        pt.tampilInfo();
        pt.hitungTotalBiaya(2, 25000, 3000);
    }
}