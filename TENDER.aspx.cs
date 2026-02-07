using ServiceProvider;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Globalization;
using DocumentFormat.OpenXml.Office.Word;

public partial class TENDER : System.Web.UI.Page    
{
    private string connectionString = ConfigurationManager.ConnectionStrings["MDLVendorconnect"].ToString();
    SHA512Helper sHA512Helper = new SHA512Helper(); //akash
    protected void Page_Load(object sender, EventArgs e)
    {
        FillCaptcha();
    }

    protected void imgrefress_Click(object sender, ImageClickEventArgs e)
    {
        FillCaptcha();
    }

    public void FillCaptcha()
    {
     
        Random res = new Random();
        String ran = "";
        string str = "abcdefghpqrstuvwxyzABCDEFGHIJKLMNOPXYZ1234567890@#$%$";
        int size = 6;
        for (int i = 0; i < size; i++)
        {
            int x = res.Next(str.Length);
            ran = ran + str[x];
        }
        string checkCode = ran;
        Session["captcha"] = ran;
        Image1.ImageUrl = "balanceconfirmation/GenerateCaptcha.aspx?" + DateTime.Now.Ticks.ToString();

        string captcha = Session["captcha"].ToString();
        string captchahash = sHA512Helper.sha512hash(captcha);
        Session["captchahash"] = captchahash;
    }



    protected void rblpayment_SelectedIndexChanged(object sender, EventArgs e)
    {
        if(rblpayment.SelectedValue == "Individual")
        {
            divIndividual.Visible = true;
            divorganisation.Visible = false;
        }
        else
        {
            divIndividual.Visible = false;
            divorganisation.Visible = true;
        }
    }

    protected void btnback_Click(object sender, EventArgs e)
    {

    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        //txtpaycategory.Text = "";
        txtorderno.Text = "";
        txtvendorcode.Text = "";
        txtVendorPan.Text = "";
        txtvenderRepName.Text = "";
        txtVendorAdd.Text = "";
        txtPayment.Text = "";
        txtVRemarks.Text = "";
        txtMDLExec.Text = "";
        txtvenmobile.Text = "";
        txtVemail.Text = "";
        txtamount.Text = "";
        txtremarks.Text = "";
        txtname.Text = "";
        txtdob.Text = "";
        txtmob.Text = "";
        txtemail.Text = "";
        txtyourname.Text = "";
        txtorgnum.Text = "";
        txtOrganisation.Text = "";
        txtDOincorp.Text = "";
        txtorgemail.Text = "";

    }

    protected void btnNext_Click(object sender, EventArgs e)
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            using (SqlCommand command = new SqlCommand("Usp_PaymentTender", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                // Add parameters
                command.Parameters.AddWithValue("@PaymentCategory", txtpaycategory.Text);
                command.Parameters.AddWithValue("@TenderNo", txtorderno.Text);
                command.Parameters.AddWithValue("@VendorNameOrCode", txtvendorcode.Text);
                command.Parameters.AddWithValue("@VendorPan", txtVendorPan.Text);
                command.Parameters.AddWithValue("@VendorRepresentativeName", txtvenderRepName.Text);
                command.Parameters.AddWithValue("@VendorAddress", txtVendorAdd.Text);
                command.Parameters.AddWithValue("@PaymentPupose", txtPayment.Text);
                command.Parameters.AddWithValue("@Remarks", txtVRemarks.Text);
                command.Parameters.AddWithValue("@MDLExecutiveName", txtMDLExec.Text);
                command.Parameters.AddWithValue("@VendorMobileNumber", txtvenmobile.Text);
                command.Parameters.AddWithValue("@Emailid", txtVemail.Text);
                command.Parameters.AddWithValue("@Amount", txtamount.Text);
                command.Parameters.AddWithValue("@RemarkSecond", txtremarks.Text);
                command.Parameters.AddWithValue("@Name", txtname.Text);
                command.Parameters.AddWithValue("@DateofBirth", txtdob.Text);
                command.Parameters.AddWithValue("@Mobile", txtmob.Text);
                command.Parameters.AddWithValue("@UserEmailid", txtemail.Text);
                command.Parameters.AddWithValue("@Createdate", DateTime.Now);
                command.Parameters.AddWithValue("@UserName", txtyourname.Text);
                command.Parameters.AddWithValue("@Organum", txtorgnum.Text);
                command.Parameters.AddWithValue("@OrgaName", txtOrganisation.Text);
                DateTime dateOfIncorporation;
                if (DateTime.TryParseExact(txtDOincorp.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out dateOfIncorporation))
                {
                    command.Parameters.AddWithValue("@DateofIncor", dateOfIncorporation);
                }
                command.Parameters.AddWithValue("@OrgaEmail", txtorgemail.Text);
                command.Parameters.AddWithValue("@IpAddress", "34");
               // command.Parameters.AddWithValue("@Calltype", param2);

                try
                {
                    connection.Open();
                    SqlDataAdapter da = new SqlDataAdapter(command);
                    DataSet ds = new DataSet();
                    da.Fill(ds);
                    //command.ExecuteNonQuery();
                    string str = ds.Tables[0].Rows[0][0].ToString();
                    Session["id"] = str;
                    Session["type"] = "Tender";
                    Response.Redirect("/app/Paynow.aspx");
                }
                catch (Exception ex)
                {
                    // Handle exception
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }
    }
}