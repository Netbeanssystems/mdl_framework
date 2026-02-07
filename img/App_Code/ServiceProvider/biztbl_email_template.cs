using System;
using System.Data;
using System.Collections.Generic;
using System.Text;
using Com.MDL.Database;

namespace Com.MDL.Services
{

    public class biztbl_email_template
    {
        jobportal objDal = new jobportal();
        /// <summary>
        /// Parameter name variables
        /// <summary>
        private string IdName;
        private string Email_titleName;
        private string Email_subjectName;
        private string Email_bodyName;
        private string Added_byName;
        private string Mod_byName;
        private string Added_onName;
        private string Mod_onName;
        private string Add_ipName;
        private string Mod_ipName;
        private string Degree_stsName;
        private string Email_template_stsName;
        private string successName;
        private string idsName;

        /// <summary>
        /// Parameter type variables
        /// <summary>
        private SqlDbType IdType;
        private SqlDbType Email_titleType;
        private SqlDbType Email_subjectType;
        private SqlDbType Email_bodyType;
        private SqlDbType Added_byType;
        private SqlDbType Mod_byType;
        private SqlDbType Added_onType;
        private SqlDbType Mod_onType;
        private SqlDbType Add_ipType;
        private SqlDbType Mod_ipType;
        private SqlDbType Degree_stsType;
        private SqlDbType Email_template_stsType;
        private SqlDbType successType;
        private SqlDbType idsType;

        /// <summary>
        /// tbl_email_template constructor
        /// <summary>
        public biztbl_email_template()
        {
            //
            // Parameter name variables initializations
            //
            IdName = "@Id";
            Email_titleName = "@Email_title";
            Email_subjectName = "@Email_subject";
            Email_bodyName = "@Email_body";
            Added_byName = "@Added_by";
            Mod_byName = "@Mod_by";
            Added_onName = "@Added_on";
            Mod_onName = "@Mod_on";
            Add_ipName = "@Add_ip";
            Mod_ipName = "@Mod_ip";
            Degree_stsName = "@Degree_sts";
            Email_template_stsName = "@Email_template_sts";
            successName = "@success";
            idsName = "@ids";

            //
            // Parameter type variables initialization
            //
            IdType = SqlDbType.Int;
            Email_titleType = SqlDbType.VarChar;
            Email_subjectType = SqlDbType.VarChar;
            Email_bodyType = SqlDbType.VarChar;
            Added_byType = SqlDbType.VarChar;
            Mod_byType = SqlDbType.VarChar;
            Added_onType = SqlDbType.DateTime;
            Mod_onType = SqlDbType.DateTime;
            Add_ipType = SqlDbType.VarChar;
            Mod_ipType = SqlDbType.VarChar;
            Degree_stsType = SqlDbType.Char;
            Email_template_stsType = SqlDbType.Char;
            successType = SqlDbType.Int;
            idsType = SqlDbType.VarChar;
        }

        /// <summary>
        /// Gets or sets Id
        /// <summary>
        private object mId;
        public object Id
        {
            get
            {
                return mId;
            }
            set
            {
                mId = value;
            }
        }

        /// <summary>
        /// Gets or sets Email_title
        /// <summary>
        private object mEmail_title;
        public object Email_title
        {
            get
            {
                return mEmail_title;
            }
            set
            {
                mEmail_title = value;
            }
        }

        /// <summary>
        /// Gets or sets Email_subject
        /// <summary>
        private object mEmail_subject;
        public object Email_subject
        {
            get
            {
                return mEmail_subject;
            }
            set
            {
                mEmail_subject = value;
            }
        }

        /// <summary>
        /// Gets or sets Email_body
        /// <summary>
        private object mEmail_body;
        public object Email_body
        {
            get
            {
                return mEmail_body;
            }
            set
            {
                mEmail_body = value;
            }
        }

