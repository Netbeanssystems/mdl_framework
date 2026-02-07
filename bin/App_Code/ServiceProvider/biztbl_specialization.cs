using System;
using System.Data;
using System.Collections.Generic;
using System.Text;
using Com.MDL.Database;

namespace Com.MDL.Services
{

    public class biztbl_specialization
    {
        jobportal objDal = new jobportal();
        /// <summary>
        /// Parameter name variables
        /// <summary>
        private string IdName;
        private string Degree_idName;
        private string Specialization_nameName;
        private string Added_byName;
        private string Mod_byName;
        private string Added_onName;
        private string Mod_onName;
        private string Add_ipName;
        private string Mod_ipName;
        private string Specialization_stsName;
        private string Del_stsName;
        private string successName;
        private string idsName;

        /// <summary>
        /// Parameter type variables
        /// <summary>
        private SqlDbType IdType;
        private SqlDbType Degree_idType;
        private SqlDbType Specialization_nameType;
        private SqlDbType Added_byType;
        private SqlDbType Mod_byType;
        private SqlDbType Added_onType;
        private SqlDbType Mod_onType;
        private SqlDbType Add_ipType;
        private SqlDbType Mod_ipType;
        private SqlDbType Specialization_stsType;
        private SqlDbType Del_stsType;
        private SqlDbType successType;
        private SqlDbType idsType;

        /// <summary>
        /// tbl_specialization constructor
        /// <summary>
        public biztbl_specialization()
        {
            //
            // Parameter name variables initializations
            //
            IdName = "@Id";
            Degree_idName = "@Degree_id";
            Specialization_nameName = "@Specialization_name";
            Added_byName = "@Added_by";
            Mod_byName = "@Mod_by";
            Added_onName = "@Added_on";
            Mod_onName = "@Mod_on";
            Add_ipName = "@Add_ip";
            Mod_ipName = "@Mod_ip";
            Specialization_stsName = "@Specialization_sts";
            Del_stsName = "@Del_sts";
            successName = "@success";
            idsName = "@ids";

            //
            // Parameter type variables initialization
            //
            IdType = SqlDbType.Int;
            Degree_idType = SqlDbType.Int;
            Specialization_nameType = SqlDbType.VarChar;
            Added_byType = SqlDbType.VarChar;
            Mod_byType = SqlDbType.VarChar;
            Added_onType = SqlDbType.DateTime;
            Mod_onType = SqlDbType.DateTime;
            Add_ipType = SqlDbType.VarChar;
            Mod_ipType = SqlDbType.VarChar;
            Specialization_stsType = SqlDbType.Char;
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
        /// Gets or sets Degree_id
        /// <summary>
        private object mDegree_id;
        public object Degree_id
        {
            get
            {
                return mDegree_id;
            }
            set
            {
                mDegree_id = value;
            }
        }

        /// <summary>
        /// Gets or sets Specialization_name
        /// <summary>
        private object mSpecialization_name;
        public object Specialization_name
        {
            get
            {
                return mSpecialization_name;
            }
            set
            {
                mSpecialization_name = value;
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
        /// Gets or sets Specialization_sts
        /// <summary>
        private object mSpecialization_sts;
        public object Specialization_sts
        {
            get
            {
                return mSpecialization_sts;
            }
            set
            {
                mSpecialization_sts = value;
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
        /// Gets or sets tbl_specialization table
        /// <summary>
        private DataSet mdstbl_specialization;
        public DataSet Dstbl_specialization
        {
            get
            {
                return mdstbl_specialization;
            }
            set
            {
                mdstbl_specialization = value;
            }
        }

        /// <summary>
        /// Retrives data from database
        /// <summary>
        public void Searchtbl_specialization()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].uspSearchtbl_specialization";
                Dstbl_specialization = db.GetRecords();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Retrives data from database
        /// <summary>
        public void Searchtbl_specializationByID()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].uspSearchtbl_specializationByID";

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

                Dstbl_specialization = db.GetRecords();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Inserts data to database
        /// <summary>
        public void Inserttbl_specialization()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].uspInserttbl_specialization";

                string[] parameterNames = new string[11];
                parameterNames[0] = Degree_idName;
                parameterNames[1] = Specialization_nameName;
                parameterNames[2] = Added_byName;
                parameterNames[3] = Mod_byName;
                parameterNames[4] = Added_onName;
                parameterNames[5] = Mod_onName;
                parameterNames[6] = Add_ipName;
                parameterNames[7] = Mod_ipName;
                parameterNames[8] = Specialization_stsName;
                parameterNames[9] = Del_stsName;
                parameterNames[10] = successName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[11];
                parameterTypes[0] = Degree_idType;
                parameterTypes[1] = Specialization_nameType;
                parameterTypes[2] = Added_byType;
                parameterTypes[3] = Mod_byType;
                parameterTypes[4] = Added_onType;
                parameterTypes[5] = Mod_onType;
                parameterTypes[6] = Add_ipType;
                parameterTypes[7] = Mod_ipType;
                parameterTypes[8] = Specialization_stsType;
                parameterTypes[9] = Del_stsType;
                parameterTypes[10] = successType;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[11];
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
                parameterDirections[10] = ParameterDirection.Output;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[11];
                parameterValues[0] = objDal.Sanitize_text(Degree_id);
                parameterValues[1] = objDal.Sanitize_text(Specialization_name);
                parameterValues[2] = objDal.Sanitize_text(Added_by);
                parameterValues[3] = objDal.Sanitize_text(Mod_by);
                parameterValues[4] = objDal.Sanitize_text(Added_on);
                parameterValues[5] = objDal.Sanitize_text(Mod_on);
                parameterValues[6] = objDal.Sanitize_text(Add_ip);
                parameterValues[7] = objDal.Sanitize_text(Mod_ip);
                parameterValues[8] = objDal.Sanitize_text(Specialization_sts);
                parameterValues[9] = objDal.Sanitize_text(Del_sts);
                parameterValues[10] = DBNull.Value;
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
        public void Updatetbl_specialization()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].uspUpdatetbl_specialization";

                string[] parameterNames = new string[12];
                parameterNames[0] = IdName;
                parameterNames[1] = Degree_idName;
                parameterNames[2] = Specialization_nameName;
                parameterNames[3] = Added_byName;
                parameterNames[4] = Mod_byName;
                parameterNames[5] = Added_onName;
                parameterNames[6] = Mod_onName;
                parameterNames[7] = Add_ipName;
                parameterNames[8] = Mod_ipName;
                parameterNames[9] = Specialization_stsName;
                parameterNames[10] = Del_stsName;
                parameterNames[11] = successName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[12];
                parameterTypes[0] = IdType;
                parameterTypes[1] = Degree_idType;
                parameterTypes[2] = Specialization_nameType;
                parameterTypes[3] = Added_byType;
                parameterTypes[4] = Mod_byType;
                parameterTypes[5] = Added_onType;
                parameterTypes[6] = Mod_onType;
                parameterTypes[7] = Add_ipType;
                parameterTypes[8] = Mod_ipType;
                parameterTypes[9] = Specialization_stsType;
                parameterTypes[10] = Del_stsType;
                parameterTypes[11] = successType;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[12];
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
                parameterDirections[11] = ParameterDirection.Output;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[12];
                parameterValues[0] = objDal.Sanitize_text(Id);
                parameterValues[1] = objDal.Sanitize_text(Degree_id);
                parameterValues[2] = objDal.Sanitize_text(Specialization_name);
                parameterValues[3] = objDal.Sanitize_text(Added_by);
                parameterValues[4] = objDal.Sanitize_text(Mod_by);
                parameterValues[5] = objDal.Sanitize_text(Added_on);
                parameterValues[6] = objDal.Sanitize_text(Mod_on);
                parameterValues[7] = objDal.Sanitize_text(Add_ip);
                parameterValues[8] = objDal.Sanitize_text(Mod_ip);
                parameterValues[9] = objDal.Sanitize_text(Specialization_sts);
                parameterValues[10] = objDal.Sanitize_text(Del_sts);
                parameterValues[11] = DBNull.Value;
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
        public void Deletetbl_specialization()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].uspDeletetbl_specialization";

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

