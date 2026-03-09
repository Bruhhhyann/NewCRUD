using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CRUD
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
           //get user and pass from the textboxes. remove extra spaces

            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();
            //check if user of pass is empty
            if (username == ""|| password=="")
            {
                MessageBox.Show("Please Enter user and password");
                return; //stop program/process
            }

            //Call db connection sttring
            DBConnect db = new DBConnect();

            try//main codee
            {
                db.Open();///? Open databai connection
                //sql query to count matching usrname and passwrod
                string query = "SELECT COUNT(*) FROM users WHERE " +
                    "username=@username AND password=@password";


                //create mysql command
                MySql.Data.MySqlClient.MySqlCommand cmd =
                    new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);
                //add parameters to prevent sql injection
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@password", password);

                //Execute query and get result
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                if (count ==1)//if 1 record found, login succesful
                {
                    MessageBox.Show("Login Successfull");
                        //opendashboard
                        Dashboard dashboard = new Dashboard();
                    dashboard.Show();
                    this.Hide();
                }
                else
                {
                    //no match found
                    MessageBox.Show("Invalid username or password");
                }



            }
            catch (Exception ex)//  show error message if smthng wronggg
            {
                MessageBox.Show(ex.Message);
            }
            finally  //close DB
            { 
            
            db.Close();

            }
        }
    }
}
