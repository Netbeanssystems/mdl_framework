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

public partial class TOPUP : System.Web.UI.Page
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
        txtcategory.Text = "";
        ddlempcategory.ClearSelection();
        txtEmpName.Text = "";
        txtEmpNu.Text = "";
        txtDOP.Text = "";
        ddlCoverage.ClearSelection();
        txtAmount.Text = "";
        ddlAmount.ClearSelection();
        txtRemark.Text = "";
        txtname.Text = "";
        txtmob.Text = "";
        txtdob.Text = "";
        txtemail.Text = "";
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
            using (SqlCommand command = new SqlCommand("Usp_PaymentTender", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                // Add parameters
                command.Parameters.AddWithValue("@PaymentCategory", txtcategory.Text);
                command.Parameters.AddWithValue("@TenderNo", ddlempcategory.SelectedItem.Text);
                command.Parameters.AddWithValue("@VendorNameOrCode", txtEmpName.Text);
                command.Parameters.AddWithValue("@VendorPan", txtEmpNu.Text);
                command.Parameters.AddWithValue("@VendorRepresentativeName", txtDOP.Text);
                command.Parameters.AddWithValue("@VendorAddress", ddlCoverage.SelectedItem.Text);
                command.Parameters.AddWithValue("@PaymentPupose", txtAmount.Text);
                command.Parameters.AddWithValue("@Remarks", ddlAmount.SelectedItem.Text);
                command.Parameters.AddWithValue("@MDLExecutiveName", txtRemark.Text);
                command.Parameters.AddWithValue("@VendorMobileNumber", txtname.Text);
                command.Parameters.AddWithValue("@Emailid", txtmob.Text);
                command.Parameters.AddWithValue("@Amount", txtdob.Text);
                command.Parameters.AddWithValue("@RemarkSecond", txtemail.Text);
                command.Parameters.AddWithValue("@Name", txtyourname.Text);
                command.Parameters.AddWithValue("@DateofBirth", txtorgnum.Text);
                command.Parameters.AddWithValue("@Mobile", txtOrganisation.Text);
                command.Parameters.AddWithValue("@Createdate", DateTime.Now);
                command.Parameters.AddWithValue("@UserName", txtorgemail.Text);
                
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
                    command.ExecuteNonQuery();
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