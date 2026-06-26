namespace BajiAdminSneaker.Models;

public class Merek
{
    public int IdMerek       { get; set; }
    public string NamaMerek  { get; set; } = string.Empty;
    public override string ToString() => NamaMerek;
}
