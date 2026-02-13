using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataProvider;
using ServiceProvider;

public partial class control_AddNotification : Session
{
    #region Object Declaration
    INotification objnotification = new Notification();
    Validate objvalid = new Validate();

    #endregion

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!Page.IsPostBack)
            {
                if (!string.IsNullOrEmpty(SecureQueryString.PrimaryId.ToString()))
                {
                    lblTenderDate.Text = "Revised Tender Date";
                    BindCategory();
                    BindData();
                    divUpdate.Visible = true;
                }
                else
                {
                    lblTenderDate.Text = "Tender Date";
                    divUpdate.Visible = false;
                    BindCategory();
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void BindData()
    {
        try
        {
            DataSet ds = new DataSet();
            ds = objnotification.GetNotificationData(SecureQueryString.PrimaryId.ToString());
            if (ds.Tables[0].Rows.Count > 0)
            {
                ddlCategory.Items.FindByValue(ds.Tables[0].Rows[0]["Category_id"].ToString()).Selected = true;
                txtTenderNo.Value = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Tender_No"].ToString());
                txttentdernohindi.Value = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Tender_No_Hindi"].ToString());
                txtTenderMoreInfo.Value = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["TenderNumberMoreInfo"].ToString());
                txtWorkDescription.Value = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Work_Description"].ToString());
                txtworkdescriptionhindi.Value = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["work_desc_hindi"].ToString());
                txtTenderDateTime.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["Tender_Date"].ToString()).ToString("dd/MM/yyyy");
                txt_Closing_date.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["TenderClosingDate"].ToString()).ToString("dd/MM/yyyy");
                txtarchivedate.Text = Convert.ToDateTime(ds.Tables[0].Rows[0]["Archive"].ToString()).ToString("dd/MM/yyyy");
                txtTenderFee.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Tender_Fee"].ToString());
                txtEMD.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["EMD"].ToString());
                txtemdhindi.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["EmdHindi"].ToString());
                txtTenderClosingTime.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["TenderClosingTime"].ToString());
                txttenderclosingtimeHindi.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["TenderClosingTimeHindi"].ToString());
                txtLinkName.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["LinkName"].ToString());
                txtLinkURL.Text = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["LinkURL"].ToString());




                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["UpdatedTenderClosingDate"].ToString()))
                {
                    txtUpdatedClosingDate.Value = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["UpdatedTenderClosingDate"].ToString());
                }

                if (!string.IsNullOrEmpty(ds.Tables[0].Rows[0]["Updated_Work_Description"].ToString()))
                {
                    txtUpdatedWordDescription.Value = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Updated_Work_Description"].ToString());
                }

            }
            if (ds.Tables[1].Rows.Count > 0)
            {
                GvBindDocuments.Visible = true;
                GvBindDocuments.DataSource = ds.Tables[1];
                GvBindDocuments.DataBind();
            }
            else
            {
                GvBindDocuments.Visible = false;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }


    public string CheckTStringIsNullOrEmptyFunction(string value)
    {
        if (!string.IsNullOrEmpty(value.ToString()))
        {
            return CommonModel.Strings.HtmlDecode(value.ToString());
        }
        else
        {
            return DBNull.Value.ToString();
        }
    }
    private void BindCategory()
    {
        DataSet dsCategory = new DataSet();
        try
        {
            dsCategory = objnotification.GetCategory();
            if (dsCategory.Tables[0].Rows.Count > 0)
            {
                // DataRow[] drCaste = dsCategory.Tables[0].Select("Caste_id<>9");
                ddlCategory.Items.Clear();
                ddlCategory.Items.Add(new ListItem("Select", "0"));
                foreach (DataRow dr in dsCategory.Tables[0].Rows)
                {
                    ddlCategory.Items.Add(new ListItem(dr["Category_Name"].ToString(), dr["Category_id"].ToString()));
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        finally
        {
            dsCategory.Dispose();
        }
    }

    protected void imgbtndelete_Click(object sender, EventArgs e)
    {
        try
        {
            int id = Convert.ToInt32(((ImageButton)sender).CommandArgument.ToString());
            string msg = objnotification.Delete_Document(id);
            if (msg == "1")
            {
                BindData();
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btnUpload_Click(object sender, EventArgs e)
    {
        //try
        //{
        int count = 0;
        HttpFileCollection hfc = Request.Files;

        Random objrandom = new Random();
        string PDF_XML = "<ROOT>";

        for (int Index = 0; Index < GridView1.Rows.Count; Index++)
        {
            FileUpload fuTitleFile = (FileUpload)GridView1.Rows[Index].FindControl("fuTitleFile");
            if (fuTitleFile != null)
            {
                var extension = objvalid.GetFileExtType(fuTitleFile.FileBytes).ToUpper();
                var allowedExtensionsStr = "PDF";

                if (!fuTitleFile.HasFile)
                {
                    ScriptManager.RegisterStartupScript(
                        this,
                        GetType(),
                        "NoFile",
                        "alert('Please select a PDF file.');",
                        true
                    );
                    return;
                }

                var allowedExtensions = allowedExtensionsStr.Split(',').ToList();

                if (allowedExtensions.Count > 0 && allowedExtensions.Contains(extension))
                {
                    TextBox txtTitle = (TextBox)GridView1.Rows[Index].FindControl("txtTitle");
                    if (!string.IsNullOrEmpty(txtTitle.ToString()))
                    {
                        //   FileUpload fuTitleFile = (FileUpload)GridView1.Rows[Index].FindControl("fuTitleFile");
                        if (fuTitleFile.HasFile)
                        {
                            //string act_file = System.IO.Path.GetFileName(fuTitleFile.FileName);
                            //DateTime dt = DateTime.Now;
                            //int mil = dt.Millisecond;
                            //string fname = objrandom.Next(1000).ToString() + dt.Millisecond.ToString();
                            //fname += dt.ToString().Replace("/", "");
                            //fname = fname.ToString().Replace(":", "");
                            //fname = fname.ToString().Replace(" ", "");
                            //fname = fname + act_file.Replace(" ", "");
                            //fname = fname.Replace("&", "and");
                            //PDF_XML += "<pdf Document_Name='" + RemoveSpecialChars(txtTitle.Text.Replace("'", "")).Trim() + "' Document_PDF='" + RemoveSpecialChars(fname.Replace("'", "")).Trim() + "'></pdf>";
                            //fuTitleFile.SaveAs(Server.MapPath("../writereaddata/tenders\\") + RemoveSpecialChars(fname.Replace("'", "")).Trim());

                            try
                            {
                                string uploadPath = Server.MapPath("../writereaddata/tenders/");

                                string safeFileName = SecureUploadHelper.SaveFile(
                                    fuTitleFile.PostedFile,
                                    uploadPath,
                                    new[] { ".pdf" },
                                    1024 // 1 MB
                                );

                                PDF_XML += "<pdf Document_Name='" +
                                    RemoveSpecialChars(txtTitle.Text.Replace("'", "")).Trim() +
                                    "' Document_PDF='" +
                                    safeFileName +
                                    "'></pdf>";
                            }
                            catch (Exception ex)
                            {
                                ScriptManager.RegisterStartupScript(
                                    this,
                                    GetType(),
                                    "UploadError",
                                    "alert('Invalid or corrupted PDF file.');",
                                    true
                                );
                                return;
                            }

                        }
                        else
                        {
                            divError.InnerText = "Please select file";
                        }
                    }
                    else
                    {
                        divError.InnerText = "Please select document title.";
                    }
                }
                else
                {
                    count++;
                }
            }



        }
        PDF_XML += "</ROOT>";
        if (count == 0)
        {
            object[] insertdata = new object[30];
            if (ddlCategory.SelectedValue != "0")
            {

                // Func<string, string> parseAndFormatDate = inputDate =>
                // {
                // const string expectedFormat = "yyyy/MM/dd";
                // CultureInfo culture = CultureInfo.InvariantCulture;
                // DateTime parsedDate;

                // return DateTime.TryParseExact(inputDate, expectedFormat, culture, DateTimeStyles.None, out parsedDate)
                // ? parsedDate.ToString(expectedFormat, culture)
                // : string.Empty;
                // };
                //DateTime datetender = DateTime.ParseExact(txtTenderDateTime.Text.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                //DateTime dateclose = DateTime.ParseExact(txt_Closing_date.Text.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture);

                insertdata[0] = ddlCategory.SelectedItem.Value;
                insertdata[1] = txtTenderNo.Value.ToString();
                insertdata[2] = txtTenderMoreInfo.Value.ToString();
                insertdata[3] = txtWorkDescription.Value.ToString();
                //insertdata[4] = CommonModel.Dates.DateConvert(txtTenderDateTime.Text.Trim().Replace("'", "''")).ToString();
                //insertdata[5] = CommonModel.Dates.DateConvert(txt_Closing_date.Text.Trim().Replace("'", "''")).ToString();

                insertdata[4] = DateTime.ParseExact(txtTenderDateTime.Text.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture);

                insertdata[5] = DateTime.ParseExact(txt_Closing_date.Text.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                insertdata[6] = txtTenderClosingTime.Text.ToString();
                //Response.Write("<script>alert(" + insertdata[5] + ")</script>");
                if (!string.IsNullOrEmpty(txtTenderFee.Text.ToString()))
                {
                    insertdata[7] = txtTenderFee.Text.ToString();
                }
                else
                {
                    insertdata[7] = DBNull.Value;
                }

                if (!string.IsNullOrEmpty(txtEMD.Text.ToString()))
                {
                    insertdata[8] = txtEMD.Text.ToString();
                }
                else
                {
                    insertdata[8] = DBNull.Value;
                }

                insertdata[9] = IpAddress();

                if (!string.IsNullOrEmpty(PDF_XML))
                {
                    insertdata[10] = PDF_XML.Replace("&", "and");
                }
                else
                {
                    insertdata[10] = DBNull.Value;
                }

                if (!string.IsNullOrEmpty(txtLinkName.Text.ToString()))
                {
                    insertdata[11] = txtLinkName.Text.ToString();
                }
                else
                {
                    insertdata[11] = DBNull.Value;
                }

                if (!string.IsNullOrEmpty(txtLinkURL.Text.ToString()))
                {
                    insertdata[12] = txtLinkURL.Text.ToString();
                }
                else
                {
                    insertdata[12] = DBNull.Value;
                }
                insertdata[18] = txtworkdescriptionhindi.Value.ToString(); //Akash
                                                                           //insertdata[19] = txtarchivedate.Text.Trim().ToString();
                insertdata[20] = txttenderclosingtimeHindi.Text.ToString();
                insertdata[24] = txtemdhindi.Text.ToString();
                insertdata[21] = txttentdernohindi.Value.ToString();
                insertdata[19] = DateTime.ParseExact(txtarchivedate.Text.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture);  //Akash
                string id = "";
                if (!string.IsNullOrEmpty(SecureQueryString.PrimaryId.ToString()))
                {
                    insertdata[13] = txtUpdatedWordDescription.Value.ToString();
                    insertdata[14] = txtUpdatedClosingDate.Value.ToString();
                    insertdata[15] = SecureQueryString.PrimaryId.ToString();
                    insertdata[16] = txtworkdescriptionhindi.Value.ToString(); //Akash

                    insertdata[17] = DateTime.ParseExact(txtarchivedate.Text.Trim(), "dd/MM/yyyy", CultureInfo.InvariantCulture);
                    insertdata[22] = txttenderclosingtimeHindi.Text.ToString();
                    insertdata[23] = txttentdernohindi.Value.ToString();
                    insertdata[25] = txtemdhindi.Text.ToString();
                    id = objnotification.UpdateNotification(insertdata);
                }
                else
                {
                    id = objnotification.InsertNotification(insertdata);
                }

                if (id == "1")
                {
                    divSuccess.InnerHtml = "Notification added successfully.";
                    divForm.Visible = false;
                    divUpdate.Visible = false;
                    divSuccess.Visible = true;
                }
                else if (id == "2")
                {
                    divSuccess.InnerHtml = "Notification Updated successfully.";
                    divForm.Visible = false;
                    divUpdate.Visible = false;
                    divSuccess.Visible = true;
                }
                else
                {
                    divSuccess.InnerHtml = "Notification can not be added.";
                }
            }
        }
        else
        {
            ScriptManager.RegisterStartupScript(this, GetType(), "FixMenus", "alert('Please upload a valid file')", true);

        }



        //}
        //catch (Exception ex)
        //{
        //    Response.Write("<script>alert(" + ex.ToString() + ")</script>");
        //    showError(ex.ToString());
        //}
    }

    protected void GenerateRows(object sender, EventArgs e)
    {
        try
        {
            int numbers = int.Parse(this.txtNumbsers.Text.Trim());
            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(string));
            dt.Columns.Add("Name", typeof(string));
            dt.Columns.Add("Number", typeof(int));
            for (int i = 0; i < numbers; i++)
            {
                dt.Rows.Add("", "", null);
            }
            GridView1.DataSource = dt;
            GridView1.DataBind();
            btnGenerateRow.Visible = false;
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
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

    public void showError(string error)
    {
        //Response.Write(error.ToString());
        DAL.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }



    public string RemoveSpecialChars(string str)
    {
        // Create  a string array and add the special characters you want to remove
        string[] chars = new string[] { ",", ".", "/", "!", "@", "#", "$", "%", "^", "*", "'", "\"", ";", "_", "(", ")", ":", "|", "[", "]" };
        //Iterate the number of times based on the String array length.
        return str;
    }
}