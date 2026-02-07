using System;
using System.Data;
using System.Collections.Generic;
using System.Text;
using Com.MDL.Database;
using Com.MDL.Services;

namespace Com.MDL.Services
{

    public class biztbl_pay_scale
    {
        jobportal objDal = new jobportal();
        /// <summary>
        /// Parameter name variables
        /// <summary>
        private string IdName;
        private string Pay_scaleName;
        private string Added_byName;
        private string Mod_byName;
        private string Added_onName;
        private string Mod_onName;
        private string Add_ipName;
        private string Mod_ipName;
        private string Pay_scale_stsName;
        private string Del_stsName;
        private string IdsName;
        private string successName;
        private string Grade_idName;

        /// <summary>
        /// Parameter type variables
        /// <summary>
        private SqlDbType IdType;
        private SqlDbType Pay_scaleType;
        private SqlDbType Added_byType;
        private SqlDbType Mod_byType;
        private SqlDbType Added_onType;
        private SqlDbType Mod_onType;
        private SqlDbType Add_ipType;
        private SqlDbType Mod_ipType;
        private SqlDbType Pay_scale_stsType;
        private SqlDbType Del_stsType;
        private SqlDbType IdsType;
        private SqlDbType successType;
        private SqlDbType Grade_idType;

        /// <summary>
        /// tbl_pay_scale constructor
        /// <summary>
        public biztbl_pay_scale()
        {
            //
            // Parameter name variables initializations
            //
            IdName = "@Id";
            Pay_scaleName = "@Pay_scale";
            Added_byName = "@Added_by";
            Mod_byName = "@Mod_by";
            Added_onName = "@Added_on";
            Mod_onName = "@Mod_on";
            Add_ipName = "@Add_ip";
            Mod_ipName = "@Mod_ip";
            Pay_scale_stsName = "@Pay_scale_sts";
            Del_stsName = "@Del_sts";
            IdsName = "@Ids";
            successName = "@success";
            Grade_idName = "@Grade_id";

            //
            // Parameter type variables initialization
            //
            IdType = SqlDbType.Int;
            Pay_scaleType = SqlDbType.VarChar;
            Added_byType = SqlDbType.VarChar;
            Mod_byType = SqlDbType.VarChar;
            Added_onType = SqlDbType.DateTime;
            Mod_onType = SqlDbType.DateTime;
            Add_ipType = SqlDbType.VarChar;
            Mod_ipType = SqlDbType.VarChar;
            Pay_scale_stsType = SqlDbType.Char;
            Del_stsType = SqlDbType.Char;
            IdsType = SqlDbType.VarChar;
            successType = SqlDbType.Int;
            Grade_idType = SqlDbType.Int;
        }

        /// <summary>
        /// Gets or sets Id
        /// <summary>
        /// 

