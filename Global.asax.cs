using System;
using System.Web;
using System.Web.UI;

namespace work
{
    public class Global : System.Web.HttpApplication
    {
        //protected void Application_PreRequestHandlerExecute(object sender, EventArgs e)
        //{
        //    if (HttpContext.Current.Handler is Page page)
        //    {
        //        if (Session != null)
        //        {
        //            page.ViewStateUserKey = Session.SessionID;
        //        }

        //        page.PreRenderComplete += AddSecurityScript;
        //    }
        //}

        protected void Application_PreRequestHandlerExecute(object sender, EventArgs e)
        {
            Page page = HttpContext.Current.CurrentHandler as Page;

            if (page != null)
            {
                page.Init += InjectSecurityScript;
            }
        }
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

            // Generate CSRF token if not exists
            if (context.Session != null)
            {
                if (context.Session["CSRFToken"] == null)
                {
                    context.Session["CSRFToken"] = Guid.NewGuid().ToString();
                }
            }

            //  Security Headers (XSS Protection)
            HttpResponse response = context.Response;

            response.Headers["X-Content-Type-Options"] = "nosniff";
            response.Headers["X-XSS-Protection"] = "1; mode=block";
            response.Headers["Content-Security-Policy"] =
                "default-src 'self'; script-src 'self'; object-src 'none'; frame-ancestors 'none';";

            //  Secure session cookie (HTTPS only)
            if (context.Response.Cookies["ASP.NET_SessionId"] != null)
            {
                var cookie = context.Response.Cookies["ASP.NET_SessionId"];

                cookie.HttpOnly = true;
                cookie.Secure = context.Request.IsSecureConnection;
                cookie.Domain = context.Request.Url.Host;
                cookie.Path = "/app"; // change accordingly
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

        protected void Application_EndRequest(object sender, EventArgs e)
        {
            HttpContext context = HttpContext.Current;

            if (context?.Response?.Cookies == null)
                return;

            string domain = context.Request.Url.Host;

            // IMPORTANT: change this to your application virtual directory
            string appPath = "/app";

            foreach (string cookieName in context.Response.Cookies.AllKeys)
            {
                HttpCookie cookie = context.Response.Cookies[cookieName];

                if (cookie != null)
                {
                    cookie.HttpOnly = true;
                    cookie.Secure = context.Request.IsSecureConnection;

                    // FIX FOR AUDIT
                    cookie.Domain = domain;
                    cookie.Path = appPath;
                }
            }
        }
        private void InjectSecurityScript(object sender, EventArgs e)
        {
            Page page = sender as Page;

            if (page != null)
            {
                string scriptUrl = VirtualPathUtility.ToAbsolute("~/scripts/security.js");

                if (!page.ClientScript.IsClientScriptIncludeRegistered("security"))
                {
                    page.ClientScript.RegisterClientScriptInclude(
                        "security",
                        scriptUrl
                    );
                }
            }
        }
    }
}
