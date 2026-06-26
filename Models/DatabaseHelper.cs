using System;
using System.Collections.Generic;
using System.Linq;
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
}
