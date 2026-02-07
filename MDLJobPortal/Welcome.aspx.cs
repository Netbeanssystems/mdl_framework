using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Com.MDL.Services;
using ServiceProvider;
using System.Data;
using System.Text;

public partial class MDLJobPortal2016_Welcome : System.Web.UI.Page
{
    jobportal objdal = new jobportal();
    Job_Admin objAdmin = new Job_Admin();

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindNotice();
        }
    }

    private void BindNotice()
    {
        try
        {
            string NoticeFor = "3";
            DataSet ds = objAdmin.GetUploadNoticeApp(NoticeFor);
            StringBuilder str = new StringBuilder();
            str.Append("<html>");
            if (ds.Tables[0].Rows.Count > 0)
            {
                int count = ds.Tables[0].Rows.Count;
                for (int i = 0; i < count; i++)
                {
                    if (!string.IsNullOrEmpty(ds.Tables[0].Rows[i]["IsNew"].ToString()))
                    {
                        if (ds.Tables[0].Rows[i]["IsNew"].ToString() == "1")
                        {
                            str.Append("<img width=\"25\" height=\"25\"  src=\"images/WhatsNew.gif\">");
                        }
                    }
                    str.Append("<label style =\"margin-right:100px\">");

                    str.Append("" + ds.Tables[0].Rows[i]["NoticeContent"].ToString() + "");
                    str.Append("</label>");

                }
            }
            else
            {
                str.Append("<tr><td> No Notice Found </td></tr>");
            }
            str.Append("</html>");
           // lblNews.InnerHtml = str.ToString();
        }
        catch (Exception)
        {

            throw;
        }
    }

}