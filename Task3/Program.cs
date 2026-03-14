using System.Data;
using Microsoft.Data.SqlClient;
using DotNetEnv;

Env.Load("../../../");

var utils = new DbUtils();
utils.PlaceOrder(Environment.GetEnvironmentVariable("CONNECTION"), 4, 1, "John");


public class DbUtils
{
    public void PlaceOrder(string connectionString, int productId, int quantity, string customerName)
    {
        using SqlConnection conn = new SqlConnection(connectionString);
        conn.Open();

        var transaction = conn.BeginTransaction();
        try
        {
            string productInStockSql = "SELECT Stock FROM Products WHERE Id = @ProductId";
            var productInStockCmd = new SqlCommand(productInStockSql, conn, transaction);
            productInStockCmd.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;

            var stock = (int)productInStockCmd.ExecuteScalar();
            if (stock - quantity <= 0) throw new Exception("Not enough stock");

            string createOrderSql =
                "INSERT INTO Orders(ProductId, Quantity, CustomerName)\n" +
                "VALUES (@ProductId, @Quantity, @CustomerName)";

            var createOrderCmd = new SqlCommand(createOrderSql, conn, transaction);
            createOrderCmd.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;
            createOrderCmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = quantity;
            createOrderCmd.Parameters.Add("@CustomerName", SqlDbType.NVarChar, 100).Value = customerName;

            createOrderCmd.ExecuteNonQuery();

            string reduceProductStockSql = "UPDATE Products SET Stock=Stock - @Quantity WHERE Id = @ProductId";
            var reduceStockCmd = new SqlCommand(reduceProductStockSql, conn, transaction);
            reduceStockCmd.Parameters.Add("@Quantity", SqlDbType.Int).Value = quantity;
            reduceStockCmd.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;

            reduceStockCmd.ExecuteNonQuery();
            
            transaction.Commit();
        }
        catch (Exception ex)
        {
            try
            {
                transaction.Rollback();
                Console.WriteLine($"Error: {ex.Message}\nRollbacking Transaction");
            }
            catch (Exception rollbackException)
            {
                Console.WriteLine($"Error while rollbacking: {rollbackException.Message}");
            }
        }
    }
}