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

public partial class HRPRMS_REGISTRATION : System.Web.UI.Page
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
        ddlempcat.ClearSelection();
        txtEmpName.Text = "";
        txtEmpNu.Text = "";
        txtDOP.Text = "";
        ddlscheme.ClearSelection();
        txtSpouseName.Text = "";
        txtMobile.Text = "";
        txtMobile2.Text = "";
        txtEmail.Text = "";
        txtAdd1.Text = "";
        txtAdd2.Text = "";
        txtAdd3.Text = "";
        txtAdd4.Text = "";
        txtPinCode.Text = "";
        txtRegAmount.Text = "";
        // txtAmount.Text = ""; // commented out because it's not clear which field it refers to
        txtRemark.Text = "";
        txtname.Text = "";
        txtmob.Text = "";
        txtdob.Text = "";
        //txtemaiid.Text = "";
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
            using (SqlCommand command = new SqlCommand("Usp_PaymentHRPRMS", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                // Add parameters
                command.Parameters.AddWithValue("@PaymentCategory", txtcategory.Text);
                command.Parameters.AddWithValue("@Empcategory", ddlempcat.SelectedItem.Text);
                command.Parameters.AddWithValue("@Empname", txtEmpName.Text);
                command.Parameters.AddWithValue("@EmpNum", txtEmpNu.Text);
                command.Parameters.AddWithValue("@DOP", txtDOP.Text);
                command.Parameters.AddWithValue("@Scheme", ddlscheme.SelectedItem.Text);
                command.Parameters.AddWithValue("@SpouseNAme", txtSpouseName.Text);
                command.Parameters.AddWithValue("@Mobile", txtMobile.Text);
                command.Parameters.AddWithValue("@Mobile2", txtMobile2.Text);
                command.Parameters.AddWithValue("@Email", txtEmail.Text);
                command.Parameters.AddWithValue("@Address", txtAdd1.Text);
                command.Parameters.AddWithValue("@Address2", txtAdd2.Text);
                command.Parameters.AddWithValue("@Address3", txtAdd3.Text);
                command.Parameters.AddWithValue("@Address4", txtAdd4.Text);
                command.Parameters.AddWithValue("@Pincode", txtPinCode.Text);
                command.Parameters.AddWithValue("@RegAmount", txtRegAmount.Text);
                //command.Parameters.AddWithValue("@MDLExecutiveName", txtAmount.Text);
                command.Parameters.AddWithValue("@Remarks", txtRemark.Text);
                
                command.Parameters.AddWithValue("@Indname", txtname.Text);
                command.Parameters.AddWithValue("@Indmob", txtmob.Text);
                command.Parameters.AddWithValue("@Inddob", txtdob.Text);
                //command.Parameters.AddWithValue("@Indemail", txtemaiid.Text);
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
                    Session["type"] = "HR-PRMS-REGISTRATION";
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

    protected void ddlscheme_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (ddlscheme.SelectedValue == "2" || ddlscheme.SelectedValue == "3") divSpouseName.Visible = true;
        else divSpouseName.Visible = false;
    }
}