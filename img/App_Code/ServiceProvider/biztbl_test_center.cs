using System;
using System.Data;
using System.Collections.Generic;
using System.Text;
using Com.MDL.Database;

namespace Com.MDL.Services
{

    public class biztbl_test_center
    {
        jobportal objDal = new jobportal();
        /// <summary>
        /// Parameter name variables
        /// <summary>
        private string IdName;
        private string city_nameName;
        private string Added_onName;
        private string Mod_onName;
        private string city_stsName;
        private string Del_stsName;
        private string successName;
        private string idsName;

        /// <summary>
        /// Parameter type variables
        /// <summary>
        private SqlDbType IdType;
        private SqlDbType city_nameType;
        private SqlDbType Added_onType;
        private SqlDbType Mod_onType;
        private SqlDbType city_stsType;
        private SqlDbType Del_stsType;
        private SqlDbType successType;
        private SqlDbType idsType;

        /// <summary>
        /// tbl_test_center constructor
        /// <summary>
        public biztbl_test_center()
        {
            //
            // Parameter name variables initializations
            //
            IdName = "@Id";
            city_nameName = "@city_name";
            Added_onName = "@Added_on";
            Mod_onName = "@Mod_on";
            city_stsName = "@city_sts";
            Del_stsName = "@Del_sts";
            successName = "@success";
            idsName = "@ids";


            //
            // Parameter type variables initialization
            //
            IdType = SqlDbType.Int;
            city_nameType = SqlDbType.VarChar;
            Added_onType = SqlDbType.DateTime;
            Mod_onType = SqlDbType.DateTime;
            city_stsType = SqlDbType.Char;
            Del_stsType = SqlDbType.Char;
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
        /// Gets or sets city_name
        /// <summary>
        private object mcity_name;
        public object city_name
        {
            get
            {
                return mcity_name;
            }
            set
            {
                mcity_name = value;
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
        /// Gets or sets city_sts
        /// <summary>
        private object mcity_sts;
        public object city_sts
        {
            get
            {
                return mcity_sts;
            }
            set
            {
                mcity_sts = value;
            }
        }

        /// <summary>
        /// Gets or sets Del_sts
        /// <summary>
        private object mDel_sts;
        public object Del_sts
        {
            get
            {
                return mDel_sts;
            }
            set
            {
                mDel_sts = value;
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
        /// Gets or sets tbl_test_center table
        /// <summary>
        private DataSet mdstbl_test_center;
        public DataSet Dstbl_test_center
        {
            get
            {
                return mdstbl_test_center;
            }
            set
            {
                mdstbl_test_center = value;
            }
        }

        /// <summary>
        /// Retrives data from database
        /// <summary>
        public void Searchtbl_test_center(string test_center_ids = "")
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "dbo_mdl.uspSearchtbl_test_center";

                string[] parameterNames = new string[1];
                parameterNames[0] = "@test_center_ids";
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[1];
                parameterTypes[0] = city_nameType;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[1];
                parameterDirections[0] = ParameterDirection.Input;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[1];
                parameterValues[0] = objDal.Sanitize_text(test_center_ids);
                db.ParameterValues = parameterValues;

                Dstbl_test_center = db.GetRecords();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Retrives data from database
        /// <summary>
        public void Searchtbl_test_centerByID()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].uspSearchtbl_test_centerByID";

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

                Dstbl_test_center = db.GetRecords();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Inserts data to database
        /// <summary>
        public void Inserttbl_test_center()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].uspInserttbl_test_center";

                string[] parameterNames = new string[3];
                parameterNames[0] = city_nameName;
                parameterNames[1] = Added_onName;
                parameterNames[2] = successName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[3];
                parameterTypes[0] = city_nameType;
                parameterTypes[1] = Added_onType;
                parameterTypes[2] = successType;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[3];
                parameterDirections[0] = ParameterDirection.Input;
                parameterDirections[1] = ParameterDirection.Input;
                parameterDirections[2] = ParameterDirection.Output;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[3];
                parameterValues[0] = objDal.Sanitize_text(city_name);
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
        public void Updatetbl_test_center()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].uspUpdatetbl_test_center";

                string[] parameterNames = new string[4];
                parameterNames[0] = IdName;
                parameterNames[1] = city_nameName;             
                parameterNames[2] = Mod_onName;               
                parameterNames[3] = successName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[4];
                parameterTypes[0] = IdType;
                parameterTypes[1] = city_nameType;             
                parameterTypes[2] = Mod_onType;             
                parameterTypes[3] = successType;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[4];
                parameterDirections[0] = ParameterDirection.Input;
                parameterDirections[1] = ParameterDirection.Input;
                parameterDirections[2] = ParameterDirection.Input;             
                parameterDirections[3] = ParameterDirection.Output;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[4];
                parameterValues[0] = objDal.Sanitize_text(Id);
                parameterValues[1] = objDal.Sanitize_text(city_name);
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
        public void Deletetbl_test_center()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].uspDeletetbl_test_center";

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


        public void Updatetbl_test_center_block()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[uspUpdatetbl_test_center_block_ids]";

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


        public void Updatetbl_test_center_approve()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[uspUpdatetbl_test_center_approve_ids]";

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

        public void Updatetbl_test_center_delete()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[uspUpdatetbl_test_center_delete_ids]";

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


        public void Searchtbl_test_center_add_job()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[Searchtbl_test_center_add_job]";
                Dstbl_test_center = db.GetRecords();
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

