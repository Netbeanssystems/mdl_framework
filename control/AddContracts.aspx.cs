using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using DataProvider;
using ServiceProvider;

public partial class control_AddContracts : Session
{
    #region Object Declaration
    IContracts objContracts = new contracts();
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
                    BindYear();
                    //  ddlCategory.Enabled = false;
                    BindData();
                }
                else
                {
                    BindCategory();
                    BindYear();
                    BindData();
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
            ds = objContracts.GetContractsDataforEdit(SecureQueryString.PrimaryId.ToString());
            if (ds.Tables[0].Rows.Count > 0)
            {
                ddlCategory.SelectedValue = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Category_id"].ToString());
                txtNotes.Value = CheckTStringIsNullOrEmptyFunction(ds.Tables[0].Rows[0]["Notes"].ToString());
                ddlYear.Items.FindByText(ds.Tables[0].Rows[0]["Contract_year"].ToString()).Selected = true;
                // Bind Fees Details GridView
            }
            if (ds.Tables[0].Rows.Count > 0)
            {
                GVCOntractDocuments.Visible = true;
                GVCOntractDocuments.DataSource = ds.Tables[0];
                GVCOntractDocuments.DataBind();
                lblContractsDocuments.Visible = true;
            }
            else
            {
                GVCOntractDocuments.Visible = false;
                lblContractsDocuments.Visible = false;
            }
        }
        catch (Exception ex)
        {

        }
    }

    private void BindYear()
    {
        DataSet dsYear = new DataSet();
        try
        {
            dsYear = objContracts.GetYear();
            if (dsYear.Tables[0].Rows.Count > 0)
            {
                ddlYear.Items.Clear();
                ddlYear.Items.Add(new ListItem("Select", "0"));
                foreach (DataRow dr in dsYear.Tables[0].Rows)
                {
                    ddlYear.Items.Add(new ListItem(dr["Year_Name"].ToString(), dr["Year_Id"].ToString()));
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        finally
        {
            dsYear.Dispose();
        }
    }



    protected void ddlYear_SelectedIndexChanged(object sender, EventArgs e)
    {
        lblNotesyear.Text = ddlYear.SelectedItem.Text.ToString();
        lblContractsyear.Text = ddlYear.SelectedItem.Text.ToString();
        lblContractsDocuments.Text = ddlYear.SelectedItem.Text.ToString();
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
            string msg = objContracts.Delete_ContractDocument(id);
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
            //int id = Convert.ToInt32(((ImageButton)sender).CommandArgument.ToString());
            //string msg = objstacs.Delete_ForamtDocument(id);
            //if (msg == "1")
            //{
            //    BindData();
            //}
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
            //int id = Convert.ToInt32(((ImageButton)sender).CommandArgument.ToString());
            //string msg = objstacs.Delete_OthersDocument(id);
            //if (msg == "1")
            //{
            //    BindData();
            //}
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
                //          FileUpload fuTitleFile = (FileUpload)GridView1.Rows[Index].FindControl("fuTitleFile");
                //          if(fuTitleFile != null)
                //          {
                //              var extension = objvalid.GetFileExtType(fuTitleFile.FileBytes).ToUpper();
                //              var allowedExtensionsStr = "PDF";
                //              var allowedExtensions = allowedExtensionsStr.Split(',').ToList();
                //              if (allowedExtensions.Count > 0 && allowedExtensions.Contains(extension))
                //              {

                //                  TextBox txtTitle = (TextBox)GridView1.Rows[Index].FindControl("txtTitle");
                //TextBox txttitlehindi = (TextBox)GridView1.Rows[Index].FindControl("txttitlehindi");
                //                  if (!string.IsNullOrEmpty(txtTitle.Text.ToString()))
                //                  {
                //                      // FileUpload fuTitleFile = (FileUpload)GridView1.Rows[Index].FindControl("fuTitleFile");
                //                      if (fuTitleFile.HasFile)
                //                      {
                //                          string act_file = System.IO.Path.GetFileName(fuTitleFile.FileName);
                //                          DateTime dt = DateTime.Now;
                //                          int mil = dt.Millisecond;
                //                          string fname = objrandom.Next(1000).ToString() + dt.Millisecond.ToString();
                //                          fname += dt.ToString().Replace("/", "");
                //                          fname = fname.ToString().Replace(":", "");
                //                          fname = fname.ToString().Replace(" ", "");
                //                          fname = fname + act_file.Replace(" ", "");

                //                         PDF_XML += "<pdf Document_Name='" + RemoveSpecialChars(txtTitle.Text.Replace("'", "")).Trim() + "' Document_PDF='" + RemoveSpecialChars(fname.Replace("'", "")).Trim() + "' document_name_hindi='" +RemoveSpecialChars(txttitlehindi.Text.Replace("'", "")).Trim()+ "' ></pdf>";
                //                          fuTitleFile.SaveAs(Server.MapPath("../writereaddata/contracts\\") + RemoveSpecialChars(fname.Replace("'", "")).Trim());
                //                      }
                //                      else
                //                      {
                //                          divError.InnerText = "Please select file";
                //                      }
                //                  }
                //                  else
                //                  {
                //                      divError.InnerText = "Please select document title.";
                //                  }
                //              }
                //              else
                //              {
                //                  uploadcount++;

                //              }
                //          }

                FileUpload fuTitleFile =
    (FileUpload)GridView1.Rows[Index].FindControl("fuTitleFile");

                if (fuTitleFile != null)
                {
                    TextBox txtTitle =
                        (TextBox)GridView1.Rows[Index].FindControl("txtTitle");

                    TextBox txttitlehindi =
                        (TextBox)GridView1.Rows[Index].FindControl("txttitlehindi");

                    if (txtTitle == null || string.IsNullOrWhiteSpace(txtTitle.Text))
                    {
                        ScriptManager.RegisterStartupScript(
                            this,
                            GetType(),
                            "NoTitleContract",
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
                            "NoFileContract",
                            "alert('Please select PDF file.');",
                            true
                        );
                        return;
                    }

                    try
                    {
                        // 🔒 Upload path (UNCHANGED)
                        string uploadPath = Server.MapPath("../writereaddata/contracts/");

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
                                   "' document_name_hindi='" +
                                   RemoveSpecialChars(txttitlehindi.Text.Replace("'", "")).Trim() +
                                   "'></pdf>";
                    }
                    catch
                    {
                        ScriptManager.RegisterStartupScript(
                            this,
                            GetType(),
                            "InvalidPdfContract",
                            "alert('Invalid or corrupted PDF file.');",
                            true
                        );
                        return;
                    }
                }

            }
            PDF_XML += "</ROOT>";

            if (uploadcount == 0)
            {

                object[] insertdata = new object[7];
                if (ddlCategory.SelectedValue != "0")
                {
                    insertdata[0] = ddlCategory.SelectedItem.Value;
                    insertdata[1] = txtNotes.Value.ToString();
                    insertdata[2] = PDF_XML.Replace("&", "and");
                    insertdata[3] = ddlYear.SelectedItem.Text.ToString(); ;
                    insertdata[4] = IpAddress();
                    insertdata[6] = txtnoteshindi.Value.ToString();

                    string id = "";

                    if (!string.IsNullOrEmpty(SecureQueryString.PrimaryId.ToString()))
                    {
                        insertdata[5] = SecureQueryString.PrimaryId.ToString();
                        id = objContracts.UpdateContracts(insertdata);
                    }
                    else
                    {
                        id = objContracts.InsertContracts(insertdata);
                    }

                    if (id != "")
                    {
                        divSuccess.InnerHtml = "Contracts added successfully.";
                        btnUpload.Visible = false;
                        divForm.Visible = false;
                        divSuccess.Visible = true;
                    }
                    else
                    {
                        divError.InnerHtml = "Contracts can not be added";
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