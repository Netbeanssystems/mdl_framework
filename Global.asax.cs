//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Web;
//using System.Web.Security;
//using System.Web.SessionState;

//namespace work
//{
//    public class Global : System.Web.HttpApplication
//    {
//        protected void Application_BeginRequest(object sender, EventArgs e)
//        {
//            string rawUrl = HttpContext.Current.Request.RawUrl;

//            // Check for double escaping
//            if (ContainsDoubleEscaping(rawUrl))
//            {
//                // Redirect to a custom page
//                HttpContext.Current.Response.Redirect("~/CustomPage.aspx");
//            }
//        }

//        protected void Application_Start(object sender, EventArgs e)
//        {
//            if (Request.IsSecureConnection)
//            {
//                Session["SecureCookie"] = true;
//                Response.Cookies["ASP.NET_SessionId"].Secure = true;
//            }
//        }

//        private bool ContainsDoubleEscaping(string url)
//        {
//            string decodedUrl = HttpUtility.UrlDecode(url);
//            string reDecodedUrl = HttpUtility.UrlDecode(decodedUrl);

//            return url != reDecodedUrl;
//        }
//    }
//}


using System;
using System.Web;

namespace work
{
    public class Global : System.Web.HttpApplication
    {
        protected void Application_BeginRequest(object sender, EventArgs e)
        {
            HttpContext context = HttpContext.Current;

            //  Double escaping protection
            string rawUrl = context.Request.RawUrl;
            if (ContainsDoubleEscaping(rawUrl))
            {
                context.Response.Redirect("~/CustomPage.aspx", true);
                return;
            }

            //  Security Headers (XSS Protection)
            HttpResponse response = context.Response;

            response.Headers["X-Content-Type-Options"] = "nosniff";
            response.Headers["X-XSS-Protection"] = "1; mode=block";
            response.Headers["Content-Security-Policy"] =
                "default-src 'self'; script-src 'self'; object-src 'none'; frame-ancestors 'none';";

            //  Secure session cookie (HTTPS only)
            if (context.Request.IsSecureConnection &&
                context.Response.Cookies["ASP.NET_SessionId"] != null)
            {
                context.Response.Cookies["ASP.NET_SessionId"].Secure = true;
                context.Response.Cookies["ASP.NET_SessionId"].HttpOnly = true;
            }
        }

        protected void Application_Start(object sender, EventArgs e)
        {
            // Application-level startup only
        }

        private bool ContainsDoubleEscaping(string url)
        {
            string decodedUrl = HttpUtility.UrlDecode(url);
            string reDecodedUrl = HttpUtility.UrlDecode(decodedUrl);
            return url != reDecodedUrl;
        }
    }
}
