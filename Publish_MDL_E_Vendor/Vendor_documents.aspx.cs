using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.IO;
using ServiceProvider;
using DataProvider;
using MdlVendor;
using System.Linq;
using System.Text;
using System.Web.Configuration;
using System.Configuration;
using System.Collections.Generic;
using System.Text.RegularExpressions;

public partial class Publish_MDL_E_Vendor_Vendor_documents : VendorPortalUserSession
{
    string str = "";
    IUserModel objuser = new UserModel();
    IVendorDocuments objVendor = new Vendor_Documents();
    Validate objvalid = new Validate();

    DataSet ds = new DataSet();
    string vendor_type = "";
    string tr_page = "";

    IFieldLevelDifferenciation objfield = new FieldLevelDifferenciation();
    ITransactionLog objtransaction = new TransactionLogModel();
    IOriginalDocument objOrgDoc = new OriginalDocumentInfo();
    string file_icon = "";
    object[] Update_file = new object[3];
    string techfile = "";
    string VendorType = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            checkSession();
            Page.Response.AppendHeader("Cache-Control", "no-store, no-cache, must-revalidate, post-check=0, pre-check=0");
            if (Session["login_vendor_id"] == null || Session.Count == 0)
            {
                Response.Redirect("Logout.aspx", false);
                return;
            }
            if (!IsPostBack)
            {
                Check_SQL_Injection();
                if (Session["login_vendor_id"] != null || Session["login_user_cat"] != null)
                {
                    Get_Visible_Status();
                }
                else
                {
                    Response.Redirect("index.aspx", false);
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    #region Validation Files Upload
    public void Get_Visible_Status()
    {
        try
        {
            DataSet ds = new DataSet();
            if (Session["login_vendor_id"].ToString() != null || Session["login_user_cat"].ToString() != null)
            {
                string vendor_type = Session["login_vendor_type"].ToString();
                hf_VendotType.Value = vendor_type;
                if (vendor_type == "2")
                {
                    lbl_finance.Text = "2";
                    lbl_original.Text = "3";
                    legal.Visible = false;
                }
                else
                {
                    legal.Visible = true;
                }

                int id = Convert.ToInt32(Session["login_vendor_id"].ToString());
                ds = objuser.Get_userdetails_after_login(id);
                if (ds.Tables[0].Rows.Count > 0)
                {
                    string nature_of_bussiness = ds.Tables[0].Rows[0]["login_vendor_nature_of_business"].ToString();
                    string industry_type = ds.Tables[0].Rows[0]["login_Industry_type"].ToString();
                    string Vendor_DPSU_Status = ds.Tables[0].Rows[0]["Vendor_DPSU_Status"].ToString();
                    string isSCST = ds.Tables[0].Rows[0]["IsScST"].ToString();

                    hf_nature_of_bussiness.Value = nature_of_bussiness;
                    hf_industry_type.Value = industry_type;
                    hf_Vendor_DPSU_Status.Value = Vendor_DPSU_Status;

                    if (Vendor_DPSU_Status == "Y")
                    {
                        legal.Visible = false;
                        lbl_finance.Text = "2";
                        lbl_original.Text = "3";
                    }

                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["vendor_exp_date"].ToString()))
                    {
                        hdd_exp_date.Value = ds.Tables[0].Rows[0]["vendor_exp_date"].ToString();
                    }
                    hdd_today.Value = vendor.DateConvert_to_ddmmyyyy(DateTime.Now.ToString());

                    string getvendorType = GetVendorTypeId(vendor_type, nature_of_bussiness, industry_type, Vendor_DPSU_Status, isSCST);

                    DataSet ds1 = new DataSet();

                    if (vendor_type == "2")
                    {
                        ds1 = objVendor.get_common_documentForForeign(getvendorType, Session["login_vendor_id"].ToString());
                    }
                    else if (Vendor_DPSU_Status == "Y")
                    {
                        ds1 = objVendor.get_common_documentForDPSU(getvendorType, Session["login_vendor_id"].ToString());
                    }
                    else
                    {
                        ds1 = objVendor.get_vendor_Documents(getvendorType, Session["login_vendor_id"].ToString());
                    }

                    if (ds1.Tables[0].Rows.Count > 0)
                    {
                        //if (industry_type == "1" || industry_type == "4" || industry_type == "5")
                        //{
                        //    for (int i = ds1.Tables[0].Rows.Count - 1; i >= 0; i--)
                        //    {
                        //        DataRow[] foundRow = ds1.Tables[0].Select("Vendor_Document_id=5");
                        //        for (int j = 0; j < foundRow.Length; j++)
                        //        {
                        //            if (foundRow.Length > 1)
                        //            {
                        //                ds1.Tables[0].Rows[i].Delete();
                        //            }
                        //        }
                        //    }
                        //}

                        //ds1.Tables[0].AcceptChanges();

                        gvVendorDocuments.DataSource = ds1.Tables[0];
                        gvVendorDocuments.DataBind();

                        for (int i = 0; i < ds1.Tables[0].Rows.Count; i++)
                        {
                            hf_VendorDocuments.Value += ds1.Tables[0].Rows[i]["Vendor_document_Id"].ToString() + ",";
                        }

                        hf_VendorDocuments.Value = hf_VendorDocuments.Value.TrimEnd(',');
                    }

                    if (ds.Tables[0].Rows[0]["FormSubmitted"].ToString() == "Y" && ds.Tables[0].Rows[0]["Discrepancy_Status"].ToString() != "Y")
                    {
                        gvVendorDocuments.Enabled = false;
                        btn_submit.Visible = false;

                        FileUpload fu_file;
                        LinkButton lbtn_DocumentFile;

                        foreach (GridViewRow rowItem in gvVendorDocuments.Rows)
                        {
                            fu_file = (FileUpload)(rowItem.Cells[0].FindControl("fu_file"));
                            fu_file.Visible = false;

                            lbtn_DocumentFile = (LinkButton)(rowItem.Cells[0].FindControl("lbtn_DocumentFile"));
                            lbtn_DocumentFile.Visible = false;

                        }

                    }

                }
            }
            else
            {
                Response.Redirect("index.aspx", false);
                return;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }


    #endregion

    private void Check_SQL_Injection()
    {
        try
        {
            string query_str = Request.QueryString.ToString();
            bool sts = vendor.IsQueryStringSecure(query_str);
            if (sts == false)
            {
                Response.Redirect("./Error.aspx", false);
                return;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    public string IpAddress()
    {
        string strIpAddress;
        strIpAddress = Request.ServerVariables["HTTP_X_FORWARDED_FOR"];
        if (strIpAddress == null)
        {
            strIpAddress = Request.ServerVariables["REMOTE_ADDR"];

        }
        return strIpAddress;
    }


    #region gridview events
    protected void gvVendorDocuments_RowDataBound(object sender, GridViewRowEventArgs e)
    {
        try
        {
            if (e.Row.RowType == DataControlRowType.DataRow && (e.Row.RowState == DataControlRowState.Alternate
                || e.Row.RowState == DataControlRowState.Normal
                || e.Row.RowState == DataControlRowState.Selected))
            {
                TextBox txt_ExpiryDate = (TextBox)e.Row.FindControl("txt_ExpiryDate");
                Label lblExpiryDate = (Label)e.Row.FindControl("lblExpiryDate");
                HtmlAnchor a_file = (HtmlAnchor)e.Row.FindControl("a_file");
                Label lblFileName = (Label)e.Row.FindControl("lblFileName");
                LinkButton lbtn_DocumentFile = (LinkButton)e.Row.FindControl("lbtn_DocumentFile");
                Image img_Yes = (Image)e.Row.FindControl("img_Yes");
                Image img_No = (Image)e.Row.FindControl("img_No");
                Label lblExpiryDateValue = (Label)e.Row.FindControl("lblExpiryDateValue");
                HtmlGenericControl span_Star = (HtmlGenericControl)e.Row.FindControl("span_Star");
                Label lbl_Is_Mandatory = (Label)e.Row.FindControl("lbl_Is_Mandatory");
                FileUpload fu_file = (FileUpload)e.Row.FindControl("fu_file");
                Label lbl_Vendor_document_Id = (Label)e.Row.FindControl("lbl_Vendor_document_Id");
                if (lbl_Is_Mandatory.Text == "Y")
                {
                    span_Star.Visible = true;
                }
                else
                {
                    span_Star.Visible = false;
                }

                if (hf_Vendor_DPSU_Status.Value.ToString() == "N")
                {
                    if (lbl_Vendor_document_Id.Text == "7")
                    {
                        span_Star.Visible = false;
                    }
                }
                else
                {
                    if (lbl_Vendor_document_Id.Text == "29" || lbl_Vendor_document_Id.Text == "30")
                    {
                        span_Star.Visible = false;
                    }
                }

                if (hf_nature_of_bussiness.Value != "1") // Not Manufacturer
                {
                    if (lbl_Vendor_document_Id.Text == "9") // Factory license is optional
                    {
                        span_Star.Visible = false;
                    }
                }

                if (hf_nature_of_bussiness.Value == "4" || hf_nature_of_bussiness.Value == "2") // Trader or Service
                {
                    if (lbl_Vendor_document_Id.Text == "31") // Factory license is optional
                    {
                        span_Star.Visible = false; // LIST OF PLANT & MACHINERIES OWNED is optional
                    }
                }



                if (!string.IsNullOrEmpty(lblFileName.Text.ToString()))
                {
                    a_file.Visible = true;
                    lbtn_DocumentFile.Visible = true;
                    a_file.HRef = "~/writereaddata" + "\\" + lblFileName.Text.ToString();
                    img_Yes.Visible = true;
                    fu_file.Visible = false;
                }
                else
                {
                    lblFileName.Visible = false;
                    a_file.Visible = false;
                    lbtn_DocumentFile.Visible = false;
                    img_No.Visible = true;
                    fu_file.Visible = true;
                }

                if (lblExpiryDate.Text == "Y")
                {
                    lblExpiryDate.Visible = false;
                    txt_ExpiryDate.Visible = true;
                    if (!string.IsNullOrEmpty(lblExpiryDateValue.Text.ToString()))
                    {
                        txt_ExpiryDate.Text = vendor.DateConvert_to_ddmmyyyy(lblExpiryDateValue.Text.ToString());
                    }
                }
                else
                {
                    lblExpiryDate.Visible = true;
                    txt_ExpiryDate.Visible = false;
                }
            }
        }
        catch (Exception ex)
        {

        }
    }
    #endregion


    public string GetVendorTypeId(string vendor_type, string nature_of_bussiness, string industry_type, string Vendor_DPSU_Status, string isSCST)
    {
        try
        {
            string[] natureofbussiness = nature_of_bussiness.Split(',');

            if (vendor_type == "2")
            {
                VendorType += "12,"; // FOREIGN Vendor
            }

            if (Vendor_DPSU_Status == "Y")
            {
                VendorType += "9,"; // DPSU
                VendorType += "18,"; // DPSU
            }

            if (industry_type == "4")
            {
                VendorType += "14,"; // Partner ship
            }

            DataSet MSME_Status = vendor.ExecDataSet("SELECT MSME_Status FROM dbo.tbl_vendor_organisation_info where MSME_Status='Y' AND vendor_type_id=" + Convert.ToInt32(Session["login_vendor_id"].ToString()));

            if (MSME_Status.Tables[0].Rows.Count > 0)
            {
                if (!string.IsNullOrEmpty(MSME_Status.Tables[0].Rows[0]["MSME_Status"].ToString()))
                {
                    if (MSME_Status.Tables[0].Rows[0]["MSME_Status"].ToString() == "Y")
                    {
                        VendorType += "11,";

                        if (isSCST == "Y")
                        {
                            VendorType += "17,"; // SC/ST
                        }
                    }
                }
            }

            for (int i = 0; i < natureofbussiness.Length; i++)
            {
                switch (natureofbussiness[i].ToString())
                {
                    case "1": // Manufacturer
                        {
                            switch (industry_type)
                            {
                                case "1": // Public Sector Enterprise
                                    {
                                        VendorType += "1,";
                                        break;
                                    }
                                case "2": // Public Limited Company
                                    {
                                        VendorType += "1,";
                                        break;
                                    }
                                case "3": // Private Limited Company
                                    {
                                        VendorType += "1,";
                                        break;
                                    }
                                case "4": // Partnership Firm
                                    {
                                        VendorType += "3,";
                                        break;
                                    }
                                case "5": // Proprietory Firm
                                    {
                                        VendorType += "2,";
                                        break;
                                    }
                            }
                            break;
                        }
                    case "2":  // Service Sub Contractor
                        {

                            switch (industry_type)
                            {
                                case "1": // Public Sector Enterprise
                                    {
                                        VendorType += "4,";
                                        break;
                                    }
                                case "2": // Public Limited Company
                                    {
                                        VendorType += "4,";
                                        break;
                                    }
                                case "3": // Private Limited Company
                                    {
                                        VendorType += "4,";
                                        break;
                                    }
                                case "4": // Partnership Firm
                                    {
                                        VendorType += "6,";
                                        break;
                                    }
                                case "5": // Proprietory Firm
                                    {
                                        VendorType += "5,";
                                        break;
                                    }
                            }
                            break;
                        }
                    case "4":  // Trader
                        {
                            switch (industry_type)
                            {
                                case "1": // Public Sector Enterprise
                                    {
                                        VendorType += "10,";
                                        break;
                                    }
                                case "2": // Public Limited Company
                                    {
                                        VendorType += "10,";
                                        break;
                                    }
                                case "3": // Private Limited Company
                                    {
                                        VendorType += "10,";
                                        break;
                                    }
                                case "4": // Partnership Firm
                                    {
                                        VendorType += "16,";
                                        break;
                                    }
                                case "5": // Proprietory Firm
                                    {
                                        VendorType += "15,";
                                        break;
                                    }
                            }
                            break;
                        }
                    default:
                        {
                            break;
                        }
                }
            }

            VendorType += "13,"; // Common Documents for all Vendors

            VendorType = VendorType.TrimEnd(',');
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
        return VendorType;
    }

    protected void lbtn_RemoveDocumentFile_Click(object sender, EventArgs e)
    {
        try
        {
            string document_id = ((LinkButton)sender).CommandArgument.ToString();

            object[] objRemoveDocuments = new object[3];
            objRemoveDocuments[0] = document_id;
            objRemoveDocuments[1] = Session["login_vendor_id"].ToString();
            objRemoveDocuments[2] = IpAddress();

            string str = objVendor.RemoveVendorAllDocuments(objRemoveDocuments);
            if (str == "1")
            {
                Get_Visible_Status();
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    protected void btnUpdate_Click(object sender, EventArgs e)
    {
        string msg = "";
        try
        {
            string id = ((Button)sender).CommandArgument.ToString();

            Button btnUpdate = (Button)sender;
            GridViewRow currentRow = (GridViewRow)btnUpdate.Parent.Parent;
            FileUpload fu_file = (FileUpload)gvVendorDocuments.Rows[currentRow.RowIndex].FindControl("fu_file");
            HtmlAnchor a_file = (HtmlAnchor)gvVendorDocuments.Rows[currentRow.RowIndex].FindControl("a_file");
            Image img_file = (Image)gvVendorDocuments.Rows[currentRow.RowIndex].FindControl("img_file");
            Image img_Delete = (Image)gvVendorDocuments.Rows[currentRow.RowIndex].FindControl("img_Delete");
            Label lblFileName = (Label)gvVendorDocuments.Rows[currentRow.RowIndex].FindControl("lblFileName");
            Label lbl_Vendor_Document_Name = (Label)gvVendorDocuments.Rows[currentRow.RowIndex].FindControl("lbl_Vendor_Document_Name");

            string filename = "";

            if (fu_file.HasFile)
            {
                filename = getfile(fu_file);
                if (filename == "3")
                {
                    success.Visible = false;
                    error.Visible = true;
                    divCommonError.Visible = false;
                    lbl_error.Text = MessageModel.File_Size;
                    return;
                }
                else if (filename == "2")
                {
                    success.Visible = false;
                    error.Visible = true;
                    divCommonError.Visible = false;
                    lbl_error.Text = MessageModel.Invalid_file;
                    msg = "";
                    return;
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(lblFileName.Text))
                {
                    filename = lblFileName.Text.ToString();
                    a_file.HRef = "~/writereaddata" + "\\" + lblFileName.Text.ToString();
                    a_file.Visible = true;
                    img_Delete.Visible = true;
                }
                else
                {
                    filename = DBNull.Value.ToString();
                }
            }

            TextBox txt_ExpiryDate = (TextBox)gvVendorDocuments.Rows[currentRow.RowIndex].FindControl("txt_ExpiryDate");

            string expirydate = "";

            if (!string.IsNullOrEmpty(txt_ExpiryDate.Text.ToString()))
            {
                expirydate = txt_ExpiryDate.Text.ToString();

                string message = checkDateValidity(expirydate, hdd_today.Value, hdd_exp_date.Value);
                if (!string.IsNullOrEmpty(message))
                {
                    success.Visible = false;
                    error.Visible = true;
                    lbl_error.Text = lbl_Vendor_Document_Name.Text + " : ERROR - " + message.ToString();
                    txt_ExpiryDate.Text = string.Empty;
                    divCommonError.Visible = false;
                    return;
                }
            }
            else
            {
                expirydate = null;
            }

            object[] objInsert = new object[5];

            objInsert[0] = id.ToString();
            objInsert[1] = filename.ToString();

            if (!string.IsNullOrEmpty(txt_ExpiryDate.Text.ToString()))
            {
                objInsert[2] = vendor.DateConvert_to_ddmmyyyy(expirydate.ToString());
            }
            else
            {
                objInsert[2] = DBNull.Value;
            }

            objInsert[3] = IpAddress();
            objInsert[4] = Session["login_vendor_id"].ToString();

            string str = objVendor.InsertVendorAllDocuments(objInsert);
            if (str == "1")
            {
                Get_Visible_Status();
                success.Visible = true;
                lbl_success.Text = "Data Uploaded successfully.";
                error.Visible = false;
                lbl_error.Visible = false;
                divCommonError.Visible = false;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    public static bool HasXssPayloadInRawPdf(string pdfFilePath)
    {
        var patterns = new List<string>
        {
            "/JS",                         // JavaScript object
			"/JavaScript",                // Explicit JavaScript key
			"javascript:",                // JS URI
			"<script.*?>.*?</script>",    // Script tags
			"onerror\\s*=",               // Event handlers
			"onload\\s*=",
            "onclick\\s*=",
            "eval\\(",
            "document\\.",
            "window\\."
        };

        string rawContent = File.ReadAllText(pdfFilePath);

        foreach (var pattern in patterns)
        {
            if (Regex.IsMatch(rawContent, pattern, RegexOptions.IgnoreCase | RegexOptions.Singleline))
            {
                return true; // Suspicious content found
            }
        }

        return false;
    }

    //private string getfile(FileUpload Filecontrol)
    //{
    //    try
    //    {
    //        string file = "";
    //        string fpath = "";
    //        file = Filecontrol.PostedFile.FileName;
    //        if (Filecontrol.PostedFile.ContentLength < 4194304)
    //        {
    //            file = Path.GetFileName(file);
    //            if (!file.Equals(""))
    //            {
    //                string filename = Path.GetFileNameWithoutExtension(file);
    //                string extenssion = System.IO.Path.GetExtension(file);
    //                extenssion = extenssion.Trim('.');

    //	var extension = objvalid.GetFileExtType(Filecontrol.FileBytes).ToUpper();
    //	var allowedExtensionsStr = "PDF";
    //	var allowedExtensions = allowedExtensionsStr.Split(',').ToList();
    //	if (allowedExtensions.Count > 0 && allowedExtensions.Contains(extension))
    //	{
    //		if (extenssion.ToLower() == "pdf")
    //		{
    //			DateTime dt = DateTime.Now;
    //			string fname = filename + "_" + dt.ToString().Replace("/", "");
    //			fname = fname.ToString().Replace(":", "");
    //			fname = fname.ToString().Replace(" ", "");
    //			file = fname + "_" + extenssion + "." + extenssion;
    //			string s_path = Server.MapPath("~/writereaddata") + "\\";
    //			fpath = s_path + file;
    //			Filecontrol.PostedFile.SaveAs(fpath);
    //			var HasXssPayload = HasXssPayloadInRawPdf(fpath);
    //			if (HasXssPayload)
    //			{
    //				if (File.Exists(fpath))
    //					File.Delete(fpath); // delete infected file
    //				return "2"; // malware detected
    //			}
    //			else
    //			{
    //				return file;
    //			}
    //			//return file;
    //		}
    //		else
    //		{
    //			return "2";
    //		}
    //	}
    //            }
    //        }
    //        else
    //        {
    //            return "3";
    //        }
    //    }
    //    catch (Exception ex)
    //    {
    //        vendor.ErrorLog(ex.Message, ex.StackTrace);
    //    }
    //    return "";
    //}

    private string getfile(FileUpload Filecontrol)
    {
        try
        {
            if (Filecontrol == null || !Filecontrol.HasFile)
                return "";

            string savePath = Server.MapPath("~/writereaddata/");

            string savedFileName = SecureUploadHelper.SaveFile(
                Filecontrol.PostedFile,
                savePath,
                new[] { ".pdf" },
                4096 // 4 MB
            );

            return savedFileName;
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);

            ScriptManager.RegisterStartupScript(
                this,
                GetType(),
                "UploadError",
                "alert('" + ex.Message.Replace("'", "\\'") + "');",
                true
            );

            // keep your legacy return codes
            if (ex.Message.Contains("size"))
                return "3";

            return "2";
        }
    }




    public string Remove_files(string file_type)
    {
        string msg = "";
        int Id = Convert.ToInt32(Session["login_vendor_id"].ToString());
        Update_file[0] = DBNull.Value;
        Update_file[1] = file_type;
        Update_file[2] = Id.ToString();
        msg = objOrgDoc.File_Remove(Update_file);
        if (msg == "1")
        {
            error.Visible = false;
            success.Visible = true;
            divCommonError.Visible = false;
        }
        return msg;

    }


    [System.Web.Services.WebMethod]
    public static string DateCheck(string sel_date, string follow_up_date, string exp_date)
    {
        string[] tempdate = sel_date.Split('/');
        string date1 = "";
        if (tempdate.Length == 3)
        {
            string dd = tempdate[0];
            string mm = tempdate[1];
            string yy = tempdate[2];
            yy = yy.Substring(0, 4);
            date1 = mm + "/" + dd + "/" + yy;
        }
        tempdate = follow_up_date.Split('/');
        string date2 = "";
        if (tempdate.Length == 3)
        {
            string dd = tempdate[0];
            string mm = tempdate[1];
            string yy = tempdate[2];
            yy = yy.Substring(0, 4);
            date2 = mm + "/" + dd + "/" + yy;
        }

        string msg = "";


        if (date1 != "__/__/____")
        {
            DateTime selDate = Convert.ToDateTime(date1);
            DateTime followUpDate = Convert.ToDateTime(date2).AddMonths(3);

            if (selDate < followUpDate)
            {
                msg = "Date must be greater than Today + 3 Months";
            }

            if (!string.IsNullOrEmpty(exp_date))
            {
                tempdate = exp_date.Split('/');
                string date3 = "";
                if (tempdate.Length == 3)
                {
                    string dd = tempdate[1];
                    string mm = tempdate[0];
                    string yy = tempdate[2];
                    yy = yy.Substring(0, 4);
                    date3 = mm + "/" + dd + "/" + yy;
                }
                DateTime ExpiryDate = Convert.ToDateTime(date3);
                if (selDate > ExpiryDate)
                {
                    msg = "Certificate valid upto / Expiry date must be less than Vendor expiry date";
                }
            }
        }

        return msg;
    }


    public string checkDateValidity(string sel_date, string follow_up_date, string exp_date)
    {
        string[] tempdate = sel_date.Split('/');
        string date1 = "";
        if (tempdate.Length == 3)
        {
            string dd = tempdate[0];
            string mm = tempdate[1];
            string yy = tempdate[2];
            yy = yy.Substring(0, 4);
            date1 = mm + "/" + dd + "/" + yy;
        }
        tempdate = follow_up_date.Split('/');
        string date2 = "";
        if (tempdate.Length == 3)
        {
            string dd = tempdate[0];
            string mm = tempdate[1];
            string yy = tempdate[2];
            yy = yy.Substring(0, 4);
            date2 = mm + "/" + dd + "/" + yy;
        }

        string msg = "";
        DateTime selDate = Convert.ToDateTime(date1);
        DateTime followUpDate = Convert.ToDateTime(date2).AddMonths(3);

        if (selDate < followUpDate)
        {
            msg = "Date must be greater than Today + 3 Months";
        }

        if (!string.IsNullOrEmpty(exp_date))
        {
            tempdate = exp_date.Split('/');
            string date3 = "";
            if (tempdate.Length == 3)
            {
                string dd = tempdate[1];
                string mm = tempdate[0];
                string yy = tempdate[2];
                yy = yy.Substring(0, 4);
                date3 = mm + "/" + dd + "/" + yy;
            }
            DateTime ExpiryDate = Convert.ToDateTime(date3);
            if (selDate > ExpiryDate)
            {
                msg = "Certificate valid upto / Expiry date must be less than Vendor expiry date";
            }
        }

        return msg;
    }


    protected void btn_submit_Click(object sender, EventArgs e)
    {
        try
        {
            object[] update = new object[2];
            if (Session["login_vendor_id"] != null)
            {
                string strcheckIfAllDocumentFilled = checkIfAllDocumentFilled();
                DataSet dscheckIfAllDocumentFilled = new DataSet();
                if (!string.IsNullOrEmpty(strcheckIfAllDocumentFilled))
                {
                    dscheckIfAllDocumentFilled = objVendor.Get_NotUploaded_vendor_Documents(strcheckIfAllDocumentFilled);
                }
                else
                {
                    dscheckIfAllDocumentFilled = objVendor.Get_NotUploaded_vendor_Documents("0");
                }

                if (dscheckIfAllDocumentFilled.Tables[0].Rows.Count > 0)
                {
                    divCommonError.Visible = true;
                    StringBuilder str = new StringBuilder();
                    str.Append(@"<table width='100%' border='0' class='mdlventable' cellspacing='0' cellpadding='0'>");
                    str.Append(@"<tr><td><div align='justify'><font size='2' face='Verdana, Arial, Helvetica, sans-serif'>");
                    str.Append(@"Dear Vendor, <br><br> Please fill below Document(s) to submit your application. <br /><br />");
                    str.Append(@"<table width='100%' cellspacing='0' cellpadding='2' border='1' style='border: solid 1px navy'>");
                    for (int i = 0; i < dscheckIfAllDocumentFilled.Tables[0].Rows.Count; i++)
                    {
                        str.Append(@"<tr><td> " + (i + 1) + " </td><td>" + dscheckIfAllDocumentFilled.Tables[0].Rows[i]["Vendor_Document_Name"].ToString() + "</td></tr>");
                    }
                    str.Append(@"</table>");
                    str.Append(@"<b><br>");
                    str.Append(@"</font></div></td></tr>");
                    str.Append(@"</table>");
                    string sTable = str.ToString();
                    divCommonError.InnerHtml = sTable;
                    success.Visible = false;
                    error.Visible = false;
                    return;
                }
                else
                {
                    string msg = "";
                    if (Session["login_vendor_id"] != null)
                    {
                        msg = objVendor.update_DocumentUplaod(Session["login_vendor_id"].ToString());
                    }
                    else
                    {
                        Response.Redirect("index.aspx", false);
                        return;
                    }

                    if (Convert.ToInt32(msg) > 0)
                    {
                        success.Visible = true;
                        error.Visible = false;
                        divCommonError.Visible = false;
                        lbl_success.Text = MessageModel.Add;
                        #region TransactionLog
                        object[] transaction = new object[10];
                        transaction[0] = "dbo.tbl_Vendor_All_Documents";
                        transaction[1] = msg;
                        transaction[2] = "Update";
                        transaction[3] = DateTime.Now.ToString();
                        transaction[4] = Session["login_vendor_id"].ToString();
                        transaction[5] = IpAddress();
                        string log = objtransaction.Insert_transaction_log(transaction);

                        #endregion
                        #region Update_Reg_status
                        object[] Update = new object[2];
                        Update[0] = Session["login_vendor_id"].ToString();
                        string msg1 = objuser.Update_vendor_Reg_Status(Update);

                        DataSet dsGetVendorRegistrationStatus = objVendor.GetVendorRegistrationStatus(Session["login_vendor_id"].ToString());
                        if (dsGetVendorRegistrationStatus.Tables[0].Rows.Count > 0)
                        {
                            if (dsGetVendorRegistrationStatus.Tables[0].Rows[0]["msg"].ToString() == "completed")
                            {
                                //error.Visible = false;
                                //success.Visible = true;
                                //lbl_success.Text = MessageModel.save_message;

                                Response.Redirect("organization-information-preview.aspx?vendor_id=" + vendor.Encode(Session["login_vendor_id"].ToString()), false);

                                return;
                            }
                            else
                            {
                                if (dsGetVendorRegistrationStatus.Tables[0].Rows[0]["login_cat"].ToString() == "1")
                                {
                                    if (dsGetVendorRegistrationStatus.Tables[0].Rows[0]["DPSU_sts"].ToString() == "Y")
                                    {
                                        if (dsGetVendorRegistrationStatus.Tables[0].Rows[0]["org_doc_sts"].ToString() == "N")
                                        {
                                            Response.Redirect("Vendor_Documents.aspx", false);
                                            return;
                                        }
                                        else if (dsGetVendorRegistrationStatus.Tables[0].Rows[0]["org_info_sts"].ToString() == "N")
                                        {
                                            Response.Redirect("organization_information.aspx", false);
                                            return;
                                        }
                                        else if (dsGetVendorRegistrationStatus.Tables[0].Rows[0]["finance_sts"].ToString() == "N")
                                        {
                                            Response.Redirect("financial_information.aspx", false);
                                            return;
                                        }
                                    }
                                    else
                                    {
                                        if (dsGetVendorRegistrationStatus.Tables[0].Rows[0]["org_doc_sts"].ToString() == "N")
                                        {
                                            Response.Redirect("Vendor_Documents.aspx", false);
                                            return;
                                        }
                                        else if (dsGetVendorRegistrationStatus.Tables[0].Rows[0]["org_info_sts"].ToString() == "N")
                                        {
                                            Response.Redirect("organization_information.aspx", false);
                                            return;
                                        }
                                        else if (dsGetVendorRegistrationStatus.Tables[0].Rows[0]["legal_sts"].ToString() == "N")
                                        {
                                            Response.Redirect("legal_information.aspx", false);
                                            return;
                                        }
                                        else if (dsGetVendorRegistrationStatus.Tables[0].Rows[0]["finance_sts"].ToString() == "N")
                                        {
                                            Response.Redirect("financial_information.aspx", false);
                                            return;
                                        }
                                    }
                                }
                                else
                                {
                                    if (dsGetVendorRegistrationStatus.Tables[0].Rows[0]["org_doc_sts"].ToString() == "N")
                                    {
                                        Response.Redirect("Vendor_Documents.aspx", false);
                                        return;
                                    }
                                    else if (dsGetVendorRegistrationStatus.Tables[0].Rows[0]["org_info_sts"].ToString() == "N")
                                    {
                                        Response.Redirect("organization_information.aspx", false);
                                        return;
                                    }
                                    else if (dsGetVendorRegistrationStatus.Tables[0].Rows[0]["finance_sts"].ToString() == "N")
                                    {
                                        Response.Redirect("financial_information.aspx", false);
                                        return;
                                    }
                                }
                            }
                        }

                    }
                    #endregion
                }
            }
            else
            {
                Response.Redirect("index.aspx", false);
                return;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    public string checkIfAllDocumentFilled()
    {
        string strUploadedDocumentId = "";
        string stOptionalDocumentId = "";
        DataSet ds = objVendor.GetUploadedDocumentsByVendorId(Session["login_vendor_id"].ToString());
        if (ds.Tables[0].Rows.Count > 0)
        {
            if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Vendor_document_Id"].ToString()))
            {
                for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                {
                    strUploadedDocumentId += ds.Tables[0].Rows[i]["Vendor_document_Id"].ToString() + ",";
                }
            }
        }
        strUploadedDocumentId = strUploadedDocumentId.TrimEnd(',');
        string[] strArrayUploadedDocumentId = strUploadedDocumentId.Split(',');
        string[] strArrayGetvendorType = hf_VendorDocuments.Value.Split(',');
        string[] NotUploadedDocuments = strArrayGetvendorType.Except(strArrayUploadedDocumentId).ToArray();

        DataSet dsOptional = objVendor.Get_Vendor_Optional_Documents();

        if (dsOptional.Tables[0].Rows.Count > 0)
        {
            if (!string.IsNullOrEmpty(dsOptional.Tables[0].Rows[0]["Vendor_document_Id"].ToString()))
            {
                for (int i = 0; i < dsOptional.Tables[0].Rows.Count; i++)
                {
                    stOptionalDocumentId += dsOptional.Tables[0].Rows[i]["Vendor_document_Id"].ToString() + ",";
                }
            }
        }

        // Optional Documnents here
        if (hf_Vendor_DPSU_Status.Value.ToString() == "N")
        {
            stOptionalDocumentId += "7,"; // If Not DPSU then 'REGISTRATION CERTIFICATE OF MDL/GOVT. UNDERTAKING/ DEFENCE PSU/ DGQA' Optional
        }
        else
        {
            stOptionalDocumentId += "29,30,"; // IF DPSU  then '5 major orders' and 'Tax Invoices delivery challan' Optional
        }

        if (hf_nature_of_bussiness.Value != "1") // Not Manufacturer
        {
            stOptionalDocumentId += "9,"; // Factory license is optional
        }

        if (hf_nature_of_bussiness.Value == "4" || hf_nature_of_bussiness.Value == "2") // Trader or Services
        {
            stOptionalDocumentId += "31,"; // LIST OF PLANT & MACHINERIES OWNED
        }

        stOptionalDocumentId = stOptionalDocumentId.TrimEnd(',');
        string[] optional = stOptionalDocumentId.Split(',');

        string[] mandatory = NotUploadedDocuments.Except(optional).ToArray();
        string result = string.Join(",", mandatory);
        return result;
    }

    private void checkSession()
    {
        try
        {
            Session["Reset"] = true;
            Configuration config = WebConfigurationManager.OpenWebConfiguration("~/Web.Config");
            SessionStateSection section = (SessionStateSection)config.GetSection("system.web/sessionState");
            int timeout = (int)section.Timeout.TotalMinutes * 1000 * 60;
            Page.ClientScript.RegisterStartupScript(this.GetType(), "SessionAlert", "SessionExpireAlert(" + timeout + ");", true);
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }
}