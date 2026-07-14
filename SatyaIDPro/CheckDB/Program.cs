using Microsoft.Data.Sqlite;

var dbPath = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
    "SatyaIDPro", "SatyaIDPro.db");

Console.WriteLine($"DB: {dbPath}");
Console.WriteLine($"Exists: {File.Exists(dbPath)}");

using var con = new SqliteConnection($"Data Source={dbPath}");
con.Open();

// Check Users table
var cmd = con.CreateCommand();
cmd.CommandText = "SELECT Id, Username, PasswordHash, IsActive, Role FROM Users";
using var r = cmd.ExecuteReader();
Console.WriteLine("\n=== USERS ===");
while (r.Read())
    Console.WriteLine($"  Id={r[0]}  User={r[1]}  Hash={r[2]}  Active={r[3]}  Role={r[4]}");

// Verify expected hash
var pwd = "admin123" + "satya_salt";
var bytes = System.Text.Encoding.UTF8.GetBytes(pwd);
var hash = System.Security.Cryptography.SHA256.HashData(bytes);
var b64 = Convert.ToBase64String(hash);
Console.WriteLine($"\nExpected hash: {b64}");

// Check if they match
cmd = con.CreateCommand();
cmd.CommandText = "SELECT COUNT(*) FROM Users WHERE Username='admin' AND PasswordHash=@h AND IsActive=1";
cmd.Parameters.AddWithValue("@h", b64);
var count = (long)(cmd.ExecuteScalar() ?? 0L);
Console.WriteLine($"\nAdmin login would succeed: {count > 0}");
