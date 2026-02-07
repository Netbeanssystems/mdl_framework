using System;
using System.Data;
using System.Collections.Generic;
using System.Text;
using Com.MDL.Database;

namespace Com.MDL.Services
{

    public class biztbl_post_job
    {
        jobportal objDal = new jobportal();
        /// <summary>
        /// Parameter name variables
        /// <summary>
        private string IdName;
        private string Job_post_dateName;
        private string Last_date_applyName;
        private string Date_of_interviewName;
        private string Advertisement_noName;
        private string Job_titleName;
        private string Job_overviewName;
        private string Age_limit_onName;
        private string Post_age_minName;
        private string Post_age_maxName;
        private string Total_postName;
        private string General_postName;
        private string General_age_relaxationName;
        private string General_feesName;
        private string Sc_postName;
        private string Sc_age_relaxationName;
        private string Sc_feesName;
        private string Obc_postName;
        private string Obc_age_relaxationName;
        private string Obc_feesName;
        private string Mdl_postName;
        private string Mdl_age_relaxationName;
        private string Mdl_feesName;
        private string St_postName;
        private string St_age_relaxationName;
        private string St_feesName;
        private string Ex_serviceman_postName;
        private string Ex_serviceman_age_relaxationName;
        private string Ex_serviceman_feesName;
        private string Physical_disability_postName;
        private string Physical_disability_age_relaxationName;
        private string Physical_disability_feesName;
        private string Vh_postName;
        private string Hh_postName;
        private string Oh_postName;
        private string Post_other_informationName;
        private string Degree_idsName;
        private string Specialization_idsName;
        private string Experience_minName;
        private string Experience_maxName;
        private string Percentage_minName;
        private string post_only_forName;
        private string Educational_other_informationName;
        private string Grade_idName;
        private string Job_descriptionName;
        private string Pay_scale_idName;
        private string Contract_jobName;
        private string Contract_durationName;
        private string Job_requirementName;
        private string Job_other_informationName;
        private string Upload_file_nameName;
        private string Added_byName;
        private string Mod_byName;
        private string Added_onName;
        private string Mod_onName;
        private string Add_ipName;
        private string Mod_ipName;
        private string Job_stsName;
        private string Job_del_stsName;
        private string successName;
        private string idsName; 
        private string Job_responseName;
        private string From_dateName;
        private string To_dateName;
        private string Gate_regName; 
        private string isSSCName;
        private string isHSCName;
        private string isGraduationName;
        private string isPostGraduationName;
        private string isDiplomaName; 
        private string test_center_idsName; 
        private string regidsName;
        private string JobTileName;
        private string where;
         

        /// <summary>
        /// Parameter type variables
        /// <summary>
        private SqlDbType IdType;
        private SqlDbType Job_post_dateType;
        private SqlDbType Last_date_applyType;
        private SqlDbType Date_of_interviewType;
        private SqlDbType Advertisement_noType;
        private SqlDbType Job_titleType;
        private SqlDbType Job_overviewType;
        private SqlDbType Age_limit_onType;
        private SqlDbType Post_age_minType;
        private SqlDbType Post_age_maxType;
        private SqlDbType Total_postType;
        private SqlDbType General_postType;
        private SqlDbType General_age_relaxationType;
        private SqlDbType General_feesType;
        private SqlDbType Sc_postType;
        private SqlDbType Sc_age_relaxationType;
        private SqlDbType Sc_feesType;
        private SqlDbType Obc_postType;
        private SqlDbType Obc_age_relaxationType;
        private SqlDbType Obc_feesType;
        private SqlDbType Mdl_postType;
        private SqlDbType Mdl_age_relaxationType;
        private SqlDbType Mdl_feesType;
        private SqlDbType St_postType;
        private SqlDbType St_age_relaxationType;
        private SqlDbType St_feesType;
        private SqlDbType Ex_serviceman_postType;
        private SqlDbType Ex_serviceman_age_relaxationType;
        private SqlDbType Ex_serviceman_feesType;
        private SqlDbType Physical_disability_postType;
        private SqlDbType Physical_disability_age_relaxationType;
        private SqlDbType Physical_disability_feesType;
        private SqlDbType Vh_postType;
        private SqlDbType Hh_postType;
        private SqlDbType Oh_postType;
        private SqlDbType Post_other_informationType;
        private SqlDbType Degree_idsType;
        private SqlDbType Specialization_idsType;
        private SqlDbType Experience_minType;
        private SqlDbType Experience_maxType;
        private SqlDbType Percentage_minType;
        private SqlDbType post_only_forType;
        private SqlDbType Educational_other_informationType;
        private SqlDbType Grade_idType;
        private SqlDbType Job_descriptionType;
        private SqlDbType Pay_scale_idType;
        private SqlDbType Contract_jobType;
        private SqlDbType Contract_durationType;
        private SqlDbType Job_requirementType;
        private SqlDbType Job_other_informationType;
        private SqlDbType Upload_file_nameType;
        private SqlDbType Added_byType;
        private SqlDbType Mod_byType;
        private SqlDbType Added_onType;
        private SqlDbType Mod_onType;
        private SqlDbType Add_ipType;
        private SqlDbType Mod_ipType;
        private SqlDbType Job_stsType;
        private SqlDbType Job_del_stsType;
        private SqlDbType successType;
        private SqlDbType idsType;
        private SqlDbType Job_responseType;
        private SqlDbType From_dateType;
        private SqlDbType To_dateType;
        private SqlDbType Gate_regType; 
        private SqlDbType isSSCType;
        private SqlDbType isHSCType;
        private SqlDbType isGraduationType;
        private SqlDbType isPostGraduationType;
        private SqlDbType isDiplomaType; 
        private SqlDbType Test_center_idsType; 
        private SqlDbType regidsType; 
        private SqlDbType JobTileNameType;
        private SqlDbType whereType;


