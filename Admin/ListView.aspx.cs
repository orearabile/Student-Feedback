using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.OleDb;
using System.Linq;
using System.Reflection.Emit;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PortFolio
{
    public partial class ListView : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string CS = ConfigurationManager.ConnectionStrings["Connectionstring"].ConnectionString;
                using (OleDbConnection dbConn = new OleDbConnection(CS))
                {
                    string sqlCommand = "SELECT [Email] FROM [Feedback]";
                    OleDbCommand cmd = new OleDbCommand(sqlCommand, dbConn);
                    dbConn.Open();

                    using (OleDbDataReader reader = cmd.ExecuteReader())
                    {
                        System.Data.DataTable dt = new System.Data.DataTable();
                        dt.Load(reader);

                        DropDownList1.DataSource = dt;
                        DropDownList1.DataTextField = "Email";
                        DropDownList1.DataValueField = "Email";
                        DropDownList1.DataBind();
                    }
                }

                // Optionally add a default item
                DropDownList1.Items.Insert(0, new ListItem("-- Select an Email --", ""));
            }

        }

        protected void DropDownList1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedEmail = DropDownList1.SelectedValue;

            if (!string.IsNullOrEmpty(selectedEmail))
            {
                string CS = ConfigurationManager.ConnectionStrings["Connectionstring"].ConnectionString;
                using (OleDbConnection dbConn = new OleDbConnection(CS))
                {
                    string sqlCommand = "SELECT * FROM [Feedback] WHERE [Email] = @Email";
                    OleDbCommand cmd = new OleDbCommand(sqlCommand, dbConn);
                    cmd.Parameters.AddWithValue("@Email", selectedEmail);
                    dbConn.Open();

                    using (OleDbDataReader reader = cmd.ExecuteReader())
                    {
                        DataTable dt = new DataTable();
                        dt.Load(reader);
                        GridView1.DataSource = dt;
                        GridView1.DataBind();
                    }
                }
            }
            else
            {
                GridView1.DataSource = null;
                GridView1.DataBind();
            }
        }
    }
    
}