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
using System.Web.UI.HtmlControls;
using System.Linq;
using Ionic.Zip;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.Collections.Generic;
using iTextSharp.text.html.simpleparser;
using System.Data.OleDb;
using ICSharpCode.SharpZipLib.Zip;

public partial class Call_letter_written_test : System.Web.UI.Page
{
    DataTable dt;
    jobportal objdal = new jobportal();
    IJob_Admin objJob = new Job_Admin();
    DataTable ds = new DataTable();
    IJob_User obj_JobUser = new Job_User();
    Job_Admin objAdmin = new Job_Admin();
    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["id"] != null)
                {
                    string NewDir = (Server.MapPath("") + "\\writereaddata\\" + DateTime.Now.ToString("yyyy-MMM-dd-HHmmss") + "pdf\\");
                    string date_now = DateTime.Now.ToString("yyyy-MMM-dd-HHmmss");
                    if (!Directory.Exists(NewDir))
                    {
                        // Create the directory.
                        Directory.CreateDirectory(NewDir);
                    }

                    string reg_id = objdal.Decode(Request.QueryString["reg_id"].ToString().Trim());
                    string id = objdal.Decode(Request.QueryString["id"].ToString().Trim());
                    if (id != "")
                    {
                        int c = Call_letter(reg_id, id);
                        if (c == 0)
                        {
                            Response.Redirect("Application_status.aspx");
                        }

                        string attachment = "Call letter for Written Test(" + id + ").pdf";
                        StringWriter s_tw = new StringWriter();
                        HtmlTextWriter h_textw = new HtmlTextWriter(s_tw);
                      
                        h_textw.AddStyleAttribute("font-size", "14pt");
                        h_textw.AddStyleAttribute("color", "Black");
                        divApplicantData.RenderControl(h_textw);
                        Document doc = new Document();
                        doc = new Document(PageSize.A3, 50, 50, 50, 50);
                        _events ew = new _events();
                        var output = new FileStream(Path.Combine((NewDir), attachment), FileMode.Create);
                        PdfWriter pdfDoc = PdfWriter.GetInstance(doc, output);
                        pdfDoc.PageEvent = ew;
                        StringReader s_tr = new StringReader(s_tw.ToString().Trim());
                        List<IElement> elements = HTMLWorker.ParseToList(s_tr, null);
                        //Open the Document
                        doc.Open();
                        //doc.Add(mdl_jpg);
                        //loop through all elements
                        foreach (IElement el in elements)
                        {
                            //add individual element to Document
                            doc.Add(el);
                        }
                        //Close the document
                        doc.Close();
                    }
                    string path = NewDir; ;
                    Response.Clear();
                    Response.ContentType = "application/zip";
                    Response.AddHeader("Content-Disposition", string.Format("attachment; filename=\"{0}\"", "Call letter for Written Test" + date_now + ".zip"));
                    Response.BufferOutput = false;

                    byte[] buffer = new byte[1024 * 1024];
                    using (ICSharpCode.SharpZipLib.Zip.ZipOutputStream zo = new ICSharpCode.SharpZipLib.Zip.ZipOutputStream(Response.OutputStream))
                    {
                        zo.SetLevel(0);
                        DirectoryInfo di = new DirectoryInfo(path);
                        foreach (string file in Directory.GetFiles(di.FullName, "*.*", SearchOption.AllDirectories))
                        {
                            string folder = Path.GetDirectoryName(file);
                            if (folder.Length > di.FullName.Length)
                            {
                                folder = folder.Substring(di.FullName.Length).Trim('\\') + @"\";
                            }
                            else
                            {
                                folder = string.Empty;
                            }
                            zo.PutNextEntry(new ICSharpCode.SharpZipLib.Zip.ZipEntry(folder + Path.GetFileName(file)));
                            using (FileStream fs = File.OpenRead(file))
                            {
                                ICSharpCode.SharpZipLib.Core.StreamUtils.Copy(fs, zo, buffer);
                            }
                            zo.Flush();
                            Response.Flush();
                        }
                        zo.Finish();
                    }
                    Response.Flush();
                    divApplicantData.Visible = false;
                    if (Directory.Exists(NewDir))
                    {
                        // Create the directory.
                        Directory.Delete(NewDir, true);
                    }
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "confirm", "alert('Selected PDFs has been stored inside PDF folder');", true);
                    ScriptManager.RegisterStartupScript(Page, Page.GetType(), "goBack", "history.go(-1);", true); 
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    } 
    private int Call_letter(string reg_id, string id)
    {
        try
        {
            #region try start

            DataTable dt;
            string Job_title = "";
            string Job_title_1 = "";
            string Advt_no = "";
            string Advt_no_1 = "";
            string Candidate_full_name = "";
            string Job_id = ""; 

            object[] insertdata = new object[5];
            insertdata[0] = reg_id;   
            insertdata[1] = id;
            DataSet ds_Callletter = obj_JobUser.GetUserData_by_Regid_AND_JobId(insertdata);

            if (ds_Callletter.Tables[0].Rows.Count > 0)
            { 
                if (!string.IsNullOrEmpty((ds_Callletter.Tables[0].Rows[0]["sh_wt"].ToString().Trim())))
                {
                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["Advertisement_no"].ToString().Trim()))
                    {
                        Advt_no_1 = ds_Callletter.Tables[0].Rows[0]["Advertisement_no"].ToString().Trim();
                        Advt_no = Advt_no_1.Replace("/", "");
                        lbl_advt_no.Text = Advt_no_1;
                        lbl_advt_no_1.Text = Advt_no_1;
                    }
                    else
                    {
                        lbl_advt_no.Text = "NA";
                        lbl_advt_no_1.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["Job_title"].ToString().Trim()))
                    {
                        Job_title_1 = ds_Callletter.Tables[0].Rows[0]["Job_title"].ToString().Trim();
                        Job_title = Job_title_1.Replace("/", "");

                        lbl_job_post.Text = Job_title_1;
                        lbl_job_post_1.Text = Job_title_1;
                    }
                    else
                    {
                        lbl_job_post.Text = "NA";
                        lbl_job_post_1.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["first_name"].ToString().Trim()))
                    {
                        string first_name = ds_Callletter.Tables[0].Rows[0]["first_name"].ToString().Trim();
                        string middle_name = ds_Callletter.Tables[0].Rows[0]["middle_name"].ToString().Trim();
                        string last_name = ds_Callletter.Tables[0].Rows[0]["last_name"].ToString().Trim();
                        Candidate_full_name = first_name + " " + middle_name + " " + last_name;
                        lbl_Candidate_full_name.Text = Candidate_full_name;
                        lbl_candidate_full_name_1.Text = Candidate_full_name;
                    }
                    else
                    {
                        lbl_Candidate_full_name.Text = "NA";
                        lbl_candidate_full_name_1.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["JobId"].ToString().Trim()))
                    {
                        Job_id = ds_Callletter.Tables[0].Rows[0]["JobId"].ToString().Trim();
                    }
                    else
                    {
                        Job_id = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["salutation"].ToString().Trim()))
                    {
                        lbl_salutation.Text = ds_Callletter.Tables[0].Rows[0]["salutation"].ToString().Trim();
                    }
                    else
                    {
                        lbl_salutation.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["Category"].ToString().Trim()))
                    {
                        lbl_category_1.Text = ds_Callletter.Tables[0].Rows[0]["Category"].ToString().Trim();
                    }
                    else
                    {
                        lbl_category_1.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["wt_date"].ToString().Trim()))
                    {
                        lbl_dt_call.Text = ds_Callletter.Tables[0].Rows[0]["wt_date"].ToString().Trim();
                        lbl_date_written_test_1.Text= ds_Callletter.Tables[0].Rows[0]["wt_date"].ToString().Trim();
                    }
                    //if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["wt_venue"].ToString().Trim()))
                    //{
                    //    string venueID = ds_Callletter.Tables[0].Rows[0]["wt_venue"].ToString();
                    //    DataSet dsTestCenter = objAdmin.Gettest_centerById(venueID);
                    //    if (dsTestCenter.Tables[0].Rows.Count > 0)
                    //    {
                    //        lbl_veneue_address_1_1.Text = dsTestCenter.Tables[0].Rows[0]["city_name"].ToString();

                    //    }
                    //    else
                    //    {
                    //        lbl_veneue_address_1_1.Text = "NA";
                    //    }
                    //}
                    //else
                    //{
                    //    lbl_veneue_address_1_1.Text = "NA";
                    //} 
                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["wt_time"].ToString().Trim()))
                    {
                        lbl_reporting_time_1.Text = ds_Callletter.Tables[0].Rows[0]["wt_time"].ToString().Trim();
                    }
                    else
                    {
                        lbl_reporting_time_1.Text = "NA";
                    }
                    //added
                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["login_id"].ToString().Trim()))
                    {
                        lbl_loginid_1.Text = ds_Callletter.Tables[0].Rows[0]["login_id"].ToString().Trim();
                    }
                    else
                    {
                        lbl_loginid_1.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["password"].ToString().Trim()))
                    {
                        lbl_password_1.Text = ds_Callletter.Tables[0].Rows[0]["password"].ToString().Trim();
                    }
                    else
                    {
                        lbl_password_1.Text = "NA";
                    }
                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["roll_no"].ToString().Trim()))
                    {
                        lbl_roll_no_1.Text = lbl_roll_no.Text= lbl_roll_no.Text=ds_Callletter.Tables[0].Rows[0]["roll_no"].ToString().Trim();

                    }
                    else
                    {
                        lbl_roll_no_1.Text = lbl_roll_no.Text= "NA";
                    }
                    if (!string.IsNullOrEmpty(ds_Callletter.Tables[0].Rows[0]["wt_street1"].ToString().Trim()))
                    {
                        lbl_venue.Text= ds_Callletter.Tables[0].Rows[0]["wt_venue"].ToString();

                        lbl_city.Text= ds_Callletter.Tables[0].Rows[0]["wt_City"].ToString();
                        lbl_veneue_address_1_1.Text = ds_Callletter.Tables[0].Rows[0]["wt_street1"].ToString();
                        lbl_venue_adddress_2_1.Text = ds_Callletter.Tables[0].Rows[0]["wt_street2"].ToString();
                        lbl_venue_address_3_1.Text = ds_Callletter.Tables[0].Rows[0]["wt_street3"].ToString();
                        lbl_venue_address_4_1.Text = ds_Callletter.Tables[0].Rows[0]["wt_street4"].ToString();

                    }
                    else
                    {

                    }


                    //
                }
            }
            else
            {
                return 0;
            }
            #endregion try end
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
        return 1;
    }
    private DataTable Import_To_Grid(string FilePath, string Extension)
    {
        string conStr = "";
        switch (Extension)
        {
            case ".xls": //Excel 97-03
                conStr = ConfigurationManager.ConnectionStrings["Excel03ConString"].ConnectionString;
                break;
            case ".xlsx": //Excel 07
                conStr = ConfigurationManager.ConnectionStrings["Excel07ConString"].ConnectionString;
                break;
        }
        conStr = String.Format(conStr, FilePath);
        OleDbConnection connExcel = new OleDbConnection(conStr);
        OleDbCommand cmdExcel = new OleDbCommand();
        OleDbDataAdapter oda = new OleDbDataAdapter();
        DataTable dt = new DataTable();
        cmdExcel.Connection = connExcel;
        //Get the name of First Sheet
        connExcel.Open();
        DataTable dtExcelSchema;
        dtExcelSchema = connExcel.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
        string SheetName = dtExcelSchema.Rows[0]["TABLE_NAME"].ToString().Trim();
        SheetName = SheetName.Replace("'", "");
        //SheetName = SheetName + "A3:EP";
        connExcel.Close();
        //Read Data from First Sheet
        connExcel.Open();
        cmdExcel.CommandText = "SELECT * From [" + SheetName + "]";
        oda.SelectCommand = cmdExcel;
        oda.Fill(dt);
        connExcel.Close();
        return dt;
    }
    class _events : PdfPageEventHelper
    {
        PdfContentByte pdfContent;
        public override void OnEndPage(PdfWriter writer, Document document)
        {
            try
            {
                string imageFilePath_mdl = HttpRuntime.AppDomainAppPath + "\\images\\mdl_logo.png";
                iTextSharp.text.Image mdl_jpg = iTextSharp.text.Image.GetInstance(imageFilePath_mdl);
                //Resize image depend upon your need
                mdl_jpg.ScaleAbsolute(367, 100);

                //Create PdfTable object
                PdfPTable pdfTab = new PdfPTable(1);
                //PdfPTable pdfTab1 = new PdfPTable(1);
                //We will have to create separate cells to include image logo and 2 separate strings
                PdfPCell pdfCell1 = new PdfPCell(mdl_jpg);

                pdfCell1.HorizontalAlignment = Element.ALIGN_CENTER;

                pdfCell1.Border = 0;

                pdfTab.AddCell(pdfCell1);

                pdfTab.TotalWidth = document.PageSize.Width - 20;

                pdfTab.WriteSelectedRows(0, -1, 10, document.PageSize.Height - 22, writer.DirectContent);

                pdfContent = writer.DirectContent;
            }

            catch (Exception ex)
            {
                //  showError(ex.ToString());
            }
        }

    } 
    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }

}
