using System;
using System.Web.UI;
using MdlVendor;
using System.Web;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;
using System.Collections.Generic;
using ICSharpCode.SharpZipLib.Zip;
using System.Data;
using ServiceProvider;
using System.Text;

public partial class Publish_MDL_E_Vendor_control_Vendor_Certificate : VendorPortalAdminSession
{
    IUserModel objuser = new UserModel();
    IFinancialInformation objfinance = new FinancialInformationModel();
    IAdmin objadmin = new AdminModel();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Request.QueryString["id"] == null)
        {
            Response.Redirect("index.aspx", false);
            return;
        }
        if (!IsPostBack)
        {
            try
            {
                Check_SQL_Injection();
                BindData();
            }
            catch (Exception ex)
            {
                vendor.ErrorLog(ex.Message, ex.StackTrace);
            }
        }
    }

    protected void BindData()
    {
        try
        {
            //lblDate.Text = DateTime.Now.ToString("dd/MM/yyyy");
            int vendor_id = Convert.ToInt32(vendor.Decode(Request.QueryString["id"].ToString()));
            DataSet ds = objuser.GetVenderVerificationStatus(vendor_id);
            if (ds.Tables[0].Rows.Count > 0)
            {
                lblRefNo.Text = ds.Tables[0].Rows[0]["Certificate_Ref_No"].ToString();
                lblVendorName.Text = ds.Tables[0].Rows[0]["login_vendor_company_name"].ToString();
                lbl_vendor_exp_date.Text = ds.Tables[0].Rows[0]["vendor_exp_date"].ToString();
                lbl_vendor_code.Text = ds.Tables[0].Rows[0]["vendor_code"].ToString();
                lblDate.Text = ds.Tables[0].Rows[0]["login_after_reg_date"].ToString();

            }

            DataSet dsOrganization = objuser.Get_organization_information_by_vendor_id(vendor_id);
            if (dsOrganization.Tables[0].Rows.Count > 0)
            {
                //lblVendorAddress.Text = dsOrganization.Tables[0].Rows[0]["vendor_Factory_address"].ToString();
                //lblVendorTelNo.Text = dsOrganization.Tables[0].Rows[0]["vendor_Factory_ph_no"].ToString();
                //lblVendorFaxNo.Text = dsOrganization.Tables[0].Rows[0]["vendor_Factory_fax_no"].ToString();
                //lblVendorEmailID.Text = dsOrganization.Tables[0].Rows[0]["vendor_Factory_emailid"].ToString();

                lblVendorAddress.Text = dsOrganization.Tables[0].Rows[0]["vendor_Reg_Office_address"].ToString();
                lblVendorTelNo.Text = dsOrganization.Tables[0].Rows[0]["vendor_Reg_Office_ph_no1"].ToString();
                lblVendorFaxNo.Text = dsOrganization.Tables[0].Rows[0]["vendor_Reg_Office_fax_no"].ToString();
                lblVendorEmailID.Text = dsOrganization.Tables[0].Rows[0]["vendor_Reg_Office_emailid"].ToString();
            }
            DataSet dsFinancialInfo = objadmin.Get_Vendor_Material(vendor_id);

           // DataSet dsFinancialInfo = objfinance.GetFinancialInformation(vendor_id);
            if (dsFinancialInfo.Tables[0].Rows.Count > 0)
            {
                StringBuilder html = new StringBuilder();
                html.Append(@"<table width='100%' border='1' style='border-collapse: collapse;'>");
                html.Append(@"<tr>");
                html.Append(@"<td width='30%' align='center'><strong>MATERIAL GROUP</strong></td><td width='70%' align='center'><strong>MATERIAL DESCRIPTION</strong></td>");
                html.Append(@"</tr>");
                for (int i = 0; i < dsFinancialInfo.Tables[0].Rows.Count; i++)
                {
                    html.Append(@"<tr>");
                    html.Append(@"<td width='30%' align='center'>" + dsFinancialInfo.Tables[0].Rows[i]["Material_SAC_Number"].ToString().Trim() + "</td><td width='70%'>" + dsFinancialInfo.Tables[0].Rows[i]["Material_HSN"].ToString().Trim() + "</td>");
                    html.Append(@"</tr>");
                }
                html.Append(@"</table>");
                string sTable = html.ToString();
                litMaterialGroup.Text = sTable;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    protected void btnDownlodPDF_Click(object sender, EventArgs e)
    {
        try
        {
            #region Write PDF
            Response.ContentType = "application/pdf";
            Response.AddHeader("content-disposition", "attachment;filename=VendorCertificate.pdf");
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            StringWriter sw = new StringWriter();
            HtmlTextWriter hw = new HtmlTextWriter(sw);
            hw.AddStyleAttribute("font-size", "14pt");
            hw.AddStyleAttribute("color", "Black");
            divCertificate.RenderControl(hw);
            StringReader sr = new StringReader(sw.ToString());
            Document pdfDoc = new Document(PageSize.A3, 50f, 50f, 50f, 50f);
            HTMLWorker htmlparser = new HTMLWorker(pdfDoc);
            PdfWriter.GetInstance(pdfDoc, Response.OutputStream);
            pdfDoc.Open();
            htmlparser.Parse(sr);
            pdfDoc.Close();
            Response.Write(pdfDoc);
            Response.End();
            #endregion Write PDF

            #region old Code
            //string NewDir = (Server.MapPath("") + "\\writereaddata\\" + DateTime.Now.ToString("yyyy-MMM-dd-HHmmss") + "pdf\\");
            //string date_now = DateTime.Now.ToString("yyyy-MMM-dd-HHmmss");
            //if (!Directory.Exists(NewDir))
            //{
            //    // Create the directory.
            //    Directory.CreateDirectory(NewDir);
            //}
            //string attachment = "VendorCertificate.pdf";
            //StringWriter s_tw = new StringWriter();
            //HtmlTextWriter h_textw = new HtmlTextWriter(s_tw);
            //h_textw.AddStyleAttribute("font-size", "14pt");
            //h_textw.AddStyleAttribute("color", "Black");
            //divCertificate.RenderControl(h_textw);
            //Document doc = new Document();
            //doc = new Document(PageSize.A3, 50, 50, 50, 50);
            //var output = new FileStream(Path.Combine((NewDir), attachment), FileMode.Create);
            //PdfWriter pdfDoc = PdfWriter.GetInstance(doc, output);
            //StringReader s_tr = new StringReader(s_tw.ToString().Trim());
            //List<IElement> elements = HTMLWorker.ParseToList(s_tr, null);
            //doc.Open();
            //foreach (IElement el in elements)
            //{
            //    doc.Add(el);
            //}
            //doc.Close();
            //string path = NewDir; ;
            //Response.Clear();
            //Response.ContentType = "application/zip";
            //Response.AddHeader("Content-Disposition", string.Format("attachment; filename=\"{0}\"", "VendorCertificate" + date_now + ".zip"));
            //Response.BufferOutput = false;
            //byte[] buffer = new byte[1024 * 1024];
            //using (ZipOutputStream zo = new ZipOutputStream(Response.OutputStream))
            //{
            //    zo.SetLevel(0);
            //    DirectoryInfo di = new DirectoryInfo(path);
            //    foreach (string file in Directory.GetFiles(di.FullName, "*.*", SearchOption.AllDirectories))
            //    {
            //        string folder = Path.GetDirectoryName(file);
            //        if (folder.Length > di.FullName.Length)
            //        {
            //            folder = folder.Substring(di.FullName.Length).Trim('\\') + @"\";
            //        }
            //        else
            //        {
            //            folder = string.Empty;
            //        }
            //        zo.PutNextEntry(new ZipEntry(folder + Path.GetFileName(file)));
            //        using (FileStream fs = File.OpenRead(file))
            //        {
            //            ICSharpCode.SharpZipLib.Core.StreamUtils.Copy(fs, zo, buffer);
            //        }
            //        zo.Flush();
            //        Response.Flush();
            //    }
            //    zo.Finish();
            //}
            //Response.Flush();
            //if (Directory.Exists(NewDir))
            //{
            //    Directory.Delete(NewDir, true);
            //}
            #endregion old Code

        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    private void Check_SQL_Injection()
    {
        try
        {
            string query_str = Request.QueryString.ToString();
            bool sts = vendor.IsQueryStringSecure(query_str);
            if (sts == false)
            {
                Response.Redirect("../Error.aspx", false);
                return;
            }
        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

}