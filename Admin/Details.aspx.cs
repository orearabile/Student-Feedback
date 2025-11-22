using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.OleDb;
using System.Linq;
using System.Reflection.Emit;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PortFolio
{
    public partial class Details : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Enter_Click(object sender, EventArgs e)
        {
            if (RequiredFieldValidator1.IsValid)
            {
                string CS = ConfigurationManager.ConnectionStrings["Connectionstring"].ConnectionString;
                using (OleDbConnection dbConn = new OleDbConnection(CS))
                {
                    dbConn.Open();

                    // 🔹 Check if email already exists
                    string checkQuery = "SELECT COUNT(*) FROM [Feedback] WHERE [Email] = @Email";
                    OleDbCommand checkCmd = new OleDbCommand(checkQuery, dbConn);
                    checkCmd.Parameters.AddWithValue("@Email", TextBox1.Text);

                    int count = (int)checkCmd.ExecuteScalar();

                    if (count <= 0)
                    {
                        Label2.Text = "Student with that email does not exist";
                        return; // stop further execution
                    }

                    //display the details of stutdent
                    string sqlcommand1 = "SELECT * FROM [Feedback] WHERE [Email] = @email";
                    OleDbCommand cmd1 = new OleDbCommand(sqlcommand1, dbConn);

                    cmd1.Parameters.AddWithValue("@email", TextBox1.Text);
                    
                    OleDbDataReader student = cmd1.ExecuteReader();
                    DetailsView1.DataSource = student;
                    DetailsView1.DataBind();
                    dbConn.Close();
                }
            }
        }
    }
}