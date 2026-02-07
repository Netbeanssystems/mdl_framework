using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using DataProvider;
using ServiceProvider;

/// <summary>
/// Summary description for Notification
/// </summary>
public class Notification : INotification
{
    #region Object Declaration

    DataView dv = new DataView();
    DataSet ds = new DataSet();

    #endregion

    public DataSet GetCategory()
    {
        ds = DAL.ExecDataSet("USP_GetCategories");
        return ds;
    }

    public string InsertNotification(object[] InsertData)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Category_id", InsertData[0].ToString());
        mylist.Add("@Tender_No", InsertData[1].ToString());
        mylist.Add("@TenderNumberMoreInfo", InsertData[2].ToString());
        mylist.Add("@Work_Description", InsertData[3].ToString());
        mylist.Add("@Tender_Date", InsertData[4].ToString());
        mylist.Add("@TenderClosingDate", InsertData[5].ToString());
        mylist.Add("@TenderClosingTime", InsertData[6].ToString());
        mylist.Add("@Tender_Fee", InsertData[7].ToString());
        mylist.Add("@EMD", InsertData[8].ToString());
        mylist.Add("@Added_Ip", InsertData[9].ToString());
        mylist.Add("@PDF_xml", InsertData[10].ToString());
        mylist.Add("@LinkName", InsertData[11].ToString());
        mylist.Add("@LinkURL", InsertData[12].ToString());

        string str = DAL.ExcuteNonQueryProcwithParam(mylist, "USP_InsertNotifications");
        return str;
    }

    public DataSet GetNotificationList(string where)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@where", where.ToString());
        ds = DAL.ExcuteDataSetProcwithParam(mylist, "USP_GetNotificationsList");
        return ds;
    }

    public DataSet GetNotificationData(string tender_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Tender_id", tender_id.ToString());
        ds = DAL.ExcuteDataSetProcwithParam(mylist, "uspGetNotificationDatafor");
        return ds;
    }

    public string Delete_Document(int Document_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Document_id", Document_id.ToString());
        string str = DAL.ExcuteNonQueryProcwithParam(mylist, "uspDeleteNotificationDocument");
        return str;
    }

    public string UpdateNotification(object[] UpdateData)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Category_id", UpdateData[0].ToString());
        mylist.Add("@Tender_No", UpdateData[1].ToString());
        mylist.Add("@TenderNumberMoreInfo", UpdateData[2].ToString());
        mylist.Add("@Work_Description", UpdateData[3].ToString());
        mylist.Add("@Tender_Date", UpdateData[4].ToString());
        mylist.Add("@TenderClosingDate", UpdateData[5].ToString());
        mylist.Add("@TenderClosingTime", UpdateData[6].ToString());
        mylist.Add("@Tender_Fee", UpdateData[7].ToString());
        mylist.Add("@EMD", UpdateData[8].ToString());
        mylist.Add("@Added_Ip", UpdateData[9].ToString());
        mylist.Add("@PDF_xml", UpdateData[10].ToString());
        mylist.Add("@LinkName", UpdateData[11].ToString());
        mylist.Add("@LinkURL", UpdateData[12].ToString());
        mylist.Add("@Updated_Work_Description", UpdateData[13].ToString());
        mylist.Add("@UpdatedTenderClosingDate", UpdateData[14].ToString());
        mylist.Add("@pk_tender_id", UpdateData[15].ToString());

        string str = DAL.ExcuteNonQueryProcwithParam(mylist, "USP_UpdateNotifications");
        return str;
    }

    public DataSet GetDocumentsbyTenderId(string Tender_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Tender_id", Tender_id.ToString());
        ds = DAL.ExcuteDataSetProcwithParam(mylist, "uspGetDocumentsbyTenderId");
        return ds;
    }

    public DataSet GetNotificationCategories()
    {
        ds = DAL.ExecDataSet("USP_GetNotificationCategories");
        return ds;
    }

    public string UpdateNotificationStatusByTender_ID(string Status, string Tender_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Status", Status.ToString());
        mylist.Add("@Tender_id", Tender_id.ToString());

        string str = DAL.ExcuteNonQueryProcwithParam(mylist, "usp_UpdateNotificationStatusByTender_ID");
        return str;
    }

    public string DeleteNotificationByTender_ID(string Tender_id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Tender_id", Tender_id.ToString());

        string str = DAL.ExcuteNonQueryProcwithParam(mylist, "usp_DeleteNotificationByTender_ID");
        return str;
    }

}