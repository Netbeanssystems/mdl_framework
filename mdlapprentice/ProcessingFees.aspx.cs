using System;
using System.Configuration;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Drawing;
using Com.MDL.Services;
using System.IO;
using ServiceProvider;
using System.Text;
using System.Web;
using System.Globalization;

public partial class MDLJobPortal2016_ProcessingFees : ApprenticePortalUserSession
{
    DataTable dt;
    jobportal objdal = new jobportal();
    IApp_User objApp = new App_User();
    string flagChalan = "";

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (Session["Login_id"] != null)
            {
            }
            else
            {
                Response.Redirect("logout.aspx", false);
                return;
            }
            if (!IsPostBack)
            {
                if (Session["reg_id"] != null)
                {
                    GetAppliedJob_byRegId();
                }
                else
                {
                    Response.Redirect("Logout.aspx", false);
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    private void GetAppliedJob_byRegId()
    {
        try
        {
            DataSet ds = objApp.App_GetAppliedJobCompleted_byRegId(Session["reg_id"].ToString());
            if (ds.Tables[0].Rows.Count > 0)
            {
                ddlJobList.Items.Add(new ListItem("Select", "0"));
                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    ddlJobList.Items.Add(new ListItem(dr["Job_title"].ToString(), dr["Id"].ToString()));
                } 
            }
            else
            {
                lbl_ErrorMsg.Visible = true;
                lbl_ErrorMsg.Text = "No Pending processing fees";
                divProcessingFees.Visible = false;
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void ddlJobList_SelectedIndexChanged(object sender, EventArgs e)
    {
        try
        {
            if (Session["reg_id"] != null)
            {
                if (ddlJobList.SelectedValue.ToString() != "0")
                {
                    string JobId = ddlJobList.SelectedValue.ToString();
                    string RegID = Session["reg_id"].ToString();

                    DataSet dsExamFee = objdal.ExecDataSet(" SELECT * FROM dbo_mdl.tbl_App_Job_Applicants WHERE Id=" + JobId + " AND reg_Id=" + RegID + " ");
                    if (dsExamFee.Tables[0].Rows.Count > 0)
                    {
                        if (!string.IsNullOrEmpty(dsExamFee.Tables[0].Rows[0]["Exam_Fee"].ToString()))
                        {
                            lbl_amount.Text = dsExamFee.Tables[0].Rows[0]["Exam_Fee"].ToString().Trim(); 
                        }
                    } 
                    txtDateOfRemitance.Text = string.Empty;
                }
                else
                {
                    txtDateOfRemitance.Text = string.Empty;
                    lbl_amount.Text = string.Empty;
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    protected void btn_Fees_Click(object sender, EventArgs e)
    {
        try
        {
            if (Session["reg_id"] != null)
            {
                if (ddlJobList.SelectedValue.ToString() != "0")
                {
                    object[] UpdateData = new object[10];
                    UpdateData[0] = ddlJobList.SelectedValue.ToString();
                    UpdateData[1] = Session["reg_id"].ToString();
                    if (!string.IsNullOrEmpty(txtDateOfRemitance.Text.ToString()))
                    {
                        UpdateData[2] = objdal.DateConvert(txtDateOfRemitance.Text.ToString());
                    }
                    else
                    {
                        UpdateData[2] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txtBankCode.Text.ToString()))
                    {
                        UpdateData[3] = txtBankCode.Text.ToString();
                    }
                    else
                    {
                        UpdateData[3] = DBNull.Value;
                    } 
                    if (!string.IsNullOrEmpty(txtBankBranch.Text.ToString()))
                    {
                        UpdateData[4] = txtBankBranch.Text.ToString();
                    }
                    else
                    {
                        UpdateData[4] = DBNull.Value;
                    }
                    if (!string.IsNullOrEmpty(txtDDNo.Text.ToString()))
                    {
                        UpdateData[5] = txtDDNo.Text.ToString().Trim();
                    }
                    else
                    {
                        UpdateData[5] = DBNull.Value;
                    } 
                    if (!string.IsNullOrEmpty(lbl_amount.Text.ToString()))
                    {
                        UpdateData[6] = lbl_amount.Text.ToString();
                    }
                    else
                    {
                        UpdateData[6] = DBNull.Value;
                    }
                    UpdateData[7] = InsertChalan();
                    UpdateData[8] = IpAddress();
                    if (flagChalan == "true")
                    {
                        return;
                    }

                    string succcess = objApp.App_Update_UploadChallanFees(UpdateData);
                    if (succcess == "1")
                    {
                        //Response.Redirect("ThankYou.aspx", false);
                        Response.Redirect("ThankYou.aspx?reg_id=" + objdal.Encode(Session["reg_id"].ToString()) + "&id=" + objdal.Encode(ddlJobList.SelectedValue.ToString()), false);
                    }
                    else if (succcess == "2")
                    {
                        ScriptManager.RegisterStartupScript(this, GetType(), "showalert", "alert('Enter Valid Journal Number');", true);
                        return;
                    } 
                }
            } 
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    public string InsertChalan()
    {
        string FileName = "";
        try
        {
            if (!string.IsNullOrEmpty(fu_chalan.FileName))
            {
                string filepath = Server.MapPath("~/MDLApprentice/writereaddata/Chalan/");
                HttpFileCollection UploadFiles = Request.Files;
                for (int i = 0; i < UploadFiles.Count; i++)
                {
                    if (UploadFiles.GetKey(i).Contains("fu_chalan"))
                    {
                        HttpPostedFile UserPostedFile = UploadFiles[i];
                        string Extension = Path.GetExtension(UserPostedFile.FileName);

                        if (Extension == ".jpg" || Extension == ".jpeg" || Extension == ".JPG" ||
                            Extension == ".JPEG" || Extension == ".PNG" || Extension == ".png" ||
                            Extension == ".BMP" || Extension == ".bmp" || Extension == ".pdf" || Extension == ".PDF")
                        {
                            if (UserPostedFile.ContentLength >= 0 && UserPostedFile.ContentLength < 700000)
                            {
                                DateTime dt = DateTime.Now;
                                string date = dt.ToString();
                                date = date.ToString().Replace("/", "");
                                date = date.ToString().Replace(":", "");
                                date = date.ToString().Replace(" ", "");
                                FileName = date + "_" + System.IO.Path.GetFileName(UserPostedFile.FileName.ToString().Replace(" ", ""));
                                UserPostedFile.SaveAs(filepath + "\\" + FileName.ToString());
                                string imgUrl = "~/MDLApprentice/writereaddata/Chalan/" + FileName.ToString();
                            }
                            else
                            {
                                flagChalan = "true";
                                lbl_ErrorMsg.Visible = true;
                                lbl_ErrorMsg.Text = "Chalan Upload File Size Limit Exceeds 700 KB";
                            }
                        }
                        else
                        {
                            flagChalan = "true";
                            lbl_ErrorMsg.Visible = true;
                            lbl_ErrorMsg.Text = "Please select only jpg, jpeg, bmp, png, gif and pdf file.";
                        }
                    }
                }
            } 
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return FileName;
    }
     
    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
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

}