        /// <summary>
        /// Gets or sets Added_by
        /// <summary>
        private object mAdded_by;
        public object Added_by
        {
            get
            {
                return mAdded_by;
            }
            set
            {
                mAdded_by = value;
            }
        }

        /// <summary>
        /// Gets or sets Mod_by
        /// <summary>
        private object mMod_by;
        public object Mod_by
        {
            get
            {
                return mMod_by;
            }
            set
            {
                mMod_by = value;
            }
        }

        /// <summary>
        /// Gets or sets Added_on
        /// <summary>
        private object mAdded_on;
        public object Added_on
        {
            get
            {
                return mAdded_on;
            }
            set
            {
                mAdded_on = value;
            }
        }

        /// <summary>
        /// Gets or sets Mod_on
        /// <summary>
        private object mMod_on;
        public object Mod_on
        {
            get
            {
                return mMod_on;
            }
            set
            {
                mMod_on = value;
            }
        }

        /// <summary>
        /// Gets or sets Add_ip
        /// <summary>
        private object mAdd_ip;
        public object Add_ip
        {
            get
            {
                return mAdd_ip;
            }
            set
            {
                mAdd_ip = value;
            }
        }

        /// <summary>
        /// Gets or sets Mod_ip
        /// <summary>
        private object mMod_ip;
        public object Mod_ip
        {
            get
            {
                return mMod_ip;
            }
            set
            {
                mMod_ip = value;
            }
        }

        /// <summary>
        /// Gets or sets Degree_sts
        /// <summary>
        private object mDegree_sts;
        public object Degree_sts
        {
            get
            {
                return mDegree_sts;
            }
            set
            {
                mDegree_sts = value;
            }
        }

        /// <summary>
        /// Gets or sets Email_template_sts
        /// <summary>
        private object mEmail_template_sts;
        public object Email_template_sts
        {
            get
            {
                return mEmail_template_sts;
            }
            set
            {
                mEmail_template_sts = value;
            }
        }

        /// <summary>
        /// Gets or sets result for insert or update records to database.
        /// <summary>
        private int msuccess;
        public int Success
        {
            get
            {
                return msuccess;
            }
            set
            {
                msuccess = value;
            }
        }

        private object mids;
        public object ids
        {
            get
            {
                return mids;
            }
            set
            {
                mids = value;
            }
        }

        
        /// <summary>
        /// Gets or sets tbl_email_template table
        /// <summary>
        private DataSet mdstbl_email_template;
        public DataSet Dstbl_email_template
        {
            get
            {
                return mdstbl_email_template;
            }
            set
            {
                mdstbl_email_template = value;
            }
        }

