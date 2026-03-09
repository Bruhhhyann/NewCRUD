using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using MySql.Data.MySqlClient;

namespace CRUD
{
    public partial class RegisterStudent : Form
    {
        public RegisterStudent()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string first_name = textBox1.Text;
            string second_name = textBox2.Text;
            string course = comboBox1.SelectedItem.ToString();
            string section = comboBox2.SelectedItem.ToString();
            int age;

            if (string.IsNullOrEmpty(first_name) || string.IsNullOrEmpty(second_name) || string.IsNullOrEmpty(course) || string.IsNullOrEmpty(section))
            {
                MessageBox.Show("Please Fill all Fields");
            }
            if (int.TryParse(textBox3.Text.Trim(), out age))
            {
                MessageBox.Show("Please Enter a Valid Age");
            }
            DBConnect db = new DBConnect();
            try
            {
                db.Open();
                string query = "INSERT INTO students  (firstname, lastname, course, section, age)" +
                    "VALUES (@first_name, @second_name, @course, @section, @age)";
                MySql.Data.MySqlClient.MySqlCommand cmd =
                    new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);
                cmd.Parameters.AddWithValue("@first_name", first_name);
                cmd.Parameters.AddWithValue("@second_name", second_name);
                cmd.Parameters.AddWithValue("@course", course);
                cmd.Parameters.AddWithValue("@section", section);
                cmd.Parameters.AddWithValue("@age", age);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Student Registered");
                textBox1.Clear();
                textBox1.Clear();
                comboBox1.Items.Clear();
                comboBox2.Items.Clear();
                textBox3.Clear();



            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally { db.Close(); }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
