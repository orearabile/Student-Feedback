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
    public partial class FeedBack : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
           

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            if(RequiredFieldValidator1.IsValid && RequiredFieldValidator2.IsValid && RequiredFieldValidator3.IsValid)
            {
                string CS = ConfigurationManager.ConnectionStrings["Connectionstring"].ConnectionString;
                using (OleDbConnection dbConn = new OleDbConnection(CS))
                {
                    dbConn.Open();

                    // 🔹 Check if email already exists
                    string checkQuery = "SELECT COUNT(*) FROM [Feedback] WHERE [Email] = @Email";
                    OleDbCommand checkCmd = new OleDbCommand(checkQuery, dbConn);
                    checkCmd.Parameters.AddWithValue("@Email", TextBox2.Text);

                    int count = (int)checkCmd.ExecuteScalar();

                    if (count > 0)
                    {
                        Label4.Text = "You have already sent your feedback.";
                        return; // stop further execution
                    }

                    // 🔹 Insert new feedback
                    string sqlcommand1 = "INSERT INTO [Feedback] ([Name], [Email], [FeedBack]) VALUES (@name, @email, @feedback)";
                    OleDbCommand cmd1 = new OleDbCommand(sqlcommand1, dbConn);
                    cmd1.Parameters.AddWithValue("@name", TextBox1.Text);
                    cmd1.Parameters.AddWithValue("@Email", TextBox2.Text);
                    cmd1.Parameters.AddWithValue("@feedback", TextArea1.Value);

                    int returnCode = cmd1.ExecuteNonQuery();

                    if (returnCode == 1)
                    {
                        Label4.Text = "You have submitted the feedback.";
                        TextBox1.Text = string.Empty;
                        TextBox2.Text = string.Empty;
                        TextArea1.Value = string.Empty;
                    }
                    else
                        Label4.Text = "There was a problem in submitting your info.";
                }
            }

        }
    }
}