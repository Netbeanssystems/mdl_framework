using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using DocumentFormat.OpenXml.Office2010.Excel;

public partial class Thankyou : System.Web.UI.Page
{
    public static string connect = ConfigurationManager.ConnectionStrings["MDLVendorconnect"].ConnectionString;
    protected void Page_Load(object sender, EventArgs e)
    {
        //if (Session["id"] != null )
        //{
        //    if (!IsPostBack)
        //    {
        //        BindGrid();
        //    }
        //}
        //else
        //{
        //    Response.Redirect("");
        //}
        BindGrid();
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
                Session["TranID"] = lbltrannum.Text;
            }
            con.Close();
        }
    }

    protected void btnredirect_Click(object sender, EventArgs e)
    {
        Response.Redirect("/mdlapprentice/Dashboard.aspx");
    }

    public void Bindslipdata()
    {
        using (SqlConnection con = new SqlConnection(connect))
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("dbo_mdl.usp_App_GetUserDatabyRegidANDJobId", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Job_Id", Session["job_id"].ToString());
            cmd.Parameters.AddWithValue("@reg_Id", Session["reg_id"].ToString());
            cmd.Parameters.AddWithValue("@TransactionId", Session["TranID"].ToString());

            //cmd.Parameters.AddWithValue("@calltype", 2);
            cmd.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                lbltransactionid.Text = dt.Rows[0]["PaymentId"].ToString();
                lbltrandate.Text = dt.Rows[0]["paymentdate"].ToString();
                lblbankrefrence.Text = dt.Rows[0]["TransactionId"].ToString();
                lblamount1.Text = dt.Rows[0]["Amount"].ToString();
                lbladvertisementnumber.Text = dt.Rows[0]["Advertisement_no"].ToString();
                lblapplicantname.Text = dt.Rows[0]["first_name"].ToString() + " " + dt.Rows[0]["middle_name"].ToString() + " " + dt.Rows[0]["last_name"].ToString();
                lblpostappiedfor.Text = dt.Rows[0]["Job_title"].ToString();
                lbljobregisnum.Text = dt.Rows[0]["Job_reg_No"].ToString();
                lblcategory.Text = dt.Rows[0]["Category"].ToString();
                lbldateofbirth.Text = dt.Rows[0]["date_of_birth"].ToString();
                lblapplicationsubmissiondate.Text = dt.Rows[0]["Added_On"].ToString();
                lblmobile.Text = dt.Rows[0]["mobile_no"].ToString();
                lblemailid.Text = dt.Rows[0]["primary_email"].ToString();
            }
            con.Close();
        }
    }

    public void Bindslipdataforhrprms()
    {
        using (SqlConnection con = new SqlConnection(connect))
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("dbo_mdl.usp_App_GetDatabyRegidANDJobId", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Job_Id", Session["job_id"].ToString());
            cmd.Parameters.AddWithValue("@TransactionId", Session["TranID"].ToString());
            cmd.ExecuteNonQuery();
            lnkbutton.Text = "Id, " + Session["job_id"].ToString() + "Trans, " + Session["TranID"].ToString();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                lblhrprmspaymentid.Text = dt.Rows[0]["PaymentId"].ToString();
                lblhrprmspaymentdate.Text = dt.Rows[0]["Paymentdate"].ToString();
                lblhrprmstransactionid.Text = dt.Rows[0]["TransactionId"].ToString();
                lblhrprmsamount.Text = dt.Rows[0]["Amount"].ToString();
                lblhrprmsstatus.Text = dt.Rows[0]["Status"].ToString();
                lblhrprmsempcategory.Text = dt.Rows[0]["Empcategory"].ToString();
                lblhrprmempname.Text = dt.Rows[0]["Empname"].ToString();
                lblhrprmempnum.Text = dt.Rows[0]["EmpNum"].ToString();
                lblhrprmsempcategorymedicalscheme.Text = dt.Rows[0]["Empcategory"].ToString();
                lblhrprmsdop.Text = dt.Rows[0]["DOP"].ToString();
                lblhrprmsscheme.Text = dt.Rows[0]["Scheme"].ToString();
                lblhrprmsspousename.Text = dt.Rows[0]["SpouseNAme"].ToString();
                lblhrprmsmobile.Text = dt.Rows[0]["Mobile"].ToString();
                lblhrprmsemail.Text = dt.Rows[0]["Email"].ToString();
                lblhrprmsaddress.Text = dt.Rows[0]["Address"].ToString();
                lblhrprmspincode.Text = dt.Rows[0]["Pincode"].ToString();
                lblhrprmsregamount.Text = dt.Rows[0]["RegAmount"].ToString();
                lblhrprmsremarks.Text = dt.Rows[0]["Remarks"].ToString();
                lblhrprmscreatedate.Text = dt.Rows[0]["Createdate"].ToString();
            }
            string script = "CallPrint('divHRPRMSData');";
            ClientScript.RegisterStartupScript(this.GetType(), "Thankyou", script, true);
            con.Close();
        }
    }

    public void Bindslipdataforsecuritypassfee()
    {
        using (SqlConnection con = new SqlConnection(connect))
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("dbo_mdl.usp_App_GetDatabyRegidANDJobId", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Job_Id", Session["job_id"].ToString());
            cmd.Parameters.AddWithValue("@TransactionId", Session["TranID"].ToString());
            cmd.ExecuteNonQuery();
            lnkbutton.Text = "Id, " + Session["job_id"].ToString() + "Trans, " + Session["TranID"].ToString();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                lblsecuritypassfeepaymentid.Text = dt.Rows[0]["PaymentId"].ToString();
                lblsecuritypassfeepaymentdate.Text = dt.Rows[0]["Paymentdate"].ToString();
                lblsecuritypassfeetransactionid.Text = dt.Rows[0]["TransactionId"].ToString();
                lblsecuritypassfeeamount.Text = dt.Rows[0]["Amount"].ToString();
                lblsecuritypassfeestatus.Text = dt.Rows[0]["Status"].ToString();
                lblsecuritypassfeepono.Text = dt.Rows[0]["Pono"].ToString();
                lblsecuritypassfeevendorname.Text = dt.Rows[0]["VendorName"].ToString();
                lblsecuritypassfeesupervisorname.Text = dt.Rows[0]["Supervisorname"].ToString();
                lblsecuritypassfeepasstype.Text = dt.Rows[0]["Passtype"].ToString();
                lblsecuritypassfeeremarksforpass.Text = dt.Rows[0]["Remarksforpass"].ToString();
                lblsecuritypassfeenumberofissue.Text = dt.Rows[0]["Numberofissue"].ToString();
                lblsecuritypassfeemobile.Text = dt.Rows[0]["Mobile"].ToString();
                lblsecuritypassfeeemail.Text = dt.Rows[0]["Email"].ToString();
                lblsecuritypassfeesecurityamount.Text = dt.Rows[0]["SecurityAmount"].ToString();
                lblsecuritypassfeesecurityremarks.Text = dt.Rows[0]["Remarks"].ToString();
                lblsecuritypassfeesecuritycreatedate.Text = dt.Rows[0]["Createdate"].ToString();
            }
            string script = "CallPrint('divSECURITYPASSFEEData');";
            ClientScript.RegisterStartupScript(this.GetType(), "Thankyou", script, true);
            con.Close();
        }
    }

    public void Bindslipdatafortender()
    {
        using (SqlConnection con = new SqlConnection(connect))
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("dbo_mdl.usp_App_GetDatabyRegidANDJobId", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Job_Id", Session["job_id"].ToString());
            cmd.Parameters.AddWithValue("@TransactionId", Session["TranID"].ToString());
            cmd.ExecuteNonQuery();
            lnkbutton.Text = "Id, " + Session["job_id"].ToString() + "Trans, " + Session["TranID"].ToString();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            if (dt.Rows.Count > 0)
            {
                lbltenderpaymentid.Text = dt.Rows[0]["PaymentId"].ToString();
                lbltenderpaymentdate.Text = dt.Rows[0]["Paymentdate"].ToString();
                lbltendertransactionid.Text = dt.Rows[0]["TransactionId"].ToString();
                lbltenderamount.Text = dt.Rows[0]["Amount"].ToString();
                lbltenderstatus.Text = dt.Rows[0]["Status"].ToString();

                lbltenderno.Text = dt.Rows[0]["TenderNo"].ToString();
                lbltendervendornameorcode.Text = dt.Rows[0]["VendorNameOrCode"].ToString();
                lbltendervendorpan.Text = dt.Rows[0]["VendorPan"].ToString();
                lbltendervendorrepresentativename.Text = dt.Rows[0]["VendorRepresentativeName"].ToString();
                lbltendervendoraddress.Text = dt.Rows[0]["VendorAddress"].ToString();
                lbltenderpaymentpupose.Text = dt.Rows[0]["PaymentPupose"].ToString();
                lbltendermdlexecutivename.Text = dt.Rows[0]["MDLExecutiveName"].ToString();
                lbltendervendormobilenumber.Text = dt.Rows[0]["VendorMobileNumber"].ToString();
                lbltenderemailid.Text = dt.Rows[0]["Emailid"].ToString();
                lbltendertenderamount.Text = dt.Rows[0]["TenderAmount"].ToString();
                lbltenderremarks.Text = dt.Rows[0]["Remarks"].ToString();
                lbltendercreatedate.Text = dt.Rows[0]["Createdate"].ToString();
            }
            string script = "CallPrint('divTENDERData');";
            ClientScript.RegisterStartupScript(this.GetType(), "Thankyou", script, true);
            con.Close();
        }
    }

    protected void lnkbutton_Click(object sender, EventArgs e)
    {
        if (Session["paymentType"].ToString() == "HR-PRMS-REGISTRATION")
        {
            Bindslipdataforhrprms();
        }
        else if (Session["paymentType"].ToString() == "SECURITYPASSFEE")
        {
            Bindslipdataforsecuritypassfee();
        }
        else if (Session["paymentType"].ToString() == "Tender")
        {
            Bindslipdatafortender();
        }
        else
        { }
    }
}