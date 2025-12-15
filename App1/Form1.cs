using System;
using System.Data.SqlClient;
using System.Windows.Forms;
using NLog;

namespace App1
{
    public partial class Form1 : Form
    {
        private static Logger logger = LogManager.GetCurrentClassLogger();

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string connectionString = "Server=localhost;Database=non_existent_db;Trusted_Connection=True;";
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    string query = "INSERT INTO non_existent_table (data) VALUES (@data)";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@data", textBox1.Text);
                        command.ExecuteNonQuery();
                        label1.Text = "Data saved successfully!";
                    }
                }
            }
            catch (SqlException ex)
            {
                logger.Error(ex, "Database error");
                MessageBox.Show("Database error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                logger.Error(ex, "An error occurred");
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
