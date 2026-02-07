using System;
using System.Data;
using System.Collections.Generic;
using System.Text;
using Com.MDL.Database;

namespace Com.MDL.Services
{

    public class biztbl_Job_Audit_Trail
    {
        jobportal objDal = new jobportal();
        /// <summary>
        /// Parameter name variables
        /// <summary>
        private string IdName;
        private string Job_idName;
        private string User_idName;
        private string ActionName;

        /// <summary>
        /// Parameter type variables
        /// <summary>
        private SqlDbType IdType;
        private SqlDbType Job_idType;
        private SqlDbType User_idType;
        private SqlDbType ActionType;

        /// <summary>
        /// tbl_degree constructor
        /// <summary>
        public biztbl_Job_Audit_Trail()
        {
            //
            // Parameter name variables initializations
            //
            IdName = "@Id";
            Job_idName = "@Job_id";
            User_idName = "@User_id";
            ActionName = "@Action";

            //
            // Parameter type variables initialization
            //
            IdType = SqlDbType.Int;
            Job_idType = SqlDbType.Int;
            User_idType = SqlDbType.NVarChar;
            ActionType = SqlDbType.NVarChar;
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
        /// Gets or sets Job_id
        /// <summary>
        private object mJob_id;
        public object Job_id
        {
            get
            {
                return mJob_id;
            }
            set
            {
                mJob_id = value;
            }
        }

        /// <summary>
        /// Gets or sets User_id
        /// <summary>
        private object mUser_id;
        public object User_id
        {
            get
            {
                return mUser_id;
            }
            set
            {
                mUser_id = value;
            }
        }

        /// <summary>
        /// Gets or sets Action
        /// <summary>
        private object mAction;
        public object Action
        {
            get
            {
                return mAction;
            }
            set
            {
                mAction = value;
            }
        }

        /// <summary>
        /// Gets or sets tbl_degree table
        /// <summary>
        private DataSet mdstbl_Job_Audit_Trail;
        public DataSet Dstbl_Job_Audit_Trail
        {
            get
            {
                return mdstbl_Job_Audit_Trail;
            }
            set
            {
                mdstbl_Job_Audit_Trail = value;
            }
        }
        
        /// <summary>
        /// Inserts data to database
        /// <summary>
        public void Inserttbl_Job_Audit_Trail()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "dbo_mdl.uspInserttbl_Job_Audit_Trail";

                string[] parameterNames = new string[3];
                parameterNames[0] = Job_idName;
                parameterNames[1] = User_idName;
                parameterNames[2] = ActionName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[3];
                parameterTypes[0] = Job_idType;
                parameterTypes[1] = User_idType;          
                parameterTypes[2] = ActionType;         
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[3];
                parameterDirections[0] = ParameterDirection.Input;
                parameterDirections[1] = ParameterDirection.Input;
                parameterDirections[2] = ParameterDirection.Input;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[3];
                parameterValues[0] = objDal.Sanitize_text(Job_id);
                parameterValues[1] = objDal.Sanitize_text(User_id);               
                parameterValues[2] = objDal.Sanitize_text(Action);
                db.ParameterValues = parameterValues;

                db.InsertRecords();
                
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void Searchtbl_Job_Audit_Trail_loadgrid()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].uspSearchtbl_Job_Audit_Trail";
                Dstbl_Job_Audit_Trail = db.GetRecords();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}

