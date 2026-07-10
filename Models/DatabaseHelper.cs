using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Npgsql;

namespace BajiAdminSneaker.Models;

public static class DatabaseHelper
{
    private const string ConnString = "Host=localhost;Port=5433;Database=db_baji_admin_sneaker;Username=baji;Password=baji12!@";

    public static async Task<List<Sneaker>> GetAllSneakerAsync()
    {
        try
        {
            await using var conn = new NpgsqlConnection(ConnString);
            var result = await conn.QueryAsync<Sneaker>(
                @"SELECT s.kodesneaker AS KodeSneaker, s.namamodel AS NamaModel, s.harga AS Harga, 
                         s.stok AS Stok, s.idmerek AS IdMerek, m.namamerek AS NamaMerek 
                  FROM tbl_sneaker s 
                  JOIN tbl_merek m ON s.idmerek = m.idmerek 
                  ORDER BY s.kodesneaker");
            return result.ToList();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"DB Error GetAllSneaker: {ex.Message}");
            return new List<Sneaker>();
        }
    }

    public static async Task<List<Merek>> GetAllMerekAsync()
    {
        try
        {
            await using var conn = new NpgsqlConnection(ConnString);
            var result = await conn.QueryAsync<Merek>(
                "SELECT idmerek AS IdMerek, namamerek AS NamaMerek FROM tbl_merek ORDER BY namamerek");
            return result.ToList();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"DB Error GetAllMerek: {ex.Message}");
            return new List<Merek>();
        }
    }

    public static async Task<int> InsertSneakerAsync(Sneaker sneaker)
    {
        try
        {
            await using var conn = new NpgsqlConnection(ConnString);
            const string sql = @"INSERT INTO tbl_sneaker (kodesneaker, namamodel, harga, stok, idmerek) 
                                 VALUES (@KodeSneaker, @NamaModel, @Harga, @Stok, @IdMerek)";
            return await conn.ExecuteAsync(sql, sneaker);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"DB Error InsertSneaker: {ex.Message}");
            throw;
        }
    }

    public static async Task<int> UpdateSneakerAsync(Sneaker sneaker)
    {
        try
        {
            await using var conn = new NpgsqlConnection(ConnString);
            const string sql = @"UPDATE tbl_sneaker 
                                 SET namamodel = @NamaModel, harga = @Harga, stok = @Stok, idmerek = @IdMerek 
                                 WHERE kodesneaker = @KodeSneaker";
            return await conn.ExecuteAsync(sql, sneaker);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"DB Error UpdateSneaker: {ex.Message}");
            throw;
        }
    }

    public static async Task<int> DeleteSneakerAsync(string kodeSneaker)
    {
        try
        {
            await using var conn = new NpgsqlConnection(ConnString);
            const string sql = "DELETE FROM tbl_sneaker WHERE kodesneaker = @kode";
            return await conn.ExecuteAsync(sql, new { kode = kodeSneaker });
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"DB Error DeleteSneaker: {ex.Message}");
            throw;
        }
    }

    public static async Task<string> GenerateKodeAsync()
    {
        try
        {
            await using var conn = new NpgsqlConnection(ConnString);
            var val = await conn.ExecuteScalarAsync<long>("SELECT nextval('sneaker_seq')");
            return $"SNK{val:D3}";
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"DB Error GenerateKode: {ex.Message}");
            throw;
        }
    }

    // =============================================
    // Utility: SHA256 Password Hashing
    // =============================================

    public static string HashPassword(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexStringLower(bytes);
    }

    // =============================================
    // User: Login & CRUD
    // =============================================

    public static async Task<User?> LoginAsync(string username, string passwordHash)
    {
        try
        {
            await using var conn = new NpgsqlConnection(ConnString);
            const string sql = @"SELECT iduser AS IdUser, username AS Username, namalengkap AS NamaLengkap, 
                                        role AS Role, createdat AS CreatedAt
                                 FROM tbl_user WHERE username = @username AND password = @passwordHash";
            return await conn.QueryFirstOrDefaultAsync<User>(sql, new { username, passwordHash });
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"DB Error Login: {ex.Message}");
            return null;
        }
    }

    public static async Task<List<User>> GetAllUserAsync()
    {
        try
        {
            await using var conn = new NpgsqlConnection(ConnString);
            var result = await conn.QueryAsync<User>(
                @"SELECT iduser AS IdUser, username AS Username, namalengkap AS NamaLengkap, 
                         role AS Role, createdat AS CreatedAt 
                  FROM tbl_user ORDER BY iduser");
            return result.ToList();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"DB Error GetAllUser: {ex.Message}");
            return new List<User>();
        }
    }

    public static async Task<int> InsertUserAsync(User user)
    {
        try
        {
            await using var conn = new NpgsqlConnection(ConnString);
            const string sql = @"INSERT INTO tbl_user (username, password, namalengkap, role) 
                                 VALUES (@Username, @Password, @NamaLengkap, @Role)";
            return await conn.ExecuteAsync(sql, user);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"DB Error InsertUser: {ex.Message}");
            throw;
        }
    }

    public static async Task<int> UpdateUserAsync(User user)
    {
        try
        {
            await using var conn = new NpgsqlConnection(ConnString);
            const string sql = @"UPDATE tbl_user 
                                 SET username = @Username, namalengkap = @NamaLengkap, role = @Role
                                 WHERE iduser = @IdUser";
            return await conn.ExecuteAsync(sql, user);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"DB Error UpdateUser: {ex.Message}");
            throw;
        }
    }

    public static async Task<int> UpdateUserPasswordAsync(int idUser, string passwordHash)
    {
        try
        {
            await using var conn = new NpgsqlConnection(ConnString);
            const string sql = "UPDATE tbl_user SET password = @passwordHash WHERE iduser = @idUser";
            return await conn.ExecuteAsync(sql, new { idUser, passwordHash });
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"DB Error UpdateUserPassword: {ex.Message}");
            throw;
        }
    }

    public static async Task<int> DeleteUserAsync(int idUser)
    {
        try
        {
            await using var conn = new NpgsqlConnection(ConnString);
            const string sql = "DELETE FROM tbl_user WHERE iduser = @idUser";
            return await conn.ExecuteAsync(sql, new { idUser });
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"DB Error DeleteUser: {ex.Message}");
            throw;
        }
    }

    // =============================================
    // Transaksi: CRUD & Stok Management
    // =============================================

    public static async Task<string> GenerateKodeTransaksiAsync()
    {
        try
        {
            await using var conn = new NpgsqlConnection(ConnString);
            var val = await conn.ExecuteScalarAsync<long>("SELECT nextval('transaksi_seq')");
            return $"TRX{val:D3}";
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"DB Error GenerateKodeTransaksi: {ex.Message}");
            throw;
        }
    }

    public static async Task InsertTransaksiAsync(Transaksi transaksi, List<DetailTransaksi> details)
    {
        try
        {
            await using var conn = new NpgsqlConnection(ConnString);
            await conn.OpenAsync();
            await using var transaction = await conn.BeginTransactionAsync();

            try
            {
                // Insert transaksi header
                const string sqlHeader = @"INSERT INTO tbl_transaksi (kodetransaksi, iduser, totalharga) 
                                           VALUES (@KodeTransaksi, @IdUser, @TotalHarga)
                                           RETURNING idtransaksi";
                var idTransaksi = await conn.ExecuteScalarAsync<int>(sqlHeader, transaksi, transaction);

                // Insert detail items & kurangi stok
                foreach (var d in details)
                {
                    d.IdTransaksi = idTransaksi;

                    const string sqlDetail = @"INSERT INTO tbl_detail_transaksi (idtransaksi, kodesneaker, jumlah, hargasatuan, subtotal) 
                                               VALUES (@IdTransaksi, @KodeSneaker, @Jumlah, @HargaSatuan, @Subtotal)";
                    await conn.ExecuteAsync(sqlDetail, d, transaction);

                    // Kurangi stok sneaker
                    const string sqlStok = "UPDATE tbl_sneaker SET stok = stok - @Jumlah WHERE kodesneaker = @KodeSneaker";
                    await conn.ExecuteAsync(sqlStok, new { d.Jumlah, d.KodeSneaker }, transaction);
                }

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"DB Error InsertTransaksi: {ex.Message}");
            throw;
        }
    }

    public static async Task<List<Transaksi>> GetAllTransaksiAsync()
    {
        try
        {
            await using var conn = new NpgsqlConnection(ConnString);
            var result = await conn.QueryAsync<Transaksi>(
                @"SELECT t.idtransaksi AS IdTransaksi, t.kodetransaksi AS KodeTransaksi,
                         t.tanggaltransaksi AS TanggalTransaksi, t.iduser AS IdUser,
                         t.totalharga AS TotalHarga, u.namalengkap AS NamaKasir
                  FROM tbl_transaksi t
                  JOIN tbl_user u ON t.iduser = u.iduser
                  ORDER BY t.tanggaltransaksi DESC");
            return result.ToList();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"DB Error GetAllTransaksi: {ex.Message}");
            return new List<Transaksi>();
        }
    }

    public static async Task<List<Transaksi>> GetTransaksiByUserAsync(int idUser)
    {
        try
        {
            await using var conn = new NpgsqlConnection(ConnString);
            var result = await conn.QueryAsync<Transaksi>(
                @"SELECT t.idtransaksi AS IdTransaksi, t.kodetransaksi AS KodeTransaksi,
                         t.tanggaltransaksi AS TanggalTransaksi, t.iduser AS IdUser,
                         t.totalharga AS TotalHarga, u.namalengkap AS NamaKasir
                  FROM tbl_transaksi t
                  JOIN tbl_user u ON t.iduser = u.iduser
                  WHERE t.iduser = @idUser
                  ORDER BY t.tanggaltransaksi DESC", new { idUser });
            return result.ToList();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"DB Error GetTransaksiByUser: {ex.Message}");
            return new List<Transaksi>();
        }
    }

    public static async Task<List<DetailTransaksi>> GetDetailTransaksiAsync(int idTransaksi)
    {
        try
        {
            await using var conn = new NpgsqlConnection(ConnString);
            var result = await conn.QueryAsync<DetailTransaksi>(
                @"SELECT d.iddetail AS IdDetail, d.idtransaksi AS IdTransaksi,
                         d.kodesneaker AS KodeSneaker, d.jumlah AS Jumlah,
                         d.hargasatuan AS HargaSatuan, d.subtotal AS Subtotal,
                         s.namamodel AS NamaModel
                  FROM tbl_detail_transaksi d
                  JOIN tbl_sneaker s ON d.kodesneaker = s.kodesneaker
                  WHERE d.idtransaksi = @idTransaksi
                  ORDER BY d.iddetail", new { idTransaksi });
            return result.ToList();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"DB Error GetDetailTransaksi: {ex.Message}");
            return new List<DetailTransaksi>();
        }
    }
}
