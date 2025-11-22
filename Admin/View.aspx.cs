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
    public partial class View : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string CS;
                CS = ConfigurationManager.ConnectionStrings["Connectionstring"].ConnectionString;
                
                OleDbConnection dbConn = new OleDbConnection(CS);

                string sqlcmd = "SELECT * FROM [Feedback]";
                OleDbCommand cmd = new OleDbCommand(sqlcmd, dbConn);

                dbConn.Open();
                OleDbDataReader student = cmd.ExecuteReader();
                GridView1.DataSource =student;
                GridView1.DataBind();
                dbConn.Close();
            }

        }
    }
}