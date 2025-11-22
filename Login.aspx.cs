using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.OleDb;
using System.Linq;
using System.Reflection.Emit;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PortFolio
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if (Page.IsValid)
            {
                string CS = ConfigurationManager.ConnectionStrings["Connectionstring"].ConnectionString;
                using (OleDbConnection dbConn = new OleDbConnection(CS))
                {
                    dbConn.Open();

                    // 🔹 Check if credentials exist
                    string checkQuery = "SELECT COUNT(*) FROM [User] WHERE [Name] = @name AND [Password] = @password";
                    OleDbCommand checkCmd = new OleDbCommand(checkQuery, dbConn);
                    checkCmd.Parameters.AddWithValue("@name", TextBox1.Text);
                    string password = System.Web.Security.FormsAuthentication.HashPasswordForStoringInConfigFile(TextBox2.Text, "SHA1");
                    checkCmd.Parameters.AddWithValue("@password", password);

                    int count = (int)checkCmd.ExecuteScalar();

                    if (count <= 0)
                    {
                        Label3.Text = "Wrong credentials";
                        return; // stop further execution
                    }
                    else
                    {
                        Label3.Text = "You are logged in";
                        FormsAuthentication.RedirectFromLoginPage(TextBox1.Text, false);
                    }
                }
            }
        }
    }
}