using System;
using System.Collections.Generic;
using System.Text;
using System.Data.SqlClient;
namespace Minahil_project_2
{
    internal class OrderRepo
    {
        private readonly string DbConnection =
            "Server=DESKTOP-8E68G98\\SQLEXPRESS;Database=RestaurantDB;Trusted_Connection=True;";

        public OrderRepo()
        {
        }

        public void SaveInDb(OrderModel order)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "INSERT INTO OrderModel (OrderId, ItemName, Quantity, TotalBill) " +
                               "VALUES (@OrderId, @ItemName, @Quantity, @TotalBill)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@OrderId", order.GetorderId());
                cmd.Parameters.AddWithValue("@ItemName", order.GetitemName());
                cmd.Parameters.AddWithValue("@Quantity", order.Getquantity());
                cmd.Parameters.AddWithValue("@TotalBill", order.GettotalBill());
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<OrderModel> GetOrdersFromDb()
        {
            List<OrderModel> ordersList = new List<OrderModel>();
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                SqlCommand cmd = new SqlCommand("SELECT OrderId, ItemName, Quantity, TotalBill FROM OrderModel", conn);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int orderId = Convert.ToInt32(reader["OrderId"]);
                        string itemName = reader["ItemName"].ToString();
                        int quantity = Convert.ToInt32(reader["Quantity"]);
                        float totalBill = Convert.ToSingle(reader["TotalBill"]);
                        ordersList.Add(new OrderModel(orderId, itemName, quantity, totalBill));
                    }
                }
            }
            return ordersList;
        }
    }
}