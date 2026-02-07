using System.Collections.Generic;
using DataProvider;
using ServiceProvider;
using System.Data;
using System;
using Com.MDL.Database;
using Com.MDL.Services;

/// <summary>
/// Summary description for App_AdminMasters
/// </summary>
public class App_AdminMasters : IApp_AdminMasters
{
    #region Object Declaration
    jobportal objDal = new jobportal();
    DataView dv = new DataView();
    DataSet ds = new DataSet();
    #endregion

    public DataSet App_GetGroupNames()
    {
        ds = objDal.ExecDataSet("dbo_mdl.usp_App_GetGroupNames");
        return ds;
    }

    public string App_AddEducation(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Group_Id", insertdata[0].ToString());
        mylist.Add("@Education_name", insertdata[1].ToString());
        mylist.Add("@Added_by", insertdata[2].ToString());
        mylist.Add("@Add_ip", insertdata[3].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_InsertEducation");
        return str;
    }

    public string App_UpdateEducation(object[] updatedata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Group_Id", updatedata[0].ToString());
        mylist.Add("@Education_name", updatedata[1].ToString());
        mylist.Add("@Mod_by", updatedata[2].ToString());
        mylist.Add("@Mod_ip", updatedata[3].ToString());
        mylist.Add("@Education_Id", updatedata[4].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_UpdateEducation");
        return str;
    }

    public DataSet App_GetEducations(string GroupId)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Group_Id", GroupId.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist,"usp_App_GetEducations");
        return ds;
    }

    public DataSet App_SearchEducation()
    {
        ds = objDal.ExecDataSet("dbo_mdl.usp_App_SearchEducation");
        return ds;
    }

    public string App_updateEducations_AppBlkDelSts_ids(object[] Data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Education_Id", Data[0].ToString());
        mylist.Add("@Status", Data[1].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_updateEducations_AppBlkDelSts_ids");
        return str;
    }

    public string App_AddTrades(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Education_Id", insertdata[0].ToString());
        mylist.Add("@Trade_Name", insertdata[1].ToString());
        mylist.Add("@Trade_Duration", insertdata[2].ToString());
        mylist.Add("@Added_by", insertdata[3].ToString());
        mylist.Add("@Add_ip", insertdata[4].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_InsertTrades");
        return str;
    }

    public string App_UpdateTrades(object[] updatedata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Trade_Id", updatedata[0].ToString());
        mylist.Add("@Education_Id", updatedata[1].ToString());
        mylist.Add("@Trade_Name", updatedata[2].ToString());
        mylist.Add("@Trade_Duration", updatedata[3].ToString());
        mylist.Add("@Added_by", updatedata[4].ToString());
        mylist.Add("@Add_ip", updatedata[5].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_UpdateTrades");
        return str;
    }

    public DataSet App_GetTrades()
    {
        ds = objDal.ExecDataSet("dbo_mdl.usp_App_GetTrades");
        return ds;
    }

    public string App_updateTrades_AppBlkDelSts_ids(object[] Data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Trade_Id", Data[0].ToString());
        mylist.Add("@Status", Data[1].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_updateTrades_AppBlkDelSts_ids");
        return str;
    }

    public string App_AddState(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@State_Name", insertdata[0].ToString());
        mylist.Add("@Added_by", insertdata[1].ToString());
        mylist.Add("@Added_ip", insertdata[2].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_InsertState");
        return str;
    }

    public string App_UpdateState(object[] updatedata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@State_Name", updatedata[0].ToString());
        mylist.Add("@Mod_by", updatedata[1].ToString());
        mylist.Add("@Mod_ip", updatedata[2].ToString());
        mylist.Add("@State_Id", updatedata[3].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_UpdateState");
        return str;
    }

    public DataSet App_GetStates()
    {
        ds = objDal.ExecDataSet("dbo_mdl.usp_App_GetStates");
        return ds;
    }

    public string App_updateStates_AppBlkDelSts_ids(object[] Data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@State_Id", Data[0].ToString());
        mylist.Add("@Status", Data[1].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_updateStates_AppBlkDelSts_ids");
        return str;
    }
      
    public string App_AddComment(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Comment_Name", insertdata[0].ToString());
        mylist.Add("@Added_by", insertdata[1].ToString());
        mylist.Add("@Added_ip", insertdata[2].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_InsertComment");
        return str;
    }

    public string App_UpdateComment(object[] updatedata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Comment_Name", updatedata[0].ToString());
        mylist.Add("@Mod_by", updatedata[1].ToString());
        mylist.Add("@Mod_ip", updatedata[2].ToString());
        mylist.Add("@Comment_Id", updatedata[3].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_UpdateComment");
        return str;
    }

    public DataSet App_GetComments()
    {
        ds = objDal.ExecDataSet("dbo_mdl.usp_App_GetComments");
        return ds;
    }

    public string App_updateComments_AppBlkDelSts_ids(object[] Data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Comment_Id", Data[0].ToString());
        mylist.Add("@Status", Data[1].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_updateComments_AppBlkDelSts_ids");
        return str;
    }

    public string App_AddCategory(object[] insertdata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Category_Name", insertdata[0].ToString());
        mylist.Add("@Added_by", insertdata[1].ToString());
        mylist.Add("@Added_ip", insertdata[2].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_InsertCategory");
        return str;
    }

    public string App_UpdateCategory(object[] updatedata)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Category_Name", updatedata[0].ToString());
        mylist.Add("@Mod_by", updatedata[1].ToString());
        mylist.Add("@Mod_ip", updatedata[2].ToString());
        mylist.Add("@Category_Id", updatedata[3].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_UpdateCategory");
        return str;
    }

    public DataSet App_GetCategories()
    {
        ds = objDal.ExecDataSet("dbo_mdl.usp_App_GetCategories");
        return ds;
    }

    public string App_updateCategories_AppBlkDelSts_ids(object[] Data)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Category_Id", Data[0].ToString());
        mylist.Add("@Status", Data[1].ToString());
        string str = objDal.ExcuteNonQueryProcwithParam(mylist, "usp_App_updateCategories_AppBlkDelSts_ids");
        return str;
    }

    public DataSet App_GetEducationMode()
    {
        ds = objDal.ExecDataSet("dbo_mdl.usp_App_GetEducationMode");
        return ds;
    }

    public DataSet App_GetTestCenter()
    {
        ds = objDal.ExecDataSet("dbo_mdl.usp_App_GetTestCenter");
        return ds;
    }

    public DataSet App_GetPayScaleByGradeId(string Grade_Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Grade_Id", Grade_Id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_App_GetPayScaleByGradeId");
        return ds;
    }

    public DataSet App_GetTradesByEducationId(string Education_Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Education_Id", Education_Id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_App_GetTradesByEducationId");
        return ds;
    }

    public DataSet App_GetDocuments()
    {
        ds = objDal.ExecDataSet("dbo_mdl.usp_App_GetDocuments");
        return ds;
    }
    //
    public DataSet App_GetTradesByGroupId(string Group_Id)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Group_Id", Group_Id.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_App_GetTradesByGroupId");
        return ds;
    }

    public DataSet App_GetDocuments_byGroupname(string GroupId)
    {
        Dictionary<string, string> mylist = new Dictionary<string, string>();
        mylist.Add("@Group_Id", GroupId.ToString());
        ds = objDal.ExcuteDataSetProcwithParam(mylist, "usp_App_GetDocuments_bygroupname");
        return ds;
    }
}