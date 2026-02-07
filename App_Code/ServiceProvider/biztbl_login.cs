using System;
using System.Data;
using System.Collections.Generic;
using System.Text;
using Com.MDL.Database;

namespace Com.MDL.Services
{

    public class biztbl_login
    {
        jobportal objDal = new jobportal();
        /// <summary>
        /// Parameter name variables
        /// <summary>
        private string IdName;
        private string UsernameName;
        private string Password_loginName;
        private string Login_catName;
        private string Last_login_dateName;
        private string Last_login_date_backupName;
        private string Login_countName;
        private string Added_onName;
        private string Mod_onName;
        private string Add_ipName;
        private string Mod_ipName;
        private string Login_stsName;
        private string Login_del_stsName;
        private string successName;
        private string EmailName;
        private string Last_AttemptName;
        private string Attempt_CountName;
        private string Tpwd;


        /// <summary>
        /// Parameter type variables
        /// <summary>
        private SqlDbType IdType;
        private SqlDbType UsernameType;
        private SqlDbType Password_loginType;
        private SqlDbType Login_catType;
        private SqlDbType Last_login_dateType;
        private SqlDbType Last_login_date_backupType;
        private SqlDbType Login_countType;
        private SqlDbType Added_onType;
        private SqlDbType Mod_onType;
        private SqlDbType Add_ipType;
        private SqlDbType Mod_ipType;
        private SqlDbType Login_stsType;
        private SqlDbType Login_del_stsType;
        private SqlDbType successType;
        private SqlDbType EmailType;
        private SqlDbType Last_AttemptType;
        private SqlDbType Attempt_CountType;
        private SqlDbType TpwdType;


        /// <summary>
        /// tbl_login constructor
        /// <summary>
        public biztbl_login()
        {
            //
            // Parameter name variables initializations
            //
            IdName = "@Id";
            UsernameName = "@Username";
            Password_loginName = "@Password_login";
            Login_catName = "@Login_cat";
            Last_login_dateName = "@Last_login_date";
            Last_login_date_backupName = "@Last_login_date_backup";
            Login_countName = "@Login_count";
            Added_onName = "@Added_on";
            Mod_onName = "@Mod_on";
            Add_ipName = "@Add_ip";
            Mod_ipName = "@Mod_ip";
            Login_stsName = "@Login_sts";
            Login_del_stsName = "@Login_del_sts";
            successName = "@success";
            EmailName = "@Email";
            Last_AttemptName = "@Last_Attempt";
            Attempt_CountName = "@Attempt_Count";
            Tpwd = "@Tpwd";

            //
            // Parameter type variables initialization
            //
            IdType = SqlDbType.Int;
            UsernameType = SqlDbType.VarChar;
            Password_loginType = SqlDbType.VarChar;
            Login_catType = SqlDbType.Char;
            Last_login_dateType = SqlDbType.DateTime;
            Last_login_date_backupType = SqlDbType.DateTime;
            Login_countType = SqlDbType.Int;
            Added_onType = SqlDbType.DateTime;
            Mod_onType = SqlDbType.DateTime;
            Add_ipType = SqlDbType.DateTime;
            Mod_ipType = SqlDbType.DateTime;
            Login_stsType = SqlDbType.Char;
            Login_del_stsType = SqlDbType.Char;
            successType = SqlDbType.Int;
            EmailType = SqlDbType.VarChar;
            Last_AttemptType = SqlDbType.DateTime;
            Attempt_CountType = SqlDbType.Int;
            TpwdType = SqlDbType.VarChar;
        }

        /// <summary>
        /// Gets or sets Last_Attempt
        /// <summary>
        private object mLast_Attempt;
        public object Last_Attempt
        {
            get
            {
                return mLast_Attempt;
            }
            set
            {
                mLast_Attempt = value;
            }
        }

