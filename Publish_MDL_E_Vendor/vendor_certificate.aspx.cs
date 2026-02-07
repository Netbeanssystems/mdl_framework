using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;
using MdlVendor;
using ServiceProvider;
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI;

public partial class Publish_MDL_E_Vendor_vendor_certificate : VendorPortalUserSession
{
    IUserModel objuser = new UserModel();
    IFinancialInformation objfinance = new FinancialInformationModel();
    IAdmin objadmin = new AdminModel();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["login_vendor_id"] == null)
        {
            Response.Redirect("index.aspx", false);
            return;
        }
        if (!IsPostBack)
        {
            try
            {
                if (Session["login_vendor_id"] != null)
                {
                    BindMenu();
                    BindData();
                }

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

            int vendor_id = Convert.ToInt32(Session["login_vendor_id"].ToString());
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
                lblVendorAddress.Text = dsOrganization.Tables[0].Rows[0]["vendor_Reg_Office_address"].ToString();
                lblVendorTelNo.Text = dsOrganization.Tables[0].Rows[0]["vendor_Reg_Office_ph_no1"].ToString();
                lblVendorFaxNo.Text = dsOrganization.Tables[0].Rows[0]["vendor_Reg_Office_fax_no"].ToString();
                lblVendorEmailID.Text = dsOrganization.Tables[0].Rows[0]["vendor_Reg_Office_emailid"].ToString();
            }
            DataSet dsFinancialInfo = objadmin.Get_Vendor_Material(vendor_id);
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

        }
        catch (Exception ex)
        {
            vendor.ErrorLog(ex.Message, ex.StackTrace);
        }
    }

    private void BindMenu()
    {
        int vendor_id = Convert.ToInt32(Session["login_vendor_id"].ToString());
        DataSet ds = objuser.Get_userdetails_after_login(vendor_id);
        if (ds.Tables[0].Rows.Count > 0)
        {
            if (ds.Tables[0].Rows[0]["Renewal_Status"].ToString() == "Y")
            {
                menu.Visible = false;
                Renew_menu.Visible = true;
            }

        }
    }

}