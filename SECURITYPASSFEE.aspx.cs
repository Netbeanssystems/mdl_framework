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

public partial class SECURITYPASSFEE : System.Web.UI.Page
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
        if (rblpayment.SelectedValue == "Individual")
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
        //txtcategory.Text = "";
      //  ddlCoverage.ClearSelection();
        txtPONO.Text = "";
        txtVendorName.Text = "";
        txtSupervisorName.Text = "";
       // ddlCoverage.ClearSelection();
        txtRemarksForPass.Text = "";
        txtNumberOfIssue.Text = "";
        txtMobile.Text = "";
        txtEmail.Text = "";
        txtAmount.Text = "";
        txtAmount2.Text = "";
        txtRemark.Text = "";
        txtname.Text = "";
        txtmob.Text = "";
        txtdob.Text = "";
        txtemailid.Text = "";
        txtyourname.Text = "";
        txtorgnum.Text = "";
        txtOrganisation.Text = "";
        txtorgemail.Text = "";
        txtDOincorp.Text = "";

    }

    protected void btnNext_Click(object sender, EventArgs e)
    {
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            using (SqlCommand command = new SqlCommand("Usp_PaymentSecurityFee", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                // Add parameters
                command.Parameters.AddWithValue("@PaymentCategory", txtcategory.Text);
                //command.Parameters.AddWithValue("@Coverage", ddlCoverage.SelectedItem.Text);
                command.Parameters.AddWithValue("@Pono", txtPONO.Text);
                command.Parameters.AddWithValue("@VendorName", txtVendorName.Text);
                command.Parameters.AddWithValue("@Supervisorname", txtSupervisorName.Text);
                command.Parameters.AddWithValue("@Passtype", ddlCoverage.SelectedItem.Text);
                command.Parameters.AddWithValue("@Remarksforpass", txtRemarksForPass.Text);
                command.Parameters.AddWithValue("@Numberofissue", txtNumberOfIssue.Text);
                command.Parameters.AddWithValue("@Mobile", txtMobile.Text);
                command.Parameters.AddWithValue("@Email", txtEmail.Text);
                command.Parameters.AddWithValue("@Amount", txtAmount.Text);
                command.Parameters.AddWithValue("@Amount2", txtAmount2.Text);
                command.Parameters.AddWithValue("@Remarks", txtRemark.Text);


                command.Parameters.AddWithValue("@Indname", txtname.Text);
                command.Parameters.AddWithValue("@Indmob", txtmob.Text);
                command.Parameters.AddWithValue("@Inddob", txtdob.Text);
                command.Parameters.AddWithValue("@Indemail", txtemailid.Text);
                command.Parameters.AddWithValue("@OrgYourName", txtyourname.Text);
                command.Parameters.AddWithValue("@Orgnum", txtorgnum.Text);
                command.Parameters.AddWithValue("@Organisation", txtOrganisation.Text);
                command.Parameters.AddWithValue("@Createdate", DateTime.Now);
                command.Parameters.AddWithValue("@OrgEmail", txtorgemail.Text);

                DateTime dateOfIncorporation;
                if (DateTime.TryParseExact(txtDOincorp.Text, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out dateOfIncorporation))
                {
                    command.Parameters.AddWithValue("@DateofIncor", dateOfIncorporation);
                }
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
                    Session["type"] = "SECURITYPASSFEE";
                    Response.Redirect("/app/Paynow.aspx");
                    //command.ExecuteNonQuery();
                    //Session["Tendertypt"] = txtcategory.Text.ToString();
                    //Response.Redirect("Paynow.aspx");
                }
                catch (Exception ex)
                {
                    // Handle exception
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }

    }

    protected void ddlCoverage_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlCoverage.SelectedValue == "8") divRemarksForPass.Visible = true;
        else divRemarksForPass.Visible = false;
    }
}