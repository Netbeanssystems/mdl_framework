using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Security.Cryptography.X509Certificates;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ServiceProvider;
using System.Data;
using Com.MDL.Services;
using System.Configuration;
using System.Collections.Specialized;

public partial class MDLApprentice_mdlapprentice_payresponse : System.Web.UI.Page
{
    jobportal objdal = new jobportal();
    IApp_User objApp = new App_User();

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                NameValueCollection nvc = Request.Form;

                if (Request.Params["mmp_txn"] != null)
                {
                    string postingmmp_txn = Request.Params["mmp_txn"].ToString();
                    string postingmer_txn = Request.Params["mer_txn"].ToString();
                    string postinamount = Request.Params["amt"].ToString();
                    string postingprod = Request.Params["prod"].ToString();
                    string postingdate = Request.Params["date"].ToString();
                    string postingbank_txn = Request.Params["bank_txn"].ToString();
                    string postingf_code = Request.Params["f_code"].ToString();
                    string postingbank_name = Request.Params["bank_name"].ToString();
                    string signature = Request.Params["signature"].ToString();
                    string postingdiscriminator = Request.Params["discriminator"].ToString();
                    string AdditionalDetails = Request.Params["udf9"].ToString();
                    string[] addnl_param = AdditionalDetails.Split(',');
                    string reg_id = addnl_param[0].ToString().Trim();
                    string job_id = addnl_param[1].ToString().Trim();

                    string respHashKey = "fdb412b361e33378d0";
                    string ressignature = "";
                    string strsignature = postingmmp_txn + postingmer_txn + postingf_code + postingprod + postingdiscriminator + postinamount + postingbank_txn;
                    byte[] bytes = Encoding.UTF8.GetBytes(respHashKey);
                    byte[] b = new System.Security.Cryptography.HMACSHA512(bytes).ComputeHash(Encoding.UTF8.GetBytes(strsignature));
                    ressignature = byteToHexString(b).ToLower();

                    if (signature == ressignature)
                    {
                        if (postingf_code == "Ok")
                        {
                            object[] Updatedata = new object[5];
                            Updatedata[0] = job_id.ToString().Trim();
                            Updatedata[1] = reg_id.ToString().Trim();
                            Updatedata[2] = postinamount;
                            Updatedata[3] = postingmmp_txn;
                            Updatedata[4] = "Y";
                            string succcess = objApp.App_Update_ShipmentData(Updatedata);
                            if (succcess == "1")
                            {
                                Response.Redirect("Receipt.aspx?job_id=" + objdal.Encode(job_id.ToString()) + "&reg_id=" + objdal.Encode(reg_id.ToString()), false);
                            }
                        }
                        else if (postingf_code == "F" || postingf_code == "C")
                        {
                            object[] Updatedata = new object[5];
                            Updatedata[0] = job_id.ToString().Trim();
                            Updatedata[1] = reg_id.ToString().Trim();
                            Updatedata[2] = postinamount;
                            Updatedata[3] = postingmmp_txn;
                            Updatedata[4] = "N";
                            string succcess = objApp.App_Update_ShipmentData(Updatedata);
                            if (succcess == "1")
                            {
                                Response.Redirect("Receipt.aspx?job_id=" + objdal.Encode(job_id.ToString()) + "&reg_id=" + objdal.Encode(reg_id.ToString()), false);
                            }
                        }
                    }
                    else
                    {
                        object[] Updatedata = new object[5];
                        Updatedata[0] = job_id.ToString().Trim();
                        Updatedata[1] = reg_id.ToString().Trim();
                        Updatedata[2] = postinamount;
                        Updatedata[3] = postingmmp_txn;
                        Updatedata[4] = "N";
                        string succcess = objApp.App_Update_ShipmentData(Updatedata);
                        if (succcess == "1")
                        {
                            Response.Redirect("Receipt.aspx?job_id=" + objdal.Encode(job_id.ToString()) + "&reg_id=" + objdal.Encode(reg_id.ToString()), false);
                        }
                    }
                }
                else
                {
                    Response.Redirect("Logout.aspx");
                }
            }
        }
        catch (Exception ex)
        {
            throw ex;
        }
    }

    public static string byteToHexString(byte[] byData)
    {
        StringBuilder sb = new StringBuilder((byData.Length * 2));
        for (int i = 0; (i < byData.Length); i++)
        {
            int v = (byData[i] & 255);
            if ((v < 16))
            {
                sb.Append('0');
            }
            sb.Append(v.ToString("X"));
        }
        return sb.ToString();
    }
}