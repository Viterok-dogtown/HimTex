using System;
using System.Data;
using System.Data.SqlClient;

namespace HimTexApp.Data
{
    public class DbHelper
    {
        private string connectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=HimTex;Integrated Security=True;TrustServerCertificate=True";

        public DataTable GetData(string query)
        {
            DataTable dt = new DataTable();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                adapter.Fill(dt);
            }
            return dt;
        }
        public void ExecuteQuery(string query)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlCommand command = new SqlCommand(query, connection);
                command.ExecuteNonQuery();
            }
        }
        public bool CreateOrder(int userId, int positionId, int quantity, decimal price, out string errorMessage)
        {
            errorMessage = "";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    string queryOrder = "INSERT INTO Orders (UserId, OrderDate) OUTPUT INSERTED.OrderId VALUES (@userId, GETDATE())";
                    SqlCommand cmdOrder = new SqlCommand(queryOrder, connection, transaction);
                    cmdOrder.Parameters.AddWithValue("@userId", userId);
                    int newOrderId = (int)cmdOrder.ExecuteScalar();
                    string queryItem = "INSERT INTO OrderItems (OrderId, PositionId, Quantity, Price) VALUES (@orderId, @posId, @qty, @price)";
                    SqlCommand cmdItem = new SqlCommand(queryItem, connection, transaction);
                    cmdItem.Parameters.AddWithValue("@orderId", newOrderId);
                    cmdItem.Parameters.AddWithValue("@posId", positionId);
                    cmdItem.Parameters.AddWithValue("@qty", quantity);
                    cmdItem.Parameters.AddWithValue("@price", price);
                    cmdItem.ExecuteNonQuery();
                    string queryStock = "UPDATE ProductPositions SET Quantity = Quantity - @qty WHERE PositionId = @posId";
                    SqlCommand cmdStock = new SqlCommand(queryStock, connection, transaction);
                    cmdStock.Parameters.AddWithValue("@qty", quantity);
                    cmdStock.Parameters.AddWithValue("@posId", positionId);
                    cmdStock.ExecuteNonQuery();
                    transaction.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    errorMessage = ex.Message;
                    return false;
                }
            }
        }

        public void ExecuteQuery(string query, SqlParameter[] parameters)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}