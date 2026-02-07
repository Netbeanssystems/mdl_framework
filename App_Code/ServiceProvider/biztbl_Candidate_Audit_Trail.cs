using System;
using System.Data;
using System.Collections.Generic;
using System.Text;
using Com.MDL.Database;

namespace Com.MDL.Services
{

    public class biztbl_Candidate_Audit_Trail
    {
        jobportal objDal = new jobportal();
        /// <summary>
        /// Parameter name variables
        /// <summary>
        private string IdName;
        private string Can_idName;
        private string User_idName;
        private string ActionName;
        private string JobIdName;

        /// <summary>
        /// Parameter type variables
        /// <summary>
        private SqlDbType IdType;
        private SqlDbType Can_idType;
        private SqlDbType User_idType;
        private SqlDbType ActionType;
        private SqlDbType JobIdType;

        /// <summary>
        /// tbl_degree constructor
        /// <summary>
        public biztbl_Candidate_Audit_Trail()
        {
            //
            // Parameter name variables initializations
            //
            IdName = "@Id";
            Can_idName = "@Can_id";
            User_idName = "@User_id";
            ActionName = "@Action";

            JobIdName = "@JobId";

            //
            // Parameter type variables initialization
            //
            IdType = SqlDbType.Int;
            Can_idType = SqlDbType.VarChar;
            User_idType = SqlDbType.NVarChar;
            ActionType = SqlDbType.NVarChar;
            JobIdType = SqlDbType.Int;
        }


        private object mJobId;
        public object JobId
        {
            get
            {
                return mJobId;
            }
            set
            {
                mJobId = value;
            }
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
        /// Gets or sets Can_id
        /// <summary>
        private object mCan_id;
        public object Can_id
        {
            get
            {
                return mCan_id;
            }
            set
            {
                mCan_id = value;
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
        private DataSet mdstbl_Candidate_Audit_Trail;
        public DataSet Dstbl_Candidate_Audit_Trail
        {
            get
            {
                return mdstbl_Candidate_Audit_Trail;
            }
            set
            {
                mdstbl_Candidate_Audit_Trail = value;
            }
        }
        
        /// <summary>
        /// Inserts data to database
        /// <summary>
        public void Inserttbl_Candidate_Audit_Trail()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "dbo_mdl.uspInserttbl_Candidate_Audit_Trail";

                string[] parameterNames = new string[4];
                parameterNames[0] = Can_idName;
                parameterNames[1] = User_idName;
                parameterNames[2] = ActionName;
                parameterNames[3] = JobIdName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[4];
                parameterTypes[0] = Can_idType;
                parameterTypes[1] = User_idType;          
                parameterTypes[2] = ActionType;         
                parameterTypes[3] = JobIdType;         
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[4];
                parameterDirections[0] = ParameterDirection.Input;
                parameterDirections[1] = ParameterDirection.Input;
                parameterDirections[2] = ParameterDirection.Input;
                parameterDirections[3] = ParameterDirection.Input;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[4];
                parameterValues[0] = objDal.Sanitize_text(Can_id);
                parameterValues[1] = objDal.Sanitize_text(User_id);               
                parameterValues[2] = objDal.Sanitize_text(Action);
                parameterValues[3] = objDal.Sanitize_text(JobId);
                db.ParameterValues = parameterValues;

                db.InsertRecords();
                
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void Searchtbl_Candidate_Audit_Trail_loadgrid()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].uspSearchtbl_Candidate_Audit_Trail";
                Dstbl_Candidate_Audit_Trail = db.GetRecords();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}

