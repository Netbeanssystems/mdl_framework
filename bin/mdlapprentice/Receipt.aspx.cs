using System;
using System.Web.UI;
using Com.MDL.Services;
using System.Collections.Generic;
using System.Data;
using ServiceProvider;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;
using iTextSharp.text;
using iTextSharp.text.html.simpleparser;
using iTextSharp.text.pdf;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

public partial class MDLApprentice_Receipt : System.Web.UI.Page
{
    jobportal objdal = new jobportal();
    IApp_User objApp = new App_User();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.QueryString["job_id"] != null && Request.QueryString["reg_id"] != null)
            {
                string job_id = objdal.Decode(Request.QueryString["job_id"].ToString());
                string reg_id = objdal.Decode(Request.QueryString["reg_id"].ToString());
                GetData(job_id, reg_id);
            }
        }
    }

    protected void GetData(string job_id, string reg_id)
    {
        DataSet dsInfo = new DataSet();
        dsInfo = objApp.App_GetShipmentDetails(job_id, reg_id);
        if (dsInfo.Tables[0].Rows.Count > 0)
        {
            lblJobName.Text = dsInfo.Tables[0].Rows[0]["Job_title"].ToString();
            lblJobRegistrationNumber.Text = dsInfo.Tables[0].Rows[0]["Job_reg_No"].ToString();
            lblName.Text = dsInfo.Tables[0].Rows[0]["salutation"].ToString() + " " + dsInfo.Tables[0].Rows[0]["first_name"].ToString() + " " + dsInfo.Tables[0].Rows[0]["middle_name"].ToString() + " " + dsInfo.Tables[0].Rows[0]["last_name"].ToString();
            lblTransactionDate.Text = dsInfo.Tables[0].Rows[0]["Remitance_Date"].ToString();
            lblAmount.Text = dsInfo.Tables[0].Rows[0]["Amount"].ToString() + " Rs.";
            lblTotalAmtInWord.Text = "Rupees " + changeNumericToWords(dsInfo.Tables[0].Rows[0]["Amount"].ToString().Trim()) + " Only";
        }
        else
        {
            Response.Redirect("Dashboard.aspx", false);
            return;
        }
    }

    private string DynamicHTML()
    {
        string MDLLogo = "http://mazagondock.in/images/logo-english.jpg";
        string strbody = "";

        strbody += "<table cellpadding='4' border='1' rules='cols' frame='box'>";
        #region First Row
        strbody += "<tr>";
        strbody += "<td  colspan='2'><img src='" + MDLLogo + "' alt='GSL Logo' height='65px' width='220px'></img></td>";
        strbody += "</tr>";
        #endregion
        #region Second Row
        strbody += "<tr>";
        strbody += "<td width='20%'><strong>Job Name:</strong></td>";
        strbody += "<td width='60%'>" + lblJobName.Text + "</td>";
        strbody += "</tr>";
        #endregion
        #region Third Row
        strbody += "<tr>";
        strbody += "<td><strong>Job Registration Number:</strong></td>";
        strbody += "<td>" + lblJobRegistrationNumber.Text + "</td>";
        strbody += "</tr>";
        #endregion
        #region Forth Row
        strbody += "<tr>";
        strbody += "<td><strong>Name in Full:</strong></td>";
        strbody += "<td>" + lblName.Text + "</td>";
        strbody += "</tr>";
        #endregion
        #region Fifth Row
        strbody += "<tr>";
        strbody += "<td><strong>Transaction Date:</strong></td>";
        strbody += "<td>" + lblTransactionDate.Text + "</td>";
        strbody += "</tr>";
        #endregion
        #region Sixth Row
        strbody += "<tr>";
        strbody += "<td><strong>Amount:</strong></td>";
        strbody += "<td>" + lblAmount.Text + "</td>";
        strbody += "</tr>";
        #endregion
        #region Seventh Row
        strbody += "<tr>";
        strbody += "<td><strong>Amount in Words:</strong></td>";
        strbody += "<td>" + lblTotalAmtInWord.Text + "</td>";
        strbody += "</tr>";
        #endregion
        strbody += "</table>";

        return strbody;
    }

    protected void btnDownload_Click(object sender, EventArgs e)
    {
        try
        {
            StringBuilder html = new StringBuilder();
            html.Append(DynamicHTML());
            Response.ContentType = "application/pdf";
            Response.AddHeader("content-disposition", "attachment;filename=MDLReceipt.pdf");
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            StringWriter sw = new StringWriter(html);
            HtmlTextWriter hw = new HtmlTextWriter(sw);
            StringReader sr = new StringReader(sw.ToString());
            Document pdfDoc = new Document(PageSize.A4, 50f, 50f, 10f, 0f);
            HTMLWorker htmlparser = new HTMLWorker(pdfDoc);
            PdfWriter.GetInstance(pdfDoc, Response.OutputStream);
            pdfDoc.Open();
            htmlparser.Parse(sr);
            pdfDoc.Close();
            Response.Write(pdfDoc);
            Response.End();
        }
        catch (Exception ex)
        {

        }
    }

    #region Change Figure to Word

    public String changeNumericToWords(double numb)
    {
        String num = numb.ToString(); return changeToWords(num, false);

    }

    public String changeCurrencyToWords(String numb)
    {
        return changeToWords(numb, true);

    }

    public String changeNumericToWords(String numb)
    {
        return changeToWords(numb, false);

    }

    public String changeCurrencyToWords(double numb)
    {
        return changeToWords(numb.ToString(), true);

    }

    private String changeToWords(String numb, bool isCurrency)
    {

        String val = "", wholeNo = numb, points = "", andStr = "", pointStr = "";
        String endStr = (isCurrency) ? ("Only") : ("");

        try
        {
            int decimalPlace = numb.IndexOf("."); if (decimalPlace > 0)
            {

                wholeNo = numb.Substring(0, decimalPlace);

                points = numb.Substring(decimalPlace + 1);
                if (Convert.ToInt32(points) > 0)
                {

                    andStr = (isCurrency) ? ("and") : ("and");// just to separate whole numbers from points/cents
                    endStr = (isCurrency) ? ("Paisa " + endStr) : ("Paisa ");

                    pointStr = translateCents(points);

                }

            }
            val = String.Format("{0} {1}{2} {3}", translateWholeNumber(wholeNo).Trim(), andStr, pointStr, endStr);

        }
        catch {; }
        return val;

    }

    private String translateWholeNumber(String number)
    {

        string word = "";

        try
        {

            bool beginsZero = false;//tests for 0XX

            bool isDone = false;//test if already translated
            double dblAmt = (Convert.ToDouble(number));

            //if ((dblAmt > 0) && number.StartsWith("0"))
            if (dblAmt > 0)
            {//test for zero or digit zero in a nuemric
                beginsZero = number.StartsWith("0");

                int numDigits = number.Length;

                int pos = 0;//store digit grouping

                String place = "";//digit grouping name:hundres,thousand,etc...
                switch (numDigits)
                {

                    case 1://ones' range

                        word = ones(number);
                        isDone = true;

                        break;

                    case 2://tens' range

                        word = tens(number);
                        isDone = true;

                        break;

                    case 3://hundreds' range

                        pos = (numDigits % 3) + 1;
                        place = " Hundred ";

                        break;

                    case 4://thousands' range
                    case 5:

                        pos = (numDigits % 4) + 1;

                        place = " Thousand ";
                        break;

                    case 6://Lakhs' range
                    case 7:

                        pos = (numDigits % 6) + 1;

                        place = " Lakh ";
                        break;

                    case 8://Crores' range
                    case 9:

                        pos = (numDigits % 8) + 1;

                        place = " Crore ";
                        break;

                    case 10://Arabs range
                    case 11:

                        pos = (numDigits % 10) + 1;
                        place = " Arab ";

                        break;


                    //add extra case options for anything above Billion...
                    default:

                        isDone = true;
                        break;

                }
                if (!isDone)
                {//if transalation is not done, continue...(Recursion comes in now!!)

                    word = translateWholeNumber(number.Substring(0, pos)) + place + translateWholeNumber(number.Substring(pos));

                    //check for trailing zeros
                    if (beginsZero) word = " and " + word.Trim();

                }

                //ignore digit grouping names
                if (word.Trim().Equals(place.Trim())) word = "";

            }

            String Result = word.Trim();
            Result = Result.Replace("and Hundred", "");
            Result = Result.Replace("and Thousand", "");
            Result = Result.Replace("and Lakh", "");
            Result = Result.Replace("and Crore", "");
            Result = Result.Replace(" and ", " ");

            word = Result;
        }
        catch {; }
        return word.Trim();

    }

    private String tens(String digit)
    {

        int digt = Convert.ToInt32(digit);
        String name = null; switch (digt)
        {

            case 10:
                name = "Ten";

                break;
            case 11:

                name = "Eleven";
                break;

            case 12:
                name = "Twelve";

                break;
            case 13:

                name = "Thirteen";
                break;

            case 14:
                name = "Fourteen";

                break;
            case 15:

                name = "Fifteen";
                break;

            case 16:
                name = "Sixteen";

                break;
            case 17:

                name = "Seventeen";
                break;

            case 18:
                name = "Eighteen";

                break;
            case 19:

                name = "Nineteen";
                break;

            case 20:
                name = "Twenty";

                break;
            case 30:

                name = "Thirty";
                break;

            case 40:
                name = "Fourty";

                break;
            case 50:

                name = "Fifty";
                break;

            case 60:
                name = "Sixty";

                break;
            case 70:

                name = "Seventy";
                break;

            case 80:
                name = "Eighty";

                break;
            case 90:

                name = "Ninety";
                break;

            default:
                if (digt > 0)
                {
                    name = tens(digit.Substring(0, 1) + "0") + " " + ones(digit.Substring(1));

                }
                break;

        }
        return name;

    }

    private String ones(String digit)
    {
        int digt = Convert.ToInt32(digit);

        String name = "";
        switch (digt)
        {
            case 1:

                name = "One";
                break;

            case 2:
                name = "Two";

                break;
            case 3:

                name = "Three";
                break;

            case 4:
                name = "Four";

                break;
            case 5:

                name = "Five";
                break;

            case 6:
                name = "Six";

                break;
            case 7:

                name = "Seven";
                break;

            case 8:
                name = "Eight";

                break;
            case 9:

                name = "Nine";
                break;

        }
        return name;

    }

    private String translateCents(String cents)
    {
        String cts = "", digit = "", engOne = "";
        for (int i = 0; i < cents.Length; i++)
        {
            digit = cents[i].ToString();
            if (digit.Equals("0"))
            {
                engOne = "Zero";
            }
            else
            {
                engOne = ones(digit);
            }
            cts += " " + engOne;
            if (i == 1)
            {
                if (Convert.ToInt32(cents) > 9 && Convert.ToInt32(cents) < 21)
                {
                    cts = " " + tens(cents);
                }
                else
                {
                    digit = cents[0].ToString();
                    cts = " " + tens(digit + "0");
                    digit = cents[1].ToString();
                    cts += " " + ones(digit);
                }
            }
        }
        return cts;
    }

    #endregion
}