        /// <summary>
        /// tbl_post_job constructor
        /// <summary>
        public biztbl_post_job()
        {
            //
            // Parameter name variables initializations
            //
            IdName = "@Id";
            Job_post_dateName = "@Job_post_date";
            Last_date_applyName = "@Last_date_apply";
            Date_of_interviewName = "@Date_of_interview";
            Advertisement_noName = "@Advertisement_no";
            Job_titleName = "@Job_title";
            Job_overviewName = "@Job_overview";
            Age_limit_onName = "@Age_limit_on";
            Post_age_minName = "@Post_age_min";
            Post_age_maxName = "@Post_age_max";
            Total_postName = "@Total_post";
            General_postName = "@General_post";
            General_age_relaxationName = "@General_age_relaxation";
            General_feesName = "@General_fees";
            Sc_postName = "@Sc_post";
            Sc_age_relaxationName = "@Sc_age_relaxation";
            Sc_feesName = "@Sc_fees";
            Obc_postName = "@Obc_post";
            Obc_age_relaxationName = "@Obc_age_relaxation";
            Obc_feesName = "@Obc_fees";
            Mdl_postName = "@Mdl_post";
            Mdl_age_relaxationName = "@Mdl_age_relaxation";
            Mdl_feesName = "@Mdl_fees";
            St_postName = "@St_post";
            St_age_relaxationName = "@St_age_relaxation";
            St_feesName = "@St_fees";
            Ex_serviceman_postName = "@Ex_serviceman_post";
            Ex_serviceman_age_relaxationName = "@Ex_serviceman_age_relaxation";
            Ex_serviceman_feesName = "@Ex_serviceman_fees";
            Physical_disability_postName = "@Physical_disability_post";
            Physical_disability_age_relaxationName = "@Physical_disability_age_relaxation";
            Physical_disability_feesName = "@Physical_disability_fees";
            Vh_postName = "@Vh_post";
            Hh_postName = "@Hh_post";
            Oh_postName = "@Oh_post";
            Post_other_informationName = "@Post_other_information";
            Degree_idsName = "@Degree_ids";
            Specialization_idsName = "@Specialization_ids";
            Experience_minName = "@Experience_min";
            Experience_maxName = "@Experience_max";
            Percentage_minName = "@Percentage_min";
            post_only_forName = "@post_only_for";
            Educational_other_informationName = "@Educational_other_information";
            Grade_idName = "@Grade_id";
            Job_descriptionName = "@Job_description";
            Pay_scale_idName = "@Pay_scale_id";
            Contract_jobName = "@Contract_job";
            Contract_durationName = "@Contract_duration";
            Job_requirementName = "@Job_requirement";
            Job_other_informationName = "@Job_other_information";
            Upload_file_nameName = "@Upload_file_name";
            Added_byName = "@Added_by";
            Mod_byName = "@Mod_by";
            Added_onName = "@Added_on";
            Mod_onName = "@Mod_on";
            Add_ipName = "@Add_ip";
            Mod_ipName = "@Mod_ip";
            Job_stsName = "@Job_sts";
            Job_del_stsName = "@Job_del_sts";
            successName = "@success";
            idsName = "@ids"; 
            Job_responseName = "@Job_response";
            From_dateName = "@From_date";
            To_dateName = "@To_date";
            Gate_regName = "@Gate_reg"; 
            isSSCName = "@isSSC";
            isHSCName = "@isHSC";
            isGraduationName = "@isGraduation";
            isPostGraduationName = "@isPostGraduation";
            isDiplomaName = "@isDiploma"; 
            test_center_idsName = "@Test_center_ids"; 
            regidsName = "@reg_Id";
            JobTileName = "@Job_title";
            where = "@where";


            //
            // Parameter type variables initialization
            //
            IdType = SqlDbType.Int;
            Job_post_dateType = SqlDbType.DateTime;
            Last_date_applyType = SqlDbType.DateTime;
            Date_of_interviewType = SqlDbType.DateTime;
            Advertisement_noType = SqlDbType.VarChar;
            Job_titleType = SqlDbType.VarChar;
            Job_overviewType = SqlDbType.VarChar;
            Age_limit_onType = SqlDbType.DateTime;
            Post_age_minType = SqlDbType.Int;
            Post_age_maxType = SqlDbType.Int;
            Total_postType = SqlDbType.Int;
            General_postType = SqlDbType.Int;
            General_age_relaxationType = SqlDbType.Int;
            General_feesType = SqlDbType.Float;
            Sc_postType = SqlDbType.Int;
            Sc_age_relaxationType = SqlDbType.Int;
            Sc_feesType = SqlDbType.Float;
            Obc_postType = SqlDbType.Int;
            Obc_age_relaxationType = SqlDbType.Int;
            Obc_feesType = SqlDbType.Float;
            Mdl_postType = SqlDbType.Int;
            Mdl_age_relaxationType = SqlDbType.Int;
            Mdl_feesType = SqlDbType.Float;
            St_postType = SqlDbType.Int;
            St_age_relaxationType = SqlDbType.Int;
            St_feesType = SqlDbType.Float;
            Ex_serviceman_postType = SqlDbType.Int;
            Ex_serviceman_age_relaxationType = SqlDbType.Int;
            Ex_serviceman_feesType = SqlDbType.Float;
            Physical_disability_postType = SqlDbType.Int;
            Physical_disability_age_relaxationType = SqlDbType.Int;
            Physical_disability_feesType = SqlDbType.Float;
            Vh_postType = SqlDbType.Int;
            Hh_postType = SqlDbType.Int;
            Oh_postType = SqlDbType.Int;
            Post_other_informationType = SqlDbType.VarChar;
            Degree_idsType = SqlDbType.VarChar;
            Specialization_idsType = SqlDbType.VarChar;
            Experience_minType = SqlDbType.Float;
            Experience_maxType = SqlDbType.Float;
            Percentage_minType = SqlDbType.VarChar;
            post_only_forType = SqlDbType.VarChar;
            Educational_other_informationType = SqlDbType.VarChar;
            Grade_idType = SqlDbType.VarChar;
            Job_descriptionType = SqlDbType.VarChar;
            Pay_scale_idType = SqlDbType.Int;
            Contract_jobType = SqlDbType.Char;
            Contract_durationType = SqlDbType.VarChar;
            Job_requirementType = SqlDbType.VarChar;
            Job_other_informationType = SqlDbType.VarChar;
            Upload_file_nameType = SqlDbType.VarChar;
            Added_byType = SqlDbType.VarChar;
            Mod_byType = SqlDbType.VarChar;
            Added_onType = SqlDbType.DateTime;
            Mod_onType = SqlDbType.DateTime;
            Add_ipType = SqlDbType.VarChar;
            Mod_ipType = SqlDbType.VarChar;
            Job_stsType = SqlDbType.Char;
            Job_del_stsType = SqlDbType.Char;
            successType = SqlDbType.Int;
            idsType = SqlDbType.VarChar;
            Job_responseType = SqlDbType.Int;
            From_dateType = SqlDbType.VarChar;
            To_dateType = SqlDbType.VarChar;
            Gate_regType = SqlDbType.Char; 
            isSSCType = SqlDbType.Char;
            isHSCType = SqlDbType.Char;
            isGraduationType = SqlDbType.Char;
            isPostGraduationType = SqlDbType.Char;
            isDiplomaType = SqlDbType.Char; 
            Test_center_idsType = SqlDbType.VarChar; 
            regidsType = SqlDbType.VarChar; 
            JobTileNameType = SqlDbType.VarChar;
            whereType = SqlDbType.NVarChar; 
        }


        private object misSSC;
        public object isSSC
        {
            get
            {
                return misSSC;
            }
            set
            {
                misSSC = value;
            }
        }
         
        private object misHSC;
        public object isHSC
        {
            get
            {
                return misHSC;
            }
            set
            {
                misHSC = value;
            }
        }
         
        private object misGraduation;
        public object isGraduation
        {
            get
            {
                return misGraduation;
            }
            set
            {
                misGraduation = value;
            }
        }
          
        private object misPostGraduation;
        public object isPostGraduation
        {
            get
            {
                return misPostGraduation;
            }
            set
            {
                misPostGraduation = value;
            }
        }

        private object misDiploma;
        public object isDiploma
        {
            get
            {
                return misDiploma;
            }
            set
            {
                misDiploma = value;
            }
        }
  
        private object mGate_reg;
        public object Gate_reg
        {
            get
            {
                return mGate_reg;
            }
            set
            {
                mGate_reg = value;
            }
        }
         
        private string mFrom_date;
        public string From_date
        {
            get
            {
                return mFrom_date;
            }
            set
            {
                mFrom_date = value;
            }
        }

