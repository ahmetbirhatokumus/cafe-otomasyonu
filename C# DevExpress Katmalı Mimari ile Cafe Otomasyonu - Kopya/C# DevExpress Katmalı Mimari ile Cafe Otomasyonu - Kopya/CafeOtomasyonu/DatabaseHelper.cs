using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace CafeOtomasyonu
{
    public static class DatabaseHelper
    {
        private static string ConnectionString => ConfigurationManager.ConnectionStrings["CafeOtomasyonuContext"].ConnectionString;

        public static DataTable GetDataTable(string query)
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                {
                    DataTable dataTable = new DataTable();
                    try
                    {
                        connection.Open();
                        adapter.Fill(dataTable);
                    }
                    catch (Exception ex)
                    {
                        System.Windows.Forms.MessageBox.Show("Veritabanı hatası: " + ex.Message);
                    }
                    return dataTable;
                }
            }
        }

        public static void ExecuteNonQuery(string query)
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    try
                    {
                        connection.Open();
                        command.ExecuteNonQuery();
                    }
                    catch (Exception ex)
                    {
                        System.Windows.Forms.MessageBox.Show("Veritabanı hatası: " + ex.Message);
                    }
                }
            }
        }
    }
}
