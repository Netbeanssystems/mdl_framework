using Com.MDL.Services;
using ServiceProvider;
using System;
using System.Data;
using System.Web;

public partial class PayNow : System.Web.UI.Page

{
    jobportal objdal = new jobportal();
    IApp_User objApp = new App_User();
    string amount = string.Empty;
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Session["type"].ToString() == "1" || Session["type"].ToString() == "JobPortal")
            {
                if (Request.QueryString["id"] != null)
                {

                    getdata();
                }
                else
                {
                    amount = Session["Fees"].ToString();
                    encriptData();
                }
            }
            else if (Session["type"].ToString() == "Tender" || Session["type"].ToString() == "HR-PRMS-REGISTRATION" || Session["type"].ToString() == "SECURITYPASSFEE")
            {
                //amount = Session["amount"].ToString();
                amount = "1";
                encriptData();
            }
        }

    }

    public void getdata()
    {
        Session["job_id"] = objdal.Decode(Request.QueryString["id"].ToString());

        // Response.Write(Session["job_id"] +" "+Session["reg_id"]);
        // Response.End();
        string Where = "  Where  ";
        Where += " tbl_App_Job_Applicants.Id='" + objdal.Decode(Request.QueryString["id"].ToString()) + "' AND dbo_mdl.tbl_App_Shipment.IsPaid='N' AND ";
        Where += " tbl_App_Job_Applicants.reg_Id='" + objdal.Decode(Request.QueryString["reg_id"].ToString()) + "'  ";
        DataSet ds = objApp.App_GetApplicantFeesDetails(Where);
        if (ds.Tables[0].Rows.Count > 0)
        {
            //Session["post_id"] = lbl_JobTitle1.Text = ds.Tables[0].Rows[0]["ApplicantJobID"].ToString();
            //lbl_JobTitle.Text = lbl_JobTitle1.Text = ds.Tables[0].Rows[0]["Job_title"].ToString();
            amount = ds.Tables[0].Rows[0]["Exam_Fee"].ToString();
            //hf_Job_reg_No.Value = ds.Tables[0].Rows[0]["Job_reg_No"].ToString();
            //hf_primary_email.Value = ds.Tables[0].Rows[0]["primary_email"].ToString();
            //hf_mobile_no.Value = ds.Tables[0].Rows[0]["mobile_no"].ToString();
            // int Amount = Convert.ToInt32(amount);
            encriptData();
        }
        else
        {
            Response.Redirect("Dashboard.aspx", false);
        }
    }

    public void encriptData()
    {
        string others = "";
        if (Session["type"].ToString() == "1" || Session["type"].ToString() == "JobPortal") others = Session["type"].ToString() + "," + Session["Tendertypt"] + "," + Session["job_id"] + "," + Session["reg_id"];
        else if (Session["type"].ToString() == "Tender" || Session["type"].ToString() == "HR-PRMS-REGISTRATION" || Session["type"].ToString() == "SECURITYPASSFEE") others = Session["type"] + "," + Session["id"].ToString();
        string MID = merchantId.Text;
        string Collaborator_Id = collaboratorId.Text;
        string Operating_Mode = operatingMode.Text;
        string Country = CountryCode.Text;
        string Currency = currency_Code.Text;
        string Amount = amount;
        string Order_Number = orderNumber.Text;
        string Other_Details = others;
        string Success_URL = successUrl.Text;
        string Failure_URL = failureUrl.Text;
    
        AES256 aes = new AES256();

        DateTime now = DateTime.Now;

        //Order_Number = now.ToString("MdMdHHmmyyMyy");
        Order_Number = GenerateOrderNumber();

        orderNumber.Text = Order_Number;

        Session["order"] = Order_Number;


        HttpCookie myCookie = new HttpCookie("MyCookie");

        myCookie["order"] = Order_Number;


        string key_Array = "A7C9F96EEE0602A61F184F4F1B92F0566B9E61D98059729EAD3229F882E81C3A";
        //string key_Array = "tgqVp8e2sHpAywivUuORO9TooVqSIAmVnCw5YG3t18M=";

        string Requestparameter = MID + "|" + Operating_Mode + "|" + Country + "|" + Currency + "|" + Amount + "|" + Other_Details + "|" + Success_URL + "|" + Failure_URL + "|" + Collaborator_Id + "|" + Order_Number + "|" + txtMerCustomerId.Text + "|" + txtpayMode.Text + "|" + txtAccessmedium.Text + "|" + txtTransSource.Text;


        string EncryptedParam = aes.Encrypt(Requestparameter, key_Array);

        //string EncryptedParam = Encrypt(Requestparameter, key_Array);

        requestparams.Value = EncryptedParam;


    }

    protected void chkConfirm_CheckedChanged(object sender, EventArgs e)
    {
        //if (chkConfirm.Checked)
        //{
        //    encriptData();
        //}
    }

    public static string GenerateOrderNumber()
    {
        // Generate a unique order number based on current timestamp and a random number
        string timestamp = DateTime.Now.ToString("yyyyMMddHHmmss");
        string randomPart = new Random().Next(1000, 9999).ToString(); // Random number between 1000 and 9999

        return $"{timestamp}{randomPart}";
    }

    protected void btn1_Click(object sender, EventArgs e)
    {
        encriptData();
    }

    // protected void chkConfirm_CheckedChanged1(object sender, EventArgs e)
    // {
    // if (chkConfirm.Checked)
    // {
    // encriptData();
    // }
    // }
}