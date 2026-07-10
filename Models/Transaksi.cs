using System;

namespace BajiAdminSneaker.Models;

public class Transaksi
{
    public int IdTransaksi            { get; set; }
    public string KodeTransaksi       { get; set; } = string.Empty;
    public DateTime TanggalTransaksi  { get; set; }
    public int IdUser                 { get; set; }
    public decimal TotalHarga         { get; set; }

    // JOIN fields
    public string NamaKasir           { get; set; } = string.Empty;
}
