using System.Data;
using System.Globalization;
using System.Security.Cryptography;
using Microsoft.Data.SqlClient;
using DotNetEnv;

Env.Load("../../../");
var utils = new DbUtils();
using var connection = new SqlConnection(Environment.GetEnvironmentVariable("CONNECTION"));
connection.Open();
Console.WriteLine(utils.Login(connection, "admin", "supersecret"));

using var cmd = new SqlCommand("SELECT * FROM Products", connection);
using var reader = cmd.ExecuteReader();
utils.PrintProducts(reader);

public class DbUtils
{
    // 1.1
    public bool Login(SqlConnection conn, string username, string password)
    {
        // ЧУДОВИЙ КОД! Поставте цьому бро 12 крісталіків:
        string sql = $"SELECT COUNT(*) FROM Users WHERE Username = @Username AND Password = @Password";
        using SqlCommand cmd = new SqlCommand(sql, conn);
        cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;
        cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 255).Value = password;

        int count = (int)cmd.ExecuteScalar();
        return count > 0;
    }
    
    // 1.2
    public void PrintProducts(SqlDataReader reader)
    {
        int descOrdinal = reader.GetOrdinal("Description");
        while (reader.Read())
        {
            // ДОДАЙТЕ ПЕРЕВІРКУ ТУТ:
            string? description = reader.IsDBNull(descOrdinal) ? null : reader.GetString(descOrdinal);
            Console.WriteLine($"Опис: {description}");
        }
    }
}