        private object mGrade_id;
        public object Grade_id
        {
            get
            {
                return mGrade_id;
            }
            set
            {
                mGrade_id = value;
            }
        }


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
        /// Gets or sets Pay_scale
        /// <summary>
        private object mPay_scale;
        public object Pay_scale
        {
            get
            {
                return mPay_scale;
            }
            set
            {
                mPay_scale = value;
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
        /// Gets or sets Pay_scale_sts
        /// <summary>
        private object mPay_scale_sts;
        public object Pay_scale_sts
        {
            get
            {
                return mPay_scale_sts;
            }
            set
            {
                mPay_scale_sts = value;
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

        private object mIds;
        public object Ids
        {
            get
            {
                return mIds;
            }
            set
            {
                mIds = value;
            }
        }
       


        /// <summary>
        /// Gets or sets tbl_pay_scale table
        /// <summary>
        private DataSet mdstbl_pay_scale;
        public DataSet Dstbl_pay_scale
        {
            get
            {
                return mdstbl_pay_scale;
            }
            set
            {
                mdstbl_pay_scale = value;
            }
        }

        /// <summary>
        /// Retrives data from database
        /// <summary>
        public void Searchtbl_pay_scale()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "dbo_mdl.uspSearchtbl_pay_scale";
                Dstbl_pay_scale = db.GetRecords();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void Searchtbl_payscale()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "dbo_mdl.uspSearchtbl_pay_scale";
                Dstbl_pay_scale = db.GetRecords();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Retrives data from database
        /// <summary>
        public void Searchtbl_pay_scaleByID()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].uspSearchtbl_pay_scaleByID";

                string[] parameterNames = new string[1];
                parameterNames[0] = Grade_idName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[1];
                parameterTypes[0] = Grade_idType;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[1];
                parameterDirections[0] = ParameterDirection.Input;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[1];
                parameterValues[0] = objDal.Sanitize_text(Grade_id);
                db.ParameterValues = parameterValues;

                Dstbl_pay_scale = db.GetRecords();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Inserts data to database
        /// <summary>
        public void Inserttbl_pay_scale()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].uspInserttbl_pay_scale";

                string[] parameterNames = new string[5];
                parameterNames[0] = Pay_scaleName;
                parameterNames[1] = Added_byName;                             
                parameterNames[2] = Add_ipName;
                parameterNames[3] = Grade_idName;           
                parameterNames[4] = successName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[5];
                parameterTypes[0] = Pay_scaleType;
                parameterTypes[1] = Added_byType;            
                parameterTypes[2] = Add_ipType;
                parameterTypes[3] = Grade_idType;
                parameterTypes[4] = successType;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[5];
                parameterDirections[0] = ParameterDirection.Input;
                parameterDirections[1] = ParameterDirection.Input;
                parameterDirections[2] = ParameterDirection.Input;
                parameterDirections[3] = ParameterDirection.Input;
                parameterDirections[4] = ParameterDirection.Output;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[5];
                parameterValues[0] = objDal.Sanitize_text(Pay_scale);
                parameterValues[1] = objDal.Sanitize_text(Added_by);               
                parameterValues[2] = objDal.Sanitize_text(Add_ip);
                parameterValues[3] = objDal.Sanitize_text(Grade_id);
                parameterValues[4] = DBNull.Value;
                db.ParameterValues = parameterValues;

                db.InsertRecords();
                GetReturnValues(db);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void Updatetbl_pay_scale_block()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "dbo_mdl.uspupdate_pay_scale_Block_ids";

                string[] parameterNames = new string[2];
                parameterNames[0] = IdsName;
                parameterNames[1] = successName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[2];
                parameterTypes[0] = IdsType;
                parameterTypes[1] = successType;
               
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[2];
                parameterDirections[0] = ParameterDirection.Input;
                parameterDirections[1] = ParameterDirection.Output;
               
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[2];
                parameterValues[0] = objDal.Sanitize_text(Ids);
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

        public void Updatetbl_pay_scale_approve()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "dbo_mdl.uspupdate_pay_scale_Approve_ids";

                string[] parameterNames = new string[2];
                parameterNames[0] = IdsName;
                parameterNames[1] = successName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[2];
                parameterTypes[0] = IdsType;
                parameterTypes[1] = successType;

                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[2];
                parameterDirections[0] = ParameterDirection.Input;
                parameterDirections[1] = ParameterDirection.Output;

                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[2];
                parameterValues[0] = objDal.Sanitize_text(Ids);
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

        /// <summary>
        /// Updatess data to database
        /// <summary>
        public void Updatetbl_pay_scale()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "dbo_mdl.uspUpdatetbl_pay_scale";

                string[] parameterNames = new string[7];
                parameterNames[0] = IdName;
                parameterNames[1] = Pay_scaleName;               
                parameterNames[2] = Mod_byName;                
                parameterNames[3] = Mod_onName;               
                parameterNames[4] = Mod_ipName;
                parameterNames[5] = Grade_idName;
                parameterNames[6] = successName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[7];
                parameterTypes[0] = IdType;
                parameterTypes[1] = Pay_scaleType;             
                parameterTypes[2] = Mod_byType;               
                parameterTypes[3] = Mod_onType;              
                parameterTypes[4] = Mod_ipType;
                parameterTypes[5] = Grade_idType;
                parameterTypes[6] = successType;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[7];
                parameterDirections[0] = ParameterDirection.Input;
                parameterDirections[1] = ParameterDirection.Input;
                parameterDirections[2] = ParameterDirection.Input;
                parameterDirections[3] = ParameterDirection.Input;
                parameterDirections[4] = ParameterDirection.Input;
                parameterDirections[5] = ParameterDirection.Input;
                parameterDirections[6] = ParameterDirection.Output;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[7];
                parameterValues[0] = objDal.Sanitize_text(Id);
                parameterValues[1] = objDal.Sanitize_text(Pay_scale);              
                parameterValues[2] = objDal.Sanitize_text(Mod_by);               
                parameterValues[3] = objDal.Sanitize_text(Mod_on);              
                parameterValues[4] = objDal.Sanitize_text(Mod_ip);
                parameterValues[5] = objDal.Sanitize_text(Grade_id);
                parameterValues[6] = DBNull.Value;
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
        public void Deletetbl_pay_scale()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = " [dbo_mdl].uspDeletetbl_pay_scale";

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

        public void Deletetbl_pay_scale_delete()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[uspDeletetbl_pay_scale_ids]";

                string[] parameterNames = new string[2];
                parameterNames[0] = IdsName;
                parameterNames[1] = successName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[2];
                parameterTypes[0] = IdsType;
                parameterTypes[1] = successType;

                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[2];
                parameterDirections[0] = ParameterDirection.Input;
                parameterDirections[1] = ParameterDirection.Output;

                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[2];
                parameterValues[0] = objDal.Sanitize_text(Ids);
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


        public void Searchtbl_payscale_Job_Post()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[uspSearchtbl_pay_scale_job_post]";
                Dstbl_pay_scale = db.GetRecords();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public void Searchtbl_pay_scale_gridview()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "dbo_mdl.uspSearchtbl_pay_scale_gridview";
                Dstbl_pay_scale = db.GetRecords();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public void Searchtbl_pay_scale_gradecount()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[Searchtbl_pay_scale_gradecount]";

                string[] parameterNames = new string[1];
                parameterNames[0] = Grade_idName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[1];
                parameterTypes[0] = Grade_idType;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[1];
                parameterDirections[0] = ParameterDirection.Input;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[1];
                parameterValues[0] = objDal.Sanitize_text(Grade_id);
                db.ParameterValues = parameterValues;

                Dstbl_pay_scale = db.GetRecords();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



    }
}

