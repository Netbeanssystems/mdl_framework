using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Activities.Expressions;

public partial class control_PaymentDetail : System.Web.UI.Page
{
    public static string connect = ConfigurationManager.ConnectionStrings["MDLVendorconnect"].ConnectionString;
   // public static SqlConnection con = new SqlConnection();
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["User_id"] != null && Session["User_id"].ToString() == "PaymentAdmin01")
        {
            if (!IsPostBack)
            {
                BindGrid();
            }
        }
        else
        { 
            Response.Redirect("Login.aspx");
        }

    }
    public void BindGrid()
    {
        using (SqlConnection con = new SqlConnection(connect))
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("Usp_getpaymentdetail", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Paymenttype", ddlformtype.SelectedItem.Text);
            cmd.Parameters.AddWithValue("@Fromdate", txtfromDate.Text);
            cmd.Parameters.AddWithValue("@Todate", txtToDate.Text);
            cmd.Parameters.AddWithValue("@calltype", 1);
            //SqlCommand cmd = new SqlCommand("Select Hodname from Hodmaster", con);
            cmd.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            ViewState["myViewState"] = dt;


            if (dt.Rows.Count > 0)
            {
                GVpayment.DataSource = dt;
                GVpayment.DataBind();
            }
            con.Close();
        }
    }
}