        /// <summary>
        /// Retrives data from database
        /// <summary>
        public void Searchtbl_email_template()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].uspSearchtbl_email_template";
                Dstbl_email_template = db.GetRecords();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Retrives data from database
        /// <summary>
        public void Searchtbl_email_templateByID()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].uspSearchtbl_email_templateByID";

                string[] parameterNames = new string[1];
                parameterNames[0] = IdName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[1];
                parameterTypes[0] = IdType;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[1];
                parameterDirections[0] = ParameterDirection.Input;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[1];
                parameterValues[0] = objDal.Sanitize_text(Id);
                db.ParameterValues = parameterValues;

                Dstbl_email_template = db.GetRecords();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Inserts data to database
        /// <summary>
        public void Inserttbl_email_template()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "dbo_mdl.uspInserttbl_email_template";

                string[] parameterNames = new string[6];
                parameterNames[0] = Email_titleName;
                parameterNames[1] = Email_subjectName;
                parameterNames[2] = Email_bodyName;
                parameterNames[3] = Added_byName; 
                parameterNames[4] = Add_ipName;
                parameterNames[5] = successName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[6];
                parameterTypes[0] = Email_titleType;
                parameterTypes[1] = Email_subjectType;
                parameterTypes[2] = Email_bodyType;
                parameterTypes[3] = Added_byType;          
                parameterTypes[4] = Add_ipType;
                parameterTypes[5] = successType;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[6];
                parameterDirections[0] = ParameterDirection.Input;
                parameterDirections[1] = ParameterDirection.Input;
                parameterDirections[2] = ParameterDirection.Input;
                parameterDirections[3] = ParameterDirection.Input;
                parameterDirections[4] = ParameterDirection.Input;               
                parameterDirections[5] = ParameterDirection.Output;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[6];
                parameterValues[0] = objDal.Sanitize_text(Email_title);
                parameterValues[1] = objDal.Sanitize_text(Email_subject);
                parameterValues[2] = objDal.Sanitize_text(Email_body);
                parameterValues[3] = objDal.Sanitize_text(Added_by);
                parameterValues[4] = objDal.Sanitize_text(Add_ip);
                parameterValues[5] = DBNull.Value;
                db.ParameterValues = parameterValues;

                db.InsertRecords();
                GetReturnValues(db);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Updatess data to database
        /// <summary>
        public void Updatetbl_email_template()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "dbo_mdl.uspUpdatetbl_email_template";

                string[] parameterNames = new string[8];
                parameterNames[0] = IdName;
                parameterNames[1] = Email_titleName;
                parameterNames[2] = Email_subjectName;
                parameterNames[3] = Email_bodyName;             
                parameterNames[4] = Mod_byName;              
                parameterNames[5] = Mod_onName;               
                parameterNames[6] = Mod_ipName;
                parameterNames[7] = successName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[8];
                parameterTypes[0] = IdType;
                parameterTypes[1] = Email_titleType;
                parameterTypes[2] = Email_titleType;
                parameterTypes[3] = Email_titleType;               
                parameterTypes[4] = Mod_byType;               
                parameterTypes[5] = Mod_onType;               
                parameterTypes[6] = Mod_ipType;
                parameterTypes[7] = successType;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[8];
                parameterDirections[0] = ParameterDirection.Input;
                parameterDirections[1] = ParameterDirection.Input;
                parameterDirections[2] = ParameterDirection.Input;
                parameterDirections[3] = ParameterDirection.Input;
                parameterDirections[4] = ParameterDirection.Input;
                parameterDirections[5] = ParameterDirection.Input;
                parameterDirections[6] = ParameterDirection.Input;
                parameterDirections[7] = ParameterDirection.Output;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[8];
                parameterValues[0] = objDal.Sanitize_text(Id);
                parameterValues[1] = objDal.Sanitize_text(Email_title);
                parameterValues[2] = objDal.Sanitize_text(Email_subject);
                parameterValues[3] = objDal.Sanitize_text(Email_body);             
                parameterValues[4] = objDal.Sanitize_text(Mod_by);            
                parameterValues[5] = objDal.Sanitize_text(Mod_on);
                parameterValues[6] = objDal.Sanitize_text(Mod_ip);
                parameterValues[7] = DBNull.Value;
                db.ParameterValues = parameterValues;
                db.UpdateRecords();
                GetReturnValues(db);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Deletes data from database
        /// <summary>
        public void Deletetbl_email_template()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].uspDeletetbl_email_template";

                string[] parameterNames = new string[1];
                parameterNames[0] = IdName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[1];
                parameterTypes[0] = IdType;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[1];
                parameterDirections[0] = ParameterDirection.Input;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[1];
                parameterValues[0] = objDal.Sanitize_text(Id);
                db.ParameterValues = parameterValues;

                db.DeleteRecords();
                GetReturnValues(db);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Gets the output valus from the stored procedure for the object db
        /// <summary>
        /// <param name="db">SqlDataBaseConnections object</param>
        private void GetReturnValues(SqlDataBaseConnections db)
        {
            if (db.ReturnValues != null)
            {
                for (int i = 0; i < db.ReturnValues.Length / 2; i++)
                {
                    if (((string)db.ReturnValues[i, 0]).CompareTo(successName) == 0)
                        msuccess = (int)db.ReturnValues[i, 1];
                }
            }
        }


        public void Inserttbl_email_template_add()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].uspInserttbl_email_template_add";

                string[] parameterNames = new string[6];
                parameterNames[0] = Email_titleName;
                parameterNames[1] = Email_subjectName;
                parameterNames[2] = Email_bodyName;
                parameterNames[3] = Added_byName;                    
                parameterNames[4] = Add_ipName;     
                parameterNames[5] = successName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[6];
                parameterTypes[0] = Email_titleType;
                parameterTypes[1] = Email_subjectType;
                parameterTypes[2] = Email_bodyType;
                parameterTypes[3] = Added_byType;               
                parameterTypes[4] = Add_ipType;              
                parameterTypes[5] = successType;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[6];
                parameterDirections[0] = ParameterDirection.Input;
                parameterDirections[1] = ParameterDirection.Input;
                parameterDirections[2] = ParameterDirection.Input;
                parameterDirections[3] = ParameterDirection.Input;
                parameterDirections[4] = ParameterDirection.Input;
                parameterDirections[5] = ParameterDirection.Output;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[6];
                parameterValues[0] = objDal.Sanitize_text(Email_title);
                parameterValues[1] = objDal.Sanitize_text(Email_subject);
                parameterValues[2] = objDal.Sanitize_text(Email_body);
                parameterValues[3] = objDal.Sanitize_text(Added_by);
                parameterValues[4] = objDal.Sanitize_text(Add_ip);               
                parameterValues[5] = DBNull.Value;
                db.ParameterValues = parameterValues;

                db.InsertRecords();
                GetReturnValues(db);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void Searchtbl_email_template_loadgrid()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].uspSearchtbl_email_template";
                Dstbl_email_template = db.GetRecords();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void uspDeletetbl_email_template_stsByIDs()
        {

            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].uspDeletetbl_email_template_ids";

                string[] parameterNames = new string[2];
                parameterNames[0] = idsName;
                parameterNames[1] = successName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[2];
                parameterTypes[0] = idsType;
                parameterTypes[1] = successType;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[2];
                parameterDirections[0] = ParameterDirection.Input;
                parameterDirections[1] = ParameterDirection.Output;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[2];
                parameterValues[0] = objDal.Sanitize_text(ids);
                parameterValues[1] = DBNull.Value;
                db.ParameterValues = parameterValues;

                db.DeleteRecords();
                GetReturnValues(db);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void uspUpdatetbl_email_template_Block_stsByIDs()
        {

            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[uspupdate_email_template_Block_ids]";

                string[] parameterNames = new string[2];
                parameterNames[0] = idsName;
                parameterNames[1] = successName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[2];
                parameterTypes[0] = idsType;
                parameterTypes[1] = successType;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[2];
                parameterDirections[0] = ParameterDirection.Input;
                parameterDirections[1] = ParameterDirection.Output;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[2];
                parameterValues[0] = objDal.Sanitize_text(ids);
                parameterValues[1] = DBNull.Value;
                db.ParameterValues = parameterValues;

                db.DeleteRecords();
                GetReturnValues(db);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void uspUpdatetbl_email_template_Approve_stsByIDs()
        {

            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[uspUpdatetbl_email_template_approve_ids]";

                string[] parameterNames = new string[2];
                parameterNames[0] = idsName;
                parameterNames[1] = successName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[2];
                parameterTypes[0] = idsType;
                parameterTypes[1] = successType;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[2];
                parameterDirections[0] = ParameterDirection.Input;
                parameterDirections[1] = ParameterDirection.Output;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[2];
                parameterValues[0] = objDal.Sanitize_text(ids);
                parameterValues[1] = DBNull.Value;
                db.ParameterValues = parameterValues;

                db.DeleteRecords();
                GetReturnValues(db);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    }
}

