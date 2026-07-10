using System;

namespace BajiAdminSneaker.Models;

public class User
{
    public int IdUser          { get; set; }
    public string Username     { get; set; } = string.Empty;
    public string Password     { get; set; } = string.Empty;
    public string NamaLengkap  { get; set; } = string.Empty;
    public string Role         { get; set; } = string.Empty;
    public DateTime CreatedAt  { get; set; }

    public bool IsAdmin => Role == "admin";

    public override string ToString() => $"{NamaLengkap} ({Role})";
}
