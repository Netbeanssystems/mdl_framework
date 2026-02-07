using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

public partial class Thankyou : System.Web.UI.Page
{
    public static string connect = ConfigurationManager.ConnectionStrings["MDLVendorconnect"].ConnectionString;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["id"] != null )
        {
            if (!IsPostBack)
            {
                BindGrid();
            }
        }
        else
        {
            Response.Redirect("");
        }
      
    }
    public void BindGrid()
    {
        using (SqlConnection con = new SqlConnection(connect))
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("Usp_getpaymentdetail", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@paymentid", Session["id"].ToString());
            //cmd.Parameters.AddWithValue("@paymentid", "527527161824524");
            cmd.Parameters.AddWithValue("@calltype", 2);
            cmd.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                lblordernum.Text = dt.Rows[0]["PaymentId"].ToString();
                lbltrannum.Text = dt.Rows[0]["TransactionId"].ToString();
                lblcurrency.Text = dt.Rows[0]["CurrencyCode"].ToString();
                lbldate.Text = dt.Rows[0]["Paymentdate"].ToString();
                lblamount.Text = dt.Rows[0]["Amount"].ToString();
                lblstatus.Text = dt.Rows[0]["Status"].ToString();
            }
            con.Close();
        }
    }
	protected void btnredirect_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/mdlapprentice/Dashboard.aspx");
    }
}