        private string mTo_date;
        public string To_Date
        {
            get
            {
                return mTo_date;
            }
            set
            {
                mTo_date = value;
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
         
        private object mExperience_min;
        public object Experience_min
        {
            get
            {
                return mExperience_min;
            }
            set
            {
                mExperience_min = value;
            }
        }

        /// <summary>
        /// Gets or sets Job_post_date
        /// <summary>
        private object mJob_post_date;
        public object Job_post_date
        {
            get
            {
                return mJob_post_date;
            }
            set
            {
                mJob_post_date = value;
            }
        }

        /// <summary>
        /// Gets or sets Last_date_apply
        /// <summary>
        private object mLast_date_apply;
        public object Last_date_apply
        {
            get
            {
                return mLast_date_apply;
            }
            set
            {
                mLast_date_apply = value;
            }
        }

        /// <summary>
        /// Gets or sets Date_of_interview
        /// <summary>
        private object mDate_of_interview;
        public object Date_of_interview
        {
            get
            {
                return mDate_of_interview;
            }
            set
            {
                mDate_of_interview = value;
            }
        }

        /// <summary>
        /// Gets or sets Advertisement_no
        /// <summary>
        private object mAdvertisement_no;
        public object Advertisement_no
        {
            get
            {
                return mAdvertisement_no;
            }
            set
            {
                mAdvertisement_no = value;
            }
        }

        /// <summary>
        /// Gets or sets Job_title
        /// <summary>
        private object mJob_title;
        public object Job_title
        {
            get
            {
                return mJob_title;
            }
            set
            {
                mJob_title = value;
            }
        }

        /// <summary>
        /// Gets or sets Job_overview
        /// <summary>
        private object mJob_overview;
        public object Job_overview
        {
            get
            {
                return mJob_overview;
            }
            set
            {
                mJob_overview = value;
            }
        }

        /// <summary>
        /// Gets or sets Age_limit_on
        /// <summary>
        private object mAge_limit_on;
        public object Age_limit_on
        {
            get
            {
                return mAge_limit_on;
            }
            set
            {
                mAge_limit_on = value;
            }
        }

        /// <summary>
        /// Gets or sets Post_age_min
        /// <summary>
        private object mPost_age_min;
        public object Post_age_min
        {
            get
            {
                return mPost_age_min;
            }
            set
            {
                mPost_age_min = value;
            }
        }

        /// <summary>
        /// Gets or sets Post_age_max
        /// <summary>
        private object mPost_age_max;
        public object Post_age_max
        {
            get
            {
                return mPost_age_max;
            }
            set
            {
                mPost_age_max = value;
            }
        }

        /// <summary>
        /// Gets or sets Total_post
        /// <summary>
        private object mTotal_post;
        public object Total_post
        {
            get
            {
                return mTotal_post;
            }
            set
            {
                mTotal_post = value;
            }
        }

        /// <summary>
        /// Gets or sets General_post
        /// <summary>
        private object mGeneral_post;
        public object General_post
        {
            get
            {
                return mGeneral_post;
            }
            set
            {
                mGeneral_post = value;
            }
        }

        /// <summary>
        /// Gets or sets General_age_relaxation
        /// <summary>
        private object mGeneral_age_relaxation;
        public object General_age_relaxation
        {
            get
            {
                return mGeneral_age_relaxation;
            }
            set
            {
                mGeneral_age_relaxation = value;
            }
        }

        /// <summary>
        /// Gets or sets General_fees
        /// <summary>
        private object mGeneral_fees;
        public object General_fees
        {
            get
            {
                return mGeneral_fees;
            }
            set
            {
                mGeneral_fees = value;
            }
        }

        /// <summary>
        /// Gets or sets Sc_post
        /// <summary>
        private object mSc_post;
        public object Sc_post
        {
            get
            {
                return mSc_post;
            }
            set
            {
                mSc_post = value;
            }
        }

        /// <summary>
        /// Gets or sets Sc_age_relaxation
        /// <summary>
        private object mSc_age_relaxation;
        public object Sc_age_relaxation
        {
            get
            {
                return mSc_age_relaxation;
            }
            set
            {
                mSc_age_relaxation = value;
            }
        }

        /// <summary>
        /// Gets or sets Sc_fees
        /// <summary>
        private object mSc_fees;
        public object Sc_fees
        {
            get
            {
                return mSc_fees;
            }
            set
            {
                mSc_fees = value;
            }
        }

        /// <summary>
        /// Gets or sets Obc_post
        /// <summary>
        private object mObc_post;
        public object Obc_post
        {
            get
            {
                return mObc_post;
            }
            set
            {
                mObc_post = value;
            }
        }

        /// <summary>
        /// Gets or sets Obc_age_relaxation
        /// <summary>
        private object mObc_age_relaxation;
        public object Obc_age_relaxation
        {
            get
            {
                return mObc_age_relaxation;
            }
            set
            {
                mObc_age_relaxation = value;
            }
        }

        /// <summary>
        /// Gets or sets Obc_fees
        /// <summary>
        private object mObc_fees;
        public object Obc_fees
        {
            get
            {
                return mObc_fees;
            }
            set
            {
                mObc_fees = value;
            }
        }

        /// <summary>
        /// Gets or sets Mdl_post
        /// <summary>
        private object mMdl_post;
        public object Mdl_post
        {
            get
            {
                return mMdl_post;
            }
            set
            {
                mMdl_post = value;
            }
        }

        /// <summary>
        /// Gets or sets Mdl_age_relaxation
        /// <summary>
        private object mMdl_age_relaxation;
        public object Mdl_age_relaxation
        {
            get
            {
                return mMdl_age_relaxation;
            }
            set
            {
                mMdl_age_relaxation = value;
            }
        }

        /// <summary>
        /// Gets or sets Mdl_fees
        /// <summary>
        private object mMdl_fees;
        public object Mdl_fees
        {
            get
            {
                return mMdl_fees;
            }
            set
            {
                mMdl_fees = value;
            }
        }

        /// <summary>
        /// Gets or sets St_post
        /// <summary>
        private object mSt_post;
        public object St_post
        {
            get
            {
                return mSt_post;
            }
            set
            {
                mSt_post = value;
            }
        }

        /// <summary>
        /// Gets or sets St_age_relaxation
        /// <summary>
        private object mSt_age_relaxation;
        public object St_age_relaxation
        {
            get
            {
                return mSt_age_relaxation;
            }
            set
            {
                mSt_age_relaxation = value;
            }
        }

        /// <summary>
        /// Gets or sets St_fees
        /// <summary>
        private object mSt_fees;
        public object St_fees
        {
            get
            {
                return mSt_fees;
            }
            set
            {
                mSt_fees = value;
            }
        }

        /// <summary>
        /// Gets or sets Ex_serviceman_post
        /// <summary>
        private object mEx_serviceman_post;
        public object Ex_serviceman_post
        {
            get
            {
                return mEx_serviceman_post;
            }
            set
            {
                mEx_serviceman_post = value;
            }
        }

        /// <summary>
        /// Gets or sets Ex_serviceman_age_relaxation
        /// <summary>
        private object mEx_serviceman_age_relaxation;
        public object Ex_serviceman_age_relaxation
        {
            get
            {
                return mEx_serviceman_age_relaxation;
            }
            set
            {
                mEx_serviceman_age_relaxation = value;
            }
        }

        /// <summary>
        /// Gets or sets Ex_serviceman_fees
        /// <summary>
        private object mEx_serviceman_fees;
        public object Ex_serviceman_fees
        {
            get
            {
                return mEx_serviceman_fees;
            }
            set
            {
                mEx_serviceman_fees = value;
            }
        }

        /// <summary>
        /// Gets or sets Physical_disability_post
        /// <summary>
        private object mPhysical_disability_post;
        public object Physical_disability_post
        {
            get
            {
                return mPhysical_disability_post;
            }
            set
            {
                mPhysical_disability_post = value;
            }
        }

        /// <summary>
        /// Gets or sets Physical_disability_age_relaxation
        /// <summary>
        private object mPhysical_disability_age_relaxation;
        public object Physical_disability_age_relaxation
        {
            get
            {
                return mPhysical_disability_age_relaxation;
            }
            set
            {
                mPhysical_disability_age_relaxation = value;
            }
        }

        /// <summary>
        /// Gets or sets Physical_disability_fees
        /// <summary>
        private object mPhysical_disability_fees;
        public object Physical_disability_fees
        {
            get
            {
                return mPhysical_disability_fees;
            }
            set
            {
                mPhysical_disability_fees = value;
            }
        }

        /// <summary>
        /// Gets or sets Vh_post
        /// <summary>
        private object mVh_post;
        public object Vh_post
        {
            get
            {
                return mVh_post;
            }
            set
            {
                mVh_post = value;
            }
        }

        /// <summary>
        /// Gets or sets Hh_post
        /// <summary>
        private object mHh_post;
        public object Hh_post
        {
            get
            {
                return mHh_post;
            }
            set
            {
                mHh_post = value;
            }
        }

        /// <summary>
        /// Gets or sets Oh_post
        /// <summary>
        private object mOh_post;
        public object Oh_post
        {
            get
            {
                return mOh_post;
            }
            set
            {
                mOh_post = value;
            }
        }

        /// <summary>
        /// Gets or sets Post_other_information
        /// <summary>
        private object mPost_other_information;
        public object Post_other_information
        {
            get
            {
                return mPost_other_information;
            }
            set
            {
                mPost_other_information = value;
            }
        }

        /// <summary>
        /// Gets or sets Degree_ids
        /// <summary>
        private object mDegree_ids;
        public object Degree_ids
        {
            get
            {
                return mDegree_ids;
            }
            set
            {
                mDegree_ids = value;
            }
        }


        private object mJob_response;
        public object Job_response
        {
            get
            {
                return mJob_response;
            }
            set
            {
                mJob_response = value;
            }
        }

        /// <summary>
        /// Gets or sets Specialization_ids
        /// <summary>
        private object mSpecialization_ids;
        public object Specialization_ids
        {
            get
            {
                return mSpecialization_ids;
            }
            set
            {
                mSpecialization_ids = value;
            }
        }

        /// <summary>
        /// Gets or sets Experience_min
        /// <summary>

        /// <summary>
        /// Gets or sets Experience_max
        /// <summary>
        private object mExperience_max;
        public object Experience_max
        {
            get
            {
                return mExperience_max;
            }
            set
            {
                mExperience_max = value;
            }
        }

        /// <summary>
        /// Gets or sets Percentage_min
        /// <summary>
        private object mPercentage_min;
        public object Percentage_min
        {
            get
            {
                return mPercentage_min;
            }
            set
            {
                mPercentage_min = value;
            }
        }

        /// <summary>
        /// Gets or sets Job Post Only for
        /// <summary>
        private object mpost_only_for;
        public object post_only_for
        {
            get
            {
                return mpost_only_for;
            }
            set
            {
                mpost_only_for = value;
            }
        }


        /// <summary>
        /// Gets or sets Educational_other_information
        /// <summary>
        private object mEducational_other_information;
        public object Educational_other_information
        {
            get
            {
                return mEducational_other_information;
            }
            set
            {
                mEducational_other_information = value;
            }
        }

        /// <summary>
        /// Gets or sets Grade_id
        /// <summary>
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

        /// <summary>
        /// Gets or sets Job_description
        /// <summary>
        private object mJob_description;
        public object Job_description
        {
            get
            {
                return mJob_description;
            }
            set
            {
                mJob_description = value;
            }
        }

        /// <summary>
        /// Gets or sets Pay_scale_id
        /// <summary>
        private object mPay_scale_id;
        public object Pay_scale_id
        {
            get
            {
                return mPay_scale_id;
            }
            set
            {
                mPay_scale_id = value;
            }
        }

        /// <summary>
        /// Gets or sets Contract_job
        /// <summary>
        private object mContract_job;
        public object Contract_job
        {
            get
            {
                return mContract_job;
            }
            set
            {
                mContract_job = value;
            }
        }

        /// <summary>
        /// Gets or sets Contract_duration
        /// <summary>
        private object mContract_duration;
        public object Contract_duration
        {
            get
            {
                return mContract_duration;
            }
            set
            {
                mContract_duration = value;
            }
        }

        /// <summary>
        /// Gets or sets Job_requirement
        /// <summary>
        private object mJob_requirement;
        public object Job_requirement
        {
            get
            {
                return mJob_requirement;
            }
            set
            {
                mJob_requirement = value;
            }
        }

        /// <summary>
        /// Gets or sets Job_other_information
        /// <summary>
        private object mJob_other_information;
        public object Job_other_information
        {
            get
            {
                return mJob_other_information;
            }
            set
            {
                mJob_other_information = value;
            }
        }

        /// <summary>
        /// Gets or sets Upload_file_name
        /// <summary>
        private object mUpload_file_name;
        public object Upload_file_name
        {
            get
            {
                return mUpload_file_name;
            }
            set
            {
                mUpload_file_name = value;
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
        /// Gets or sets Job_sts
        /// <summary>
        private object mJob_sts;
        public object Job_sts
        {
            get
            {
                return mJob_sts;
            }
            set
            {
                mJob_sts = value;
            }
        }

        /// <summary>
        /// Gets or sets Job_del_sts
        /// <summary>
        private object mJob_del_sts;
        public object Job_del_sts
        {
            get
            {
                return mJob_del_sts;
            }
            set
            {
                mJob_del_sts = value;
            }
        }

        private object mids;
        private object mregids;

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
        /// Gets or sets tbl_post_job table
        /// <summary>
        private DataSet mdstbl_post_job;
        public DataSet Dstbl_post_job
        {
            get
            {
                return mdstbl_post_job;
            }
            set
            {
                mdstbl_post_job = value;
            }
        }

        /// <summary>
        /// Gets or sets Test_center_ids
        /// <summary>
        private object mTest_center_ids;
        public object Test_center_ids
        {
            get
            {
                return mTest_center_ids;
            }
            set
            {
                mTest_center_ids = value;
            }
        }
         
        public object regids
        {
            get
            {
                return mregids;
            }
            set
            {
                mregids = value;
            }
        }

        private object mJobTitle1;
        public object JobTitle1
        {
            get
            {
                return mJobTitle1;
            }
            set
            {
                mJobTitle1 = value;
            }
        } 

        private DataSet mGetSearchData;
        public DataSet GetSearchData
        {
            get
            {
                return mGetSearchData;
            }
            set
            {
                mGetSearchData = value;
            }
        }

        private object miswhere;
        public object where1
        {
            get
            {
                return miswhere;
            }
            set
            {
                miswhere = value;
            }
        }

        /// <summary>
        /// Retrives data from database
        /// <summary>
        public void Searchtbl_post_job()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].uspSearchtbl_post_job";
                Dstbl_post_job = db.GetRecords();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void Searchtbl_post_job_user()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].uspSearchtbl_post_job_user";
                Dstbl_post_job = db.GetRecords();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        //public void Searchtbl_post_job_user()
        //{
        //    try
        //    {


        //        SqlDataBaseConnections db = new SqlDataBaseConnections();
        //        db.UserQueryType = QueryType.StoredProcedure;
        //        db.StoredProcedure = "[dbo_mdl].uspSearchtbl_post_job_user";

        //        string[] parameterNames = new string[1];
        //        parameterNames[0] = where;
        //        db.ParameterNames = parameterNames;

        //        SqlDbType[] parameterTypes = new SqlDbType[1];
        //        parameterTypes[0] = whereType;
        //        db.ParameterTypes = parameterTypes;

        //        ParameterDirection[] parameterDirections = new ParameterDirection[1];
        //        parameterDirections[0] = ParameterDirection.Input;
        //        db.ParameterDirections = parameterDirections;

        //        object[] parameterValues = new object[1];
        //        parameterValues[0] = objDal.Sanitize_text(where1);
        //        db.ParameterValues = parameterValues;

        //        Dstbl_post_job = db.GetRecords();
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}



        /// <summary>
        /// Retrives data from database
        /// <summary>
        public void Searchtbl_post_jobByID()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].uspSearchtbl_post_jobByID";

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

