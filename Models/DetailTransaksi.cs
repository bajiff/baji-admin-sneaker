namespace BajiAdminSneaker.Models;

public class DetailTransaksi
{
    public int IdDetail          { get; set; }
    public int IdTransaksi       { get; set; }
    public string KodeSneaker    { get; set; } = string.Empty;
    public int Jumlah            { get; set; }
    public decimal HargaSatuan   { get; set; }
    public decimal Subtotal      { get; set; }

    // JOIN fields
    public string NamaModel      { get; set; } = string.Empty;
}
