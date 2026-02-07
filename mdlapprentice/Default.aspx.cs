using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class _Default : System.Web.UI.Page
{
    protected void Page_Load( object sender, EventArgs e )
    {

    }

    public void payment()
    {
        string Url = "fonepaisa.aspx";
        string Method = "post";
        string FormName = "form1";

        NameValueCollection FormFields = new NameValueCollection();

        FormFields.Add("invoice", txtInvoiceNo.Text);
        FormFields.Add("invoice_amt", amount.Text);
        FormFields.Add("mobile_no", phone.Text);
        FormFields.Add("email", email.Text);
        FormFields.Add("note", txtNote.Text);
        Response.Clear();
        StringBuilder sb = new StringBuilder();
        sb.Append("<html><head>");
        sb.Append(string.Format("</head><body onload=\"document.{0}.submit()\">", FormName));
        sb.Append(string.Format("<form name=\"{0}\" method=\"{1}\" action=\"{2}\" >", FormName, Method, Url));
        for (int i = 0; i < FormFields.Keys.Count; i++)
        {
            sb.Append(string.Format("<input name=\"{0}\" type=\"hidden\" value=\"{1}\"/>", FormFields.Keys[i], FormFields[FormFields.Keys[i]]));
        }
        sb.Append("</form>");
        sb.Append("</body></html>");
        Response.Write(sb.ToString());
        Response.End();
    }


    protected void Button1_Click( object sender, EventArgs e )
    {
        string Url = "fonepaisa.aspx";
        string Method = "post";
        string FormName = "form1";

        NameValueCollection FormFields = new NameValueCollection();

        FormFields.Add( "invoice", txtInvoiceNo.Text );
        FormFields.Add( "invoice_amt", amount.Text );
        FormFields.Add( "mobile_no", phone.Text );
        FormFields.Add( "email", email.Text );
        FormFields.Add( "note", txtNote.Text );
        Response.Clear();
        StringBuilder sb = new StringBuilder();
        sb.Append( "<html><head>" );
        sb.Append( string.Format( "</head><body onload=\"document.{0}.submit()\">", FormName ) );
        sb.Append( string.Format( "<form name=\"{0}\" method=\"{1}\" action=\"{2}\" >", FormName, Method, Url ) );
        for ( int i = 0; i < FormFields.Keys.Count; i++ )
        {
            sb.Append( string.Format( "<input name=\"{0}\" type=\"hidden\" value=\"{1}\"/>", FormFields.Keys[i], FormFields[FormFields.Keys[i]] ) );
        }
        sb.Append( "</form>" );
        sb.Append( "</body></html>" );
        Response.Write( sb.ToString() );
        Response.End();
    }
}