                Dstbl_post_job = db.GetRecords();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Inserts data to database
        /// <summary>
        public void Inserttbl_post_job()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].uspInserttbl_post_job";

                string[] parameterNames = new string[58];
                parameterNames[0] = Job_post_dateName;
                parameterNames[1] = Last_date_applyName;
                parameterNames[2] = Date_of_interviewName;
                parameterNames[3] = Advertisement_noName;
                parameterNames[4] = Job_titleName;
                parameterNames[5] = Job_overviewName;
                parameterNames[6] = Age_limit_onName;
                parameterNames[7] = Post_age_minName;
                parameterNames[8] = Post_age_maxName;
                parameterNames[9] = Total_postName;
                parameterNames[10] = General_postName;
                parameterNames[11] = General_age_relaxationName;
                parameterNames[12] = General_feesName;
                parameterNames[13] = Sc_postName;
                parameterNames[14] = Sc_age_relaxationName;
                parameterNames[15] = Sc_feesName;
                parameterNames[16] = Obc_postName;
                parameterNames[17] = Obc_age_relaxationName;
                parameterNames[18] = Obc_feesName;
                parameterNames[19] = Mdl_postName;
                parameterNames[20] = Mdl_age_relaxationName;
                parameterNames[21] = Mdl_feesName;
                parameterNames[22] = St_postName;
                parameterNames[23] = St_age_relaxationName;
                parameterNames[24] = St_feesName;
                parameterNames[25] = Ex_serviceman_postName;
                parameterNames[26] = Ex_serviceman_age_relaxationName;
                parameterNames[27] = Ex_serviceman_feesName;
                parameterNames[28] = Physical_disability_postName;
                parameterNames[29] = Physical_disability_age_relaxationName;
                parameterNames[30] = Physical_disability_feesName;
                parameterNames[31] = Vh_postName;
                parameterNames[32] = Hh_postName;
                parameterNames[33] = Oh_postName;
                parameterNames[34] = Post_other_informationName;
                parameterNames[35] = Degree_idsName;
                parameterNames[36] = Specialization_idsName;
                parameterNames[37] = Experience_minName;
                parameterNames[38] = Experience_maxName;
                parameterNames[39] = Percentage_minName;
                parameterNames[40] = post_only_forName;
                parameterNames[41] = Educational_other_informationName;
                parameterNames[42] = Grade_idName;
                parameterNames[43] = Job_descriptionName;
                parameterNames[44] = Pay_scale_idName;
                parameterNames[45] = Contract_jobName;
                parameterNames[46] = Contract_durationName;
                parameterNames[47] = Job_requirementName;
                parameterNames[48] = Job_other_informationName;
                parameterNames[49] = Upload_file_nameName;
                parameterNames[50] = Added_byName;
                parameterNames[51] = Add_ipName;
                parameterNames[52] = Gate_regName;
                parameterNames[53] = successName;
                //new parameter               
                parameterNames[54] = isSSCName;
                parameterNames[55] = isHSCName;
                parameterNames[56] = isGraduationName;
                parameterNames[57] = test_center_idsName;

                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[58];
                parameterTypes[0] = Job_post_dateType;
                parameterTypes[1] = Last_date_applyType;
                parameterTypes[2] = Date_of_interviewType;
                parameterTypes[3] = Advertisement_noType;
                parameterTypes[4] = Job_titleType;
                parameterTypes[5] = Job_overviewType;
                parameterTypes[6] = Age_limit_onType;
                parameterTypes[7] = Post_age_minType;
                parameterTypes[8] = Post_age_maxType;
                parameterTypes[9] = Total_postType;
                parameterTypes[10] = General_postType;
                parameterTypes[11] = General_age_relaxationType;
                parameterTypes[12] = General_feesType;
                parameterTypes[13] = Sc_postType;
                parameterTypes[14] = Sc_age_relaxationType;
                parameterTypes[15] = Sc_feesType;
                parameterTypes[16] = Obc_postType;
                parameterTypes[17] = Obc_age_relaxationType;
                parameterTypes[18] = Obc_feesType;
                parameterTypes[19] = Mdl_postType;
                parameterTypes[20] = Mdl_age_relaxationType;
                parameterTypes[21] = Mdl_feesType;
                parameterTypes[22] = St_postType;
                parameterTypes[23] = St_age_relaxationType;
                parameterTypes[24] = St_feesType;
                parameterTypes[25] = Ex_serviceman_postType;
                parameterTypes[26] = Ex_serviceman_age_relaxationType;
                parameterTypes[27] = Ex_serviceman_feesType;
                parameterTypes[28] = Physical_disability_postType;
                parameterTypes[29] = Physical_disability_age_relaxationType;
                parameterTypes[30] = Physical_disability_feesType;
                parameterTypes[31] = Vh_postType;
                parameterTypes[32] = Hh_postType;
                parameterTypes[33] = Oh_postType;
                parameterTypes[34] = Post_other_informationType;
                parameterTypes[35] = Degree_idsType;
                parameterTypes[36] = Specialization_idsType;
                parameterTypes[37] = Experience_minType;
                parameterTypes[38] = Experience_maxType;
                parameterTypes[39] = Percentage_minType;
                parameterTypes[40] = post_only_forType;
                parameterTypes[41] = Educational_other_informationType;
                parameterTypes[42] = Grade_idType;
                parameterTypes[43] = Job_descriptionType;
                parameterTypes[44] = Pay_scale_idType;
                parameterTypes[45] = Contract_jobType;
                parameterTypes[46] = Contract_durationType;
                parameterTypes[47] = Job_requirementType;
                parameterTypes[48] = Job_other_informationType;
                parameterTypes[49] = Upload_file_nameType;
                parameterTypes[50] = Added_byType;
                parameterTypes[51] = Add_ipType;
                parameterTypes[52] = Gate_regType;
                parameterTypes[53] = successType;
                //New parameter               
                parameterTypes[54] = isSSCType;
                parameterTypes[55] = isHSCType;
                parameterTypes[56] = isGraduationType;
                parameterTypes[57] = Test_center_idsType;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[64];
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
                parameterDirections[12] = ParameterDirection.Input;
                parameterDirections[13] = ParameterDirection.Input;
                parameterDirections[14] = ParameterDirection.Input;
                parameterDirections[15] = ParameterDirection.Input;
                parameterDirections[16] = ParameterDirection.Input;
                parameterDirections[17] = ParameterDirection.Input;
                parameterDirections[18] = ParameterDirection.Input;
                parameterDirections[19] = ParameterDirection.Input;
                parameterDirections[20] = ParameterDirection.Input;
                parameterDirections[21] = ParameterDirection.Input;
                parameterDirections[22] = ParameterDirection.Input;
                parameterDirections[23] = ParameterDirection.Input;
                parameterDirections[24] = ParameterDirection.Input;
                parameterDirections[25] = ParameterDirection.Input;
                parameterDirections[26] = ParameterDirection.Input;
                parameterDirections[27] = ParameterDirection.Input;
                parameterDirections[28] = ParameterDirection.Input;
                parameterDirections[29] = ParameterDirection.Input;
                parameterDirections[30] = ParameterDirection.Input;
                parameterDirections[31] = ParameterDirection.Input;
                parameterDirections[32] = ParameterDirection.Input;
                parameterDirections[33] = ParameterDirection.Input;
                parameterDirections[34] = ParameterDirection.Input;
                parameterDirections[35] = ParameterDirection.Input;
                parameterDirections[36] = ParameterDirection.Input;
                parameterDirections[37] = ParameterDirection.Input;
                parameterDirections[38] = ParameterDirection.Input;
                parameterDirections[39] = ParameterDirection.Input;
                parameterDirections[40] = ParameterDirection.Input;
                parameterDirections[41] = ParameterDirection.Input;
                parameterDirections[42] = ParameterDirection.Input;
                parameterDirections[43] = ParameterDirection.Input;
                parameterDirections[44] = ParameterDirection.Input;
                parameterDirections[45] = ParameterDirection.Input;
                parameterDirections[46] = ParameterDirection.Input;
                parameterDirections[47] = ParameterDirection.Input;
                parameterDirections[48] = ParameterDirection.Input;
                parameterDirections[49] = ParameterDirection.Input;
                parameterDirections[50] = ParameterDirection.Input;
                parameterDirections[51] = ParameterDirection.Input;
                parameterDirections[52] = ParameterDirection.Input;
                parameterDirections[53] = ParameterDirection.Output;
                //new parameter
                parameterDirections[54] = ParameterDirection.Input;
                parameterDirections[55] = ParameterDirection.Input;
                parameterDirections[56] = ParameterDirection.Input;
                parameterDirections[57] = ParameterDirection.Input;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[58];
                //parameterValues[0] = objDal.Sanitize_text(Job_post_date);
                parameterValues[0] = Job_post_date;
                //parameterValues[1] = objDal.Sanitize_text(Last_date_apply);
                parameterValues[1] = Last_date_apply;
                //parameterValues[2] = objDal.Sanitize_text(Date_of_interview);
                parameterValues[2] = Date_of_interview;
                //parameterValues[3] = objDal.Sanitize_text(Advertisement_no);
                parameterValues[3] = objDal.Sanitize_text(Advertisement_no);
                parameterValues[4] = objDal.Sanitize_text(Job_title);
                parameterValues[5] = objDal.Sanitize_text(Job_overview);
                //parameterValues[6] = objDal.Sanitize_text(Age_limit_on);
                parameterValues[6] = Age_limit_on;
                parameterValues[7] = objDal.Sanitize_text(Post_age_min);
                parameterValues[8] = objDal.Sanitize_text(Post_age_max);
                parameterValues[9] = objDal.Sanitize_text(Total_post);
                parameterValues[10] = objDal.Sanitize_text(General_post);
                parameterValues[11] = objDal.Sanitize_text(General_age_relaxation);
                parameterValues[12] = objDal.Sanitize_text(General_fees);
                parameterValues[13] = objDal.Sanitize_text(Sc_post);
                parameterValues[14] = objDal.Sanitize_text(Sc_age_relaxation);
                parameterValues[15] = objDal.Sanitize_text(Sc_fees);
                parameterValues[16] = objDal.Sanitize_text(Obc_post);
                parameterValues[17] = objDal.Sanitize_text(Obc_age_relaxation);
                parameterValues[18] = objDal.Sanitize_text(Obc_fees);
                parameterValues[19] = objDal.Sanitize_text(Mdl_post);
                parameterValues[20] = objDal.Sanitize_text(Mdl_age_relaxation);
                parameterValues[21] = objDal.Sanitize_text(Mdl_fees);
                parameterValues[22] = objDal.Sanitize_text(St_post);
                parameterValues[23] = objDal.Sanitize_text(St_age_relaxation);
                parameterValues[24] = objDal.Sanitize_text(St_fees);
                parameterValues[25] = objDal.Sanitize_text(Ex_serviceman_post);
                parameterValues[26] = objDal.Sanitize_text(Ex_serviceman_age_relaxation);
                parameterValues[27] = objDal.Sanitize_text(Ex_serviceman_fees);
                parameterValues[28] = objDal.Sanitize_text(Physical_disability_post);
                parameterValues[29] = objDal.Sanitize_text(Physical_disability_age_relaxation);
                parameterValues[30] = objDal.Sanitize_text(Physical_disability_fees);
                parameterValues[31] = objDal.Sanitize_text(Vh_post);
                parameterValues[32] = objDal.Sanitize_text(Hh_post);
                parameterValues[33] = objDal.Sanitize_text(Oh_post);
                parameterValues[34] = objDal.Sanitize_text(Post_other_information);
                parameterValues[35] = objDal.Sanitize_text(Degree_ids);
                parameterValues[36] = objDal.Sanitize_text(Specialization_ids);
                parameterValues[37] = objDal.Sanitize_text(Experience_min);
                parameterValues[38] = objDal.Sanitize_text(Experience_max);
                parameterValues[39] = objDal.Sanitize_text(Percentage_min);
                parameterValues[40] = objDal.Sanitize_text(post_only_for);
                parameterValues[41] = objDal.Sanitize_text(Educational_other_information);
                parameterValues[42] = objDal.Sanitize_text(Grade_id);
                parameterValues[43] = objDal.Sanitize_text(Job_description);
                parameterValues[44] = objDal.Sanitize_text(Pay_scale_id);
                parameterValues[45] = objDal.Sanitize_text(Contract_job);
                parameterValues[46] = objDal.Sanitize_text(Contract_duration);
                parameterValues[47] = objDal.Sanitize_text(Job_requirement);
                parameterValues[48] = objDal.Sanitize_text(Job_other_information);
                parameterValues[49] = objDal.Sanitize_text(Upload_file_name);
                parameterValues[50] = objDal.Sanitize_text(Added_by);
                parameterValues[51] = objDal.Sanitize_text(Add_ip);
                parameterValues[52] = objDal.Sanitize_text(Gate_reg);
                parameterValues[53] = DBNull.Value;
                //new parameter               
                parameterValues[54] = objDal.Sanitize_text(isSSC);
                parameterValues[55] = objDal.Sanitize_text(isHSC);
                parameterValues[56] = objDal.Sanitize_text(isGraduation);
                parameterValues[57] = objDal.Sanitize_text(Test_center_ids);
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
        public void Updatetbl_post_job()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].uspUpdatetbl_post_job";

                string[] parameterNames = new string[60];
                parameterNames[0] = IdName;
                parameterNames[1] = Job_post_dateName;
                parameterNames[2] = Last_date_applyName;
                parameterNames[3] = Date_of_interviewName;
                parameterNames[4] = Advertisement_noName;
                parameterNames[5] = Job_titleName;
                parameterNames[6] = Job_overviewName;
                parameterNames[7] = Age_limit_onName;
                parameterNames[8] = Post_age_minName;
                parameterNames[9] = Post_age_maxName;
                parameterNames[10] = Total_postName;
                parameterNames[11] = General_postName;
                parameterNames[12] = General_age_relaxationName;
                parameterNames[13] = General_feesName;
                parameterNames[14] = Sc_postName;
                parameterNames[15] = Sc_age_relaxationName;
                parameterNames[16] = Sc_feesName;
                parameterNames[17] = Obc_postName;
                parameterNames[18] = Obc_age_relaxationName;
                parameterNames[19] = Obc_feesName;
                parameterNames[20] = Mdl_postName;
                parameterNames[21] = Mdl_age_relaxationName;
                parameterNames[22] = Mdl_feesName;
                parameterNames[23] = St_postName;
                parameterNames[24] = St_age_relaxationName;
                parameterNames[25] = St_feesName;
                parameterNames[26] = Ex_serviceman_postName;
                parameterNames[27] = Ex_serviceman_age_relaxationName;
                parameterNames[28] = Ex_serviceman_feesName;
                parameterNames[29] = Physical_disability_postName;
                parameterNames[30] = Physical_disability_age_relaxationName;
                parameterNames[31] = Physical_disability_feesName;
                parameterNames[32] = Vh_postName;
                parameterNames[33] = Hh_postName;
                parameterNames[34] = Oh_postName;
                parameterNames[35] = Post_other_informationName;
                parameterNames[36] = Degree_idsName;
                parameterNames[37] = Specialization_idsName;
                parameterNames[38] = Experience_minName;
                parameterNames[39] = Experience_maxName;
                parameterNames[40] = Percentage_minName;
                parameterNames[41] = post_only_forName;
                parameterNames[42] = Educational_other_informationName;
                parameterNames[43] = Grade_idName;
                parameterNames[44] = Job_descriptionName;
                parameterNames[45] = Pay_scale_idName;
                parameterNames[46] = Contract_jobName;
                parameterNames[47] = Contract_durationName;
                parameterNames[48] = Job_requirementName;
                parameterNames[49] = Job_other_informationName;
                parameterNames[50] = Upload_file_nameName;
                parameterNames[51] = Mod_byName;
                parameterNames[52] = Mod_onName;
                parameterNames[53] = Mod_ipName;
                parameterNames[54] = Gate_regName;
                parameterNames[55] = successName;
                //new parameter               
                parameterNames[56] = isSSCName;
                parameterNames[57] = isHSCName;
                parameterNames[58] = isGraduationName;
                parameterNames[59] = test_center_idsName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[60];
                parameterTypes[0] = IdType;
                parameterTypes[1] = Job_post_dateType;
                parameterTypes[2] = Last_date_applyType;
                parameterTypes[3] = Date_of_interviewType;
                parameterTypes[4] = Advertisement_noType;
                parameterTypes[5] = Job_titleType;
                parameterTypes[6] = Job_overviewType;
                parameterTypes[7] = Age_limit_onType;
                parameterTypes[8] = Post_age_minType;
                parameterTypes[9] = Post_age_maxType;
                parameterTypes[10] = Total_postType;
                parameterTypes[11] = General_postType;
                parameterTypes[12] = General_age_relaxationType;
                parameterTypes[13] = General_feesType;
                parameterTypes[14] = Sc_postType;
                parameterTypes[15] = Sc_age_relaxationType;
                parameterTypes[16] = Sc_feesType;
                parameterTypes[17] = Obc_postType;
                parameterTypes[18] = Obc_age_relaxationType;
                parameterTypes[19] = Obc_feesType;
                parameterTypes[20] = Mdl_postType;
                parameterTypes[21] = Mdl_age_relaxationType;
                parameterTypes[22] = Mdl_feesType;
                parameterTypes[23] = St_postType;
                parameterTypes[24] = St_age_relaxationType;
                parameterTypes[25] = St_feesType;
                parameterTypes[26] = Ex_serviceman_postType;
                parameterTypes[27] = Ex_serviceman_age_relaxationType;
                parameterTypes[28] = Ex_serviceman_feesType;
                parameterTypes[29] = Physical_disability_postType;
                parameterTypes[30] = Physical_disability_age_relaxationType;
                parameterTypes[31] = Physical_disability_feesType;
                parameterTypes[32] = Vh_postType;
                parameterTypes[33] = Hh_postType;
                parameterTypes[34] = Oh_postType;
                parameterTypes[35] = Post_other_informationType;
                parameterTypes[36] = Degree_idsType;
                parameterTypes[37] = Specialization_idsType;
                parameterTypes[38] = Experience_minType;
                parameterTypes[39] = Experience_maxType;
                parameterTypes[40] = Percentage_minType;
                parameterTypes[41] = post_only_forType;
                parameterTypes[42] = Educational_other_informationType;
                parameterTypes[43] = Grade_idType;
                parameterTypes[44] = Job_descriptionType;
                parameterTypes[45] = Pay_scale_idType;
                parameterTypes[46] = Contract_jobType;
                parameterTypes[47] = Contract_durationType;
                parameterTypes[48] = Job_requirementType;
                parameterTypes[49] = Job_other_informationType;
                parameterTypes[50] = Upload_file_nameType;
                parameterTypes[51] = Mod_byType;
                parameterTypes[52] = Mod_onType;
                parameterTypes[53] = Mod_ipType;
                parameterTypes[54] = Gate_regType;
                parameterTypes[55] = successType;
                //New parameter               
                parameterTypes[56] = isSSCType;
                parameterTypes[57] = isHSCType;
                parameterTypes[58] = isGraduationType;
                parameterTypes[59] = Test_center_idsType;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[63];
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
                parameterDirections[12] = ParameterDirection.Input;
                parameterDirections[13] = ParameterDirection.Input;
                parameterDirections[14] = ParameterDirection.Input;
                parameterDirections[15] = ParameterDirection.Input;
                parameterDirections[16] = ParameterDirection.Input;
                parameterDirections[17] = ParameterDirection.Input;
                parameterDirections[18] = ParameterDirection.Input;
                parameterDirections[19] = ParameterDirection.Input;
                parameterDirections[20] = ParameterDirection.Input;
                parameterDirections[21] = ParameterDirection.Input;
                parameterDirections[22] = ParameterDirection.Input;
                parameterDirections[23] = ParameterDirection.Input;
                parameterDirections[24] = ParameterDirection.Input;
                parameterDirections[25] = ParameterDirection.Input;
                parameterDirections[26] = ParameterDirection.Input;
                parameterDirections[27] = ParameterDirection.Input;
                parameterDirections[28] = ParameterDirection.Input;
                parameterDirections[29] = ParameterDirection.Input;
                parameterDirections[30] = ParameterDirection.Input;
                parameterDirections[31] = ParameterDirection.Input;
                parameterDirections[32] = ParameterDirection.Input;
                parameterDirections[33] = ParameterDirection.Input;
                parameterDirections[34] = ParameterDirection.Input;
                parameterDirections[35] = ParameterDirection.Input;
                parameterDirections[36] = ParameterDirection.Input;
                parameterDirections[37] = ParameterDirection.Input;
                parameterDirections[38] = ParameterDirection.Input;
                parameterDirections[39] = ParameterDirection.Input;
                parameterDirections[40] = ParameterDirection.Input;
                parameterDirections[41] = ParameterDirection.Input;
                parameterDirections[42] = ParameterDirection.Input;
                parameterDirections[43] = ParameterDirection.Input;
                parameterDirections[44] = ParameterDirection.Input;
                parameterDirections[45] = ParameterDirection.Input;
                parameterDirections[46] = ParameterDirection.Input;
                parameterDirections[47] = ParameterDirection.Input;
                parameterDirections[48] = ParameterDirection.Input;
                parameterDirections[49] = ParameterDirection.Input;
                parameterDirections[50] = ParameterDirection.Input;
                parameterDirections[51] = ParameterDirection.Input;
                parameterDirections[52] = ParameterDirection.Input;
                parameterDirections[53] = ParameterDirection.Input;
                parameterDirections[54] = ParameterDirection.Input;
                parameterDirections[55] = ParameterDirection.Output;
                //new parameter
                parameterDirections[56] = ParameterDirection.Input;
                parameterDirections[57] = ParameterDirection.Input;
                parameterDirections[58] = ParameterDirection.Input;
                parameterDirections[59] = ParameterDirection.Input;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[60];
                parameterValues[0] = objDal.Sanitize_text(Id);
                parameterValues[1] = objDal.Sanitize_text(Job_post_date);
                parameterValues[2] = objDal.Sanitize_text(Last_date_apply);
                parameterValues[3] = objDal.Sanitize_text(Date_of_interview);
                parameterValues[4] = objDal.Sanitize_text(Advertisement_no);
                parameterValues[5] = objDal.Sanitize_text(Job_title);
                parameterValues[6] = objDal.Sanitize_text(Job_overview);
                parameterValues[7] = objDal.Sanitize_text(Age_limit_on);
                parameterValues[8] = objDal.Sanitize_text(Post_age_min);
                parameterValues[9] = objDal.Sanitize_text(Post_age_max);
                parameterValues[10] = objDal.Sanitize_text(Total_post);
                parameterValues[11] = objDal.Sanitize_text(General_post);
                parameterValues[12] = objDal.Sanitize_text(General_age_relaxation);
                parameterValues[13] = objDal.Sanitize_text(General_fees);
                parameterValues[14] = objDal.Sanitize_text(Sc_post);
                parameterValues[15] = objDal.Sanitize_text(Sc_age_relaxation);
                parameterValues[16] = objDal.Sanitize_text(Sc_fees);
                parameterValues[17] = objDal.Sanitize_text(Obc_post);
                parameterValues[18] = objDal.Sanitize_text(Obc_age_relaxation);
                parameterValues[19] = objDal.Sanitize_text(Obc_fees);
                parameterValues[20] = objDal.Sanitize_text(Mdl_post);
                parameterValues[21] = objDal.Sanitize_text(Mdl_age_relaxation);
                parameterValues[22] = objDal.Sanitize_text(Mdl_fees);
                parameterValues[23] = objDal.Sanitize_text(St_post);
                parameterValues[24] = objDal.Sanitize_text(St_age_relaxation);
                parameterValues[25] = objDal.Sanitize_text(St_fees);
                parameterValues[26] = objDal.Sanitize_text(Ex_serviceman_post);
                parameterValues[27] = objDal.Sanitize_text(Ex_serviceman_age_relaxation);
                parameterValues[28] = objDal.Sanitize_text(Ex_serviceman_fees);
                parameterValues[29] = objDal.Sanitize_text(Physical_disability_post);
                parameterValues[30] = objDal.Sanitize_text(Physical_disability_age_relaxation);
                parameterValues[31] = objDal.Sanitize_text(Physical_disability_fees);
                parameterValues[32] = objDal.Sanitize_text(Vh_post);
                parameterValues[33] = objDal.Sanitize_text(Hh_post);
                parameterValues[34] = objDal.Sanitize_text(Oh_post);
                parameterValues[35] = objDal.Sanitize_text(Post_other_information);
                parameterValues[36] = objDal.Sanitize_text(Degree_ids);
                parameterValues[37] = objDal.Sanitize_text(Specialization_ids);
                parameterValues[38] = objDal.Sanitize_text(Experience_min);
                parameterValues[39] = objDal.Sanitize_text(Experience_max);
                parameterValues[40] = objDal.Sanitize_text(Percentage_min);
                parameterValues[41] = objDal.Sanitize_text(post_only_for);
                parameterValues[42] = objDal.Sanitize_text(Educational_other_information);
                parameterValues[43] = objDal.Sanitize_text(Grade_id);
                parameterValues[44] = objDal.Sanitize_text(Job_description);
                parameterValues[45] = objDal.Sanitize_text(Pay_scale_id);
                parameterValues[46] = objDal.Sanitize_text(Contract_job);
                parameterValues[47] = objDal.Sanitize_text(Contract_duration);
                parameterValues[48] = objDal.Sanitize_text(Job_requirement);
                parameterValues[49] = objDal.Sanitize_text(Job_other_information);
                parameterValues[50] = objDal.Sanitize_text(Upload_file_name);
                parameterValues[51] = objDal.Sanitize_text(Mod_by);
                parameterValues[52] = objDal.Sanitize_text(Mod_on);
                parameterValues[53] = objDal.Sanitize_text(Mod_ip);
                parameterValues[54] = objDal.Sanitize_text(Gate_reg);
                parameterValues[55] = DBNull.Value;
                //new parameter               
                parameterValues[56] = objDal.Sanitize_text(isSSC);
                parameterValues[57] = objDal.Sanitize_text(isHSC);
                parameterValues[58] = objDal.Sanitize_text(isGraduation);
                parameterValues[59] = objDal.Sanitize_text(Test_center_ids);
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
        public void Deletetbl_post_job()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].uspDeletetbl_post_job";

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

        public void Updatetbl_post_job_delete_ids()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[Updatetbl_post_job_delete_ids]";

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

        public void Updatetbl_post_job_Approve_ids()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[Updatetbl_post_job_Approve_ids]";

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

        public void Updatetbl_post_job_Block_ids()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[Updatetbl_post_job_Block_ids]";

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

        public void Updatetbl_post_job_Respones()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[uspUpdatetbl_post_job_Job_response]";

                string[] parameterNames = new string[3];
                parameterNames[0] = IdName;
                parameterNames[1] = Job_responseName;
                parameterNames[2] = successName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[3];
                parameterTypes[0] = IdType;
                parameterTypes[1] = Job_responseType;
                parameterTypes[2] = successType;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[3];
                parameterDirections[0] = ParameterDirection.Input;
                parameterDirections[1] = ParameterDirection.Input;
                parameterDirections[2] = ParameterDirection.Output;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[3];
                parameterValues[0] = objDal.Sanitize_text(Id);
                parameterValues[1] = objDal.Sanitize_text(Job_response);
                parameterValues[2] = DBNull.Value;
                db.ParameterValues = parameterValues;

                db.UpdateRecords();
                GetReturnValues(db);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void Searchtbl_postGet_jobresponsecount()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[Get_jobresponsecount]";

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

                Dstbl_post_job = db.GetRecords();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void GetJobApplicationDetails_between_dates()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[uspGetJobApplicationDetails_between_dates]";

                string[] parameterNames = new string[2];
                parameterNames[0] = From_dateName;
                parameterNames[1] = To_dateName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[2];
                parameterTypes[0] = From_dateType;
                parameterTypes[1] = To_dateType;
                db.ParameterTypes = parameterTypes;



                ParameterDirection[] parameterDirections = new ParameterDirection[2];
                parameterDirections[0] = ParameterDirection.Input;
                parameterDirections[1] = ParameterDirection.Input;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[2];
                parameterValues[0] = objDal.Sanitize_text(From_date);
                parameterValues[1] = objDal.Sanitize_text(To_Date);
                db.ParameterValues = parameterValues;

                Dstbl_post_job = db.GetRecords();
            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public void Get_jobstatistics()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].uspGetJobApplication_bydate";
                Dstbl_post_job = db.GetRecords();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
          
        public void Searchtbl_user_registration()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].usp_GetData_tbl_user_registration";

                string[] parameterNames = new string[1];
                parameterNames[0] = where;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[1];
                parameterTypes[0] = whereType;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[1];
                parameterDirections[0] = ParameterDirection.Input;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[1];
                parameterValues[0] = objDal.Sanitize_text(where1);
                db.ParameterValues = parameterValues;

                Dstbl_post_job = db.GetRecords();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
          
        public void Updatetbl_user_registration_delete_Regids()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[Updatetbl_user_registration_delete_ids]";

                string[] parameterNames = new string[2];
                parameterNames[0] = regidsName;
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
                parameterValues[0] = objDal.Sanitize_text(regids);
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

        public void Updatetbl_user_registration_Approve_Regids()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[Updatetbl_user_registration_Approve_Reg_ids]";

                string[] parameterNames = new string[2];
                parameterNames[0] = regidsName;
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
                parameterValues[0] = objDal.Sanitize_text(regids);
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

        public void Updatetbl_user_registration_Block_Regids()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[Updatetbl_user_registration_Block_Reg_ids]";

                string[] parameterNames = new string[2];
                parameterNames[0] = regidsName;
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
                parameterValues[0] = objDal.Sanitize_text(regids);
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
         
        public void Search_JobTitle_by_Name()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].Search_tbl_post_job_by_JobTitle";

                string[] parameterNames = new string[1];
                parameterNames[0] = JobTileName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[1];
                parameterTypes[0] = JobTileNameType;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[1];
                parameterDirections[0] = ParameterDirection.Input;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[1];
                parameterValues[0] = objDal.Sanitize_text(JobTitle1);
                db.ParameterValues = parameterValues;

                GetSearchData = db.GetRecords();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
         
    }
}

