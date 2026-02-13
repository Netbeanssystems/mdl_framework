using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataProvider;
using ServiceProvider;
public partial class control_AddStacs : Session
{
    #region Object Declaration
    IStacs objstacs = new Stacs();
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
                    BindCategory();
                    ddlCategory.Enabled = false;
                    BindData();
                }
                else
                {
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
            ds = objstacs.GetStacsDataforEdit(SecureQueryString.PrimaryId.ToString());
            if (ds.Tables[0].Rows.Count > 0)
            {
                ddlCategory.SelectedValue = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Category_id"].ToString());
                txtNotes.Value = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Notes"].ToString());
                // Bind Fees Details GridView
            }
            if (ds.Tables[1].Rows.Count > 0)
            {
                GVST.Visible = true;
                GVST.DataSource = ds.Tables[1];
                GVST.DataBind();
                lblST.Visible = true;
            }
            else
            {
                GVST.Visible = false;
                lblST.Visible = false;
            }

            if (ds.Tables[2].Rows.Count > 0)
            {
                gvFormats.Visible = true;
                gvFormats.DataSource = ds.Tables[2];
                gvFormats.DataBind();
                lblFormats.Visible = true;
            }
            else
            {
                gvFormats.Visible = false;
                lblFormats.Visible = false;
            }

            if (ds.Tables[3].Rows.Count > 0)
            {
                gvOthers.Visible = true;
                gvOthers.DataSource = ds.Tables[3];
                gvOthers.DataBind();
                lblOther.Visible = true;
            }
            else
            {
                gvOthers.Visible = false;
                lblOther.Visible = false;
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
            string msg = objstacs.Delete_STDocument(id);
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


    protected void imgbtnFormatdelete_Click(object sender, EventArgs e)
    {
        try
        {
            int id = Convert.ToInt32(((ImageButton)sender).CommandArgument.ToString());
            string msg = objstacs.Delete_ForamtDocument(id);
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



    protected void imgbtndeleteOthers_Click(object sender, EventArgs e)
    {
        try
        {
            int id = Convert.ToInt32(((ImageButton)sender).CommandArgument.ToString());
            string msg = objstacs.Delete_OthersDocument(id);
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
        try
        {
            int uploadcount = 0;
            Random objrandom = new Random();
            string PDF_XML = "<ROOT>";
            for (int Index = 0; Index < GridView1.Rows.Count; Index++)
            {
                //FileUpload fuTitleFile = (FileUpload)GridView1.Rows[Index].FindControl("fuTitleFile");
                //if(fuTitleFile != null)
                //{
                //    var extension = objvalid.GetFileExtType(fuTitleFile.FileBytes).ToUpper();
                //    var allowedExtensionsStr = "PDF";
                //    var allowedExtensions = allowedExtensionsStr.Split(',').ToList();
                //    if (allowedExtensions.Count > 0 && allowedExtensions.Contains(extension))
                //    {
                //        TextBox txtTitle = (TextBox)GridView1.Rows[Index].FindControl("txtTitle");
                //        if (!string.IsNullOrEmpty(txtTitle.Text.ToString()))
                //        {
                //            // FileUpload fuTitleFile = (FileUpload)GridView1.Rows[Index].FindControl("fuTitleFile");
                //            if (fuTitleFile.HasFile)
                //            {
                //                string act_file = System.IO.Path.GetFileName(fuTitleFile.FileName);
                //                DateTime dt = DateTime.Now;
                //                int mil = dt.Millisecond;
                //                string fname = objrandom.Next(1000).ToString() + dt.Millisecond.ToString();
                //                fname += dt.ToString().Replace("/", "");
                //                fname = fname.ToString().Replace(":", "");
                //                fname = fname.ToString().Replace(" ", "");
                //                fname = fname + act_file.Replace(" ", "");

                //                PDF_XML += "<pdf Document_Name='" + RemoveSpecialChars(txtTitle.Text.Replace("'", "")).Trim() + "' Document_PDF='" + RemoveSpecialChars(fname.Replace("'", "")).Trim() + "'></pdf>";
                //                fuTitleFile.SaveAs(Server.MapPath("../writereaddata/stacs\\") + RemoveSpecialChars(fname.Replace("'", "")).Trim());
                //            }
                //            else
                //            {
                //                divError.InnerText = "Please select file";
                //            }
                //        }
                //        else
                //        {
                //            divError.InnerText = "Please select document title.";
                //        }
                //    }
                //    else
                //    {
                //        uploadcount ++; 

                //    }
                //    PDF_XML += "</ROOT>";
                //}

                FileUpload fuTitleFile = (FileUpload)GridView1.Rows[Index].FindControl("fuTitleFile");

                if (fuTitleFile != null)
                {
                    TextBox txtTitle = (TextBox)GridView1.Rows[Index].FindControl("txtTitle");

                    if (txtTitle == null || string.IsNullOrWhiteSpace(txtTitle.Text))
                    {
                        ScriptManager.RegisterStartupScript(
                            this,
                            GetType(),
                            "NoTitle",
                            "alert('Please select document title.');",
                            true
                        );
                        return;
                    }

                    if (!fuTitleFile.HasFile)
                    {
                        ScriptManager.RegisterStartupScript(
                            this,
                            GetType(),
                            "NoFile",
                            "alert('Please select PDF file.');",
                            true
                        );
                        return;
                    }

                    try
                    {
                        // 🔒 Upload path (UNCHANGED)
                        string uploadPath = Server.MapPath("../writereaddata/stacs/");

                        // 🔒 COMMON METHOD CALL
                        string safeFileName = SecureUploadHelper.SaveFile(
                            fuTitleFile.PostedFile,
                            uploadPath,
                            new[] { ".pdf" },   // allowed extensions
                            1024                // size in KB
                        );

                        // 🔒 XML uses SAFE filename only
                        PDF_XML += "<pdf Document_Name='" +
                                   RemoveSpecialChars(txtTitle.Text.Replace("'", "")).Trim() +
                                   "' Document_PDF='" +
                                   safeFileName +
                                   "'></pdf>";
                    }
                    catch
                    {
                        ScriptManager.RegisterStartupScript(
                            this,
                            GetType(),
                            "InvalidPdf",
                            "alert('Invalid or corrupted PDF file.');",
                            true
                        );
                        return;
                    }
                }


            }
            string PDF_Format = "<ROOT>";
            for (int Index = 0; Index < GridView2.Rows.Count; Index++)
            {
                //FileUpload fuTitleFile1 = (FileUpload)GridView2.Rows[Index].FindControl("fuTitleFile1");
                //if(fuTitleFile1 != null)
                //{
                //    var extension = objvalid.GetFileExtType(fuTitleFile1.FileBytes).ToUpper();
                //    var allowedExtensionsStr = "PDF";
                //    var allowedExtensions = allowedExtensionsStr.Split(',').ToList();
                //    if (allowedExtensions.Count > 0 && allowedExtensions.Contains(extension))
                //    {
                //        TextBox txtTitle1 = (TextBox)GridView2.Rows[Index].FindControl("txtTitle1");
                //        if (!string.IsNullOrEmpty(txtTitle1.Text.ToString()))
                //        {
                //            // FileUpload fuTitleFile1 = (FileUpload)GridView2.Rows[Index].FindControl("fuTitleFile1");
                //            if (fuTitleFile1.HasFile)
                //            {
                //                string act_file = System.IO.Path.GetFileName(fuTitleFile1.FileName);
                //                DateTime dt = DateTime.Now;
                //                int mil = dt.Millisecond;
                //                string fname1 = objrandom.Next(1000).ToString() + dt.Millisecond.ToString();
                //                fname1 += dt.ToString().Replace("/", "");
                //                fname1 = fname1.ToString().Replace(":", "");
                //                fname1 = fname1.ToString().Replace(" ", "");
                //                fname1 = fname1 + act_file.Replace(" ", "");

                //                PDF_Format += "<pdfformat Document_Name='" + RemoveSpecialChars(txtTitle1.Text.Replace("'", "")).Trim() + "' Document_PDF='" + RemoveSpecialChars(fname1.Replace("'", "")).Trim() + "'></pdfformat>";
                //                fuTitleFile1.SaveAs(Server.MapPath("../writereaddata/stacs\\") + RemoveSpecialChars(fname1.Replace("'", "")).Trim());
                //            }
                //            else
                //            {
                //                divError.InnerText = "Please select file";
                //            }
                //        }
                //        else
                //        {
                //            divError.InnerText = "Please select document title.";
                //        }
                //    }
                //    else
                //    {
                //        uploadcount++;
                //       // ScriptManager.RegisterStartupScript(this, GetType(), "FixMenus", "alert('Please upload a valid file')", true);

                //    }
                //}

                FileUpload fuTitleFile1 = (FileUpload)GridView2.Rows[Index].FindControl("fuTitleFile1");

                if (fuTitleFile1 != null)
                {
                    TextBox txtTitle1 =
                        (TextBox)GridView2.Rows[Index].FindControl("txtTitle1");

                    if (txtTitle1 == null || string.IsNullOrWhiteSpace(txtTitle1.Text))
                    {
                        ScriptManager.RegisterStartupScript(
                            this,
                            GetType(),
                            "NoTitle1",
                            "alert('Please select document title.');",
                            true
                        );
                        return;
                    }

                    if (!fuTitleFile1.HasFile)
                    {
                        ScriptManager.RegisterStartupScript(
                            this,
                            GetType(),
                            "NoFile1",
                            "alert('Please select PDF file.');",
                            true
                        );
                        return;
                    }

                    try
                    {
                        // 🔒 Upload path (UNCHANGED)
                        string uploadPath = Server.MapPath("../writereaddata/stacs/");

                        // 🔒 COMMON METHOD CALL
                        string safeFileName = SecureUploadHelper.SaveFile(
                            fuTitleFile1.PostedFile,
                            uploadPath,
                            new[] { ".pdf" },   // allowed extensions
                            1024                // size in KB
                        );

                        // 🔒 XML uses SAFE filename only
                        PDF_Format += "<pdfformat Document_Name='" +
                                      RemoveSpecialChars(txtTitle1.Text.Replace("'", "")).Trim() +
                                      "' Document_PDF='" +
                                      safeFileName +
                                      "'></pdfformat>";
                    }
                    catch
                    {
                        ScriptManager.RegisterStartupScript(
                            this,
                            GetType(),
                            "InvalidPdf1",
                            "alert('Invalid or corrupted PDF file.');",
                            true
                        );
                        return;
                    }
                }

            }
            PDF_Format += "</ROOT>";
            string PDF_Others = "<ROOT>";
            for (int Index = 0; Index < GridView3.Rows.Count; Index++)
            {
                FileUpload fuTitleFile2 = (FileUpload)GridView3.Rows[Index].FindControl("fuTitleFile2");
                //         if(fuTitleFile2 != null)
                //         {
                //             var extension = objvalid.GetFileExtType(fuTitleFile2.FileBytes).ToUpper();
                //             var allowedExtensionsStr = "PDF";
                //             var allowedExtensions = allowedExtensionsStr.Split(',').ToList();
                //             if (allowedExtensions.Count > 0 && allowedExtensions.Contains(extension))
                //             {
                //                 TextBox txtTitle2 = (TextBox)GridView3.Rows[Index].FindControl("txtTitle2");
                //TextBox txttitlehindi = (TextBox)GridView1.Rows[Index].FindControl("txttitlehindi");

                //                 if (!string.IsNullOrEmpty(txtTitle2.Text.ToString()))
                //                 {
                //                     // FileUpload fuTitleFile2 = (FileUpload)GridView3.Rows[Index].FindControl("fuTitleFile2");
                //                     if (fuTitleFile2.HasFile)
                //                     {
                //                         string act_file = System.IO.Path.GetFileName(fuTitleFile2.FileName);
                //                         DateTime dt = DateTime.Now;
                //                         int mil = dt.Millisecond;
                //                         string fname2 = objrandom.Next(1000).ToString() + dt.Millisecond.ToString();
                //                         fname2 += dt.ToString().Replace("/", "");
                //                         fname2 = fname2.ToString().Replace(":", "");
                //                         fname2 = fname2.ToString().Replace(" ", "");
                //                         fname2 = fname2 + act_file.Replace(" ", "");

                //                         //PDF_Others += "<pdfothers Document_Name='" + RemoveSpecialChars(txtTitle2.Text.Replace("'", "")).Trim() + "' Document_PDF='" + RemoveSpecialChars(fname2.Replace("'", "")).Trim() + "'></pdfothers>";
                //	  PDF_XML += "<pdfothers Document_Name='" + RemoveSpecialChars(txtTitle2.Text.Replace("'", "")).Trim() + "' Document_PDF='" + RemoveSpecialChars(fname2.Replace("'", "")).Trim() + "' doc_hindi_name='" + RemoveSpecialChars(txttitlehindi.Text.Replace("'", "")).Trim() + "' ></pdfothers>";
                //                         fuTitleFile2.SaveAs(Server.MapPath("../writereaddata/stacs\\") + RemoveSpecialChars(fname2.Replace("'", "")).Trim());
                //                     }
                //                     else
                //                     {
                //                         divError.InnerText = "Please select file";
                //                     }
                //                 }
                //                 else
                //                 {
                //                     divError.InnerText = "Please select document title.";
                //                 }

                //             }
                //             else
                //             {
                //                 uploadcount++;
                //                // ScriptManager.RegisterStartupScript(this, GetType(), "FixMenus", "alert('Please upload a valid file')", true);

                //             }
                //         } 

                if (fuTitleFile2 != null)
                {
                    TextBox txtTitle2 =
                        (TextBox)GridView3.Rows[Index].FindControl("txtTitle2");

                    TextBox txttitlehindi =
                        (TextBox)GridView1.Rows[Index].FindControl("txttitlehindi");

                    if (txtTitle2 == null || string.IsNullOrWhiteSpace(txtTitle2.Text))
                    {
                        ScriptManager.RegisterStartupScript(
                            this,
                            GetType(),
                            "NoTitle2",
                            "alert('Please select document title.');",
                            true
                        );
                        return;
                    }

                    if (!fuTitleFile2.HasFile)
                    {
                        ScriptManager.RegisterStartupScript(
                            this,
                            GetType(),
                            "NoFile2",
                            "alert('Please select PDF file.');",
                            true
                        );
                        return;
                    }

                    try
                    {
                        // 🔒 Upload path (UNCHANGED)
                        string uploadPath = Server.MapPath("../writereaddata/stacs/");

                        // 🔒 COMMON METHOD CALL
                        string safeFileName = SecureUploadHelper.SaveFile(
                            fuTitleFile2.PostedFile,
                            uploadPath,
                            new[] { ".pdf" },   // allowed extensions
                            1024                // size in KB
                        );

                        // 🔒 XML uses SAFE filename only
                        PDF_XML += "<pdfothers Document_Name='" +
                                   RemoveSpecialChars(txtTitle2.Text.Replace("'", "")).Trim() +
                                   "' Document_PDF='" +
                                   safeFileName +
                                   "' doc_hindi_name='" +
                                   RemoveSpecialChars(txttitlehindi.Text.Replace("'", "")).Trim() +
                                   "'></pdfothers>";
                    }
                    catch
                    {
                        ScriptManager.RegisterStartupScript(
                            this,
                            GetType(),
                            "InvalidPdf2",
                            "alert('Invalid or corrupted PDF file.');",
                            true
                        );
                        return;
                    }
                }

            }
            PDF_Others += "</ROOT>";
            if (uploadcount == 0)
            {
                object[] insertdata = new object[7];
                if (ddlCategory.SelectedValue != "0")
                {
                    insertdata[0] = ddlCategory.SelectedItem.Value;
                    insertdata[1] = txtNotes.Value.ToString();
                    insertdata[2] = PDF_XML.Replace("&", "and");
                    insertdata[3] = PDF_Format.Replace("&", "and");
                    insertdata[4] = PDF_Others.Replace("&", "and");
                    insertdata[5] = IpAddress();

                    string id = "";

                    if (!string.IsNullOrEmpty(SecureQueryString.PrimaryId.ToString()))
                    {
                        id = objstacs.UpdateStacs(insertdata);
                    }
                    else
                    {
                        id = objstacs.InsertStacs(insertdata);
                    }

                    if (id != "")
                    {
                        divSuccess.InnerHtml = "Stacs added successfully.";
                        btnUpload.Visible = false;
                        divForm.Visible = false;
                        divSuccess.Visible = true;
                    }
                    else
                    {
                        divError.InnerHtml = "Stacs can not be added";
                        divForm.Visible = false;
                        divError.Visible = true;
                    }
                }
            }
            else
            {
                ScriptManager.RegisterStartupScript(this, GetType(), "FixMenus", "alert('Please upload a valid file')", true);

            }


        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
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


    protected void GenerateRowsForForamts(object sender, EventArgs e)
    {
        try
        {
            int numbers = int.Parse(this.txtNumbersforFormats.Text.Trim());
            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(string));
            dt.Columns.Add("Name", typeof(string));
            dt.Columns.Add("Number", typeof(int));
            for (int i = 0; i < numbers; i++)
            {
                dt.Rows.Add("", "", null);
            }
            GridView2.DataSource = dt;
            GridView2.DataBind();
            btnGenerateRowsForFormats.Visible = false;
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }


    protected void GenerateRowsOthers(object sender, EventArgs e)
    {
        try
        {
            int numbers = int.Parse(this.txtOthers.Text.Trim());
            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(string));
            dt.Columns.Add("Name", typeof(string));
            dt.Columns.Add("Number", typeof(int));
            for (int i = 0; i < numbers; i++)
            {
                dt.Rows.Add("", "", null);
            }
            GridView3.DataSource = dt;
            GridView3.DataBind();
            btnOthers.Visible = false;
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