using System;
using System.Collections.Generic;
using System.Text;
using System.Data.SqlClient;
namespace Minahil_project_2
{

    internal class MenuItemRepo
    {
        private readonly string DbConnection =
            "Server=DESKTOP-8E68G98\\SQLEXPRESS;Database=RestaurantDB;Trusted_Connection=True;";

        public void SaveInDb(MenuItemModel item)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                string query = "INSERT INTO MenuItem (Id, Name, Category, Price) VALUES (@Id, @Name, @Category, @Price)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", item.Getid());
                cmd.Parameters.AddWithValue("@Name", item.GetName());
                cmd.Parameters.AddWithValue("@Category", item.Getcategory());
                cmd.Parameters.AddWithValue("@Price", item.Getprice());
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void SaveAllDataIntoDb(List<MenuItemModel> items)
        {
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    new SqlCommand("DELETE FROM MenuItem", conn, tran).ExecuteNonQuery();
                    foreach (MenuItemModel item in items)
                    {
                        string query = "INSERT INTO MenuItem (Id, Name, Category, Price) VALUES (@Id, @Name, @Category, @Price)";
                        SqlCommand cmd = new SqlCommand(query, conn, tran);
                        cmd.Parameters.AddWithValue("@Id", item.Getid());
                        cmd.Parameters.AddWithValue("@Name", item.GetName());
                        cmd.Parameters.AddWithValue("@Category", item.Getcategory());
                        cmd.Parameters.AddWithValue("@Price", item.Getprice());
                        cmd.ExecuteNonQuery();
                    }
                    tran.Commit();
                }
            }
        }

        public List<MenuItemModel> GetItemsFromFile()
        {
            List<MenuItemModel> itemsList = new List<MenuItemModel>();
            using (SqlConnection conn = new SqlConnection(DbConnection))
            {
                SqlCommand cmd = new SqlCommand("SELECT Id, Name, Category, Price FROM MenuItem", conn);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int id = Convert.ToInt32(reader["Id"]);
                        string name = reader["Name"].ToString();
                        string category = reader["Category"].ToString();
                        float price = Convert.ToSingle(reader["Price"]);
                        itemsList.Add(new MenuItemModel(id, name, category, price));
                    }
                }
            }
            return itemsList;
        }
    }
}