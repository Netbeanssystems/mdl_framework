
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System;
using System.Data;
using System.Collections.Generic;
using System.Text;
using Com.MDL.Database;

namespace Com.MDL.Services
{

    public class biztbl_state
    {
        jobportal objDal = new jobportal();
        /// <summary>
        /// Parameter name variables
        /// <summary>
        private string IDName;
        private string StateName;
        private string added_onName;
        private string mod_onName;
        private string state_stsName;
        private string del_stsName;
        private string successName;
        private string idsName;

        /// <summary>
        /// Parameter type variables
        /// <summary>
        private SqlDbType IDType;
        private SqlDbType StateType;
        private SqlDbType added_onType;
        private SqlDbType mod_onType;
        private SqlDbType state_stsType;
        private SqlDbType del_stsType;
        private SqlDbType successType;
        private SqlDbType idsType;

        /// <summary>
        /// tbl_state constructor
        /// <summary>
        public biztbl_state()
        {
            //
            // Parameter name variables initializations
            //
            IDName = "@ID";
            StateName = "@State";
            added_onName = "@added_on";
            mod_onName = "@mod_on";
            state_stsName = "@state_sts";
            del_stsName = "@del_sts";
            successName = "@success";
            idsName = "@ids";

            //
            // Parameter type variables initialization
            //
            IDType = SqlDbType.Int;
            StateType = SqlDbType.VarChar;
            added_onType = SqlDbType.DateTime;
            mod_onType = SqlDbType.DateTime;
            state_stsType = SqlDbType.Char;
            del_stsType = SqlDbType.Char;
            successType = SqlDbType.Int;
            idsType = SqlDbType.VarChar;
        }

        /// <summary>
        /// Gets or sets ID
        /// <summary>
        private object mID;
        public object ID
        {
            get
            {
                return mID;
            }
            set
            {
                mID = value;
            }
        }

        /// <summary>
        /// Gets or sets State
        /// <summary>
        private object mState;
        public object State
        {
            get
            {
                return mState;
            }
            set
            {
                mState = value;
            }
        }

        /// <summary>
        /// Gets or sets Added_on
        /// <summary>
        private object madded_on;
        public object Added_on
        {
            get
            {
                return madded_on;
            }
            set
            {
                madded_on = value;
            }
        }

        /// <summary>
        /// Gets or sets Mod_on
        /// <summary>
        private object mmod_on;
        public object Mod_on
        {
            get
            {
                return mmod_on;
            }
            set
            {
                mmod_on = value;
            }
        }

        /// <summary>
        /// Gets or sets state_sts
        /// <summary>
        private object mstate_sts;
        public object state_sts
        {
            get
            {
                return mstate_sts;
            }
            set
            {
                mstate_sts = value;
            }
        }

        /// <summary>
        /// Gets or sets Del_sts
        /// <summary>
        private object mdel_sts;
        public object Del_sts
        {
            get
            {
                return mdel_sts;
            }
            set
            {
                mdel_sts = value;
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
        /// Gets or sets tbl_state table
        /// <summary>
        private DataSet mdstbl_state;
        public DataSet Dstbl_state
        {
            get
            {
                return mdstbl_state;
            }
            set
            {
                mdstbl_state = value;
            }
        }

        /// <summary>
        /// Retrives data from database
        /// <summary>
        public void Searchtbl_state(bool flg = false)
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "dbo_mdl.uspSearchtbl_state";

                string[] parameterNames = new string[1];
                parameterNames[0] = "@flg";
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[1];
                parameterTypes[0] = SqlDbType.Bit;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[1];
                parameterDirections[0] = ParameterDirection.Input;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[1];
                parameterValues[0] = objDal.Sanitize_text(flg);
                db.ParameterValues = parameterValues;

                Dstbl_state = db.GetRecords();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Retrives data from database
        /// <summary>
        public void Searchtbl_stateByID()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "uspSearchtbl_stateByID";

                string[] parameterNames = new string[1];
                parameterNames[0] = IDName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[1];
                parameterTypes[0] = IDType;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[1];
                parameterDirections[0] = ParameterDirection.Input;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[1];
                parameterValues[0] = objDal.Sanitize_text(ID);
                db.ParameterValues = parameterValues;

                Dstbl_state = db.GetRecords();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Inserts data to database
        /// <summary>
        public void Inserttbl_state()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].uspInserttbl_state";

                string[] parameterNames = new string[3];
                parameterNames[0] = StateName;
                parameterNames[1] = added_onName;
                parameterNames[2] = successName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[3];
                parameterTypes[0] = StateType;
                parameterTypes[1] = added_onType;
                parameterTypes[2] = successType;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[3];
                parameterDirections[0] = ParameterDirection.Input;
                parameterDirections[1] = ParameterDirection.Input;
                parameterDirections[2] = ParameterDirection.Output;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[3];
                parameterValues[0] = objDal.Sanitize_text(State);
                parameterValues[1] = objDal.Sanitize_text(Added_on);
                parameterValues[2] = DBNull.Value;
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
        public void Updatetbl_state()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].uspUpdatetbl_state";

                string[] parameterNames = new string[4];
                parameterNames[0] = IDName;
                parameterNames[1] = StateName;
                parameterNames[2] = mod_onName;
                parameterNames[3] = successName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[4];
                parameterTypes[0] = IDType;
                parameterTypes[1] = StateType;
                parameterTypes[2] = mod_onType;
                parameterTypes[3] = successType;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[4];
                parameterDirections[0] = ParameterDirection.Input;
                parameterDirections[1] = ParameterDirection.Input;
                parameterDirections[2] = ParameterDirection.Input;
                parameterDirections[3] = ParameterDirection.Output;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[4];
                parameterValues[0] = objDal.Sanitize_text(ID);
                parameterValues[1] = objDal.Sanitize_text(State);
                parameterValues[2] = objDal.Sanitize_text(Mod_on);
                parameterValues[3] = DBNull.Value;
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
        public void Deletetbl_state()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "uspDeletetbl_state";

                string[] parameterNames = new string[1];
                parameterNames[0] = IDName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[1];
                parameterTypes[0] = IDType;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[1];
                parameterDirections[0] = ParameterDirection.Input;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[1];
                parameterValues[0] = objDal.Sanitize_text(ID);
                db.ParameterValues = parameterValues;

                db.DeleteRecords();
                GetReturnValues(db);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void Updatetbl_state_block()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[uspUpdatetbl_state_block_ids]";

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

                db.UpdateRecords();
                GetReturnValues(db);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void Updatetbl_state_approve()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[uspUpdatetbl_state_approve_ids]";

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

                db.UpdateRecords();
                GetReturnValues(db);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void Updatetbl_state_delete()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[uspUpdatetbl_state_delete_ids]";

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

                db.UpdateRecords();
                GetReturnValues(db);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void Searchtbl_state_add_job()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[Searchtbl_state_add_job]";
                Dstbl_state = db.GetRecords();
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

    }
}

