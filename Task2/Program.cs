using System.Data.Common;
using Microsoft.Data.SqlClient;
using DotNetEnv;

Env.Load("../../../");
var utils = new DbUtils(SqlClientFactory.Instance);
utils.ConnectToDatabase(Environment.GetEnvironmentVariable("CONNECTION"));

using var connection = new SqlConnection(Environment.GetEnvironmentVariable("CONNECTION"));
connection.Open();
utils.TransferMoney(connection, 1, 2, 1488);

public class DbUtils
{
    private readonly DbProviderFactory _factory;

    public DbUtils(DbProviderFactory factory)
    {
        _factory = factory;
    }
    // 2.1
    public void TransferMoney(SqlConnection conn, int fromAccount, int toAccount, decimal amount)
    {

        var transaction = conn.BeginTransaction();
        try
        {
            using SqlCommand cmdWithdraw =
                new SqlCommand("UPDATE Accounts SET Balance = Balance - @amount WHERE Id = @from", conn, transaction);
            // 2. ПРИВ'ЯЖІТЬ ТРАНЗАКЦІЮ ДО КОМАНДИ
            cmdWithdraw.Parameters.AddWithValue("@amount", amount);
            cmdWithdraw.Parameters.AddWithValue("@from", fromAccount);
            cmdWithdraw.ExecuteNonQuery();

            throw new Exception("Cloudflare servers died again!");

            using SqlCommand cmdDeposit =
                new SqlCommand("UPDATE Accounts SET Balance = Balance + @amount WHERE Id = @to", conn, transaction);
            // 2. ПРИВ'ЯЖІТЬ ТРАНЗАКЦІЮ ДО КОМАНДИ
            cmdDeposit.Parameters.AddWithValue("@amount", amount);
            cmdDeposit.Parameters.AddWithValue("@to", toAccount);
            cmdDeposit.ExecuteNonQuery();

            // 3. ЗРОБІТЬ COMMIT ТУТ
            transaction.Commit();
            Console.WriteLine("Переказ успішний!");
        }
        catch (Exception ex)
        {
            try
            {
                transaction.Rollback();
                Console.WriteLine($"Error: {ex.Message}. Money returned.");
            }
            catch (Exception rollbackEx)
            {
                Console.WriteLine($"Error while rollbacking: {rollbackEx.Message}");
            }
        }
    }
    
    // 2.2
    public void ConnectToDatabase(string connectionString)
    {
        // ЗАМІНІТЬ ЦІ РЯДКИ НА ВИКОРИСТАННЯ ФАБРИКИ (DbProviderFactory):
        using DbConnection conn = _factory.CreateConnection();
        conn.ConnectionString = connectionString;
        conn.Open();

        using DbCommand cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT GETDATE()";
        var result = cmd.ExecuteScalar();
        Console.WriteLine($"Час на сервері: {result}");
    }
}