        public void Inserttbl_specialization_add()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[uspInsertSpecialization]";
                //db.StoredProcedure = "[dbo_mdl].[uspInserttbl_specialization_add]";
                
                string[] parameterNames = new string[5];
                parameterNames[0] = Degree_idName;
                parameterNames[1] = Specialization_nameName;
                parameterNames[2] = Added_byName;          
                parameterNames[3] = Add_ipName;               
                parameterNames[4] = successName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[5];
                parameterTypes[0] = Degree_idType;
                parameterTypes[1] = Specialization_nameType;
                parameterTypes[2] = Added_byType;         
                parameterTypes[3] = Add_ipType;              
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
                parameterValues[0] = objDal.Sanitize_text(Degree_id);
                parameterValues[1] = objDal.Sanitize_text(Specialization_name);
                parameterValues[2] = objDal.Sanitize_text(Added_by);
                parameterValues[3] = objDal.Sanitize_text(Add_ip);               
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

        public void Searchtbl_specializationByID_degree()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[uspSearchtbl_degree_specializationByID]";

                string[] parameterNames = new string[1];
                parameterNames[0] = Degree_idName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[1];
                parameterTypes[0] = Degree_idType;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[1];
                parameterDirections[0] = ParameterDirection.Input;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[1];
                parameterValues[0] = objDal.Sanitize_text(Degree_id);
                db.ParameterValues = parameterValues;

                Dstbl_specialization = db.GetRecords();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void uspDeletetbl_specialization_ids()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[uspDeletetbl_specialization_ids]";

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

        public void uspUpdatetbl_specialization_block_ids()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[uspupdatetbl_specialization_block_ids]";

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

        public void uspUpdatetbl_specialization_approve_ids()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[uspupdatetbl_specialization_approve_ids]";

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

        public void Updatetbl_specialization_edit()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[uspUpdatetbl_specialization_edit]";

                string[] parameterNames = new string[6];
                parameterNames[0] = IdName;
                parameterNames[1] = Degree_idName;
                parameterNames[2] = Specialization_nameName;
                parameterNames[3] = Mod_byName;
                parameterNames[4] = Mod_ipName;
                parameterNames[5] = successName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[6];
                parameterTypes[0] = IdType;
                parameterTypes[1] = Degree_idType;
                parameterTypes[2] = Specialization_nameType;
                parameterTypes[3] = Mod_byType;
                parameterTypes[4] = Mod_ipType;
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
                parameterValues[0] = objDal.Sanitize_text(Id);
                parameterValues[1] = objDal.Sanitize_text(Degree_id);
                parameterValues[2] = objDal.Sanitize_text(Specialization_name);
                parameterValues[3] = objDal.Sanitize_text(Mod_by);
                parameterValues[4] = objDal.Sanitize_text(Mod_ip);
                parameterValues[5] = DBNull.Value;
                db.ParameterValues = parameterValues;

                db.UpdateRecords();
                GetReturnValues(db);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}

