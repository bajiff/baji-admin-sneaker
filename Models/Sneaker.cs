namespace BajiAdminSneaker.Models;

public class Sneaker
{
    public string KodeSneaker { get; set; } = string.Empty;
    public string NamaModel   { get; set; } = string.Empty;
    public decimal Harga      { get; set; }
    public int Stok           { get; set; }
    public int IdMerek        { get; set; }
    public string NamaMerek   { get; set; } = string.Empty;
}
