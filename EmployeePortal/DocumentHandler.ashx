<%@ WebHandler Language="C#" Class="DocumentHandler" %>

using System;
using System.IO;
using System.Net;
using System.Web;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.Web.Script.Serialization;
using ServiceProvider;
using System.Web.SessionState;

public class DocumentHandler : IHttpHandler, IRequiresSessionState
{

    public void ProcessRequest(HttpContext context)
    {
        try
        {
            string file = context.Request.QueryString["filename"].ToString();
            string document = context.Request.QueryString["DocumentName"].ToString();
            string filename = "";
            if (!string.IsNullOrEmpty(context.Session["Employee_Id"].ToString()))
            {
                if (document == "Procedure")
                {
                    filename = context.Server.MapPath("~/EmployeePortal/writereaddata/Upload_Procedure/" + file);
                }
                if (document == "Circular")
                {
                    filename = context.Server.MapPath("~/EmployeePortal/writereaddata/Upload_Circular/" + file);
                }
                if (document == "Payslip")
                {
                    filename = context.Server.MapPath("~/EmployeePortal/writereaddata/Upload_Employee_Payslip/" + file);
                }
                if (document == "PF")
                {
                    filename = context.Server.MapPath("~/EmployeePortal/writereaddata/Upload_Employee_PF/" + file);
                }
                if (document == "FORM16")
                {
                    filename = context.Server.MapPath("~/EmployeePortal/writereaddata/Form16/" + file);
                }
                if (document == "MyDocuments")
                {
                    filename = context.Server.MapPath("~/EmployeePortal/writereaddata/Upload_Employee_Mydocuments/" + file);
                }
                if (document == "Noticeboard")
                {
                    filename = context.Server.MapPath("~/EmployeePortal/writereaddata/Upload_NoticeBoard/" + file);
                }
                if (!string.IsNullOrEmpty(filename))
                {
                    if (File.Exists(filename))
                    {
                        try
                        {
                            HttpContext.Current.Response.Clear();
                            HttpContext.Current.Response.AddHeader("Content-Disposition", "attachment; filename=" + file);
                            HttpContext.Current.Response.ContentType = "application/pdf";
                            HttpContext.Current.Response.TransmitFile(filename);
                        }
                        finally
                        {
                            //HttpContext.Current.Response.End();
                            HttpContext.Current.Response.Flush();
                        }
                    }
                    else
                    {
                        throw new Exception("File not exist.");
                    }
                }
                else
                {
                    throw new Exception("Something went wrong. Please try again.");
                }
            }
            else
            {
                throw new Exception("Something went wrong. Please try again.");
            }
        }
        catch(Exception e)
        {
            //throw new Exception(e.ToString());
            HttpContext.Current.Response.Redirect("~/app/404.aspx");
        }

    }


    public bool IsReusable
    {
        get
        {
            return false;
        }
    }

}