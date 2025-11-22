using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.OleDb;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PortFolio
{
    public partial class Register : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if(!IsPostBack)
            {
                TextBox1.Text = "";
                TextBox2.Text = "";
            }


        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if(Page.IsValid)
            {
                string CS = ConfigurationManager.ConnectionStrings["Connectionstring"].ConnectionString;
                using (OleDbConnection dbConn = new OleDbConnection(CS))
                {
                    dbConn.Open();

                    // 🔹 Check if email already exists
                    string checkQuery = "SELECT COUNT(*) FROM [User] WHERE [Surname] = @surname";
                    OleDbCommand checkCmd = new OleDbCommand(checkQuery, dbConn);
                    checkCmd.Parameters.AddWithValue("@surname", TextBox2.Text);

                    int count = (int)checkCmd.ExecuteScalar();

                    if (count > 0)
                    {
                        Label4.Text = "You have already sent your feedback.";
                        return; // stop further execution
                    }

                    // 🔹 Insert new feedback
                    string sqlcommand1 = "INSERT INTO [User] ([Name], [Surname], [Password]) VALUES (@name, @surname, @password)";
                    OleDbCommand cmd1 = new OleDbCommand(sqlcommand1, dbConn);
                    cmd1.Parameters.AddWithValue("@name", TextBox1.Text);
                    cmd1.Parameters.AddWithValue("@surname", TextBox2.Text);

                    string password = System.Web.Security.FormsAuthentication.HashPasswordForStoringInConfigFile(TextBox3.Text, "SHA1");

                    cmd1.Parameters.AddWithValue("@password", password);

                    int returnCode = cmd1.ExecuteNonQuery();
                    dbConn.Close();

                    if (returnCode == 1)
                        Label4.Text = "You registered successfully";
                    else
                        Label4.Text = "There was a problem in registering your info.";
                }
            }
        }
    }
}