        /// <summary>
        /// Gets or sets Login_count
        /// <summary>
        private object mAttempt_Count;
        public object Attempt_Count
        {
            get
            {
                return mAttempt_Count;
            }
            set
            {
                mAttempt_Count = value;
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
        /// Gets or sets Username
        /// <summary>
        private object mUsername;
        public object Username
        {
            get
            {
                return mUsername;
            }
            set
            {
                mUsername = value;
            }
        }

        /// <summary>
        /// Gets or sets Password_login
        /// <summary>
        private object mPassword_login;
        public object Password_login
        {
            get
            {
                return mPassword_login;
            }
            set
            {
                mPassword_login = value;
            }
        }

        /// <summary>
        /// Gets or sets Login_cat
        /// <summary>
        private object mLogin_cat;
        public object Login_cat
        {
            get
            {
                return mLogin_cat;
            }
            set
            {
                mLogin_cat = value;
            }
        }

        /// <summary>
        /// Gets or sets Last_login_date
        /// <summary>
        private object mLast_login_date;
        public object Last_login_date
        {
            get
            {
                return mLast_login_date;
            }
            set
            {
                mLast_login_date = value;
            }
        }

        /// <summary>
        /// Gets or sets Last_login_date_backup
        /// <summary>
        private object mLast_login_date_backup;
        public object Last_login_date_backup
        {
            get
            {
                return mLast_login_date_backup;
            }
            set
            {
                mLast_login_date_backup = value;
            }
        }

        /// <summary>
        /// Gets or sets Login_count
        /// <summary>
        private object mLogin_count;
        public object Login_count
        {
            get
            {
                return mLogin_count;
            }
            set
            {
                mLogin_count = value;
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
        /// Gets or sets Login_sts
        /// <summary>
        private object mLogin_sts;
        public object Login_sts
        {
            get
            {
                return mLogin_sts;
            }
            set
            {
                mLogin_sts = value;
            }
        }

        /// <summary>
        /// Gets or sets Login_del_sts
        /// <summary>
        private object mLogin_del_sts;
        public object Login_del_sts
        {
            get
            {
                return mLogin_del_sts;
            }
            set
            {
                mLogin_del_sts = value;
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
        /// <summary>
        /// Gets or sets Login_del_sts
        /// <summary>
        private object mEmail;
        public object Email
        {
            get
            {
                return mEmail;
            }
            set
            {
                mEmail = value;
            }
        }


        /// <summary>
        /// Gets or sets tbl_login table
        /// <summary>
        private DataSet mdstbl_login;
        public DataSet Dstbl_login
        {
            get
            {
                return mdstbl_login;
            }
            set
            {
                mdstbl_login = value;
            }
        }

        /// <summary>
        /// Retrives Attempt data from database
        /// <summary>
        public void Searchtbl_login_Attempt()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[uspSearchtbl_login_log_attempt]";

                string[] parameterNames = new string[1];
                parameterNames[0] = UsernameName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[1];
                parameterTypes[0] = UsernameType;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[1];
                parameterDirections[0] = ParameterDirection.Input;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[1];
                parameterValues[0] = objDal.Sanitize_text(Username);
                db.ParameterValues = parameterValues;

                Dstbl_login = db.GetRecords();


            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Updatess Last attempt data to database
        /// <summary>
        public void Updatetbl_login_attempt()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].uspUpdatetbl_login_attempt";

                string[] parameterNames = new string[4];
                parameterNames[0] = IdName;
                parameterNames[1] = Attempt_CountName;
                parameterNames[2] = Last_AttemptName;
                parameterNames[3] = successName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[4];
                parameterTypes[0] = IdType;
                parameterTypes[1] = Attempt_CountType;
                parameterTypes[2] = Last_AttemptType;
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
                parameterValues[1] = objDal.Sanitize_text(Attempt_Count);
                parameterValues[2] = objDal.Sanitize_text(Last_Attempt);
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
        /// Retrives data from database
        /// <summary>
        public void Searchtbl_login()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[uspSearchtbl_login_log]";

                string[] parameterNames = new string[2];
                parameterNames[0] = UsernameName;
                parameterNames[1] = Password_loginName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[2];
                parameterTypes[0] = UsernameType;
                parameterTypes[1] = Password_loginType;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[2];
                parameterDirections[0] = ParameterDirection.Input;
                parameterDirections[1] = ParameterDirection.Input;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[2];
                parameterValues[0] = objDal.Sanitize_text(Username);
                parameterValues[1] = objDal.Sanitize_text(Password_login);
                db.ParameterValues = parameterValues;

                Dstbl_login = db.GetRecords();


            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Retrives data from database
        /// <summary>
        public void Searchtbl_loginByID()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].uspSearchtbl_loginByID";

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

                Dstbl_login = db.GetRecords();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Retrives data from database
        /// <summary>
        public void Searchtbl_loginEmailId()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "dbo_mdl.uspSearchtbl_loginEmailId";

                string[] parameterNames = new string[1];
                parameterNames[0] = EmailName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[1];
                parameterTypes[0] = EmailType;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[1];
                parameterDirections[0] = ParameterDirection.Input;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[1];
                parameterValues[0] = objDal.Sanitize_text(Email);
                db.ParameterValues = parameterValues;

                Dstbl_login = db.GetRecords();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Inserts data to database
        /// <summary>
        public void Inserttbl_login()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].uspInserttbl_login";

                string[] parameterNames = new string[13];
                parameterNames[0] = UsernameName;
                parameterNames[1] = Password_loginName;
                parameterNames[2] = Login_catName;
                parameterNames[3] = Last_login_dateName;
                parameterNames[4] = Last_login_date_backupName;
                parameterNames[5] = Login_countName;
                parameterNames[6] = Added_onName;
                parameterNames[7] = Mod_onName;
                parameterNames[8] = Add_ipName;
                parameterNames[9] = Mod_ipName;
                parameterNames[10] = Login_stsName;
                parameterNames[11] = Login_del_stsName;
                parameterNames[12] = successName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[13];
                parameterTypes[0] = UsernameType;
                parameterTypes[1] = Password_loginType;
                parameterTypes[2] = Login_catType;
                parameterTypes[3] = Last_login_dateType;
                parameterTypes[4] = Last_login_date_backupType;
                parameterTypes[5] = Login_countType;
                parameterTypes[6] = Added_onType;
                parameterTypes[7] = Mod_onType;
                parameterTypes[8] = Add_ipType;
                parameterTypes[9] = Mod_ipType;
                parameterTypes[10] = Login_stsType;
                parameterTypes[11] = Login_del_stsType;
                parameterTypes[12] = successType;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[13];
                parameterDirections[0] = ParameterDirection.Input;
                parameterDirections[1] = ParameterDirection.Input;
                parameterDirections[2] = ParameterDirection.Input;
                parameterDirections[3] = ParameterDirection.Input;
                parameterDirections[4] = ParameterDirection.Input;
                parameterDirections[5] = ParameterDirection.Input;
                parameterDirections[6] = ParameterDirection.Input;
                parameterDirections[7] = ParameterDirection.Input;
                parameterDirections[8] = ParameterDirection.Input;
                parameterDirections[9] = ParameterDirection.Input;
                parameterDirections[10] = ParameterDirection.Input;
                parameterDirections[11] = ParameterDirection.Input;
                parameterDirections[12] = ParameterDirection.Output;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[13];
                parameterValues[0] = objDal.Sanitize_text(Username);
                parameterValues[1] = objDal.Sanitize_text(Password_login);
                parameterValues[2] = objDal.Sanitize_text(Login_cat);
                parameterValues[3] = objDal.Sanitize_text(Last_login_date);
                parameterValues[4] = objDal.Sanitize_text(Last_login_date_backup);
                parameterValues[5] = objDal.Sanitize_text(Login_count);
                parameterValues[6] = objDal.Sanitize_text(Added_on);
                parameterValues[7] = objDal.Sanitize_text(Mod_on);
                parameterValues[8] = objDal.Sanitize_text(Add_ip);
                parameterValues[9] = objDal.Sanitize_text(Mod_ip);
                parameterValues[10] = objDal.Sanitize_text(Login_sts);
                parameterValues[11] = objDal.Sanitize_text(Login_del_sts);
                parameterValues[12] = DBNull.Value;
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
        public void Updatetbl_login()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].uspUpdatetbl_login";

                string[] parameterNames = new string[4];
                parameterNames[0] = IdName;               
                parameterNames[1] = Login_countName;           
                parameterNames[2] = Mod_onName;               
                parameterNames[3] = successName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[4];
                parameterTypes[0] = IdType;           
                parameterTypes[1] = Login_countType;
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
                parameterValues[1] = objDal.Sanitize_text(Login_count);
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
        public void Deletetbl_login()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].uspDeletetbl_login";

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


        public void Updatetbl_login_change_password()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[uspUpdatetbl_login_chage_password]";

                string[] parameterNames = new string[4];
                parameterNames[0] = IdName;
                parameterNames[1] = Password_loginName;
                parameterNames[2] = Mod_onName;
                parameterNames[3] = successName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[4];
                parameterTypes[0] = IdType;
                parameterTypes[1] = Password_loginType;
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
                parameterValues[1] = objDal.Sanitize_text(Password_login);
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

