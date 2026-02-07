using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace work
{
	public partial class test : System.Web.UI.Page
	{
      SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["mdlcconnect"].ConnectionString);

        protected void Page_Load(object sender, EventArgs e)
		{

		}

        protected void submit_Click(object sender, EventArgs e)
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("sp_Test", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@calltype", 1);
            cmd.Parameters.AddWithValue("@Emp_id", txtuser.Text);
            cmd.Parameters.AddWithValue("@pass", txtpass.Text);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
        }
    }
}