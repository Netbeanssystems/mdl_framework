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
    public partial class passTest : System.Web.UI.Page
    {
        SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["mdlcconnect"].ConnectionString);

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void sub_btn_Click(object sender, EventArgs e)
        {
            string txtpass = password.Text;
           string lastthree = txtpass.Substring(txtpass.Length -3);
            conn.Open();
            SqlCommand cmd = new SqlCommand("sp_ESP", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@calltype", 4);
            cmd.Parameters.AddWithValue("@Emp_id", txt_username.Text);
            cmd.Parameters.AddWithValue("@pass", txtpass);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            //EPS.DataSource = dt;
            //EPS.DataBind();

        }
    }
}