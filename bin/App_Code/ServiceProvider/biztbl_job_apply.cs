using System;
using System.Data;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Xml.Linq;
using System.Collections.Generic;
using System.Text;
using Com.MDL.Database;
namespace Com.MDL.Services
{

    public class biztbl_job_apply
    {
        jobportal objDal = new jobportal();
        /// <summary>
        /// Parameter name variables
        /// <summary>
        private string IdName;
        private string Job_idName;
        private string Job_apply_idName;
        private string Candidate_salutationName;
        private string Candidate_full_nameName;
        private string Father_salutationName;
        private string Father_full_nameName;
        private string Candidate_genderName;
        private string Candidate_marital_statusName;
        private string Husband_salutationName;
        private string Candidate_husband_NameName;
        private string Candidate_nationalityName;
        private string State_of_domicileName;
        private string Employment_exchane_noName;
        private string Candidate_DOBName;
        private string Age_as_onName;
        private string Candidate_religionName;
        private string Candidate_categoryName;
        private string Physical_disability_ohName;
        private string Physical_disability_hhName;
        private string Physical_disability_vhName;
        private string Physical_disability_percentName;
        private string Ex_servicemanName;
        private string Employee_of_mdlName;
        private string Age_relaxation_soughtName;
        private string Com_correspond_addressName;
        private string Com_cityName;
        private string Com_stateName;
        private string Com_pin_codeName;
        private string Com_contact_noName;
        private string Com_office_noName;
        private string Com_mobile_noName;
        private string Com_near_railway_stationName;
        private string Com_emailName;
        private string Com_alternate_emailName;
        private string Edu_ssc_instituteName;
        private string Edu_ssc_degreeName;
        private string Edu_ssc_specializationName;
        private string Edu_ssc_year_passingName;
        private string Edu_ssc_course_durationName;
        private string Edu_ssc_type_courseName;
        private string Edu_ssc_gradeName;
        private string Edu_ssc_percentName;
        private string Edu_hsc_instituteName;
        private string Edu_hsc_degreeName;
        private string Edu_hsc_specializationName;
        private string Edu_hsc_year_passingName;
        private string Edu_hsc_course_durationName;
        private string Edu_hsc_type_courseName;
        private string Edu_hsc_gradeName;
        private string Edu_hsc_percentName;
        private string Edu_degree_instituteName;
        private string Edu_degree_degreeName;
        private string Edu_degree_specializationName;
        private string Edu_degree_year_passingName;
        private string Edu_degree_course_durationName;
        private string Edu_degree_type_courseName;
        private string Edu_degree_gradeName;
        private string Edu_degree_percentName;
        private string Edu_post_graduation_instituteName;
        private string Edu_post_graduation_degreeName;
        private string Edu_post_graduation_specializationName;
        private string Edu_post_graduation_year_passingName;
        private string Edu_post_graduation_course_durationName;
        private string Edu_post_graduation_type_courseName;
        private string Edu_post_graduation_gradeName;
        private string Edu_post_graduation_percentName;
        private string Edu_any_otherName;
        private string Edu_any_other_instituteName;
        private string Edu_any_other_degreeName;
        private string Edu_any_other_specializationName;
        private string Edu_any_other_year_passingName;
        private string Edu_any_other_course_durationName;
        private string Edu_any_other_type_courseName;
        private string Edu_any_other_gradeName;
        private string Edu_any_other_percentName;
        private string Edu_other_infoName;
        private string Work_company_name1Name;
        private string Work_type_company1Name;
        private string Work_salary_payscale1Name;
        private string Work_designation1Name;
        private string Work_duraton_from1Name;
        private string Work_duraton_to1Name;
        private string Work_job_profile1Name;
        private string Work_company_name2Name;
        private string Work_type_company2Name;
        private string Work_salary_payscale2Name;
        private string Work_designation2Name;
        private string Work_duraton_from2Name;
        private string Work_duraton_to2Name;
        private string Work_job_profile2Name;
        private string Work_company_name3Name;
        private string Work_type_company3Name;
        private string Work_salary_payscale3Name;
        private string Work_designation3Name;
        private string Work_duraton_from3Name;
        private string Work_duraton_to3Name;
        private string Work_job_profile3Name;
        private string Work_company_name4Name;
        private string Work_type_company4Name;
        private string Work_salary_payscale4Name;
        private string Work_designation4Name;
        private string Work_duraton_from4Name;
        private string Work_duraton_to4Name;
        private string Work_job_profile4Name;
        private string Work_company_name5Name;
        private string Work_type_company5Name;
        private string Work_salary_payscale5Name;
        private string Work_designation5Name;
        private string Work_duraton_from5Name;
        private string Work_duraton_to5Name;
        private string Work_job_profile5Name;
        private string Work_other_infoName;
        private string Bank_nameName;
        private string Bank_branch_nameName;
        private string DD_numberName;
        private string DD_dateName;
        private string DD_amountName;
        private string Added_byName;
        private string Mod_byName;
        private string Added_onName;
        private string Mod_onName;
        private string Add_ipName;
        private string Mod_ipName;
        private string Apply_stsName;
        private string Del_stsName;
        private string successName;
        private string success1Name;
        private string RefName;
        private string PhotoName;
        private string idsName;
        private string Exserviceman_exprienceName;
        private string MDL_empidName;
        private string Can_signatureName;
        private string IsRejectName;
        private string Why_rejectName;
        private string Why_acceptName;
        private string Turnover_company1Name;
        private string Turnover_company2Name;
        private string Turnover_company3Name;
        private string Turnover_company4Name;
        private string Turnover_company5Name;
        private string Current_companyName;
        private string ValidateName;
        private string statusName;
        private string Gate_reg_noName;
        private string From_dateName;
        private string To_dateName;
        private string Prev_job_apply_idName;
        private string Prev_job_titleName;
        //New Parameter
        private string Work_company_name6Name;
        private string Work_type_company6Name;
        private string Work_salary_payscale6Name;
        private string Work_designation6Name;
        private string Work_duraton_from6Name;
        private string Work_duraton_to6Name;
        private string Work_job_profile6Name;
        private string Turnover_company6Name;
        private string Work_company_name7Name;
        private string Work_type_company7Name;
        private string Work_salary_payscale7Name;
        private string Work_designation7Name;
        private string Work_duraton_from7Name;
        private string Work_duraton_to7Name;
        private string Work_job_profile7Name;
        private string Turnover_company7Name;
        private string Reject_RemarkName;
        private string Test_CenterName;



        /// <summary>
        /// Parameter type variables
        /// <summary>
        private SqlDbType IdType;
        private SqlDbType Job_idType;
        private SqlDbType Job_apply_idType;
        private SqlDbType Candidate_salutationType;
        private SqlDbType Candidate_full_nameType;
        private SqlDbType Father_salutationType;
        private SqlDbType Father_full_nameType;
        private SqlDbType Candidate_genderType;
        private SqlDbType Candidate_marital_statusType;
        private SqlDbType Husband_salutationType;
        private SqlDbType Candidate_husband_NameType;
        private SqlDbType Candidate_nationalityType;
        private SqlDbType State_of_domicileType;
        private SqlDbType Employment_exchane_noType;
        private SqlDbType Candidate_DOBType;
        private SqlDbType Age_as_onType;
        private SqlDbType Candidate_religionType;
        private SqlDbType Candidate_categoryType;
        private SqlDbType Physical_disability_ohType;
        private SqlDbType Physical_disability_hhType;
        private SqlDbType Physical_disability_vhType;
        private SqlDbType Physical_disability_percentType;
        private SqlDbType Ex_servicemanType;
        private SqlDbType Employee_of_mdlType;
        private SqlDbType Age_relaxation_soughtType;
        private SqlDbType Com_correspond_addressType;
        private SqlDbType Com_cityType;
        private SqlDbType Com_stateType;
        private SqlDbType Com_pin_codeType;
        private SqlDbType Com_contact_noType;
        private SqlDbType Com_office_noType;
        private SqlDbType Com_mobile_noType;
        private SqlDbType Com_near_railway_stationType;
        private SqlDbType Com_emailType;
        private SqlDbType Com_alternate_emailType;
        private SqlDbType Edu_ssc_instituteType;
        private SqlDbType Edu_ssc_degreeType;
        private SqlDbType Edu_ssc_specializationType;
        private SqlDbType Edu_ssc_year_passingType;
        private SqlDbType Edu_ssc_course_durationType;
        private SqlDbType Edu_ssc_type_courseType;
        private SqlDbType Edu_ssc_gradeType;
        private SqlDbType Edu_ssc_percentType;
        private SqlDbType Edu_hsc_instituteType;
        private SqlDbType Edu_hsc_degreeType;
        private SqlDbType Edu_hsc_specializationType;
        private SqlDbType Edu_hsc_year_passingType;
        private SqlDbType Edu_hsc_course_durationType;
        private SqlDbType Edu_hsc_type_courseType;
        private SqlDbType Edu_hsc_gradeType;
        private SqlDbType Edu_hsc_percentType;
        private SqlDbType Edu_degree_instituteType;
        private SqlDbType Edu_degree_degreeType;
        private SqlDbType Edu_degree_specializationType;
        private SqlDbType Edu_degree_year_passingType;
        private SqlDbType Edu_degree_course_durationType;
        private SqlDbType Edu_degree_type_courseType;
        private SqlDbType Edu_degree_gradeType;
        private SqlDbType Edu_degree_percentType;
        private SqlDbType Edu_post_graduation_instituteType;
        private SqlDbType Edu_post_graduation_degreeType;
        private SqlDbType Edu_post_graduation_specializationType;
        private SqlDbType Edu_post_graduation_year_passingType;
        private SqlDbType Edu_post_graduation_course_durationType;
        private SqlDbType Edu_post_graduation_type_courseType;
        private SqlDbType Edu_post_graduation_gradeType;
        private SqlDbType Edu_post_graduation_percentType;
        private SqlDbType Edu_any_otherType;
        private SqlDbType Edu_any_other_instituteType;
        private SqlDbType Edu_any_other_degreeType;
        private SqlDbType Edu_any_other_specializationType;
        private SqlDbType Edu_any_other_year_passingType;
        private SqlDbType Edu_any_other_course_durationType;
        private SqlDbType Edu_any_other_type_courseType;
        private SqlDbType Edu_any_other_gradeType;
        private SqlDbType Edu_any_other_percentType;
        private SqlDbType Edu_other_infoType;
        private SqlDbType Work_company_name1Type;
        private SqlDbType Work_type_company1Type;
        private SqlDbType Work_salary_payscale1Type;
        private SqlDbType Work_designation1Type;
        private SqlDbType Work_duraton_from1Type;
        private SqlDbType Work_duraton_to1Type;
        private SqlDbType Work_job_profile1Type;
        private SqlDbType Work_company_name2Type;
        private SqlDbType Work_type_company2Type;
        private SqlDbType Work_salary_payscale2Type;
        private SqlDbType Work_designation2Type;
        private SqlDbType Work_duraton_from2Type;
        private SqlDbType Work_duraton_to2Type;
        private SqlDbType Work_job_profile2Type;
        private SqlDbType Work_company_name3Type;
        private SqlDbType Work_type_company3Type;
        private SqlDbType Work_salary_payscale3Type;
        private SqlDbType Work_designation3Type;
        private SqlDbType Work_duraton_from3Type;
        private SqlDbType Work_duraton_to3Type;
        private SqlDbType Work_job_profile3Type;
        private SqlDbType Work_company_name4Type;
        private SqlDbType Work_type_company4Type;
        private SqlDbType Work_salary_payscale4Type;
        private SqlDbType Work_designation4Type;
        private SqlDbType Work_duraton_from4Type;
        private SqlDbType Work_duraton_to4Type;
        private SqlDbType Work_job_profile4Type;
        private SqlDbType Work_company_name5Type;
        private SqlDbType Work_type_company5Type;
        private SqlDbType Work_salary_payscale5Type;
        private SqlDbType Work_designation5Type;
        private SqlDbType Work_duraton_from5Type;
        private SqlDbType Work_duraton_to5Type;
        private SqlDbType Work_job_profile5Type;
        private SqlDbType Work_other_infoType;
        private SqlDbType Bank_nameType;
        private SqlDbType Bank_branch_nameType;
        private SqlDbType DD_numberType;
        private SqlDbType DD_dateType;
        private SqlDbType DD_amountType;
        private SqlDbType Added_byType;
        private SqlDbType Mod_byType;
        private SqlDbType Added_onType;
        private SqlDbType Mod_onType;
        private SqlDbType Add_ipType;
        private SqlDbType Mod_ipType;
        private SqlDbType Apply_stsType;
        private SqlDbType Del_stsType;
        private SqlDbType successType;
        private SqlDbType success1Type;
        private SqlDbType RefType;
        private SqlDbType PhotoType;
        private SqlDbType idsType;
        private SqlDbType Exserviceman_exprienceType;
        private SqlDbType MDL_empidType;
        private SqlDbType Can_signatureType;
        private SqlDbType IsRejectType;
        private SqlDbType Why_rejectType;
        private SqlDbType Why_acceptType;
        private SqlDbType Turnover_company1Type;
        private SqlDbType Turnover_company2Type;
        private SqlDbType Turnover_company3Type;
        private SqlDbType Turnover_company4Type;
        private SqlDbType Turnover_company5Type;
        private SqlDbType Current_companyType;
        private SqlDbType ValidateType;
        private SqlDbType Statustype;
        private SqlDbType From_dateType;
        private SqlDbType To_dateType;
        private SqlDbType Gate_reg_notype;
        private SqlDbType Prev_job_apply_idtype;
        private SqlDbType Prev_job_titletype;
        //New Parameter
        private SqlDbType Work_company_name6Type;
        private SqlDbType Work_type_company6Type;
        private SqlDbType Work_salary_payscale6Type;
        private SqlDbType Work_designation6Type;
        private SqlDbType Work_duraton_from6Type;
        private SqlDbType Work_duraton_to6Type;
        private SqlDbType Work_job_profile6Type;
        private SqlDbType Turnover_company6Type;
        private SqlDbType Work_company_name7Type;
        private SqlDbType Work_type_company7Type;
        private SqlDbType Work_salary_payscale7Type;
        private SqlDbType Work_designation7Type;
        private SqlDbType Work_duraton_from7Type;
        private SqlDbType Work_duraton_to7Type;
        private SqlDbType Work_job_profile7Type;
        private SqlDbType Turnover_company7Type;
        private SqlDbType Reject_RemarkType;
        private SqlDbType Test_CenterType;

        public biztbl_job_apply()
        {
            //
            // Parameter name variables initializations
            //
            IdName = "@Id";
            Job_idName = "@Job_id";
            Job_apply_idName = "@Job_apply_id";
            Candidate_salutationName = "@Candidate_salutation";
            Candidate_full_nameName = "@Candidate_full_name";
            Father_salutationName = "@Father_salutation";
            Father_full_nameName = "@Father_full_name";
            Candidate_genderName = "@Candidate_gender";
            Candidate_marital_statusName = "@Candidate_marital_status";
            Husband_salutationName = "@Husband_salutation";
            Candidate_husband_NameName = "@Candidate_husband_Name";
            Candidate_nationalityName = "@Candidate_nationality";
            State_of_domicileName = "@State_of_domicile";
            Employment_exchane_noName = "@Employment_exchane_no";
            Candidate_DOBName = "@Candidate_DOB";
            Age_as_onName = "@Age_as_on";
            Candidate_religionName = "@Candidate_religion";
            Candidate_categoryName = "@Candidate_category";
            Physical_disability_ohName = "@Physical_disability_oh";
            Physical_disability_hhName = "@Physical_disability_hh";
            Physical_disability_vhName = "@Physical_disability_vh";
            Physical_disability_percentName = "@Physical_disability_percent";
            Ex_servicemanName = "@Ex_serviceman";
            Employee_of_mdlName = "@Employee_of_mdl";
            Age_relaxation_soughtName = "@Age_relaxation_sought";
            Com_correspond_addressName = "@Com_correspond_address";
            Com_cityName = "@Com_city";
            Com_stateName = "@Com_state";
            Com_pin_codeName = "@Com_pin_code";
            Com_contact_noName = "@Com_contact_no";
            Com_office_noName = "@Com_office_no";
            Com_mobile_noName = "@Com_mobile_no";
            Com_near_railway_stationName = "@Com_near_railway_station";
            Com_emailName = "@Com_email";
            Com_alternate_emailName = "@Com_alternate_email";
            Edu_ssc_instituteName = "@Edu_ssc_institute";
            Edu_ssc_degreeName = "@Edu_ssc_degree";
            Edu_ssc_specializationName = "@Edu_ssc_specialization";
            Edu_ssc_year_passingName = "@Edu_ssc_year_passing";
            Edu_ssc_course_durationName = "@Edu_ssc_course_duration";
            Edu_ssc_type_courseName = "@Edu_ssc_type_course";
            Edu_ssc_gradeName = "@Edu_ssc_grade";
            Edu_ssc_percentName = "@Edu_ssc_percent";
            Edu_hsc_instituteName = "@Edu_hsc_institute";
            Edu_hsc_degreeName = "@Edu_hsc_degree";
            Edu_hsc_specializationName = "@Edu_hsc_specialization";
            Edu_hsc_year_passingName = "@Edu_hsc_year_passing";
            Edu_hsc_course_durationName = "@Edu_hsc_course_duration";
            Edu_hsc_type_courseName = "@Edu_hsc_type_course";
            Edu_hsc_gradeName = "@Edu_hsc_grade";
            Edu_hsc_percentName = "@Edu_hsc_percent";
            Edu_degree_instituteName = "@Edu_degree_institute";
            Edu_degree_degreeName = "@Edu_degree_degree";
            Edu_degree_specializationName = "@Edu_degree_specialization";
            Edu_degree_year_passingName = "@Edu_degree_year_passing";
            Edu_degree_course_durationName = "@Edu_degree_course_duration";
            Edu_degree_type_courseName = "@Edu_degree_type_course";
            Edu_degree_gradeName = "@Edu_degree_grade";
            Edu_degree_percentName = "@Edu_degree_percent";
            Edu_post_graduation_instituteName = "@Edu_post_graduation_institute";
            Edu_post_graduation_degreeName = "@Edu_post_graduation_degree";
            Edu_post_graduation_specializationName = "@Edu_post_graduation_specialization";
            Edu_post_graduation_year_passingName = "@Edu_post_graduation_year_passing";
            Edu_post_graduation_course_durationName = "@Edu_post_graduation_course_duration";
            Edu_post_graduation_type_courseName = "@Edu_post_graduation_type_course";
            Edu_post_graduation_gradeName = "@Edu_post_graduation_grade";
            Edu_post_graduation_percentName = "@Edu_post_graduation_percent";
            Edu_any_otherName = "@Edu_any_other";
            Edu_any_other_instituteName = "@Edu_any_other_institute";
            Edu_any_other_degreeName = "@Edu_any_other_degree";
            Edu_any_other_specializationName = "@Edu_any_other_specialization";
            Edu_any_other_year_passingName = "@Edu_any_other_year_passing";
            Edu_any_other_course_durationName = "@Edu_any_other_course_duration";
            Edu_any_other_type_courseName = "@Edu_any_other_type_course";
            Edu_any_other_gradeName = "@Edu_any_other_grade";
            Edu_any_other_percentName = "@Edu_any_other_percent";
            Edu_other_infoName = "@Edu_other_info";
            Work_company_name1Name = "@Work_company_name1";
            Work_type_company1Name = "@Work_type_company1";
            Work_salary_payscale1Name = "@Work_salary_payscale1";
            Work_designation1Name = "@Work_designation1";
            Work_duraton_from1Name = "@Work_duraton_from1";
            Work_duraton_to1Name = "@Work_duraton_to1";
            Work_job_profile1Name = "@Work_job_profile1";
            Work_company_name2Name = "@Work_company_name2";
            Work_type_company2Name = "@Work_type_company2";
            Work_salary_payscale2Name = "@Work_salary_payscale2";
            Work_designation2Name = "@Work_designation2";
            Work_duraton_from2Name = "@Work_duraton_from2";
            Work_duraton_to2Name = "@Work_duraton_to2";
            Work_job_profile2Name = "@Work_job_profile2";
            Work_company_name3Name = "@Work_company_name3";
            Work_type_company3Name = "@Work_type_company3";
            Work_salary_payscale3Name = "@Work_salary_payscale3";
            Work_designation3Name = "@Work_designation3";
            Work_duraton_from3Name = "@Work_duraton_from3";
            Work_duraton_to3Name = "@Work_duraton_to3";
            Work_job_profile3Name = "@Work_job_profile3";
            Work_company_name4Name = "@Work_company_name4";
            Work_type_company4Name = "@Work_type_company4";
            Work_salary_payscale4Name = "@Work_salary_payscale4";
            Work_designation4Name = "@Work_designation4";
            Work_duraton_from4Name = "@Work_duraton_from4";
            Work_duraton_to4Name = "@Work_duraton_to4";
            Work_job_profile4Name = "@Work_job_profile4";
            Work_company_name5Name = "@Work_company_name5";
            Work_type_company5Name = "@Work_type_company5";
            Work_salary_payscale5Name = "@Work_salary_payscale5";
            Work_designation5Name = "@Work_designation5";
            Work_duraton_from5Name = "@Work_duraton_from5";
            Work_duraton_to5Name = "@Work_duraton_to5";
            Work_job_profile5Name = "@Work_job_profile5";
            Work_other_infoName = "@Work_other_info";
            Bank_nameName = "@Bank_name";
            Bank_branch_nameName = "@Bank_branch_name";
            DD_numberName = "@DD_number";
            DD_dateName = "@DD_date";
            DD_amountName = "@DD_amount";
            Added_byName = "@Added_by";
            Mod_byName = "@Mod_by";
            Added_onName = "@Added_on";
            Mod_onName = "@Mod_on";
            Add_ipName = "@Add_ip";
            Mod_ipName = "@Mod_ip";
            Apply_stsName = "@Apply_sts";
            Del_stsName = "@Del_sts";
            successName = "@success";
            success1Name = "@success1";
            RefName = "@Ref";
            PhotoName = "@Photo";
            idsName = "@ids";
            Exserviceman_exprienceName = "@Exserviceman_exprience";
            MDL_empidName = "@MDL_empid";
            Can_signatureName = "@Can_signature";
            IsRejectName = "@IsReject";
            Why_acceptName = "@Why_accept";
            Why_rejectName = "@Why_reject";
            Turnover_company1Name = "@Turnover_company1";
            Turnover_company2Name = "@Turnover_company2";
            Turnover_company3Name = "@Turnover_company3";
            Turnover_company4Name = "@Turnover_company4";
            Turnover_company5Name = "@Turnover_company5";
            Current_companyName = "@current_company";
            ValidateName = "@Validate";
            statusName = "@Job_status";
            From_dateName = "@From_date";
            To_dateName = "@To_date";
            Gate_reg_noName = "@Gate_reg_no";
            Prev_job_apply_idName = "@Prev_job_apply_id";
            Prev_job_titleName = "@Prev_job_title";
            //New Parameter
            Work_company_name6Name = "@Work_company_name6";
            Work_type_company6Name = "@Work_type_company6";
            Work_salary_payscale6Name = "@Work_salary_payscale6";
            Work_designation6Name = "@Work_designation6";
            Work_duraton_from6Name = "@Work_duraton_from6";
            Work_duraton_to6Name = "@Work_duraton_to6";
            Work_job_profile6Name = "@Work_job_profile6";
            Turnover_company6Name = "@Turnover_company6";
            Work_company_name7Name = "@Work_company_name7";
            Work_type_company7Name = "@Work_type_company7";
            Work_salary_payscale7Name = "@Work_salary_payscale7";
            Work_designation7Name = "@Work_designation7";
            Work_duraton_from7Name = "@Work_duraton_from7";
            Work_duraton_to7Name = "@Work_duraton_to7";
            Work_job_profile7Name = "@Work_job_profile7";
            Turnover_company7Name = "@Turnover_company7";
            Reject_RemarkName = "@Reject_Remark";
            Test_CenterName = "@Test_Center";


            //
            // Parameter type variables initialization
            //
            IdType = SqlDbType.Int;
            Job_idType = SqlDbType.Int;
            Job_apply_idType = SqlDbType.VarChar;
            Candidate_salutationType = SqlDbType.VarChar;
            Candidate_full_nameType = SqlDbType.VarChar;
            Father_salutationType = SqlDbType.VarChar;
            Father_full_nameType = SqlDbType.VarChar;
            Candidate_genderType = SqlDbType.Char;
            Candidate_marital_statusType = SqlDbType.VarChar;
            Husband_salutationType = SqlDbType.VarChar;
            Candidate_husband_NameType = SqlDbType.VarChar;
            Candidate_nationalityType = SqlDbType.VarChar;
            State_of_domicileType = SqlDbType.VarChar;
            Employment_exchane_noType = SqlDbType.VarChar;
            Candidate_DOBType = SqlDbType.DateTime;
            Age_as_onType = SqlDbType.VarChar;
            Candidate_religionType = SqlDbType.VarChar;
            Candidate_categoryType = SqlDbType.VarChar;
            Physical_disability_ohType = SqlDbType.Char;
            Physical_disability_hhType = SqlDbType.Char;
            Physical_disability_vhType = SqlDbType.Char;
            Physical_disability_percentType = SqlDbType.VarChar;
            Ex_servicemanType = SqlDbType.Char;
            Employee_of_mdlType = SqlDbType.Char;
            Age_relaxation_soughtType = SqlDbType.VarChar;
            Com_correspond_addressType = SqlDbType.VarChar;
            Com_cityType = SqlDbType.VarChar;
            Com_stateType = SqlDbType.VarChar;
            Com_pin_codeType = SqlDbType.VarChar;
            Com_contact_noType = SqlDbType.VarChar;
            Com_office_noType = SqlDbType.VarChar;
            Com_mobile_noType = SqlDbType.VarChar;
            Com_near_railway_stationType = SqlDbType.VarChar;
            Com_emailType = SqlDbType.VarChar;
            Com_alternate_emailType = SqlDbType.VarChar;
            Edu_ssc_instituteType = SqlDbType.VarChar;
            Edu_ssc_degreeType = SqlDbType.VarChar;
            Edu_ssc_specializationType = SqlDbType.VarChar;
            Edu_ssc_year_passingType = SqlDbType.VarChar;
            Edu_ssc_course_durationType = SqlDbType.VarChar;
            Edu_ssc_type_courseType = SqlDbType.Int;
            Edu_ssc_gradeType = SqlDbType.VarChar;
            Edu_ssc_percentType = SqlDbType.VarChar;
            Edu_hsc_instituteType = SqlDbType.VarChar;
            Edu_hsc_degreeType = SqlDbType.VarChar;
            Edu_hsc_specializationType = SqlDbType.VarChar;
            Edu_hsc_year_passingType = SqlDbType.VarChar;
            Edu_hsc_course_durationType = SqlDbType.VarChar;
            Edu_hsc_type_courseType = SqlDbType.Int;
            Edu_hsc_gradeType = SqlDbType.VarChar;
            Edu_hsc_percentType = SqlDbType.VarChar;
            Edu_degree_instituteType = SqlDbType.VarChar;
            Edu_degree_degreeType = SqlDbType.Int;
            Edu_degree_specializationType = SqlDbType.Int;
            Edu_degree_year_passingType = SqlDbType.VarChar;
            Edu_degree_course_durationType = SqlDbType.VarChar;
            Edu_degree_type_courseType = SqlDbType.Int;
            Edu_degree_gradeType = SqlDbType.VarChar;
            Edu_degree_percentType = SqlDbType.VarChar;
            Edu_post_graduation_instituteType = SqlDbType.VarChar;
            Edu_post_graduation_degreeType = SqlDbType.Int;
            Edu_post_graduation_specializationType = SqlDbType.Int;
            Edu_post_graduation_year_passingType = SqlDbType.VarChar;
            Edu_post_graduation_course_durationType = SqlDbType.VarChar;
            Edu_post_graduation_type_courseType = SqlDbType.Int;
            Edu_post_graduation_gradeType = SqlDbType.VarChar;
            Edu_post_graduation_percentType = SqlDbType.VarChar;
            Edu_any_otherType = SqlDbType.VarChar;
            Edu_any_other_instituteType = SqlDbType.VarChar;
            Edu_any_other_degreeType = SqlDbType.VarChar;
            Edu_any_other_specializationType = SqlDbType.VarChar;
            Edu_any_other_year_passingType = SqlDbType.VarChar;
            Edu_any_other_course_durationType = SqlDbType.VarChar;
            Edu_any_other_type_courseType = SqlDbType.Int;
            Edu_any_other_gradeType = SqlDbType.VarChar;
            Edu_any_other_percentType = SqlDbType.VarChar;
            Edu_other_infoType = SqlDbType.VarChar;
            Work_company_name1Type = SqlDbType.VarChar;
            Work_type_company1Type = SqlDbType.Int;
            Work_salary_payscale1Type = SqlDbType.VarChar;
            Work_designation1Type = SqlDbType.VarChar;
            Work_duraton_from1Type = SqlDbType.VarChar;
            Work_duraton_to1Type = SqlDbType.VarChar;
            Work_job_profile1Type = SqlDbType.VarChar;
            Work_company_name2Type = SqlDbType.VarChar;
            Work_type_company2Type = SqlDbType.Int;
            Work_salary_payscale2Type = SqlDbType.VarChar;
            Work_designation2Type = SqlDbType.VarChar;
            Work_duraton_from2Type = SqlDbType.VarChar;
            Work_duraton_to2Type = SqlDbType.VarChar;
            Work_job_profile2Type = SqlDbType.VarChar;
            Work_company_name3Type = SqlDbType.VarChar;
            Work_type_company3Type = SqlDbType.Int;
            Work_salary_payscale3Type = SqlDbType.VarChar;
            Work_designation3Type = SqlDbType.VarChar;
            Work_duraton_from3Type = SqlDbType.VarChar;
            Work_duraton_to3Type = SqlDbType.VarChar;
            Work_job_profile3Type = SqlDbType.VarChar;
            Work_company_name4Type = SqlDbType.VarChar;
            Work_type_company4Type = SqlDbType.Int;
            Work_salary_payscale4Type = SqlDbType.VarChar;
            Work_designation4Type = SqlDbType.VarChar;
            Work_duraton_from4Type = SqlDbType.VarChar;
            Work_duraton_to4Type = SqlDbType.VarChar;
            Work_job_profile4Type = SqlDbType.VarChar;
            Work_company_name5Type = SqlDbType.VarChar;
            Work_type_company5Type = SqlDbType.Int;
            Work_salary_payscale5Type = SqlDbType.VarChar;
            Work_designation5Type = SqlDbType.VarChar;
            Work_duraton_from5Type = SqlDbType.VarChar;
            Work_duraton_to5Type = SqlDbType.VarChar;
            Work_job_profile5Type = SqlDbType.VarChar;
            Work_other_infoType = SqlDbType.VarChar;
            Bank_nameType = SqlDbType.VarChar;
            Bank_branch_nameType = SqlDbType.VarChar;
            DD_numberType = SqlDbType.VarChar;
            DD_dateType = SqlDbType.DateTime;
            DD_amountType = SqlDbType.VarChar;
            Added_byType = SqlDbType.VarChar;
            Mod_byType = SqlDbType.VarChar;
            Added_onType = SqlDbType.DateTime;
            Mod_onType = SqlDbType.DateTime;
            Add_ipType = SqlDbType.VarChar;
            Mod_ipType = SqlDbType.VarChar;
            Apply_stsType = SqlDbType.VarChar;
            Del_stsType = SqlDbType.Char;
            successType = SqlDbType.Int;
            success1Type = SqlDbType.Int;
            RefType = SqlDbType.Int;
            PhotoType = SqlDbType.VarChar;
            idsType = SqlDbType.VarChar;
            Exserviceman_exprienceType = SqlDbType.Int;
            MDL_empidType = SqlDbType.VarChar;
            Can_signatureType = SqlDbType.VarChar;
            IsRejectType = SqlDbType.VarChar;
            Why_acceptType = SqlDbType.VarChar;
            Why_rejectType = SqlDbType.VarChar;
            Turnover_company1Type = SqlDbType.VarChar;
            Turnover_company2Type = SqlDbType.VarChar;
            Turnover_company3Type = SqlDbType.VarChar;
            Turnover_company4Type = SqlDbType.VarChar;
            Turnover_company5Type = SqlDbType.VarChar;
            Current_companyType = SqlDbType.VarChar;
            ValidateType = SqlDbType.Char;
            Statustype = SqlDbType.VarChar;
            From_dateType = SqlDbType.VarChar;
            To_dateType = SqlDbType.VarChar;
            Gate_reg_notype = SqlDbType.VarChar;
            Prev_job_apply_idtype = SqlDbType.VarChar;
            Prev_job_titletype = SqlDbType.VarChar;
            //New Parameter
            Work_company_name6Type = SqlDbType.VarChar;
            Work_type_company6Type = SqlDbType.Int;
            Work_salary_payscale6Type = SqlDbType.VarChar;
            Work_designation6Type = SqlDbType.VarChar;
            Work_duraton_from6Type = SqlDbType.VarChar;
            Work_duraton_to6Type = SqlDbType.VarChar;
            Work_job_profile6Type = SqlDbType.VarChar;
            Turnover_company6Type = SqlDbType.VarChar;
            Work_company_name7Type = SqlDbType.VarChar;
            Work_type_company7Type = SqlDbType.Int;
            Work_salary_payscale7Type = SqlDbType.VarChar;
            Work_designation7Type = SqlDbType.VarChar;
            Work_duraton_from7Type = SqlDbType.VarChar;
            Work_duraton_to7Type = SqlDbType.VarChar;
            Work_job_profile7Type = SqlDbType.VarChar;
            Turnover_company7Type = SqlDbType.VarChar;
            Reject_RemarkType = SqlDbType.VarChar;
            Test_CenterType = SqlDbType.VarChar;

        }


        /// <summary>
        /// Gets or sets Test_Center
        /// <summary>
        private object mTest_Center;
        public object Test_Center
        {
            get
            {
                return mTest_Center;
            }
            set
            {
                mTest_Center = value;
            }
        }


        /// <summary>
        /// Gets or sets Reject_Remark
        /// <summary>
        private object mReject_Remark;
        public object Reject_Remark
        {
            get
            {
                return mReject_Remark;
            }
            set
            {
                mReject_Remark = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_company_name7
        /// <summary>
        private object mWork_company_name7;
        public object Work_company_name7
        {
            get
            {
                return mWork_company_name7;
            }
            set
            {
                mWork_company_name7 = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_type_company7
        /// <summary>
        private object mWork_type_company7;
        public object Work_type_company7
        {
            get
            {
                return mWork_type_company7;
            }
            set
            {
                mWork_type_company7 = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_salary_payscale7
        /// <summary>
        private object mWork_salary_payscale7;
        public object Work_salary_payscale7
        {
            get
            {
                return mWork_salary_payscale7;
            }
            set
            {
                mWork_salary_payscale7 = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_designation7
        /// <summary>
        private object mWork_designation7;
        public object Work_designation7
        {
            get
            {
                return mWork_designation7;
            }
            set
            {
                mWork_designation7 = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_duraton_from7
        /// <summary>
        private object mWork_duraton_from7;
        public object Work_duraton_from7
        {
            get
            {
                return mWork_duraton_from7;
            }
            set
            {
                mWork_duraton_from7 = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_duraton_to7
        /// <summary>
        private object mWork_duraton_to7;
        public object Work_duraton_to7
        {
            get
            {
                return mWork_duraton_to7;
            }
            set
            {
                mWork_duraton_to7 = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_job_profile7
        /// <summary>
        private object mWork_job_profile7;
        public object Work_job_profile7
        {
            get
            {
                return mWork_job_profile7;
            }
            set
            {
                mWork_job_profile7 = value;
            }
        }

        /// <summary>
        /// Gets or sets Private Company7 Turnover
        /// <summary>
        /// 

        private object mTurnover_company7;
        public object Turnover_company7
        {
            get
            {
                return mTurnover_company7;
            }
            set
            {
                mTurnover_company7 = value;
            }
        }


        /// <summary>
        /// Gets or sets Work_company_name6
        /// <summary>
        private object mWork_company_name6;
        public object Work_company_name6
        {
            get
            {
                return mWork_company_name6;
            }
            set
            {
                mWork_company_name6 = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_type_company6
        /// <summary>
        private object mWork_type_company6;
        public object Work_type_company6
        {
            get
            {
                return mWork_type_company6;
            }
            set
            {
                mWork_type_company6 = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_salary_payscale6
        /// <summary>
        private object mWork_salary_payscale6;
        public object Work_salary_payscale6
        {
            get
            {
                return mWork_salary_payscale6;
            }
            set
            {
                mWork_salary_payscale6 = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_designation6
        /// <summary>
        private object mWork_designation6;
        public object Work_designation6
        {
            get
            {
                return mWork_designation6;
            }
            set
            {
                mWork_designation6 = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_duraton_from6
        /// <summary>
        private object mWork_duraton_from6;
        public object Work_duraton_from6
        {
            get
            {
                return mWork_duraton_from6;
            }
            set
            {
                mWork_duraton_from6 = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_duraton_to6
        /// <summary>
        private object mWork_duraton_to6;
        public object Work_duraton_to6
        {
            get
            {
                return mWork_duraton_to6;
            }
            set
            {
                mWork_duraton_to6 = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_job_profile6
        /// <summary>
        private object mWork_job_profile6;
        public object Work_job_profile6
        {
            get
            {
                return mWork_job_profile6;
            }
            set
            {
                mWork_job_profile6 = value;
            }
        }

        /// <summary>
        /// Gets or sets Private Company6 Turnover
        /// <summary>
        /// 

        private object mTurnover_company6;
        public object Turnover_company6
        {
            get
            {
                return mTurnover_company6;
            }
            set
            {
                mTurnover_company6 = value;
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


        private object mPrev_job_title;
        public object Prev_job_title
        {
            get
            {
                return mPrev_job_title;
            }
            set
            {
                mPrev_job_title = value;
            }
        }


        private object mPrev_job_apply_id;
        public object Prev_job_apply_id
        {
            get
            {
                return mPrev_job_apply_id;
            }
            set
            {
                mPrev_job_apply_id = value;
            }
        }


        private object mGate_reg_no;
        public object Gate_reg_no
        {
            get
            {
                return mGate_reg_no;
            }
            set
            {
                mGate_reg_no = value;
            }
        }

        /// <summary>
        /// Gets or sets Apply status of candidate
        /// <summary>
        /// 



        private string mstatus;
        public string status
        {
            get
            {
                return mstatus;
            }
            set
            {
                mstatus = value;
            }
        }


        /// <summary>
        /// Gets or sets Validate
        /// <summary>
        /// 

        private object mValidate;
        public object Validate
        {
            get
            {
                return mValidate;
            }
            set
            {
                mValidate = value;
            }
        }

        /// <summary>
        /// Gets or sets Current Company
        /// <summary>
        /// 

        private object mCurrent_company;
        public object Current_company
        {
            get
            {
                return mCurrent_company;
            }
            set
            {
                mCurrent_company = value;
            }
        }

        /// <summary>
        /// Gets or sets Private Company1 Turnover
        /// <summary>
        /// 

        private object mTurnover_company1;
        public object Turnover_company1
        {
            get
            {
                return mTurnover_company1;
            }
            set
            {
                mTurnover_company1 = value;
            }
        }

        /// <summary>
        /// Gets or sets Private Company2 Turnover
        /// <summary>
        /// 

        private object mTurnover_company2;
        public object Turnover_company2
        {
            get
            {
                return mTurnover_company2;
            }
            set
            {
                mTurnover_company2 = value;
            }
        }

        /// <summary>
        /// Gets or sets Private Company3 Turnover
        /// <summary>
        /// 

        private object mTurnover_company3;
        public object Turnover_company3
        {
            get
            {
                return mTurnover_company3;
            }
            set
            {
                mTurnover_company3 = value;
            }
        }

        /// <summary>
        /// Gets or sets Private Company4 Turnover
        /// <summary>
        /// 

        private object mTurnover_company4;
        public object Turnover_company4
        {
            get
            {
                return mTurnover_company4;
            }
            set
            {
                mTurnover_company4 = value;
            }
        }

        /// <summary>
        /// Gets or sets Private Company5 Turnover
        /// <summary>
        /// 

        private object mTurnover_company5;
        public object Turnover_company5
        {
            get
            {
                return mTurnover_company5;
            }
            set
            {
                mTurnover_company5 = value;
            }
        }

        /// <summary>
        /// Gets or sets Id
        /// <summary>
        /// 

        private object mWhy_reject;
        public object Why_reject
        {
            get
            {
                return mWhy_reject;
            }
            set
            {
                mWhy_reject = value;
            }
        }

        private object mIsReject;
        public object IsReject
        {
            get
            {
                return mIsReject;
            }
            set
            {
                mIsReject = value;
            }
        }


        private object mWhy_accept;
        public object Why_accept
        {
            get
            {
                return mWhy_accept;
            }
            set
            {
                mWhy_accept = value;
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


        private object mCan_signature;
        public object Can_signature
        {
            get
            {
                return mCan_signature;
            }
            set
            {
                mCan_signature = value;
            }
        }


        /// <summary>
        /// Gets or sets Job_apply_id
        /// <summary>
        private object mJob_apply_id;
        public object Job_apply_id
        {
            get
            {
                return mJob_apply_id;
            }
            set
            {
                mJob_apply_id = value;
            }
        }

        /// <summary>
        /// Gets or sets Candidate_salutation
        /// <summary>
        private object mCandidate_salutation;
        public object Candidate_salutation
        {
            get
            {
                return mCandidate_salutation;
            }
            set
            {
                mCandidate_salutation = value;
            }
        }

        /// <summary>
        /// Gets or sets Candidate_full_name
        /// <summary>
        private object mCandidate_full_name;
        public object Candidate_full_name
        {
            get
            {
                return mCandidate_full_name;
            }
            set
            {
                mCandidate_full_name = value;
            }
        }

        /// <summary>
        /// Gets or sets Father_salutation
        /// <summary>
        private object mFather_salutation;
        public object Father_salutation
        {
            get
            {
                return mFather_salutation;
            }
            set
            {
                mFather_salutation = value;
            }
        }

        /// <summary>
        /// Gets or sets Father_full_name
        /// <summary>
        private object mFather_full_name;
        public object Father_full_name
        {
            get
            {
                return mFather_full_name;
            }
            set
            {
                mFather_full_name = value;
            }
        }

        /// <summary>
        /// Gets or sets Candidate_gender
        /// <summary>
        private object mCandidate_gender;
        public object Candidate_gender
        {
            get
            {
                return mCandidate_gender;
            }
            set
            {
                mCandidate_gender = value;
            }
        }

        /// <summary>
        /// Gets or sets Candidate_marital_status
        /// <summary>
        private object mCandidate_marital_status;
        public object Candidate_marital_status
        {
            get
            {
                return mCandidate_marital_status;
            }
            set
            {
                mCandidate_marital_status = value;
            }
        }

        /// <summary>
        /// Gets or sets Husband_salutation
        /// <summary>
        private object mHusband_salutation;
        public object Husband_salutation
        {
            get
            {
                return mHusband_salutation;
            }
            set
            {
                mHusband_salutation = value;
            }
        }

        /// <summary>
        /// Gets or sets Candidate_husband_Name
        /// <summary>
        private object mCandidate_husband_Name;
        public object Candidate_husband_Name
        {
            get
            {
                return mCandidate_husband_Name;
            }
            set
            {
                mCandidate_husband_Name = value;
            }
        }

        /// <summary>
        /// Gets or sets Candidate_nationality
        /// <summary>
        private object mCandidate_nationality;
        public object Candidate_nationality
        {
            get
            {
                return mCandidate_nationality;
            }
            set
            {
                mCandidate_nationality = value;
            }
        }

        /// <summary>
        /// Gets or sets State_of_domicile
        /// <summary>
        private object mState_of_domicile;
        public object State_of_domicile
        {
            get
            {
                return mState_of_domicile;
            }
            set
            {
                mState_of_domicile = value;
            }
        }

        /// <summary>
        /// Gets or sets Employment_exchane_no
        /// <summary>
        private object mEmployment_exchane_no;
        public object Employment_exchane_no
        {
            get
            {
                return mEmployment_exchane_no;
            }
            set
            {
                mEmployment_exchane_no = value;
            }
        }

        /// <summary>
        /// Gets or sets Candidate_DOB
        /// <summary>
        private object mCandidate_DOB;
        public object Candidate_DOB
        {
            get
            {
                return mCandidate_DOB;
            }
            set
            {
                mCandidate_DOB = value;
            }
        }

        /// <summary>
        /// Gets or sets Age_as_on
        /// <summary>
        private object mAge_as_on;
        public object Age_as_on
        {
            get
            {
                return mAge_as_on;
            }
            set
            {
                mAge_as_on = value;
            }
        }

        /// <summary>
        /// Gets or sets Candidate_religion
        /// <summary>
        private object mCandidate_religion;
        public object Candidate_religion
        {
            get
            {
                return mCandidate_religion;
            }
            set
            {
                mCandidate_religion = value;
            }
        }

        /// <summary>
        /// Gets or sets Candidate_category
        /// <summary>
        private object mCandidate_category;
        public object Candidate_category
        {
            get
            {
                return mCandidate_category;
            }
            set
            {
                mCandidate_category = value;
            }
        }

        /// <summary>
        /// Gets or sets Physical_disability_oh
        /// <summary>
        private object mPhysical_disability_oh;
        public object Physical_disability_oh
        {
            get
            {
                return mPhysical_disability_oh;
            }
            set
            {
                mPhysical_disability_oh = value;
            }
        }

        /// <summary>
        /// Gets or sets Physical_disability_hh
        /// <summary>
        private object mPhysical_disability_hh;
        public object Physical_disability_hh
        {
            get
            {
                return mPhysical_disability_hh;
            }
            set
            {
                mPhysical_disability_hh = value;
            }
        }

        /// <summary>
        /// Gets or sets Physical_disability_vh
        /// <summary>
        private object mPhysical_disability_vh;
        public object Physical_disability_vh
        {
            get
            {
                return mPhysical_disability_vh;
            }
            set
            {
                mPhysical_disability_vh = value;
            }
        }

        /// <summary>
        /// Gets or sets Physical_disability_percent
        /// <summary>
        private object mPhysical_disability_percent;
        public object Physical_disability_percent
        {
            get
            {
                return mPhysical_disability_percent;
            }
            set
            {
                mPhysical_disability_percent = value;
            }
        }

        /// <summary>
        /// Gets or sets Ex_serviceman
        /// <summary>
        private object mEx_serviceman;
        public object Ex_serviceman
        {
            get
            {
                return mEx_serviceman;
            }
            set
            {
                mEx_serviceman = value;
            }
        }

        /// <summary>
        /// Gets or sets Employee_of_mdl
        /// <summary>
        private object mEmployee_of_mdl;
        public object Employee_of_mdl
        {
            get
            {
                return mEmployee_of_mdl;
            }
            set
            {
                mEmployee_of_mdl = value;
            }
        }

        /// <summary>
        /// Gets or sets Age_relaxation_sought
        /// <summary>
        private object mAge_relaxation_sought;
        public object Age_relaxation_sought
        {
            get
            {
                return mAge_relaxation_sought;
            }
            set
            {
                mAge_relaxation_sought = value;
            }
        }

        /// <summary>
        /// Gets or sets Com_correspond_address
        /// <summary>
        private object mCom_correspond_address;
        public object Com_correspond_address
        {
            get
            {
                return mCom_correspond_address;
            }
            set
            {
                mCom_correspond_address = value;
            }
        }

        /// <summary>
        /// Gets or sets Com_city
        /// <summary>
        private object mCom_city;
        public object Com_city
        {
            get
            {
                return mCom_city;
            }
            set
            {
                mCom_city = value;
            }
        }

        /// <summary>
        /// Gets or sets Com_state
        /// <summary>
        private object mCom_state;
        public object Com_state
        {
            get
            {
                return mCom_state;
            }
            set
            {
                mCom_state = value;
            }
        }

        /// <summary>
        /// Gets or sets Com_pin_code
        /// <summary>
        private object mCom_pin_code;
        public object Com_pin_code
        {
            get
            {
                return mCom_pin_code;
            }
            set
            {
                mCom_pin_code = value;
            }
        }

        /// <summary>
        /// Gets or sets Com_contact_no
        /// <summary>
        private object mCom_contact_no;
        public object Com_contact_no
        {
            get
            {
                return mCom_contact_no;
            }
            set
            {
                mCom_contact_no = value;
            }
        }

        /// <summary>
        /// Gets or sets Com_office_no
        /// <summary>
        private object mCom_office_no;
        public object Com_office_no
        {
            get
            {
                return mCom_office_no;
            }
            set
            {
                mCom_office_no = value;
            }
        }

        /// <summary>
        /// Gets or sets Com_mobile_no
        /// <summary>
        private object mCom_mobile_no;
        public object Com_mobile_no
        {
            get
            {
                return mCom_mobile_no;
            }
            set
            {
                mCom_mobile_no = value;
            }
        }

        /// <summary>
        /// Gets or sets Com_near_railway_station
        /// <summary>
        private object mCom_near_railway_station;
        public object Com_near_railway_station
        {
            get
            {
                return mCom_near_railway_station;
            }
            set
            {
                mCom_near_railway_station = value;
            }
        }

        /// <summary>
        /// Gets or sets Com_email
        /// <summary>
        private object mCom_email;
        public object Com_email
        {
            get
            {
                return mCom_email;
            }
            set
            {
                mCom_email = value;
            }
        }

        /// <summary>
        /// Gets or sets Com_alternate_email
        /// <summary>
        private object mCom_alternate_email;
        public object Com_alternate_email
        {
            get
            {
                return mCom_alternate_email;
            }
            set
            {
                mCom_alternate_email = value;
            }
        }

        /// <summary>
        /// Gets or sets Edu_ssc_institute
        /// <summary>
        private object mEdu_ssc_institute;
        public object Edu_ssc_institute
        {
            get
            {
                return mEdu_ssc_institute;
            }
            set
            {
                mEdu_ssc_institute = value;
            }
        }

        /// <summary>
        /// Gets or sets Edu_ssc_degree
        /// <summary>
        private object mEdu_ssc_degree;
        public object Edu_ssc_degree
        {
            get
            {
                return mEdu_ssc_degree;
            }
            set
            {
                mEdu_ssc_degree = value;
            }
        }

        /// <summary>
        /// Gets or sets Edu_ssc_specialization
        /// <summary>
        private object mEdu_ssc_specialization;
        public object Edu_ssc_specialization
        {
            get
            {
                return mEdu_ssc_specialization;
            }
            set
            {
                mEdu_ssc_specialization = value;
            }
        }

        /// <summary>
        /// Gets or sets Edu_ssc_year_passing
        /// <summary>
        private object mEdu_ssc_year_passing;
        public object Edu_ssc_year_passing
        {
            get
            {
                return mEdu_ssc_year_passing;
            }
            set
            {
                mEdu_ssc_year_passing = value;
            }
        }

        /// <summary>
        /// Gets or sets Edu_ssc_course_duration
        /// <summary>
        private object mEdu_ssc_course_duration;
        public object Edu_ssc_course_duration
        {
            get
            {
                return mEdu_ssc_course_duration;
            }
            set
            {
                mEdu_ssc_course_duration = value;
            }
        }

        /// <summary>
        /// Gets or sets Edu_ssc_type_course
        /// <summary>
        private object mEdu_ssc_type_course;
        public object Edu_ssc_type_course
        {
            get
            {
                return mEdu_ssc_type_course;
            }
            set
            {
                mEdu_ssc_type_course = value;
            }
        }

        /// <summary>
        /// Gets or sets Edu_ssc_grade
        /// <summary>
        private object mEdu_ssc_grade;
        public object Edu_ssc_grade
        {
            get
            {
                return mEdu_ssc_grade;
            }
            set
            {
                mEdu_ssc_grade = value;
            }
        }

        /// <summary>
        /// Gets or sets Edu_ssc_percent
        /// <summary>
        private object mEdu_ssc_percent;
        public object Edu_ssc_percent
        {
            get
            {
                return mEdu_ssc_percent;
            }
            set
            {
                mEdu_ssc_percent = value;
            }
        }

        /// <summary>
        /// Gets or sets Edu_hsc_institute
        /// <summary>
        private object mEdu_hsc_institute;
        public object Edu_hsc_institute
        {
            get
            {
                return mEdu_hsc_institute;
            }
            set
            {
                mEdu_hsc_institute = value;
            }
        }

        /// <summary>
        /// Gets or sets Edu_hsc_degree
        /// <summary>
        private object mEdu_hsc_degree;
        public object Edu_hsc_degree
        {
            get
            {
                return mEdu_hsc_degree;
            }
            set
            {
                mEdu_hsc_degree = value;
            }
        }

        /// <summary>
        /// Gets or sets Edu_hsc_specialization
        /// <summary>
        private object mEdu_hsc_specialization;
        public object Edu_hsc_specialization
        {
            get
            {
                return mEdu_hsc_specialization;
            }
            set
            {
                mEdu_hsc_specialization = value;
            }
        }

        /// <summary>
        /// Gets or sets Edu_hsc_year_passing
        /// <summary>
        private object mEdu_hsc_year_passing;
        public object Edu_hsc_year_passing
        {
            get
            {
                return mEdu_hsc_year_passing;
            }
            set
            {
                mEdu_hsc_year_passing = value;
            }
        }

        /// <summary>
        /// Gets or sets Edu_hsc_course_duration
        /// <summary>
        private object mEdu_hsc_course_duration;
        public object Edu_hsc_course_duration
        {
            get
            {
                return mEdu_hsc_course_duration;
            }
            set
            {
                mEdu_hsc_course_duration = value;
            }
        }

        /// <summary>
        /// Gets or sets Edu_hsc_type_course
        /// <summary>
        private object mEdu_hsc_type_course;
        public object Edu_hsc_type_course
        {
            get
            {
                return mEdu_hsc_type_course;
            }
            set
            {
                mEdu_hsc_type_course = value;
            }
        }

        /// <summary>
        /// Gets or sets Edu_hsc_grade
        /// <summary>
        private object mEdu_hsc_grade;
        public object Edu_hsc_grade
        {
            get
            {
                return mEdu_hsc_grade;
            }
            set
            {
                mEdu_hsc_grade = value;
            }
        }

        /// <summary>
        /// Gets or sets Edu_hsc_percent
        /// <summary>
        private object mEdu_hsc_percent;
        public object Edu_hsc_percent
        {
            get
            {
                return mEdu_hsc_percent;
            }
            set
            {
                mEdu_hsc_percent = value;
            }
        }

        /// <summary>
        /// Gets or sets Edu_degree_institute
        /// <summary>
        private object mEdu_degree_institute;
        public object Edu_degree_institute
        {
            get
            {
                return mEdu_degree_institute;
            }
            set
            {
                mEdu_degree_institute = value;
            }
        }

        /// <summary>
        /// Gets or sets Edu_degree_degree
        /// <summary>
        private object mEdu_degree_degree;
        public object Edu_degree_degree
        {
            get
            {
                return mEdu_degree_degree;
            }
            set
            {
                mEdu_degree_degree = value;
            }
        }

        /// <summary>
        /// Gets or sets Edu_degree_specialization
        /// <summary>
        private object mEdu_degree_specialization;
        public object Edu_degree_specialization
        {
            get
            {
                return mEdu_degree_specialization;
            }
            set
            {
                mEdu_degree_specialization = value;
            }
        }

        /// <summary>
        /// Gets or sets Edu_degree_year_passing
        /// <summary>
        private object mEdu_degree_year_passing;
        public object Edu_degree_year_passing
        {
            get
            {
                return mEdu_degree_year_passing;
            }
            set
            {
                mEdu_degree_year_passing = value;
            }
        }

        /// <summary>
        /// Gets or sets Edu_degree_course_duration
        /// <summary>
        private object mEdu_degree_course_duration;
        public object Edu_degree_course_duration
        {
            get
            {
                return mEdu_degree_course_duration;
            }
            set
            {
                mEdu_degree_course_duration = value;
            }
        }

        /// <summary>
        /// Gets or sets Edu_degree_type_course
        /// <summary>
        private object mEdu_degree_type_course;
        public object Edu_degree_type_course
        {
            get
            {
                return mEdu_degree_type_course;
            }
            set
            {
                mEdu_degree_type_course = value;
            }
        }

        /// <summary>
        /// Gets or sets Edu_degree_grade
        /// <summary>
        private object mEdu_degree_grade;
        public object Edu_degree_grade
        {
            get
            {
                return mEdu_degree_grade;
            }
            set
            {
                mEdu_degree_grade = value;
            }
        }

        /// <summary>
        /// Gets or sets Edu_degree_percent
        /// <summary>
        private object mEdu_degree_percent;
        public object Edu_degree_percent
        {
            get
            {
                return mEdu_degree_percent;
            }
            set
            {
                mEdu_degree_percent = value;
            }
        }

        /// <summary>
        /// Gets or sets Edu_post_graduation_institute
        /// <summary>
        private object mEdu_post_graduation_institute;
        public object Edu_post_graduation_institute
        {
            get
            {
                return mEdu_post_graduation_institute;
            }
            set
            {
                mEdu_post_graduation_institute = value;
            }
        }

        /// <summary>
        /// Gets or sets Edu_post_graduation_degree
        /// <summary>
        private object mEdu_post_graduation_degree;
        public object Edu_post_graduation_degree
        {
            get
            {
                return mEdu_post_graduation_degree;
            }
            set
            {
                mEdu_post_graduation_degree = value;
            }
        }

        /// <summary>
        /// Gets or sets Edu_post_graduation_specialization
        /// <summary>
        private object mEdu_post_graduation_specialization;
        public object Edu_post_graduation_specialization
        {
            get
            {
                return mEdu_post_graduation_specialization;
            }
            set
            {
                mEdu_post_graduation_specialization = value;
            }
        }

        /// <summary>
        /// Gets or sets Edu_post_graduation_year_passing
        /// <summary>
        private object mEdu_post_graduation_year_passing;
        public object Edu_post_graduation_year_passing
        {
            get
            {
                return mEdu_post_graduation_year_passing;
            }
            set
            {
                mEdu_post_graduation_year_passing = value;
            }
        }

        /// <summary>
        /// Gets or sets Edu_post_graduation_course_duration
        /// <summary>
        private object mEdu_post_graduation_course_duration;
        public object Edu_post_graduation_course_duration
        {
            get
            {
                return mEdu_post_graduation_course_duration;
            }
            set
            {
                mEdu_post_graduation_course_duration = value;
            }
        }

        /// <summary>
        /// Gets or sets Edu_post_graduation_type_course
        /// <summary>
        private object mEdu_post_graduation_type_course;
        public object Edu_post_graduation_type_course
        {
            get
            {
                return mEdu_post_graduation_type_course;
            }
            set
            {
                mEdu_post_graduation_type_course = value;
            }
        }

        /// <summary>
        /// Gets or sets Edu_post_graduation_grade
        /// <summary>
        private object mEdu_post_graduation_grade;
        public object Edu_post_graduation_grade
        {
            get
            {
                return mEdu_post_graduation_grade;
            }
            set
            {
                mEdu_post_graduation_grade = value;
            }
        }

        /// <summary>
        /// Gets or sets Edu_post_graduation_percent
        /// <summary>
        private object mEdu_post_graduation_percent;
        public object Edu_post_graduation_percent
        {
            get
            {
                return mEdu_post_graduation_percent;
            }
            set
            {
                mEdu_post_graduation_percent = value;
            }
        }

        /// <summary>
        /// Gets or sets Edu_any_other
        /// <summary>
        private object mEdu_any_other;
        public object Edu_any_other
        {
            get
            {
                return mEdu_any_other;
            }
            set
            {
                mEdu_any_other = value;
            }
        }

        /// <summary>
        /// Gets or sets Edu_any_other_institute
        /// <summary>
        private object mEdu_any_other_institute;
        public object Edu_any_other_institute
        {
            get
            {
                return mEdu_any_other_institute;
            }
            set
            {
                mEdu_any_other_institute = value;
            }
        }

        /// <summary>
        /// Gets or sets Edu_any_other_degree
        /// <summary>
        private object mEdu_any_other_degree;
        public object Edu_any_other_degree
        {
            get
            {
                return mEdu_any_other_degree;
            }
            set
            {
                mEdu_any_other_degree = value;
            }
        }

        /// <summary>
        /// Gets or sets Edu_any_other_specialization
        /// <summary>
        private object mEdu_any_other_specialization;
        public object Edu_any_other_specialization
        {
            get
            {
                return mEdu_any_other_specialization;
            }
            set
            {
                mEdu_any_other_specialization = value;
            }
        }

        /// <summary>
        /// Gets or sets Edu_any_other_year_passing
        /// <summary>
        private object mEdu_any_other_year_passing;
        public object Edu_any_other_year_passing
        {
            get
            {
                return mEdu_any_other_year_passing;
            }
            set
            {
                mEdu_any_other_year_passing = value;
            }
        }

        /// <summary>
        /// Gets or sets Edu_any_other_course_duration
        /// <summary>
        private object mEdu_any_other_course_duration;
        public object Edu_any_other_course_duration
        {
            get
            {
                return mEdu_any_other_course_duration;
            }
            set
            {
                mEdu_any_other_course_duration = value;
            }
        }

        /// <summary>
        /// Gets or sets Edu_any_other_type_course
        /// <summary>
        private object mEdu_any_other_type_course;
        public object Edu_any_other_type_course
        {
            get
            {
                return mEdu_any_other_type_course;
            }
            set
            {
                mEdu_any_other_type_course = value;
            }
        }

        /// <summary>
        /// Gets or sets Edu_any_other_grade
        /// <summary>
        private object mEdu_any_other_grade;
        public object Edu_any_other_grade
        {
            get
            {
                return mEdu_any_other_grade;
            }
            set
            {
                mEdu_any_other_grade = value;
            }
        }

        /// <summary>
        /// Gets or sets Edu_any_other_percent
        /// <summary>
        private object mEdu_any_other_percent;
        public object Edu_any_other_percent
        {
            get
            {
                return mEdu_any_other_percent;
            }
            set
            {
                mEdu_any_other_percent = value;
            }
        }

        /// <summary>
        /// Gets or sets Edu_other_info
        /// <summary>
        private object mEdu_other_info;
        public object Edu_other_info
        {
            get
            {
                return mEdu_other_info;
            }
            set
            {
                mEdu_other_info = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_company_name1
        /// <summary>
        private object mWork_company_name1;
        public object Work_company_name1
        {
            get
            {
                return mWork_company_name1;
            }
            set
            {
                mWork_company_name1 = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_type_company1
        /// <summary>
        private object mWork_type_company1;
        public object Work_type_company1
        {
            get
            {
                return mWork_type_company1;
            }
            set
            {
                mWork_type_company1 = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_salary_payscale1
        /// <summary>
        private object mWork_salary_payscale1;
        public object Work_salary_payscale1
        {
            get
            {
                return mWork_salary_payscale1;
            }
            set
            {
                mWork_salary_payscale1 = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_designation1
        /// <summary>
        private object mWork_designation1;
        public object Work_designation1
        {
            get
            {
                return mWork_designation1;
            }
            set
            {
                mWork_designation1 = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_duraton_from1
        /// <summary>
        private object mWork_duraton_from1;
        public object Work_duraton_from1
        {
            get
            {
                return mWork_duraton_from1;
            }
            set
            {
                mWork_duraton_from1 = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_duraton_to1
        /// <summary>
        private object mWork_duraton_to1;
        public object Work_duraton_to1
        {
            get
            {
                return mWork_duraton_to1;
            }
            set
            {
                mWork_duraton_to1 = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_job_profile1
        /// <summary>
        private object mWork_job_profile1;
        public object Work_job_profile1
        {
            get
            {
                return mWork_job_profile1;
            }
            set
            {
                mWork_job_profile1 = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_company_name2
        /// <summary>
        private object mWork_company_name2;
        public object Work_company_name2
        {
            get
            {
                return mWork_company_name2;
            }
            set
            {
                mWork_company_name2 = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_type_company2
        /// <summary>
        private object mWork_type_company2;
        public object Work_type_company2
        {
            get
            {
                return mWork_type_company2;
            }
            set
            {
                mWork_type_company2 = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_salary_payscale2
        /// <summary>
        private object mWork_salary_payscale2;
        public object Work_salary_payscale2
        {
            get
            {
                return mWork_salary_payscale2;
            }
            set
            {
                mWork_salary_payscale2 = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_designation2
        /// <summary>
        private object mWork_designation2;
        public object Work_designation2
        {
            get
            {
                return mWork_designation2;
            }
            set
            {
                mWork_designation2 = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_duraton_from2
        /// <summary>
        private object mWork_duraton_from2;
        public object Work_duraton_from2
        {
            get
            {
                return mWork_duraton_from2;
            }
            set
            {
                mWork_duraton_from2 = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_duraton_to2
        /// <summary>
        private object mWork_duraton_to2;
        public object Work_duraton_to2
        {
            get
            {
                return mWork_duraton_to2;
            }
            set
            {
                mWork_duraton_to2 = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_job_profile2
        /// <summary>
        private object mWork_job_profile2;
        public object Work_job_profile2
        {
            get
            {
                return mWork_job_profile2;
            }
            set
            {
                mWork_job_profile2 = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_company_name3
        /// <summary>
        private object mWork_company_name3;
        public object Work_company_name3
        {
            get
            {
                return mWork_company_name3;
            }
            set
            {
                mWork_company_name3 = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_type_company3
        /// <summary>
        private object mWork_type_company3;
        public object Work_type_company3
        {
            get
            {
                return mWork_type_company3;
            }
            set
            {
                mWork_type_company3 = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_salary_payscale3
        /// <summary>
        private object mWork_salary_payscale3;
        public object Work_salary_payscale3
        {
            get
            {
                return mWork_salary_payscale3;
            }
            set
            {
                mWork_salary_payscale3 = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_designation3
        /// <summary>
        private object mWork_designation3;
        public object Work_designation3
        {
            get
            {
                return mWork_designation3;
            }
            set
            {
                mWork_designation3 = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_duraton_from3
        /// <summary>
        private object mWork_duraton_from3;
        public object Work_duraton_from3
        {
            get
            {
                return mWork_duraton_from3;
            }
            set
            {
                mWork_duraton_from3 = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_duraton_to3
        /// <summary>
        private object mWork_duraton_to3;
        public object Work_duraton_to3
        {
            get
            {
                return mWork_duraton_to3;
            }
            set
            {
                mWork_duraton_to3 = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_job_profile3
        /// <summary>
        private object mWork_job_profile3;
        public object Work_job_profile3
        {
            get
            {
                return mWork_job_profile3;
            }
            set
            {
                mWork_job_profile3 = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_company_name4
        /// <summary>
        private object mWork_company_name4;
        public object Work_company_name4
        {
            get
            {
                return mWork_company_name4;
            }
            set
            {
                mWork_company_name4 = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_type_company4
        /// <summary>
        private object mWork_type_company4;
        public object Work_type_company4
        {
            get
            {
                return mWork_type_company4;
            }
            set
            {
                mWork_type_company4 = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_salary_payscale4
        /// <summary>
        private object mWork_salary_payscale4;
        public object Work_salary_payscale4
        {
            get
            {
                return mWork_salary_payscale4;
            }
            set
            {
                mWork_salary_payscale4 = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_designation4
        /// <summary>
        private object mWork_designation4;
        public object Work_designation4
        {
            get
            {
                return mWork_designation4;
            }
            set
            {
                mWork_designation4 = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_duraton_from4
        /// <summary>
        private object mWork_duraton_from4;
        public object Work_duraton_from4
        {
            get
            {
                return mWork_duraton_from4;
            }
            set
            {
                mWork_duraton_from4 = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_duraton_to4
        /// <summary>
        private object mWork_duraton_to4;
        public object Work_duraton_to4
        {
            get
            {
                return mWork_duraton_to4;
            }
            set
            {
                mWork_duraton_to4 = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_job_profile4
        /// <summary>
        private object mWork_job_profile4;
        public object Work_job_profile4
        {
            get
            {
                return mWork_job_profile4;
            }
            set
            {
                mWork_job_profile4 = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_company_name5
        /// <summary>
        private object mWork_company_name5;
        public object Work_company_name5
        {
            get
            {
                return mWork_company_name5;
            }
            set
            {
                mWork_company_name5 = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_type_company5
        /// <summary>
        private object mWork_type_company5;
        public object Work_type_company5
        {
            get
            {
                return mWork_type_company5;
            }
            set
            {
                mWork_type_company5 = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_salary_payscale5
        /// <summary>
        private object mWork_salary_payscale5;
        public object Work_salary_payscale5
        {
            get
            {
                return mWork_salary_payscale5;
            }
            set
            {
                mWork_salary_payscale5 = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_designation5
        /// <summary>
        private object mWork_designation5;
        public object Work_designation5
        {
            get
            {
                return mWork_designation5;
            }
            set
            {
                mWork_designation5 = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_duraton_from5
        /// <summary>
        private object mWork_duraton_from5;
        public object Work_duraton_from5
        {
            get
            {
                return mWork_duraton_from5;
            }
            set
            {
                mWork_duraton_from5 = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_duraton_to5
        /// <summary>
        private object mWork_duraton_to5;
        public object Work_duraton_to5
        {
            get
            {
                return mWork_duraton_to5;
            }
            set
            {
                mWork_duraton_to5 = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_job_profile5
        /// <summary>
        private object mWork_job_profile5;
        public object Work_job_profile5
        {
            get
            {
                return mWork_job_profile5;
            }
            set
            {
                mWork_job_profile5 = value;
            }
        }

        /// <summary>
        /// Gets or sets Work_other_info
        /// <summary>
        private object mWork_other_info;
        public object Work_other_info
        {
            get
            {
                return mWork_other_info;
            }
            set
            {
                mWork_other_info = value;
            }
        }

        /// <summary>
        /// Gets or sets Bank_name
        /// <summary>
        private object mBank_name;
        public object Bank_name
        {
            get
            {
                return mBank_name;
            }
            set
            {
                mBank_name = value;
            }
        }

        /// <summary>
        /// Gets or sets Bank_branch_name
        /// <summary>
        private object mBank_branch_name;
        public object Bank_branch_name
        {
            get
            {
                return mBank_branch_name;
            }
            set
            {
                mBank_branch_name = value;
            }
        }

        /// <summary>
        /// Gets or sets DD_number
        /// <summary>
        private object mDD_number;
        public object DD_number
        {
            get
            {
                return mDD_number;
            }
            set
            {
                mDD_number = value;
            }
        }

        /// <summary>
        /// Gets or sets DD_date
        /// <summary>
        private object mDD_date;
        public object DD_date
        {
            get
            {
                return mDD_date;
            }
            set
            {
                mDD_date = value;
            }
        }

        /// <summary>
        /// Gets or sets DD_amount
        /// <summary>
        private object mDD_amount;
        public object DD_amount
        {
            get
            {
                return mDD_amount;
            }
            set
            {
                mDD_amount = value;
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
        /// Gets or sets Apply_sts
        /// <summary>
        private object mApply_sts;
        public object Apply_sts
        {
            get
            {
                return mApply_sts;
            }
            set
            {
                mApply_sts = value;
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

        /// <summary>
        /// Gets or sets result for insert or update records to database.
        /// <summary>
        private int msuccess1;
        public int Success1
        {
            get
            {
                return msuccess1;
            }
            set
            {
                msuccess1 = value;
            }
        }

        /// <summary>
        /// Gets or sets result for insert or update records to database.
        /// <summary>
        private int mRef;
        public int Ref
        {
            get
            {
                return mRef;
            }
            set
            {
                mRef = value;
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
        /// Gets or sets Candidate_full_name
        /// <summary>
        private object mPhoto;
        public object Photo
        {
            get
            {
                return mPhoto;
            }
            set
            {
                mPhoto = value;
            }
        }


        private object mExserviceman_exprience;
        public object Exserviceman_exprience
        {
            get
            {
                return mExserviceman_exprience;
            }
            set
            {
                mExserviceman_exprience = value;
            }
        }

        private object mMDL_empid;
        public object MDL_empid
        {
            get
            {
                return mMDL_empid;
            }
            set
            {
                mMDL_empid = value;
            }
        }


        /// <summary>
        /// Gets or sets tbl_job_apply table
        /// <summary>
        private DataSet mdstbl_job_apply;
        public DataSet Dstbl_job_apply
        {
            get
            {
                return mdstbl_job_apply;
            }
            set
            {
                mdstbl_job_apply = value;
            }
        }

        /// <summary>
        /// Retrives data from database
        /// <summary>
        public void Searchtbl_job_apply()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "uspSearchtbl_job_apply";
                Dstbl_job_apply = db.GetRecords();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        /// <summary>
        /// Retrives data from database
        /// <summary>
        public void Searchtbl_job_applyByID()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "dbo_mdl.uspGetJobApplicationDetailsOnId";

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

                Dstbl_job_apply = db.GetRecords();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public void Searchtbl_job_apply_previewByID()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "dbo_mdl.[uspGetJobApplicationDetailspreviewOnId]";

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

                Dstbl_job_apply = db.GetRecords();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }



        /// <summary>
        /// Retrieves data from database
        /// <summary>
        public void Searchtbl_job_applyByRefID()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "dbo_mdl.uspGetJobApplicationDetailsOnRefId";

                string[] parameterNames = new string[2];
                parameterNames[0] = Job_apply_idName;
                parameterNames[1] = Candidate_DOBName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[2];
                parameterTypes[0] = Job_apply_idType;
                parameterTypes[1] = Candidate_DOBType;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[2];
                parameterDirections[0] = ParameterDirection.Input;
                parameterDirections[1] = ParameterDirection.Input;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[2];
                parameterValues[0] = objDal.Sanitize_text(Job_apply_id);
                parameterValues[1] = objDal.Sanitize_text(Candidate_DOB);
                db.ParameterValues = parameterValues;

                Dstbl_job_apply = db.GetRecords();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        /// <summary>
        /// Inserts data to database
        /// <summary>
        public void Inserttbl_job_apply()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[uspInserttbl_job_apply]";

                string[] parameterNames = new string[150];
                parameterNames[0] = Job_idName;
                parameterNames[1] = Job_apply_idName;
                parameterNames[2] = Candidate_salutationName;
                parameterNames[3] = Candidate_full_nameName;
                parameterNames[4] = Father_salutationName;
                parameterNames[5] = Father_full_nameName;
                parameterNames[6] = Candidate_genderName;
                parameterNames[7] = Candidate_marital_statusName;
                parameterNames[8] = Husband_salutationName;
                parameterNames[9] = Candidate_husband_NameName;
                parameterNames[10] = Candidate_nationalityName;
                parameterNames[11] = State_of_domicileName;
                parameterNames[12] = Employment_exchane_noName;
                parameterNames[13] = Candidate_DOBName;
                parameterNames[14] = Age_as_onName;
                parameterNames[15] = Candidate_religionName;
                parameterNames[16] = Candidate_categoryName;
                parameterNames[17] = Physical_disability_ohName;
                parameterNames[18] = Physical_disability_hhName;
                parameterNames[19] = Physical_disability_vhName;
                parameterNames[20] = Physical_disability_percentName;
                parameterNames[21] = Ex_servicemanName;
                parameterNames[22] = Employee_of_mdlName;
                parameterNames[23] = Age_relaxation_soughtName;
                parameterNames[24] = Com_correspond_addressName;
                parameterNames[25] = Com_cityName;
                parameterNames[26] = Com_stateName;
                parameterNames[27] = Com_pin_codeName;
                parameterNames[28] = Com_contact_noName;
                parameterNames[29] = Com_office_noName;
                parameterNames[30] = Com_mobile_noName;
                parameterNames[31] = Com_near_railway_stationName;
                parameterNames[32] = Com_emailName;
                parameterNames[33] = Com_alternate_emailName;
                parameterNames[34] = Edu_ssc_instituteName;
                parameterNames[35] = Edu_ssc_degreeName;
                parameterNames[36] = Edu_ssc_specializationName;
                parameterNames[37] = Edu_ssc_year_passingName;
                parameterNames[38] = Edu_ssc_course_durationName;
                parameterNames[39] = Edu_ssc_type_courseName;
                parameterNames[40] = Edu_ssc_gradeName;
                parameterNames[41] = Edu_ssc_percentName;
                parameterNames[42] = Edu_hsc_instituteName;
                parameterNames[43] = Edu_hsc_degreeName;
                parameterNames[44] = Edu_hsc_specializationName;
                parameterNames[45] = Edu_hsc_year_passingName;
                parameterNames[46] = Edu_hsc_course_durationName;
                parameterNames[47] = Edu_hsc_type_courseName;
                parameterNames[48] = Edu_hsc_gradeName;
                parameterNames[49] = Edu_hsc_percentName;
                parameterNames[50] = Edu_degree_instituteName;
                parameterNames[51] = Edu_degree_degreeName;
                parameterNames[52] = Edu_degree_specializationName;
                parameterNames[53] = Edu_degree_year_passingName;
                parameterNames[54] = Edu_degree_course_durationName;
                parameterNames[55] = Edu_degree_type_courseName;
                parameterNames[56] = Edu_degree_gradeName;
                parameterNames[57] = Edu_degree_percentName;
                parameterNames[58] = Edu_post_graduation_instituteName;
                parameterNames[59] = Edu_post_graduation_degreeName;
                parameterNames[60] = Edu_post_graduation_specializationName;
                parameterNames[61] = Edu_post_graduation_year_passingName;
                parameterNames[62] = Edu_post_graduation_course_durationName;
                parameterNames[63] = Edu_post_graduation_type_courseName;
                parameterNames[64] = Edu_post_graduation_gradeName;
                parameterNames[65] = Edu_post_graduation_percentName;
                parameterNames[66] = Edu_any_otherName;
                parameterNames[67] = Edu_any_other_instituteName;
                parameterNames[68] = Edu_any_other_degreeName;
                parameterNames[69] = Edu_any_other_specializationName;
                parameterNames[70] = Edu_any_other_year_passingName;
                parameterNames[71] = Edu_any_other_course_durationName;
                parameterNames[72] = Edu_any_other_type_courseName;
                parameterNames[73] = Edu_any_other_gradeName;
                parameterNames[74] = Edu_any_other_percentName;
                parameterNames[75] = Edu_other_infoName;
                parameterNames[76] = Work_company_name1Name;
                parameterNames[77] = Work_type_company1Name;
                parameterNames[78] = Work_salary_payscale1Name;
                parameterNames[79] = Work_designation1Name;
                parameterNames[80] = Work_duraton_from1Name;
                parameterNames[81] = Work_duraton_to1Name;
                parameterNames[82] = Work_job_profile1Name;
                parameterNames[83] = Work_company_name2Name;
                parameterNames[84] = Work_type_company2Name;
                parameterNames[85] = Work_salary_payscale2Name;
                parameterNames[86] = Work_designation2Name;
                parameterNames[87] = Work_duraton_from2Name;
                parameterNames[88] = Work_duraton_to2Name;
                parameterNames[89] = Work_job_profile2Name;
                parameterNames[90] = Work_company_name3Name;
                parameterNames[91] = Work_type_company3Name;
                parameterNames[92] = Work_salary_payscale3Name;
                parameterNames[93] = Work_designation3Name;
                parameterNames[94] = Work_duraton_from3Name;
                parameterNames[95] = Work_duraton_to3Name;
                parameterNames[96] = Work_job_profile3Name;
                parameterNames[97] = Work_company_name4Name;
                parameterNames[98] = Work_type_company4Name;
                parameterNames[99] = Work_salary_payscale4Name;
                parameterNames[100] = Work_designation4Name;
                parameterNames[101] = Work_duraton_from4Name;
                parameterNames[102] = Work_duraton_to4Name;
                parameterNames[103] = Work_job_profile4Name;
                parameterNames[104] = Work_company_name5Name;
                parameterNames[105] = Work_type_company5Name;
                parameterNames[106] = Work_salary_payscale5Name;
                parameterNames[107] = Work_designation5Name;
                parameterNames[108] = Work_duraton_from5Name;
                parameterNames[109] = Work_duraton_to5Name;
                parameterNames[110] = Work_job_profile5Name;
                parameterNames[111] = Work_other_infoName;
                parameterNames[112] = Bank_nameName;
                parameterNames[113] = Bank_branch_nameName;
                parameterNames[114] = DD_numberName;
                parameterNames[115] = DD_dateName;
                parameterNames[116] = DD_amountName;
                parameterNames[117] = Added_byName;
                parameterNames[118] = Add_ipName;
                parameterNames[119] = successName;
                parameterNames[120] = PhotoName;
                parameterNames[121] = Turnover_company1Name;
                parameterNames[122] = Turnover_company2Name;
                parameterNames[123] = Turnover_company3Name;
                parameterNames[124] = Turnover_company4Name;
                parameterNames[125] = Turnover_company5Name;
                parameterNames[126] = Exserviceman_exprienceName;
                parameterNames[127] = Can_signatureName;
                parameterNames[128] = Current_companyName;
                parameterNames[129] = Gate_reg_noName;
                parameterNames[130] = Prev_job_apply_idName;
                parameterNames[131] = Prev_job_titleName;
                parameterNames[132] = success1Name;
                parameterNames[133] = MDL_empidName;
                //New Parameter
                parameterNames[134] = Work_company_name6Name;
                parameterNames[135] = Work_type_company6Name;
                parameterNames[136] = Work_salary_payscale6Name;
                parameterNames[137] = Work_designation6Name;
                parameterNames[138] = Work_duraton_from6Name;
                parameterNames[139] = Work_duraton_to6Name;
                parameterNames[140] = Work_job_profile6Name;
                parameterNames[141] = Turnover_company6Name;
                parameterNames[142] = Work_company_name7Name;
                parameterNames[143] = Work_type_company7Name;
                parameterNames[144] = Work_salary_payscale7Name;
                parameterNames[145] = Work_designation7Name;
                parameterNames[146] = Work_duraton_from7Name;
                parameterNames[147] = Work_duraton_to7Name;
                parameterNames[148] = Work_job_profile7Name;
                parameterNames[149] = Turnover_company7Name;

                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[150];
                parameterTypes[0] = Job_idType;
                parameterTypes[1] = Job_apply_idType;
                parameterTypes[2] = Candidate_salutationType;
                parameterTypes[3] = Candidate_full_nameType;
                parameterTypes[4] = Father_salutationType;
                parameterTypes[5] = Father_full_nameType;
                parameterTypes[6] = Candidate_genderType;
                parameterTypes[7] = Candidate_marital_statusType;
                parameterTypes[8] = Husband_salutationType;
                parameterTypes[9] = Candidate_husband_NameType;
                parameterTypes[10] = Candidate_nationalityType;
                parameterTypes[11] = State_of_domicileType;
                parameterTypes[12] = Employment_exchane_noType;
                parameterTypes[13] = Candidate_DOBType;
                parameterTypes[14] = Age_as_onType;
                parameterTypes[15] = Candidate_religionType;
                parameterTypes[16] = Candidate_categoryType;
                parameterTypes[17] = Physical_disability_ohType;
                parameterTypes[18] = Physical_disability_hhType;
                parameterTypes[19] = Physical_disability_vhType;
                parameterTypes[20] = Physical_disability_percentType;
                parameterTypes[21] = Ex_servicemanType;
                parameterTypes[22] = Employee_of_mdlType;
                parameterTypes[23] = Age_relaxation_soughtType;
                parameterTypes[24] = Com_correspond_addressType;
                parameterTypes[25] = Com_cityType;
                parameterTypes[26] = Com_stateType;
                parameterTypes[27] = Com_pin_codeType;
                parameterTypes[28] = Com_contact_noType;
                parameterTypes[29] = Com_office_noType;
                parameterTypes[30] = Com_mobile_noType;
                parameterTypes[31] = Com_near_railway_stationType;
                parameterTypes[32] = Com_emailType;
                parameterTypes[33] = Com_alternate_emailType;
                parameterTypes[34] = Edu_ssc_instituteType;
                parameterTypes[35] = Edu_ssc_degreeType;
                parameterTypes[36] = Edu_ssc_specializationType;
                parameterTypes[37] = Edu_ssc_year_passingType;
                parameterTypes[38] = Edu_ssc_course_durationType;
                parameterTypes[39] = Edu_ssc_type_courseType;
                parameterTypes[40] = Edu_ssc_gradeType;
                parameterTypes[41] = Edu_ssc_percentType;
                parameterTypes[42] = Edu_hsc_instituteType;
                parameterTypes[43] = Edu_hsc_degreeType;
                parameterTypes[44] = Edu_hsc_specializationType;
                parameterTypes[45] = Edu_hsc_year_passingType;
                parameterTypes[46] = Edu_hsc_course_durationType;
                parameterTypes[47] = Edu_hsc_type_courseType;
                parameterTypes[48] = Edu_hsc_gradeType;
                parameterTypes[49] = Edu_hsc_percentType;
                parameterTypes[50] = Edu_degree_instituteType;
                parameterTypes[51] = Edu_degree_degreeType;
                parameterTypes[52] = Edu_degree_specializationType;
                parameterTypes[53] = Edu_degree_year_passingType;
                parameterTypes[54] = Edu_degree_course_durationType;
                parameterTypes[55] = Edu_degree_type_courseType;
                parameterTypes[56] = Edu_degree_gradeType;
                parameterTypes[57] = Edu_degree_percentType;
                parameterTypes[58] = Edu_post_graduation_instituteType;
                parameterTypes[59] = Edu_post_graduation_degreeType;
                parameterTypes[60] = Edu_post_graduation_specializationType;
                parameterTypes[61] = Edu_post_graduation_year_passingType;
                parameterTypes[62] = Edu_post_graduation_course_durationType;
                parameterTypes[63] = Edu_post_graduation_type_courseType;
                parameterTypes[64] = Edu_post_graduation_gradeType;
                parameterTypes[65] = Edu_post_graduation_percentType;
                parameterTypes[66] = Edu_any_otherType;
                parameterTypes[67] = Edu_any_other_instituteType;
                parameterTypes[68] = Edu_any_other_degreeType;
                parameterTypes[69] = Edu_any_other_specializationType;
                parameterTypes[70] = Edu_any_other_year_passingType;
                parameterTypes[71] = Edu_any_other_course_durationType;
                parameterTypes[72] = Edu_any_other_type_courseType;
                parameterTypes[73] = Edu_any_other_gradeType;
                parameterTypes[74] = Edu_any_other_percentType;
                parameterTypes[75] = Edu_other_infoType;
                parameterTypes[76] = Work_company_name1Type;
                parameterTypes[77] = Work_type_company1Type;
                parameterTypes[78] = Work_salary_payscale1Type;
                parameterTypes[79] = Work_designation1Type;
                parameterTypes[80] = Work_duraton_from1Type;
                parameterTypes[81] = Work_duraton_to1Type;
                parameterTypes[82] = Work_job_profile1Type;
                parameterTypes[83] = Work_company_name2Type;
                parameterTypes[84] = Work_type_company2Type;
                parameterTypes[85] = Work_salary_payscale2Type;
                parameterTypes[86] = Work_designation2Type;
                parameterTypes[87] = Work_duraton_from2Type;
                parameterTypes[88] = Work_duraton_to2Type;
                parameterTypes[89] = Work_job_profile2Type;
                parameterTypes[90] = Work_company_name3Type;
                parameterTypes[91] = Work_type_company3Type;
                parameterTypes[92] = Work_salary_payscale3Type;
                parameterTypes[93] = Work_designation3Type;
                parameterTypes[94] = Work_duraton_from3Type;
                parameterTypes[95] = Work_duraton_to3Type;
                parameterTypes[96] = Work_job_profile3Type;
                parameterTypes[97] = Work_company_name4Type;
                parameterTypes[98] = Work_type_company4Type;
                parameterTypes[99] = Work_salary_payscale4Type;
                parameterTypes[100] = Work_designation4Type;
                parameterTypes[101] = Work_duraton_from4Type;
                parameterTypes[102] = Work_duraton_to4Type;
                parameterTypes[103] = Work_job_profile4Type;
                parameterTypes[104] = Work_company_name5Type;
                parameterTypes[105] = Work_type_company5Type;
                parameterTypes[106] = Work_salary_payscale5Type;
                parameterTypes[107] = Work_designation5Type;
                parameterTypes[108] = Work_duraton_from5Type;
                parameterTypes[109] = Work_duraton_to5Type;
                parameterTypes[110] = Work_job_profile5Type;
                parameterTypes[111] = Work_other_infoType;
                parameterTypes[112] = Bank_nameType;
                parameterTypes[113] = Bank_branch_nameType;
                parameterTypes[114] = DD_numberType;
                parameterTypes[115] = DD_dateType;
                parameterTypes[116] = DD_amountType;
                parameterTypes[117] = Added_byType;
                parameterTypes[118] = Add_ipType;
                parameterTypes[119] = successType;
                parameterTypes[120] = PhotoType;
                parameterTypes[121] = Turnover_company1Type;
                parameterTypes[122] = Turnover_company2Type;
                parameterTypes[123] = Turnover_company3Type;
                parameterTypes[124] = Turnover_company4Type;
                parameterTypes[125] = Turnover_company5Type;
                parameterTypes[126] = Exserviceman_exprienceType;
                parameterTypes[127] = Can_signatureType;
                parameterTypes[128] = Current_companyType;
                parameterTypes[129] = Gate_reg_notype;
                parameterTypes[130] = Prev_job_apply_idtype;
                parameterTypes[131] = Prev_job_titletype;
                parameterTypes[132] = success1Type;
                parameterTypes[133] = MDL_empidType;
                //New Parameter
                parameterTypes[134] = Work_company_name6Type;
                parameterTypes[135] = Work_type_company6Type;
                parameterTypes[136] = Work_salary_payscale6Type;
                parameterTypes[137] = Work_designation6Type;
                parameterTypes[138] = Work_duraton_from6Type;
                parameterTypes[139] = Work_duraton_to6Type;
                parameterTypes[140] = Work_job_profile6Type;
                parameterTypes[141] = Turnover_company6Type;
                parameterTypes[142] = Work_company_name7Type;
                parameterTypes[143] = Work_type_company7Type;
                parameterTypes[144] = Work_salary_payscale7Type;
                parameterTypes[145] = Work_designation7Type;
                parameterTypes[146] = Work_duraton_from7Type;
                parameterTypes[147] = Work_duraton_to7Type;
                parameterTypes[148] = Work_job_profile7Type;
                parameterTypes[149] = Turnover_company7Type;

                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[150];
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
                parameterDirections[55] = ParameterDirection.Input;
                parameterDirections[56] = ParameterDirection.Input;
                parameterDirections[57] = ParameterDirection.Input;
                parameterDirections[58] = ParameterDirection.Input;
                parameterDirections[59] = ParameterDirection.Input;
                parameterDirections[60] = ParameterDirection.Input;
                parameterDirections[61] = ParameterDirection.Input;
                parameterDirections[62] = ParameterDirection.Input;
                parameterDirections[63] = ParameterDirection.Input;
                parameterDirections[64] = ParameterDirection.Input;
                parameterDirections[65] = ParameterDirection.Input;
                parameterDirections[66] = ParameterDirection.Input;
                parameterDirections[67] = ParameterDirection.Input;
                parameterDirections[68] = ParameterDirection.Input;
                parameterDirections[69] = ParameterDirection.Input;
                parameterDirections[70] = ParameterDirection.Input;
                parameterDirections[71] = ParameterDirection.Input;
                parameterDirections[72] = ParameterDirection.Input;
                parameterDirections[73] = ParameterDirection.Input;
                parameterDirections[74] = ParameterDirection.Input;
                parameterDirections[75] = ParameterDirection.Input;
                parameterDirections[76] = ParameterDirection.Input;
                parameterDirections[77] = ParameterDirection.Input;
                parameterDirections[78] = ParameterDirection.Input;
                parameterDirections[79] = ParameterDirection.Input;
                parameterDirections[80] = ParameterDirection.Input;
                parameterDirections[81] = ParameterDirection.Input;
                parameterDirections[82] = ParameterDirection.Input;
                parameterDirections[83] = ParameterDirection.Input;
                parameterDirections[84] = ParameterDirection.Input;
                parameterDirections[85] = ParameterDirection.Input;
                parameterDirections[86] = ParameterDirection.Input;
                parameterDirections[87] = ParameterDirection.Input;
                parameterDirections[88] = ParameterDirection.Input;
                parameterDirections[89] = ParameterDirection.Input;
                parameterDirections[90] = ParameterDirection.Input;
                parameterDirections[91] = ParameterDirection.Input;
                parameterDirections[92] = ParameterDirection.Input;
                parameterDirections[93] = ParameterDirection.Input;
                parameterDirections[94] = ParameterDirection.Input;
                parameterDirections[95] = ParameterDirection.Input;
                parameterDirections[96] = ParameterDirection.Input;
                parameterDirections[97] = ParameterDirection.Input;
                parameterDirections[98] = ParameterDirection.Input;
                parameterDirections[99] = ParameterDirection.Input;
                parameterDirections[100] = ParameterDirection.Input;
                parameterDirections[101] = ParameterDirection.Input;
                parameterDirections[102] = ParameterDirection.Input;
                parameterDirections[103] = ParameterDirection.Input;
                parameterDirections[104] = ParameterDirection.Input;
                parameterDirections[105] = ParameterDirection.Input;
                parameterDirections[106] = ParameterDirection.Input;
                parameterDirections[107] = ParameterDirection.Input;
                parameterDirections[108] = ParameterDirection.Input;
                parameterDirections[109] = ParameterDirection.Input;
                parameterDirections[110] = ParameterDirection.Input;
                parameterDirections[111] = ParameterDirection.Input;
                parameterDirections[112] = ParameterDirection.Input;
                parameterDirections[113] = ParameterDirection.Input;
                parameterDirections[114] = ParameterDirection.Input;
                parameterDirections[115] = ParameterDirection.Input;
                parameterDirections[116] = ParameterDirection.Input;
                parameterDirections[117] = ParameterDirection.Input;
                parameterDirections[118] = ParameterDirection.Input;
                parameterDirections[119] = ParameterDirection.Output;
                parameterDirections[120] = ParameterDirection.Input;
                parameterDirections[121] = ParameterDirection.Input;
                parameterDirections[122] = ParameterDirection.Input;
                parameterDirections[123] = ParameterDirection.Input;
                parameterDirections[124] = ParameterDirection.Input;
                parameterDirections[125] = ParameterDirection.Input;
                parameterDirections[126] = ParameterDirection.Input;
                parameterDirections[127] = ParameterDirection.Input;
                parameterDirections[128] = ParameterDirection.Input;
                parameterDirections[129] = ParameterDirection.Input;
                parameterDirections[130] = ParameterDirection.Input;
                parameterDirections[131] = ParameterDirection.Input;
                parameterDirections[132] = ParameterDirection.Output;
                parameterDirections[133] = ParameterDirection.Input;
                //New Parameter
                parameterDirections[134] = ParameterDirection.Input;
                parameterDirections[135] = ParameterDirection.Input;
                parameterDirections[136] = ParameterDirection.Input;
                parameterDirections[137] = ParameterDirection.Input;
                parameterDirections[138] = ParameterDirection.Input;
                parameterDirections[139] = ParameterDirection.Input;
                parameterDirections[140] = ParameterDirection.Input;
                parameterDirections[141] = ParameterDirection.Input;
                parameterDirections[142] = ParameterDirection.Input;
                parameterDirections[143] = ParameterDirection.Input;
                parameterDirections[144] = ParameterDirection.Input;
                parameterDirections[145] = ParameterDirection.Input;
                parameterDirections[146] = ParameterDirection.Input;
                parameterDirections[147] = ParameterDirection.Input;
                parameterDirections[148] = ParameterDirection.Input;
                parameterDirections[149] = ParameterDirection.Input;

                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[150];
                parameterValues[0] = objDal.Sanitize_text(Job_id);
                parameterValues[1] = objDal.Sanitize_text(Job_apply_id);
                parameterValues[2] = objDal.Sanitize_text(Candidate_salutation);
                parameterValues[3] = objDal.Sanitize_text(Candidate_full_name);
                parameterValues[4] = objDal.Sanitize_text(Father_salutation);
                parameterValues[5] = objDal.Sanitize_text(Father_full_name);
                parameterValues[6] = objDal.Sanitize_text(Candidate_gender);
                parameterValues[7] = objDal.Sanitize_text(Candidate_marital_status);
                parameterValues[8] = objDal.Sanitize_text(Husband_salutation);
                parameterValues[9] = objDal.Sanitize_text(Candidate_husband_Name);
                parameterValues[10] = objDal.Sanitize_text(Candidate_nationality);
                parameterValues[11] = objDal.Sanitize_text(State_of_domicile);
                parameterValues[12] = objDal.Sanitize_text(Employment_exchane_no);
                parameterValues[13] = objDal.Sanitize_text(Candidate_DOB);
                parameterValues[14] = objDal.Sanitize_text(Age_as_on);
                parameterValues[15] = objDal.Sanitize_text(Candidate_religion);
                parameterValues[16] = objDal.Sanitize_text(Candidate_category);
                parameterValues[17] = objDal.Sanitize_text(Physical_disability_oh);
                parameterValues[18] = objDal.Sanitize_text(Physical_disability_hh);
                parameterValues[19] = objDal.Sanitize_text(Physical_disability_vh);
                parameterValues[20] = objDal.Sanitize_text(Physical_disability_percent);
                parameterValues[21] = objDal.Sanitize_text(Ex_serviceman);
                parameterValues[22] = objDal.Sanitize_text(Employee_of_mdl);
                parameterValues[23] = objDal.Sanitize_text(Age_relaxation_sought);
                parameterValues[24] = objDal.Sanitize_text(Com_correspond_address);
                parameterValues[25] = objDal.Sanitize_text(Com_city);
                parameterValues[26] = objDal.Sanitize_text(Com_state);
                parameterValues[27] = objDal.Sanitize_text(Com_pin_code);
                parameterValues[28] = objDal.Sanitize_text(Com_contact_no);
                parameterValues[29] = objDal.Sanitize_text(Com_office_no);
                parameterValues[30] = objDal.Sanitize_text(Com_mobile_no);
                parameterValues[31] = objDal.Sanitize_text(Com_near_railway_station);
                parameterValues[32] = objDal.Sanitize_text(Com_email);
                parameterValues[33] = objDal.Sanitize_text(Com_alternate_email);
                parameterValues[34] = objDal.Sanitize_text(Edu_ssc_institute);
                parameterValues[35] = objDal.Sanitize_text(Edu_ssc_degree);
                parameterValues[36] = objDal.Sanitize_text(Edu_ssc_specialization);
                parameterValues[37] = objDal.Sanitize_text(Edu_ssc_year_passing);
                parameterValues[38] = objDal.Sanitize_text(Edu_ssc_course_duration);
                parameterValues[39] = objDal.Sanitize_text(Edu_ssc_type_course);
                parameterValues[40] = objDal.Sanitize_text(Edu_ssc_grade);
                parameterValues[41] = objDal.Sanitize_text(Edu_ssc_percent);
                parameterValues[42] = objDal.Sanitize_text(Edu_hsc_institute);
                parameterValues[43] = objDal.Sanitize_text(Edu_hsc_degree);
                parameterValues[44] = objDal.Sanitize_text(Edu_hsc_specialization);
                parameterValues[45] = objDal.Sanitize_text(Edu_hsc_year_passing);
                parameterValues[46] = objDal.Sanitize_text(Edu_hsc_course_duration);
                parameterValues[47] = objDal.Sanitize_text(Edu_hsc_type_course);
                parameterValues[48] = objDal.Sanitize_text(Edu_hsc_grade);
                parameterValues[49] = objDal.Sanitize_text(Edu_hsc_percent);
                parameterValues[50] = objDal.Sanitize_text(Edu_degree_institute);
                parameterValues[51] = objDal.Sanitize_text(Edu_degree_degree);
                parameterValues[52] = objDal.Sanitize_text(Edu_degree_specialization);
                parameterValues[53] = objDal.Sanitize_text(Edu_degree_year_passing);
                parameterValues[54] = objDal.Sanitize_text(Edu_degree_course_duration);
                parameterValues[55] = objDal.Sanitize_text(Edu_degree_type_course);
                parameterValues[56] = objDal.Sanitize_text(Edu_degree_grade);
                parameterValues[57] = objDal.Sanitize_text(Edu_degree_percent);
                parameterValues[58] = objDal.Sanitize_text(Edu_post_graduation_institute);
                parameterValues[59] = objDal.Sanitize_text(Edu_post_graduation_degree);
                parameterValues[60] = objDal.Sanitize_text(Edu_post_graduation_specialization);
                parameterValues[61] = objDal.Sanitize_text(Edu_post_graduation_year_passing);
                parameterValues[62] = objDal.Sanitize_text(Edu_post_graduation_course_duration);
                parameterValues[63] = objDal.Sanitize_text(Edu_post_graduation_type_course);
                parameterValues[64] = objDal.Sanitize_text(Edu_post_graduation_grade);
                parameterValues[65] = objDal.Sanitize_text(Edu_post_graduation_percent);
                parameterValues[66] = objDal.Sanitize_text(Edu_any_other);
                parameterValues[67] = objDal.Sanitize_text(Edu_any_other_institute);
                parameterValues[68] = objDal.Sanitize_text(Edu_any_other_degree);
                parameterValues[69] = objDal.Sanitize_text(Edu_any_other_specialization);
                parameterValues[70] = objDal.Sanitize_text(Edu_any_other_year_passing);
                parameterValues[71] = objDal.Sanitize_text(Edu_any_other_course_duration);
                parameterValues[72] = objDal.Sanitize_text(Edu_any_other_type_course);
                parameterValues[73] = objDal.Sanitize_text(Edu_any_other_grade);
                parameterValues[74] = objDal.Sanitize_text(Edu_any_other_percent);
                parameterValues[75] = objDal.Sanitize_text(Edu_other_info);
                parameterValues[76] = objDal.Sanitize_text(Work_company_name1);
                parameterValues[77] = objDal.Sanitize_text(Work_type_company1);
                parameterValues[78] = objDal.Sanitize_text(Work_salary_payscale1);
                parameterValues[79] = objDal.Sanitize_text(Work_designation1);
                parameterValues[80] = objDal.Sanitize_text(Work_duraton_from1);
                parameterValues[81] = objDal.Sanitize_text(Work_duraton_to1);
                parameterValues[82] = objDal.Sanitize_text(Work_job_profile1);
                parameterValues[83] = objDal.Sanitize_text(Work_company_name2);
                parameterValues[84] = objDal.Sanitize_text(Work_type_company2);
                parameterValues[85] = objDal.Sanitize_text(Work_salary_payscale2);
                parameterValues[86] = objDal.Sanitize_text(Work_designation2);
                parameterValues[87] = objDal.Sanitize_text(Work_duraton_from2);
                parameterValues[88] = objDal.Sanitize_text(Work_duraton_to2);
                parameterValues[89] = objDal.Sanitize_text(Work_job_profile2);
                parameterValues[90] = objDal.Sanitize_text(Work_company_name3);
                parameterValues[91] = objDal.Sanitize_text(Work_type_company3);
                parameterValues[92] = objDal.Sanitize_text(Work_salary_payscale3);
                parameterValues[93] = objDal.Sanitize_text(Work_designation3);
                parameterValues[94] = objDal.Sanitize_text(Work_duraton_from3);
                parameterValues[95] = objDal.Sanitize_text(Work_duraton_to3);
                parameterValues[96] = objDal.Sanitize_text(Work_job_profile3);
                parameterValues[97] = objDal.Sanitize_text(Work_company_name4);
                parameterValues[98] = objDal.Sanitize_text(Work_type_company4);
                parameterValues[99] = objDal.Sanitize_text(Work_salary_payscale4);
                parameterValues[100] = objDal.Sanitize_text(Work_designation4);
                parameterValues[101] = objDal.Sanitize_text(Work_duraton_from4);
                parameterValues[102] = objDal.Sanitize_text(Work_duraton_to4);
                parameterValues[103] = objDal.Sanitize_text(Work_job_profile4);
                parameterValues[104] = objDal.Sanitize_text(Work_company_name5);
                parameterValues[105] = objDal.Sanitize_text(Work_type_company5);
                parameterValues[106] = objDal.Sanitize_text(Work_salary_payscale5);
                parameterValues[107] = objDal.Sanitize_text(Work_designation5);
                parameterValues[108] = objDal.Sanitize_text(Work_duraton_from5);
                parameterValues[109] = objDal.Sanitize_text(Work_duraton_to5);
                parameterValues[110] = objDal.Sanitize_text(Work_job_profile5);
                parameterValues[111] = objDal.Sanitize_text(Work_other_info);
                parameterValues[112] = objDal.Sanitize_text(Bank_name);
                parameterValues[113] = objDal.Sanitize_text(Bank_branch_name);
                parameterValues[114] = objDal.Sanitize_text(DD_number);
                parameterValues[115] = objDal.Sanitize_text(DD_date);
                parameterValues[116] = objDal.Sanitize_text(DD_amount);
                parameterValues[117] = objDal.Sanitize_text(Added_by);
                parameterValues[118] = objDal.Sanitize_text(Add_ip);
                parameterValues[119] = DBNull.Value;
                parameterValues[120] = objDal.Sanitize_text(Photo);
                parameterValues[121] = objDal.Sanitize_text(Turnover_company1);
                parameterValues[122] = objDal.Sanitize_text(Turnover_company2);
                parameterValues[123] = objDal.Sanitize_text(Turnover_company3);
                parameterValues[124] = objDal.Sanitize_text(Turnover_company4);
                parameterValues[125] = objDal.Sanitize_text(Turnover_company5);
                parameterValues[126] = objDal.Sanitize_text(Exserviceman_exprience);
                parameterValues[127] = objDal.Sanitize_text(Can_signature);
                parameterValues[128] = objDal.Sanitize_text(Current_company);
                parameterValues[129] = objDal.Sanitize_text(Gate_reg_no);
                parameterValues[130] = objDal.Sanitize_text(Prev_job_apply_id);
                parameterValues[131] = objDal.Sanitize_text(Prev_job_title);
                parameterValues[132] = DBNull.Value;
                parameterValues[133] = objDal.Sanitize_text(MDL_empid);
                //New Parameter
                parameterValues[134] = objDal.Sanitize_text(Work_company_name6);
                parameterValues[135] = objDal.Sanitize_text(Work_type_company6);
                parameterValues[136] = objDal.Sanitize_text(Work_salary_payscale6);
                parameterValues[137] = objDal.Sanitize_text(Work_designation6);
                parameterValues[138] = objDal.Sanitize_text(Work_duraton_from6);
                parameterValues[139] = objDal.Sanitize_text(Work_duraton_to6);
                parameterValues[140] = objDal.Sanitize_text(Work_job_profile6);
                parameterValues[141] = objDal.Sanitize_text(Turnover_company6);
                parameterValues[142] = objDal.Sanitize_text(Work_company_name7);
                parameterValues[143] = objDal.Sanitize_text(Work_type_company7);
                parameterValues[144] = objDal.Sanitize_text(Work_salary_payscale7);
                parameterValues[145] = objDal.Sanitize_text(Work_designation7);
                parameterValues[146] = objDal.Sanitize_text(Work_duraton_from7);
                parameterValues[147] = objDal.Sanitize_text(Work_duraton_to7);
                parameterValues[148] = objDal.Sanitize_text(Work_job_profile7);
                parameterValues[149] = objDal.Sanitize_text(Turnover_company7);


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
        public void Updatetbl_job_apply()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[uspUpdatetbl_job_apply]";

                string[] parameterNames = new string[135];
                parameterNames[0] = IdName;
                parameterNames[1] = Job_idName;
                parameterNames[2] = Job_apply_idName;
                parameterNames[3] = Candidate_salutationName;
                parameterNames[4] = Candidate_full_nameName;
                parameterNames[5] = Father_salutationName;
                parameterNames[6] = Father_full_nameName;
                parameterNames[7] = Candidate_genderName;
                parameterNames[8] = Candidate_marital_statusName;
                parameterNames[9] = Husband_salutationName;
                parameterNames[10] = Candidate_husband_NameName;
                parameterNames[11] = Candidate_nationalityName;
                parameterNames[12] = State_of_domicileName;
                parameterNames[13] = Employment_exchane_noName;
                parameterNames[14] = Candidate_DOBName;
                parameterNames[15] = Age_as_onName;
                parameterNames[16] = Candidate_religionName;
                parameterNames[17] = Candidate_categoryName;
                parameterNames[18] = Physical_disability_ohName;
                parameterNames[19] = Physical_disability_hhName;
                parameterNames[20] = Physical_disability_vhName;
                parameterNames[21] = Physical_disability_percentName;
                parameterNames[22] = Ex_servicemanName;
                parameterNames[23] = Employee_of_mdlName;
                parameterNames[24] = Age_relaxation_soughtName;
                parameterNames[25] = Com_correspond_addressName;
                parameterNames[26] = Com_cityName;
                parameterNames[27] = Com_stateName;
                parameterNames[28] = Com_pin_codeName;
                parameterNames[29] = Com_contact_noName;
                parameterNames[30] = Com_office_noName;
                parameterNames[31] = Com_mobile_noName;
                parameterNames[32] = Com_near_railway_stationName;
                parameterNames[33] = Com_emailName;
                parameterNames[34] = Com_alternate_emailName;
                parameterNames[35] = Edu_ssc_instituteName;
                parameterNames[36] = Edu_ssc_degreeName;
                parameterNames[37] = Edu_ssc_specializationName;
                parameterNames[38] = Edu_ssc_year_passingName;
                parameterNames[39] = Edu_ssc_course_durationName;
                parameterNames[40] = Edu_ssc_type_courseName;
                parameterNames[41] = Edu_ssc_gradeName;
                parameterNames[42] = Edu_ssc_percentName;
                parameterNames[43] = Edu_hsc_instituteName;
                parameterNames[44] = Edu_hsc_degreeName;
                parameterNames[45] = Edu_hsc_specializationName;
                parameterNames[46] = Edu_hsc_year_passingName;
                parameterNames[47] = Edu_hsc_course_durationName;
                parameterNames[48] = Edu_hsc_type_courseName;
                parameterNames[49] = Edu_hsc_gradeName;
                parameterNames[50] = Edu_hsc_percentName;
                parameterNames[51] = Edu_degree_instituteName;
                parameterNames[52] = Edu_degree_degreeName;
                parameterNames[53] = Edu_degree_specializationName;
                parameterNames[54] = Edu_degree_year_passingName;
                parameterNames[55] = Edu_degree_course_durationName;
                parameterNames[56] = Edu_degree_type_courseName;
                parameterNames[57] = Edu_degree_gradeName;
                parameterNames[58] = Edu_degree_percentName;
                parameterNames[59] = Edu_post_graduation_instituteName;
                parameterNames[60] = Edu_post_graduation_degreeName;
                parameterNames[61] = Edu_post_graduation_specializationName;
                parameterNames[62] = Edu_post_graduation_year_passingName;
                parameterNames[63] = Edu_post_graduation_course_durationName;
                parameterNames[64] = Edu_post_graduation_type_courseName;
                parameterNames[65] = Edu_post_graduation_gradeName;
                parameterNames[66] = Edu_post_graduation_percentName;
                parameterNames[67] = Edu_any_otherName;
                parameterNames[68] = Edu_any_other_instituteName;
                parameterNames[69] = Edu_any_other_degreeName;
                parameterNames[70] = Edu_any_other_specializationName;
                parameterNames[71] = Edu_any_other_year_passingName;
                parameterNames[72] = Edu_any_other_course_durationName;
                parameterNames[73] = Edu_any_other_type_courseName;
                parameterNames[74] = Edu_any_other_gradeName;
                parameterNames[75] = Edu_any_other_percentName;
                parameterNames[76] = Edu_other_infoName;
                parameterNames[77] = Work_company_name1Name;
                parameterNames[78] = Work_type_company1Name;
                parameterNames[79] = Work_salary_payscale1Name;
                parameterNames[80] = Work_designation1Name;
                parameterNames[81] = Work_duraton_from1Name;
                parameterNames[82] = Work_duraton_to1Name;
                parameterNames[83] = Work_job_profile1Name;
                parameterNames[84] = Work_company_name2Name;
                parameterNames[85] = Work_type_company2Name;
                parameterNames[86] = Work_salary_payscale2Name;
                parameterNames[87] = Work_designation2Name;
                parameterNames[88] = Work_duraton_from2Name;
                parameterNames[89] = Work_duraton_to2Name;
                parameterNames[90] = Work_job_profile2Name;
                parameterNames[91] = Work_company_name3Name;
                parameterNames[92] = Work_type_company3Name;
                parameterNames[93] = Work_salary_payscale3Name;
                parameterNames[94] = Work_designation3Name;
                parameterNames[95] = Work_duraton_from3Name;
                parameterNames[96] = Work_duraton_to3Name;
                parameterNames[97] = Work_job_profile3Name;
                parameterNames[98] = Work_company_name4Name;
                parameterNames[99] = Work_type_company4Name;
                parameterNames[100] = Work_salary_payscale4Name;
                parameterNames[101] = Work_designation4Name;
                parameterNames[102] = Work_duraton_from4Name;
                parameterNames[103] = Work_duraton_to4Name;
                parameterNames[104] = Work_job_profile4Name;
                parameterNames[105] = Work_company_name5Name;
                parameterNames[106] = Work_type_company5Name;
                parameterNames[107] = Work_salary_payscale5Name;
                parameterNames[108] = Work_designation5Name;
                parameterNames[109] = Work_duraton_from5Name;
                parameterNames[110] = Work_duraton_to5Name;
                parameterNames[111] = Work_job_profile5Name;
                parameterNames[112] = Work_other_infoName;
                parameterNames[113] = Bank_nameName;
                parameterNames[114] = Bank_branch_nameName;
                parameterNames[115] = DD_numberName;
                parameterNames[116] = DD_dateName;
                parameterNames[117] = DD_amountName;
                parameterNames[118] = Added_byName;               
                parameterNames[119] = Add_ipName;
                parameterNames[120] = PhotoName;
                parameterNames[121] = Turnover_company1Name;
                parameterNames[122] = Turnover_company2Name;
                parameterNames[123] = Turnover_company3Name;
                parameterNames[124] = Turnover_company4Name;
                parameterNames[125] = Turnover_company5Name;
                parameterNames[126] = Test_CenterName;
                parameterNames[127] = Exserviceman_exprienceName;
                parameterNames[128] = Can_signatureName;
                parameterNames[129] = Current_companyName;
                parameterNames[130] = Gate_reg_noName;
                parameterNames[131] = Prev_job_apply_idName;
                parameterNames[132] = Prev_job_titleName;
                parameterNames[133] = successName;
                parameterNames[134] = MDL_empidName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[135];
                parameterTypes[0] = IdType;
                parameterTypes[1] = Job_idType;
                parameterTypes[2] = Job_apply_idType;
                parameterTypes[3] = Candidate_salutationType;
                parameterTypes[4] = Candidate_full_nameType;
                parameterTypes[5] = Father_salutationType;
                parameterTypes[6] = Father_full_nameType;
                parameterTypes[7] = Candidate_genderType;
                parameterTypes[8] = Candidate_marital_statusType;
                parameterTypes[9] = Husband_salutationType;
                parameterTypes[10] = Candidate_husband_NameType;
                parameterTypes[11] = Candidate_nationalityType;
                parameterTypes[12] = State_of_domicileType;
                parameterTypes[13] = Employment_exchane_noType;
                parameterTypes[14] = Candidate_DOBType;
                parameterTypes[15] = Age_as_onType;
                parameterTypes[16] = Candidate_religionType;
                parameterTypes[17] = Candidate_categoryType;
                parameterTypes[18] = Physical_disability_ohType;
                parameterTypes[19] = Physical_disability_hhType;
                parameterTypes[20] = Physical_disability_vhType;
                parameterTypes[21] = Physical_disability_percentType;
                parameterTypes[22] = Ex_servicemanType;
                parameterTypes[23] = Employee_of_mdlType;
                parameterTypes[24] = Age_relaxation_soughtType;
                parameterTypes[25] = Com_correspond_addressType;
                parameterTypes[26] = Com_cityType;
                parameterTypes[27] = Com_stateType;
                parameterTypes[28] = Com_pin_codeType;
                parameterTypes[29] = Com_contact_noType;
                parameterTypes[30] = Com_office_noType;
                parameterTypes[31] = Com_mobile_noType;
                parameterTypes[32] = Com_near_railway_stationType;
                parameterTypes[33] = Com_emailType;
                parameterTypes[34] = Com_alternate_emailType;
                parameterTypes[35] = Edu_ssc_instituteType;
                parameterTypes[36] = Edu_ssc_degreeType;
                parameterTypes[37] = Edu_ssc_specializationType;
                parameterTypes[38] = Edu_ssc_year_passingType;
                parameterTypes[39] = Edu_ssc_course_durationType;
                parameterTypes[40] = Edu_ssc_type_courseType;
                parameterTypes[41] = Edu_ssc_gradeType;
                parameterTypes[42] = Edu_ssc_percentType;
                parameterTypes[43] = Edu_hsc_instituteType;
                parameterTypes[44] = Edu_hsc_degreeType;
                parameterTypes[45] = Edu_hsc_specializationType;
                parameterTypes[46] = Edu_hsc_year_passingType;
                parameterTypes[47] = Edu_hsc_course_durationType;
                parameterTypes[48] = Edu_hsc_type_courseType;
                parameterTypes[49] = Edu_hsc_gradeType;
                parameterTypes[50] = Edu_hsc_percentType;
                parameterTypes[51] = Edu_degree_instituteType;
                parameterTypes[52] = Edu_degree_degreeType;
                parameterTypes[53] = Edu_degree_specializationType;
                parameterTypes[54] = Edu_degree_year_passingType;
                parameterTypes[55] = Edu_degree_course_durationType;
                parameterTypes[56] = Edu_degree_type_courseType;
                parameterTypes[57] = Edu_degree_gradeType;
                parameterTypes[58] = Edu_degree_percentType;
                parameterTypes[59] = Edu_post_graduation_instituteType;
                parameterTypes[60] = Edu_post_graduation_degreeType;
                parameterTypes[61] = Edu_post_graduation_specializationType;
                parameterTypes[62] = Edu_post_graduation_year_passingType;
                parameterTypes[63] = Edu_post_graduation_course_durationType;
                parameterTypes[64] = Edu_post_graduation_type_courseType;
                parameterTypes[65] = Edu_post_graduation_gradeType;
                parameterTypes[66] = Edu_post_graduation_percentType;
                parameterTypes[67] = Edu_any_otherType;
                parameterTypes[68] = Edu_any_other_instituteType;
                parameterTypes[69] = Edu_any_other_degreeType;
                parameterTypes[70] = Edu_any_other_specializationType;
                parameterTypes[71] = Edu_any_other_year_passingType;
                parameterTypes[72] = Edu_any_other_course_durationType;
                parameterTypes[73] = Edu_any_other_type_courseType;
                parameterTypes[74] = Edu_any_other_gradeType;
                parameterTypes[75] = Edu_any_other_percentType;
                parameterTypes[76] = Edu_other_infoType;
                parameterTypes[77] = Work_company_name1Type;
                parameterTypes[78] = Work_type_company1Type;
                parameterTypes[79] = Work_salary_payscale1Type;
                parameterTypes[80] = Work_designation1Type;
                parameterTypes[81] = Work_duraton_from1Type;
                parameterTypes[82] = Work_duraton_to1Type;
                parameterTypes[83] = Work_job_profile1Type;
                parameterTypes[84] = Work_company_name2Type;
                parameterTypes[85] = Work_type_company2Type;
                parameterTypes[86] = Work_salary_payscale2Type;
                parameterTypes[87] = Work_designation2Type;
                parameterTypes[88] = Work_duraton_from2Type;
                parameterTypes[89] = Work_duraton_to2Type;
                parameterTypes[90] = Work_job_profile2Type;
                parameterTypes[91] = Work_company_name3Type;
                parameterTypes[92] = Work_type_company3Type;
                parameterTypes[93] = Work_salary_payscale3Type;
                parameterTypes[94] = Work_designation3Type;
                parameterTypes[95] = Work_duraton_from3Type;
                parameterTypes[96] = Work_duraton_to3Type;
                parameterTypes[97] = Work_job_profile3Type;
                parameterTypes[98] = Work_company_name4Type;
                parameterTypes[99] = Work_type_company4Type;
                parameterTypes[100] = Work_salary_payscale4Type;
                parameterTypes[101] = Work_designation4Type;
                parameterTypes[102] = Work_duraton_from4Type;
                parameterTypes[103] = Work_duraton_to4Type;
                parameterTypes[104] = Work_job_profile4Type;
                parameterTypes[105] = Work_company_name5Type;
                parameterTypes[106] = Work_type_company5Type;
                parameterTypes[107] = Work_salary_payscale5Type;
                parameterTypes[108] = Work_designation5Type;
                parameterTypes[109] = Work_duraton_from5Type;
                parameterTypes[110] = Work_duraton_to5Type;
                parameterTypes[111] = Work_job_profile5Type;
                parameterTypes[112] = Work_other_infoType;
                parameterTypes[113] = Bank_nameType;
                parameterTypes[114] = Bank_branch_nameType;
                parameterTypes[115] = DD_numberType;
                parameterTypes[116] = DD_dateType;
                parameterTypes[117] = DD_amountType;
                parameterTypes[118] = Added_byType;                
                parameterTypes[119] = Add_ipType;
                parameterTypes[120] = PhotoType;
                parameterTypes[121] = Turnover_company1Type;
                parameterTypes[122] = Turnover_company2Type;
                parameterTypes[123] = Turnover_company3Type;
                parameterTypes[124] = Turnover_company4Type;
                parameterTypes[125] = Turnover_company5Type;
                parameterTypes[126] = Test_CenterType;
                parameterTypes[127] = Exserviceman_exprienceType;
                parameterTypes[128] = Can_signatureType;
                parameterTypes[129] = Current_companyType;
                parameterTypes[130] = Gate_reg_notype;
                parameterTypes[131] = Prev_job_apply_idtype;
                parameterTypes[132] = Prev_job_titletype;
                parameterTypes[133] = successType;
                parameterTypes[134] = MDL_empidType;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[135];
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
                parameterDirections[55] = ParameterDirection.Input;
                parameterDirections[56] = ParameterDirection.Input;
                parameterDirections[57] = ParameterDirection.Input;
                parameterDirections[58] = ParameterDirection.Input;
                parameterDirections[59] = ParameterDirection.Input;
                parameterDirections[60] = ParameterDirection.Input;
                parameterDirections[61] = ParameterDirection.Input;
                parameterDirections[62] = ParameterDirection.Input;
                parameterDirections[63] = ParameterDirection.Input;
                parameterDirections[64] = ParameterDirection.Input;
                parameterDirections[65] = ParameterDirection.Input;
                parameterDirections[66] = ParameterDirection.Input;
                parameterDirections[67] = ParameterDirection.Input;
                parameterDirections[68] = ParameterDirection.Input;
                parameterDirections[69] = ParameterDirection.Input;
                parameterDirections[70] = ParameterDirection.Input;
                parameterDirections[71] = ParameterDirection.Input;
                parameterDirections[72] = ParameterDirection.Input;
                parameterDirections[73] = ParameterDirection.Input;
                parameterDirections[74] = ParameterDirection.Input;
                parameterDirections[75] = ParameterDirection.Input;
                parameterDirections[76] = ParameterDirection.Input;
                parameterDirections[77] = ParameterDirection.Input;
                parameterDirections[78] = ParameterDirection.Input;
                parameterDirections[79] = ParameterDirection.Input;
                parameterDirections[80] = ParameterDirection.Input;
                parameterDirections[81] = ParameterDirection.Input;
                parameterDirections[82] = ParameterDirection.Input;
                parameterDirections[83] = ParameterDirection.Input;
                parameterDirections[84] = ParameterDirection.Input;
                parameterDirections[85] = ParameterDirection.Input;
                parameterDirections[86] = ParameterDirection.Input;
                parameterDirections[87] = ParameterDirection.Input;
                parameterDirections[88] = ParameterDirection.Input;
                parameterDirections[89] = ParameterDirection.Input;
                parameterDirections[90] = ParameterDirection.Input;
                parameterDirections[91] = ParameterDirection.Input;
                parameterDirections[92] = ParameterDirection.Input;
                parameterDirections[93] = ParameterDirection.Input;
                parameterDirections[94] = ParameterDirection.Input;
                parameterDirections[95] = ParameterDirection.Input;
                parameterDirections[96] = ParameterDirection.Input;
                parameterDirections[97] = ParameterDirection.Input;
                parameterDirections[98] = ParameterDirection.Input;
                parameterDirections[99] = ParameterDirection.Input;
                parameterDirections[100] = ParameterDirection.Input;
                parameterDirections[101] = ParameterDirection.Input;
                parameterDirections[102] = ParameterDirection.Input;
                parameterDirections[103] = ParameterDirection.Input;
                parameterDirections[104] = ParameterDirection.Input;
                parameterDirections[105] = ParameterDirection.Input;
                parameterDirections[106] = ParameterDirection.Input;
                parameterDirections[107] = ParameterDirection.Input;
                parameterDirections[108] = ParameterDirection.Input;
                parameterDirections[109] = ParameterDirection.Input;
                parameterDirections[110] = ParameterDirection.Input;
                parameterDirections[111] = ParameterDirection.Input;
                parameterDirections[112] = ParameterDirection.Input;
                parameterDirections[113] = ParameterDirection.Input;
                parameterDirections[114] = ParameterDirection.Input;
                parameterDirections[115] = ParameterDirection.Input;
                parameterDirections[116] = ParameterDirection.Input;
                parameterDirections[117] = ParameterDirection.Input;
                parameterDirections[118] = ParameterDirection.Input;
                parameterDirections[119] = ParameterDirection.Input;
                parameterDirections[120] = ParameterDirection.Input;
                parameterDirections[121] = ParameterDirection.Input;
                parameterDirections[122] = ParameterDirection.Input;
                parameterDirections[123] = ParameterDirection.Input;
                parameterDirections[124] = ParameterDirection.Input;
                parameterDirections[125] = ParameterDirection.Input;
                parameterDirections[126] = ParameterDirection.Input;
                parameterDirections[127] = ParameterDirection.Input;
                parameterDirections[128] = ParameterDirection.Input;
                parameterDirections[129] = ParameterDirection.Input;
                parameterDirections[130] = ParameterDirection.Input;
                parameterDirections[131] = ParameterDirection.Input;
                parameterDirections[132] = ParameterDirection.Input;
                parameterDirections[133] = ParameterDirection.Output;
                parameterDirections[134] = ParameterDirection.Input;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[135];
                parameterValues[0] = objDal.Sanitize_text(Id);
                parameterValues[1] = objDal.Sanitize_text(Job_id);
                parameterValues[2] = objDal.Sanitize_text(Job_apply_id);
                parameterValues[3] = objDal.Sanitize_text(Candidate_salutation);
                parameterValues[4] = objDal.Sanitize_text(Candidate_full_name);
                parameterValues[5] = objDal.Sanitize_text(Father_salutation);
                parameterValues[6] = objDal.Sanitize_text(Father_full_name);
                parameterValues[7] = objDal.Sanitize_text(Candidate_gender);
                parameterValues[8] = objDal.Sanitize_text(Candidate_marital_status);
                parameterValues[9] = objDal.Sanitize_text(Husband_salutation);
                parameterValues[10] = objDal.Sanitize_text(Candidate_husband_Name);
                parameterValues[11] = objDal.Sanitize_text(Candidate_nationality);
                parameterValues[12] = objDal.Sanitize_text(State_of_domicile);
                parameterValues[13] = objDal.Sanitize_text(Employment_exchane_no);
                parameterValues[14] = objDal.Sanitize_text(Candidate_DOB);
                parameterValues[15] = objDal.Sanitize_text(Age_as_on);
                parameterValues[16] = objDal.Sanitize_text(Candidate_religion);
                parameterValues[17] = objDal.Sanitize_text(Candidate_category);
                parameterValues[18] = objDal.Sanitize_text(Physical_disability_oh);
                parameterValues[19] = objDal.Sanitize_text(Physical_disability_hh);
                parameterValues[20] = objDal.Sanitize_text(Physical_disability_vh);
                parameterValues[21] = objDal.Sanitize_text(Physical_disability_percent);
                parameterValues[22] = objDal.Sanitize_text(Ex_serviceman);
                parameterValues[23] = objDal.Sanitize_text(Employee_of_mdl);
                parameterValues[24] = objDal.Sanitize_text(Age_relaxation_sought);
                parameterValues[25] = objDal.Sanitize_text(Com_correspond_address);
                parameterValues[26] = objDal.Sanitize_text(Com_city);
                parameterValues[27] = objDal.Sanitize_text(Com_state);
                parameterValues[28] = objDal.Sanitize_text(Com_pin_code);
                parameterValues[29] = objDal.Sanitize_text(Com_contact_no);
                parameterValues[30] = objDal.Sanitize_text(Com_office_no);
                parameterValues[31] = objDal.Sanitize_text(Com_mobile_no);
                parameterValues[32] = objDal.Sanitize_text(Com_near_railway_station);
                parameterValues[33] = objDal.Sanitize_text(Com_email);
                parameterValues[34] = objDal.Sanitize_text(Com_alternate_email);
                parameterValues[35] = objDal.Sanitize_text(Edu_ssc_institute);
                parameterValues[36] = objDal.Sanitize_text(Edu_ssc_degree);
                parameterValues[37] = objDal.Sanitize_text(Edu_ssc_specialization);
                parameterValues[38] = objDal.Sanitize_text(Edu_ssc_year_passing);
                parameterValues[39] = objDal.Sanitize_text(Edu_ssc_course_duration);
                parameterValues[40] = objDal.Sanitize_text(Edu_ssc_type_course);
                parameterValues[41] = objDal.Sanitize_text(Edu_ssc_grade);
                parameterValues[42] = objDal.Sanitize_text(Edu_ssc_percent);
                parameterValues[43] = objDal.Sanitize_text(Edu_hsc_institute);
                parameterValues[44] = objDal.Sanitize_text(Edu_hsc_degree);
                parameterValues[45] = objDal.Sanitize_text(Edu_hsc_specialization);
                parameterValues[46] = objDal.Sanitize_text(Edu_hsc_year_passing);
                parameterValues[47] = objDal.Sanitize_text(Edu_hsc_course_duration);
                parameterValues[48] = objDal.Sanitize_text(Edu_hsc_type_course);
                parameterValues[49] = objDal.Sanitize_text(Edu_hsc_grade);
                parameterValues[50] = objDal.Sanitize_text(Edu_hsc_percent);
                parameterValues[51] = objDal.Sanitize_text(Edu_degree_institute);
                parameterValues[52] = objDal.Sanitize_text(Edu_degree_degree);
                parameterValues[53] = objDal.Sanitize_text(Edu_degree_specialization);
                parameterValues[54] = objDal.Sanitize_text(Edu_degree_year_passing);
                parameterValues[55] = objDal.Sanitize_text(Edu_degree_course_duration);
                parameterValues[56] = objDal.Sanitize_text(Edu_degree_type_course);
                parameterValues[57] = objDal.Sanitize_text(Edu_degree_grade);
                parameterValues[58] = objDal.Sanitize_text(Edu_degree_percent);
                parameterValues[59] = objDal.Sanitize_text(Edu_post_graduation_institute);
                parameterValues[60] = objDal.Sanitize_text(Edu_post_graduation_degree);
                parameterValues[61] = objDal.Sanitize_text(Edu_post_graduation_specialization);
                parameterValues[62] = objDal.Sanitize_text(Edu_post_graduation_year_passing);
                parameterValues[63] = objDal.Sanitize_text(Edu_post_graduation_course_duration);
                parameterValues[64] = objDal.Sanitize_text(Edu_post_graduation_type_course);
                parameterValues[65] = objDal.Sanitize_text(Edu_post_graduation_grade);
                parameterValues[66] = objDal.Sanitize_text(Edu_post_graduation_percent);
                parameterValues[67] = objDal.Sanitize_text(Edu_any_other);
                parameterValues[68] = objDal.Sanitize_text(Edu_any_other_institute);
                parameterValues[69] = objDal.Sanitize_text(Edu_any_other_degree);
                parameterValues[70] = objDal.Sanitize_text(Edu_any_other_specialization);
                parameterValues[71] = objDal.Sanitize_text(Edu_any_other_year_passing);
                parameterValues[72] = objDal.Sanitize_text(Edu_any_other_course_duration);
                parameterValues[73] = objDal.Sanitize_text(Edu_any_other_type_course);
                parameterValues[74] = objDal.Sanitize_text(Edu_any_other_grade);
                parameterValues[75] = objDal.Sanitize_text(Edu_any_other_percent);
                parameterValues[76] = objDal.Sanitize_text(Edu_other_info);
                parameterValues[77] = objDal.Sanitize_text(Work_company_name1);
                parameterValues[78] = objDal.Sanitize_text(Work_type_company1);
                parameterValues[79] = objDal.Sanitize_text(Work_salary_payscale1);
                parameterValues[80] = objDal.Sanitize_text(Work_designation1);
                parameterValues[81] = objDal.Sanitize_text(Work_duraton_from1);
                parameterValues[82] = objDal.Sanitize_text(Work_duraton_to1);
                parameterValues[83] = objDal.Sanitize_text(Work_job_profile1);
                parameterValues[84] = objDal.Sanitize_text(Work_company_name2);
                parameterValues[85] = objDal.Sanitize_text(Work_type_company2);
                parameterValues[86] = objDal.Sanitize_text(Work_salary_payscale2);
                parameterValues[87] = objDal.Sanitize_text(Work_designation2);
                parameterValues[88] = objDal.Sanitize_text(Work_duraton_from2);
                parameterValues[89] = objDal.Sanitize_text(Work_duraton_to2);
                parameterValues[90] = objDal.Sanitize_text(Work_job_profile2);
                parameterValues[91] = objDal.Sanitize_text(Work_company_name3);
                parameterValues[92] = objDal.Sanitize_text(Work_type_company3);
                parameterValues[93] = objDal.Sanitize_text(Work_salary_payscale3);
                parameterValues[94] = objDal.Sanitize_text(Work_designation3);
                parameterValues[95] = objDal.Sanitize_text(Work_duraton_from3);
                parameterValues[96] = objDal.Sanitize_text(Work_duraton_to3);
                parameterValues[97] = objDal.Sanitize_text(Work_job_profile3);
                parameterValues[98] = objDal.Sanitize_text(Work_company_name4);
                parameterValues[99] = objDal.Sanitize_text(Work_type_company4);
                parameterValues[100] = objDal.Sanitize_text(Work_salary_payscale4);
                parameterValues[101] = objDal.Sanitize_text(Work_designation4);
                parameterValues[102] = objDal.Sanitize_text(Work_duraton_from4);
                parameterValues[103] = objDal.Sanitize_text(Work_duraton_to4);
                parameterValues[104] = objDal.Sanitize_text(Work_job_profile4);
                parameterValues[105] = objDal.Sanitize_text(Work_company_name5);
                parameterValues[106] = objDal.Sanitize_text(Work_type_company5);
                parameterValues[107] = objDal.Sanitize_text(Work_salary_payscale5);
                parameterValues[108] = objDal.Sanitize_text(Work_designation5);
                parameterValues[109] = objDal.Sanitize_text(Work_duraton_from5);
                parameterValues[110] = objDal.Sanitize_text(Work_duraton_to5);
                parameterValues[111] = objDal.Sanitize_text(Work_job_profile5);
                parameterValues[112] = objDal.Sanitize_text(Work_other_info);
                parameterValues[113] = objDal.Sanitize_text(Bank_name);
                parameterValues[114] = objDal.Sanitize_text(Bank_branch_name);
                parameterValues[115] = objDal.Sanitize_text(DD_number);
                parameterValues[116] = objDal.Sanitize_text(DD_date);
                parameterValues[117] = objDal.Sanitize_text(DD_amount);
                parameterValues[118] = objDal.Sanitize_text(Added_by);
                parameterValues[119] = objDal.Sanitize_text(Add_ip);
                parameterValues[120] = objDal.Sanitize_text(Photo);
                parameterValues[121] = objDal.Sanitize_text(Turnover_company1);
                parameterValues[122] = objDal.Sanitize_text(Turnover_company2);
                parameterValues[123] = objDal.Sanitize_text(Turnover_company3);
                parameterValues[124] = objDal.Sanitize_text(Turnover_company4);
                parameterValues[125] = objDal.Sanitize_text(Turnover_company5);
                parameterValues[126] = objDal.Sanitize_text(Test_Center);
                parameterValues[127] = objDal.Sanitize_text(Exserviceman_exprience);
                parameterValues[128] = objDal.Sanitize_text(Can_signature);
                parameterValues[129] = objDal.Sanitize_text(Current_company);
                parameterValues[130] = objDal.Sanitize_text(Gate_reg_no);
                parameterValues[131] = objDal.Sanitize_text(Prev_job_apply_id);
                parameterValues[132] = objDal.Sanitize_text(Prev_job_title);
                parameterValues[133] = DBNull.Value;
                parameterValues[134] = objDal.Sanitize_text(MDL_empid);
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
        public void Deletetbl_job_apply()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].uspDeletetbl_job_apply";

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


        public void Searchtbl_job_response_applyByID()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "dbo_mdl.uspGetJobResponseDetailsOnId";

                string[] parameterNames = new string[1];
                parameterNames[0] = Job_idName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[1];
                parameterTypes[0] = Job_idType;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[1];
                parameterDirections[0] = ParameterDirection.Input;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[1];
                parameterValues[0] = objDal.Sanitize_text(Job_id);
                db.ParameterValues = parameterValues;

                Dstbl_job_apply = db.GetRecords();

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

                    if (((string)db.ReturnValues[i, 0]).CompareTo(success1Name) == 0)
                        msuccess1 = (int)db.ReturnValues[i, 1];
                }
            }
        }


        public void Updatetbl_post_apply_Approve_ids()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[Updatetbl_job_apply_Approve_ids]";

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

        public void Updatetbl_post_apply_block_ids()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[Updatetbl_job_apply_Block_ids]";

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



        public void Updatetbl_post_apply_delete_ids()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[Updatetbl_job_apply_Delete_ids]";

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


        public void Updatetbl_job_apply_preview()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[Updatetbl_job_apply_preview]";

                string[] parameterNames = new string[134];
                parameterNames[0] = IdName;
                parameterNames[1] = Job_idName;
                parameterNames[2] = Job_apply_idName;
                parameterNames[3] = Candidate_salutationName;
                parameterNames[4] = Candidate_full_nameName;
                parameterNames[5] = Father_salutationName;
                parameterNames[6] = Father_full_nameName;
                parameterNames[7] = Candidate_genderName;
                parameterNames[8] = Candidate_marital_statusName;
                parameterNames[9] = Husband_salutationName;
                parameterNames[10] = Candidate_husband_NameName;
                parameterNames[11] = Candidate_nationalityName;
                parameterNames[12] = State_of_domicileName;
                parameterNames[13] = Employment_exchane_noName;
                parameterNames[14] = Candidate_DOBName;
                parameterNames[15] = Age_as_onName;
                parameterNames[16] = Candidate_religionName;
                parameterNames[17] = Candidate_categoryName;
                parameterNames[18] = Physical_disability_ohName;
                parameterNames[19] = Physical_disability_hhName;
                parameterNames[20] = Physical_disability_vhName;
                parameterNames[21] = Physical_disability_percentName;
                parameterNames[22] = Ex_servicemanName;
                parameterNames[23] = Employee_of_mdlName;
                parameterNames[24] = Age_relaxation_soughtName;
                parameterNames[25] = Com_correspond_addressName;
                parameterNames[26] = Com_cityName;
                parameterNames[27] = Com_stateName;
                parameterNames[28] = Com_pin_codeName;
                parameterNames[29] = Com_contact_noName;
                parameterNames[30] = Com_office_noName;
                parameterNames[31] = Com_mobile_noName;
                parameterNames[32] = Com_near_railway_stationName;
                parameterNames[33] = Com_emailName;
                parameterNames[34] = Com_alternate_emailName;
                parameterNames[35] = Edu_ssc_instituteName;
                parameterNames[36] = Edu_ssc_degreeName;
                parameterNames[37] = Edu_ssc_specializationName;
                parameterNames[38] = Edu_ssc_year_passingName;
                parameterNames[39] = Edu_ssc_course_durationName;
                parameterNames[40] = Edu_ssc_type_courseName;
                parameterNames[41] = Edu_ssc_gradeName;
                parameterNames[42] = Edu_ssc_percentName;
                parameterNames[43] = Edu_hsc_instituteName;
                parameterNames[44] = Edu_hsc_degreeName;
                parameterNames[45] = Edu_hsc_specializationName;
                parameterNames[46] = Edu_hsc_year_passingName;
                parameterNames[47] = Edu_hsc_course_durationName;
                parameterNames[48] = Edu_hsc_type_courseName;
                parameterNames[49] = Edu_hsc_gradeName;
                parameterNames[50] = Edu_hsc_percentName;
                parameterNames[51] = Edu_degree_instituteName;
                parameterNames[52] = Edu_degree_degreeName;
                parameterNames[53] = Edu_degree_specializationName;
                parameterNames[54] = Edu_degree_year_passingName;
                parameterNames[55] = Edu_degree_course_durationName;
                parameterNames[56] = Edu_degree_type_courseName;
                parameterNames[57] = Edu_degree_gradeName;
                parameterNames[58] = Edu_degree_percentName;
                parameterNames[59] = Edu_post_graduation_instituteName;
                parameterNames[60] = Edu_post_graduation_degreeName;
                parameterNames[61] = Edu_post_graduation_specializationName;
                parameterNames[62] = Edu_post_graduation_year_passingName;
                parameterNames[63] = Edu_post_graduation_course_durationName;
                parameterNames[64] = Edu_post_graduation_type_courseName;
                parameterNames[65] = Edu_post_graduation_gradeName;
                parameterNames[66] = Edu_post_graduation_percentName;
                parameterNames[67] = Edu_any_otherName;
                parameterNames[68] = Edu_any_other_instituteName;
                parameterNames[69] = Edu_any_other_degreeName;
                parameterNames[70] = Edu_any_other_specializationName;
                parameterNames[71] = Edu_any_other_year_passingName;
                parameterNames[72] = Edu_any_other_course_durationName;
                parameterNames[73] = Edu_any_other_type_courseName;
                parameterNames[74] = Edu_any_other_gradeName;
                parameterNames[75] = Edu_any_other_percentName;
                parameterNames[76] = Edu_other_infoName;
                parameterNames[77] = Work_company_name1Name;
                parameterNames[78] = Work_type_company1Name;
                parameterNames[79] = Work_salary_payscale1Name;
                parameterNames[80] = Work_designation1Name;
                parameterNames[81] = Work_duraton_from1Name;
                parameterNames[82] = Work_duraton_to1Name;
                parameterNames[83] = Work_job_profile1Name;
                parameterNames[84] = Work_company_name2Name;
                parameterNames[85] = Work_type_company2Name;
                parameterNames[86] = Work_salary_payscale2Name;
                parameterNames[87] = Work_designation2Name;
                parameterNames[88] = Work_duraton_from2Name;
                parameterNames[89] = Work_duraton_to2Name;
                parameterNames[90] = Work_job_profile2Name;
                parameterNames[91] = Work_company_name3Name;
                parameterNames[92] = Work_type_company3Name;
                parameterNames[93] = Work_salary_payscale3Name;
                parameterNames[94] = Work_designation3Name;
                parameterNames[95] = Work_duraton_from3Name;
                parameterNames[96] = Work_duraton_to3Name;
                parameterNames[97] = Work_job_profile3Name;
                parameterNames[98] = Work_company_name4Name;
                parameterNames[99] = Work_type_company4Name;
                parameterNames[100] = Work_salary_payscale4Name;
                parameterNames[101] = Work_designation4Name;
                parameterNames[102] = Work_duraton_from4Name;
                parameterNames[103] = Work_duraton_to4Name;
                parameterNames[104] = Work_job_profile4Name;
                parameterNames[105] = Work_company_name5Name;
                parameterNames[106] = Work_type_company5Name;
                parameterNames[107] = Work_salary_payscale5Name;
                parameterNames[108] = Work_designation5Name;
                parameterNames[109] = Work_duraton_from5Name;
                parameterNames[110] = Work_duraton_to5Name;
                parameterNames[111] = Work_job_profile5Name;
                parameterNames[112] = Work_other_infoName;
                parameterNames[113] = Bank_nameName;
                parameterNames[114] = Bank_branch_nameName;
                parameterNames[115] = DD_numberName;
                parameterNames[116] = DD_dateName;
                parameterNames[117] = DD_amountName;
                parameterNames[118] = Added_byName;
                parameterNames[119] = Add_ipName;
                parameterNames[120] = PhotoName;
                parameterNames[121] = Turnover_company1Name;
                parameterNames[122] = Turnover_company2Name;
                parameterNames[123] = Turnover_company3Name;
                parameterNames[124] = Turnover_company4Name;
                parameterNames[125] = Turnover_company5Name;
                parameterNames[126] = Exserviceman_exprienceName;
                parameterNames[127] = Can_signatureName;
                parameterNames[128] = Current_companyName;
                parameterNames[129] = Gate_reg_noName;
                parameterNames[130] = Prev_job_apply_idName;
                parameterNames[131] = Prev_job_titleName;
                parameterNames[132] = successName;
                parameterNames[133] = MDL_empidName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[134];
                parameterTypes[0] = IdType;
                parameterTypes[1] = Job_idType;
                parameterTypes[2] = Job_apply_idType;
                parameterTypes[3] = Candidate_salutationType;
                parameterTypes[4] = Candidate_full_nameType;
                parameterTypes[5] = Father_salutationType;
                parameterTypes[6] = Father_full_nameType;
                parameterTypes[7] = Candidate_genderType;
                parameterTypes[8] = Candidate_marital_statusType;
                parameterTypes[9] = Husband_salutationType;
                parameterTypes[10] = Candidate_husband_NameType;
                parameterTypes[11] = Candidate_nationalityType;
                parameterTypes[12] = State_of_domicileType;
                parameterTypes[13] = Employment_exchane_noType;
                parameterTypes[14] = Candidate_DOBType;
                parameterTypes[15] = Age_as_onType;
                parameterTypes[16] = Candidate_religionType;
                parameterTypes[17] = Candidate_categoryType;
                parameterTypes[18] = Physical_disability_ohType;
                parameterTypes[19] = Physical_disability_hhType;
                parameterTypes[20] = Physical_disability_vhType;
                parameterTypes[21] = Physical_disability_percentType;
                parameterTypes[22] = Ex_servicemanType;
                parameterTypes[23] = Employee_of_mdlType;
                parameterTypes[24] = Age_relaxation_soughtType;
                parameterTypes[25] = Com_correspond_addressType;
                parameterTypes[26] = Com_cityType;
                parameterTypes[27] = Com_stateType;
                parameterTypes[28] = Com_pin_codeType;
                parameterTypes[29] = Com_contact_noType;
                parameterTypes[30] = Com_office_noType;
                parameterTypes[31] = Com_mobile_noType;
                parameterTypes[32] = Com_near_railway_stationType;
                parameterTypes[33] = Com_emailType;
                parameterTypes[34] = Com_alternate_emailType;
                parameterTypes[35] = Edu_ssc_instituteType;
                parameterTypes[36] = Edu_ssc_degreeType;
                parameterTypes[37] = Edu_ssc_specializationType;
                parameterTypes[38] = Edu_ssc_year_passingType;
                parameterTypes[39] = Edu_ssc_course_durationType;
                parameterTypes[40] = Edu_ssc_type_courseType;
                parameterTypes[41] = Edu_ssc_gradeType;
                parameterTypes[42] = Edu_ssc_percentType;
                parameterTypes[43] = Edu_hsc_instituteType;
                parameterTypes[44] = Edu_hsc_degreeType;
                parameterTypes[45] = Edu_hsc_specializationType;
                parameterTypes[46] = Edu_hsc_year_passingType;
                parameterTypes[47] = Edu_hsc_course_durationType;
                parameterTypes[48] = Edu_hsc_type_courseType;
                parameterTypes[49] = Edu_hsc_gradeType;
                parameterTypes[50] = Edu_hsc_percentType;
                parameterTypes[51] = Edu_degree_instituteType;
                parameterTypes[52] = Edu_degree_degreeType;
                parameterTypes[53] = Edu_degree_specializationType;
                parameterTypes[54] = Edu_degree_year_passingType;
                parameterTypes[55] = Edu_degree_course_durationType;
                parameterTypes[56] = Edu_degree_type_courseType;
                parameterTypes[57] = Edu_degree_gradeType;
                parameterTypes[58] = Edu_degree_percentType;
                parameterTypes[59] = Edu_post_graduation_instituteType;
                parameterTypes[60] = Edu_post_graduation_degreeType;
                parameterTypes[61] = Edu_post_graduation_specializationType;
                parameterTypes[62] = Edu_post_graduation_year_passingType;
                parameterTypes[63] = Edu_post_graduation_course_durationType;
                parameterTypes[64] = Edu_post_graduation_type_courseType;
                parameterTypes[65] = Edu_post_graduation_gradeType;
                parameterTypes[66] = Edu_post_graduation_percentType;
                parameterTypes[67] = Edu_any_otherType;
                parameterTypes[68] = Edu_any_other_instituteType;
                parameterTypes[69] = Edu_any_other_degreeType;
                parameterTypes[70] = Edu_any_other_specializationType;
                parameterTypes[71] = Edu_any_other_year_passingType;
                parameterTypes[72] = Edu_any_other_course_durationType;
                parameterTypes[73] = Edu_any_other_type_courseType;
                parameterTypes[74] = Edu_any_other_gradeType;
                parameterTypes[75] = Edu_any_other_percentType;
                parameterTypes[76] = Edu_other_infoType;
                parameterTypes[77] = Work_company_name1Type;
                parameterTypes[78] = Work_type_company1Type;
                parameterTypes[79] = Work_salary_payscale1Type;
                parameterTypes[80] = Work_designation1Type;
                parameterTypes[81] = Work_duraton_from1Type;
                parameterTypes[82] = Work_duraton_to1Type;
                parameterTypes[83] = Work_job_profile1Type;
                parameterTypes[84] = Work_company_name2Type;
                parameterTypes[85] = Work_type_company2Type;
                parameterTypes[86] = Work_salary_payscale2Type;
                parameterTypes[87] = Work_designation2Type;
                parameterTypes[88] = Work_duraton_from2Type;
                parameterTypes[89] = Work_duraton_to2Type;
                parameterTypes[90] = Work_job_profile2Type;
                parameterTypes[91] = Work_company_name3Type;
                parameterTypes[92] = Work_type_company3Type;
                parameterTypes[93] = Work_salary_payscale3Type;
                parameterTypes[94] = Work_designation3Type;
                parameterTypes[95] = Work_duraton_from3Type;
                parameterTypes[96] = Work_duraton_to3Type;
                parameterTypes[97] = Work_job_profile3Type;
                parameterTypes[98] = Work_company_name4Type;
                parameterTypes[99] = Work_type_company4Type;
                parameterTypes[100] = Work_salary_payscale4Type;
                parameterTypes[101] = Work_designation4Type;
                parameterTypes[102] = Work_duraton_from4Type;
                parameterTypes[103] = Work_duraton_to4Type;
                parameterTypes[104] = Work_job_profile4Type;
                parameterTypes[105] = Work_company_name5Type;
                parameterTypes[106] = Work_type_company5Type;
                parameterTypes[107] = Work_salary_payscale5Type;
                parameterTypes[108] = Work_designation5Type;
                parameterTypes[109] = Work_duraton_from5Type;
                parameterTypes[110] = Work_duraton_to5Type;
                parameterTypes[111] = Work_job_profile5Type;
                parameterTypes[112] = Work_other_infoType;
                parameterTypes[113] = Bank_nameType;
                parameterTypes[114] = Bank_branch_nameType;
                parameterTypes[115] = DD_numberType;
                parameterTypes[116] = DD_dateType;
                parameterTypes[117] = DD_amountType;
                parameterTypes[118] = Added_byType;
                parameterTypes[119] = Add_ipType;
                parameterTypes[120] = PhotoType;
                parameterTypes[121] = Turnover_company1Type;
                parameterTypes[122] = Turnover_company2Type;
                parameterTypes[123] = Turnover_company3Type;
                parameterTypes[124] = Turnover_company4Type;
                parameterTypes[125] = Turnover_company5Type;
                parameterTypes[126] = Exserviceman_exprienceType;
                parameterTypes[127] = Can_signatureType;
                parameterTypes[128] = Current_companyType;
                parameterTypes[129] = Gate_reg_notype;
                parameterTypes[130] = Prev_job_apply_idtype;
                parameterTypes[131] = Prev_job_titletype;
                parameterTypes[132] = successType;
                parameterTypes[133] = MDL_empidType;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[134];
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
                parameterDirections[55] = ParameterDirection.Input;
                parameterDirections[56] = ParameterDirection.Input;
                parameterDirections[57] = ParameterDirection.Input;
                parameterDirections[58] = ParameterDirection.Input;
                parameterDirections[59] = ParameterDirection.Input;
                parameterDirections[60] = ParameterDirection.Input;
                parameterDirections[61] = ParameterDirection.Input;
                parameterDirections[62] = ParameterDirection.Input;
                parameterDirections[63] = ParameterDirection.Input;
                parameterDirections[64] = ParameterDirection.Input;
                parameterDirections[65] = ParameterDirection.Input;
                parameterDirections[66] = ParameterDirection.Input;
                parameterDirections[67] = ParameterDirection.Input;
                parameterDirections[68] = ParameterDirection.Input;
                parameterDirections[69] = ParameterDirection.Input;
                parameterDirections[70] = ParameterDirection.Input;
                parameterDirections[71] = ParameterDirection.Input;
                parameterDirections[72] = ParameterDirection.Input;
                parameterDirections[73] = ParameterDirection.Input;
                parameterDirections[74] = ParameterDirection.Input;
                parameterDirections[75] = ParameterDirection.Input;
                parameterDirections[76] = ParameterDirection.Input;
                parameterDirections[77] = ParameterDirection.Input;
                parameterDirections[78] = ParameterDirection.Input;
                parameterDirections[79] = ParameterDirection.Input;
                parameterDirections[80] = ParameterDirection.Input;
                parameterDirections[81] = ParameterDirection.Input;
                parameterDirections[82] = ParameterDirection.Input;
                parameterDirections[83] = ParameterDirection.Input;
                parameterDirections[84] = ParameterDirection.Input;
                parameterDirections[85] = ParameterDirection.Input;
                parameterDirections[86] = ParameterDirection.Input;
                parameterDirections[87] = ParameterDirection.Input;
                parameterDirections[88] = ParameterDirection.Input;
                parameterDirections[89] = ParameterDirection.Input;
                parameterDirections[90] = ParameterDirection.Input;
                parameterDirections[91] = ParameterDirection.Input;
                parameterDirections[92] = ParameterDirection.Input;
                parameterDirections[93] = ParameterDirection.Input;
                parameterDirections[94] = ParameterDirection.Input;
                parameterDirections[95] = ParameterDirection.Input;
                parameterDirections[96] = ParameterDirection.Input;
                parameterDirections[97] = ParameterDirection.Input;
                parameterDirections[98] = ParameterDirection.Input;
                parameterDirections[99] = ParameterDirection.Input;
                parameterDirections[100] = ParameterDirection.Input;
                parameterDirections[101] = ParameterDirection.Input;
                parameterDirections[102] = ParameterDirection.Input;
                parameterDirections[103] = ParameterDirection.Input;
                parameterDirections[104] = ParameterDirection.Input;
                parameterDirections[105] = ParameterDirection.Input;
                parameterDirections[106] = ParameterDirection.Input;
                parameterDirections[107] = ParameterDirection.Input;
                parameterDirections[108] = ParameterDirection.Input;
                parameterDirections[109] = ParameterDirection.Input;
                parameterDirections[110] = ParameterDirection.Input;
                parameterDirections[111] = ParameterDirection.Input;
                parameterDirections[112] = ParameterDirection.Input;
                parameterDirections[113] = ParameterDirection.Input;
                parameterDirections[114] = ParameterDirection.Input;
                parameterDirections[115] = ParameterDirection.Input;
                parameterDirections[116] = ParameterDirection.Input;
                parameterDirections[117] = ParameterDirection.Input;
                parameterDirections[118] = ParameterDirection.Input;
                parameterDirections[119] = ParameterDirection.Input;
                parameterDirections[120] = ParameterDirection.Input;
                parameterDirections[121] = ParameterDirection.Input;
                parameterDirections[122] = ParameterDirection.Input;
                parameterDirections[123] = ParameterDirection.Input;
                parameterDirections[124] = ParameterDirection.Input;
                parameterDirections[125] = ParameterDirection.Input;
                parameterDirections[126] = ParameterDirection.Input;
                parameterDirections[127] = ParameterDirection.Input;
                parameterDirections[128] = ParameterDirection.Input;
                parameterDirections[129] = ParameterDirection.Input;
                parameterDirections[130] = ParameterDirection.Input;
                parameterDirections[131] = ParameterDirection.Input;
                parameterDirections[132] = ParameterDirection.Output;
                parameterDirections[133] = ParameterDirection.Input;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[134];
                parameterValues[0] = objDal.Sanitize_text(Id);
                parameterValues[1] = objDal.Sanitize_text(Job_id);
                parameterValues[2] = objDal.Sanitize_text(Job_apply_id);
                parameterValues[3] = objDal.Sanitize_text(Candidate_salutation);
                parameterValues[4] = objDal.Sanitize_text(Candidate_full_name);
                parameterValues[5] = objDal.Sanitize_text(Father_salutation);
                parameterValues[6] = objDal.Sanitize_text(Father_full_name);
                parameterValues[7] = objDal.Sanitize_text(Candidate_gender);
                parameterValues[8] = objDal.Sanitize_text(Candidate_marital_status);
                parameterValues[9] = objDal.Sanitize_text(Husband_salutation);
                parameterValues[10] = objDal.Sanitize_text(Candidate_husband_Name);
                parameterValues[11] = objDal.Sanitize_text(Candidate_nationality);
                parameterValues[12] = objDal.Sanitize_text(State_of_domicile);
                parameterValues[13] = objDal.Sanitize_text(Employment_exchane_no);
                parameterValues[14] = objDal.Sanitize_text(Candidate_DOB);
                parameterValues[15] = objDal.Sanitize_text(Age_as_on);
                parameterValues[16] = objDal.Sanitize_text(Candidate_religion);
                parameterValues[17] = objDal.Sanitize_text(Candidate_category);
                parameterValues[18] = objDal.Sanitize_text(Physical_disability_oh);
                parameterValues[19] = objDal.Sanitize_text(Physical_disability_hh);
                parameterValues[20] = objDal.Sanitize_text(Physical_disability_vh);
                parameterValues[21] = objDal.Sanitize_text(Physical_disability_percent);
                parameterValues[22] = objDal.Sanitize_text(Ex_serviceman);
                parameterValues[23] = objDal.Sanitize_text(Employee_of_mdl);
                parameterValues[24] = objDal.Sanitize_text(Age_relaxation_sought);
                parameterValues[25] = objDal.Sanitize_text(Com_correspond_address);
                parameterValues[26] = objDal.Sanitize_text(Com_city);
                parameterValues[27] = objDal.Sanitize_text(Com_state);
                parameterValues[28] = objDal.Sanitize_text(Com_pin_code);
                parameterValues[29] = objDal.Sanitize_text(Com_contact_no);
                parameterValues[30] = objDal.Sanitize_text(Com_office_no);
                parameterValues[31] = objDal.Sanitize_text(Com_mobile_no);
                parameterValues[32] = objDal.Sanitize_text(Com_near_railway_station);
                parameterValues[33] = objDal.Sanitize_text(Com_email);
                parameterValues[34] = objDal.Sanitize_text(Com_alternate_email);
                parameterValues[35] = objDal.Sanitize_text(Edu_ssc_institute);
                parameterValues[36] = objDal.Sanitize_text(Edu_ssc_degree);
                parameterValues[37] = objDal.Sanitize_text(Edu_ssc_specialization);
                parameterValues[38] = objDal.Sanitize_text(Edu_ssc_year_passing);
                parameterValues[39] = objDal.Sanitize_text(Edu_ssc_course_duration);
                parameterValues[40] = objDal.Sanitize_text(Edu_ssc_type_course);
                parameterValues[41] = objDal.Sanitize_text(Edu_ssc_grade);
                parameterValues[42] = objDal.Sanitize_text(Edu_ssc_percent);
                parameterValues[43] = objDal.Sanitize_text(Edu_hsc_institute);
                parameterValues[44] = objDal.Sanitize_text(Edu_hsc_degree);
                parameterValues[45] = objDal.Sanitize_text(Edu_hsc_specialization);
                parameterValues[46] = objDal.Sanitize_text(Edu_hsc_year_passing);
                parameterValues[47] = objDal.Sanitize_text(Edu_hsc_course_duration);
                parameterValues[48] = objDal.Sanitize_text(Edu_hsc_type_course);
                parameterValues[49] = objDal.Sanitize_text(Edu_hsc_grade);
                parameterValues[50] = objDal.Sanitize_text(Edu_hsc_percent);
                parameterValues[51] = objDal.Sanitize_text(Edu_degree_institute);
                parameterValues[52] = objDal.Sanitize_text(Edu_degree_degree);
                parameterValues[53] = objDal.Sanitize_text(Edu_degree_specialization);
                parameterValues[54] = objDal.Sanitize_text(Edu_degree_year_passing);
                parameterValues[55] = objDal.Sanitize_text(Edu_degree_course_duration);
                parameterValues[56] = objDal.Sanitize_text(Edu_degree_type_course);
                parameterValues[57] = objDal.Sanitize_text(Edu_degree_grade);
                parameterValues[58] = objDal.Sanitize_text(Edu_degree_percent);
                parameterValues[59] = objDal.Sanitize_text(Edu_post_graduation_institute);
                parameterValues[60] = objDal.Sanitize_text(Edu_post_graduation_degree);
                parameterValues[61] = objDal.Sanitize_text(Edu_post_graduation_specialization);
                parameterValues[62] = objDal.Sanitize_text(Edu_post_graduation_year_passing);
                parameterValues[63] = objDal.Sanitize_text(Edu_post_graduation_course_duration);
                parameterValues[64] = objDal.Sanitize_text(Edu_post_graduation_type_course);
                parameterValues[65] = objDal.Sanitize_text(Edu_post_graduation_grade);
                parameterValues[66] = objDal.Sanitize_text(Edu_post_graduation_percent);
                parameterValues[67] = objDal.Sanitize_text(Edu_any_other);
                parameterValues[68] = objDal.Sanitize_text(Edu_any_other_institute);
                parameterValues[69] = objDal.Sanitize_text(Edu_any_other_degree);
                parameterValues[70] = objDal.Sanitize_text(Edu_any_other_specialization);
                parameterValues[71] = objDal.Sanitize_text(Edu_any_other_year_passing);
                parameterValues[72] = objDal.Sanitize_text(Edu_any_other_course_duration);
                parameterValues[73] = objDal.Sanitize_text(Edu_any_other_type_course);
                parameterValues[74] = objDal.Sanitize_text(Edu_any_other_grade);
                parameterValues[75] = objDal.Sanitize_text(Edu_any_other_percent);
                parameterValues[76] = objDal.Sanitize_text(Edu_other_info);
                parameterValues[77] = objDal.Sanitize_text(Work_company_name1);
                parameterValues[78] = objDal.Sanitize_text(Work_type_company1);
                parameterValues[79] = objDal.Sanitize_text(Work_salary_payscale1);
                parameterValues[80] = objDal.Sanitize_text(Work_designation1);
                parameterValues[81] = objDal.Sanitize_text(Work_duraton_from1);
                parameterValues[82] = objDal.Sanitize_text(Work_duraton_to1);
                parameterValues[83] = objDal.Sanitize_text(Work_job_profile1);
                parameterValues[84] = objDal.Sanitize_text(Work_company_name2);
                parameterValues[85] = objDal.Sanitize_text(Work_type_company2);
                parameterValues[86] = objDal.Sanitize_text(Work_salary_payscale2);
                parameterValues[87] = objDal.Sanitize_text(Work_designation2);
                parameterValues[88] = objDal.Sanitize_text(Work_duraton_from2);
                parameterValues[89] = objDal.Sanitize_text(Work_duraton_to2);
                parameterValues[90] = objDal.Sanitize_text(Work_job_profile2);
                parameterValues[91] = objDal.Sanitize_text(Work_company_name3);
                parameterValues[92] = objDal.Sanitize_text(Work_type_company3);
                parameterValues[93] = objDal.Sanitize_text(Work_salary_payscale3);
                parameterValues[94] = objDal.Sanitize_text(Work_designation3);
                parameterValues[95] = objDal.Sanitize_text(Work_duraton_from3);
                parameterValues[96] = objDal.Sanitize_text(Work_duraton_to3);
                parameterValues[97] = objDal.Sanitize_text(Work_job_profile3);
                parameterValues[98] = objDal.Sanitize_text(Work_company_name4);
                parameterValues[99] = objDal.Sanitize_text(Work_type_company4);
                parameterValues[100] = objDal.Sanitize_text(Work_salary_payscale4);
                parameterValues[101] = objDal.Sanitize_text(Work_designation4);
                parameterValues[102] = objDal.Sanitize_text(Work_duraton_from4);
                parameterValues[103] = objDal.Sanitize_text(Work_duraton_to4);
                parameterValues[104] = objDal.Sanitize_text(Work_job_profile4);
                parameterValues[105] = objDal.Sanitize_text(Work_company_name5);
                parameterValues[106] = objDal.Sanitize_text(Work_type_company5);
                parameterValues[107] = objDal.Sanitize_text(Work_salary_payscale5);
                parameterValues[108] = objDal.Sanitize_text(Work_designation5);
                parameterValues[109] = objDal.Sanitize_text(Work_duraton_from5);
                parameterValues[110] = objDal.Sanitize_text(Work_duraton_to5);
                parameterValues[111] = objDal.Sanitize_text(Work_job_profile5);
                parameterValues[112] = objDal.Sanitize_text(Work_other_info);
                parameterValues[113] = objDal.Sanitize_text(Bank_name);
                parameterValues[114] = objDal.Sanitize_text(Bank_branch_name);
                parameterValues[115] = objDal.Sanitize_text(DD_number);
                parameterValues[116] = objDal.Sanitize_text(DD_date);
                parameterValues[117] = objDal.Sanitize_text(DD_amount);
                parameterValues[118] = objDal.Sanitize_text(Added_by);
                parameterValues[119] = objDal.Sanitize_text(Add_ip);
                parameterValues[120] = objDal.Sanitize_text(Photo);
                parameterValues[121] = objDal.Sanitize_text(Turnover_company1);
                parameterValues[122] = objDal.Sanitize_text(Turnover_company2);
                parameterValues[123] = objDal.Sanitize_text(Turnover_company3);
                parameterValues[124] = objDal.Sanitize_text(Turnover_company4);
                parameterValues[125] = objDal.Sanitize_text(Turnover_company5);
                parameterValues[126] = objDal.Sanitize_text(Exserviceman_exprience);
                parameterValues[127] = objDal.Sanitize_text(Can_signature);
                parameterValues[128] = objDal.Sanitize_text(Current_company);
                parameterValues[129] = objDal.Sanitize_text(Gate_reg_no);
                parameterValues[130] = objDal.Sanitize_text(Prev_job_apply_id);
                parameterValues[131] = objDal.Sanitize_text(Prev_job_title);
                parameterValues[132] = DBNull.Value;
                parameterValues[133] = objDal.Sanitize_text(MDL_empid);
                db.ParameterValues = parameterValues;

                db.UpdateRecords();
                GetReturnValues(db);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void Searchtbl_job_response_count_applyByID()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[Searchtbl_job_response_count_applyByID]";

                string[] parameterNames = new string[1];
                parameterNames[0] = Job_idName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[1];
                parameterTypes[0] = Job_idType;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[1];
                parameterDirections[0] = ParameterDirection.Input;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[1];
                parameterValues[0] = objDal.Sanitize_text(Job_id);
                db.ParameterValues = parameterValues;

                Dstbl_job_apply = db.GetRecords();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void Updatetbl_job_apply_reject_candidate()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[Updatetbl_job_apply_reject_candidate]";

                string[] parameterNames = new string[5];
                parameterNames[0] = IdName;
                parameterNames[1] = IsRejectName;
                parameterNames[2] = Why_rejectName;                    
                parameterNames[3] = successName;
                //New parameter                    
                parameterNames[4] = Reject_RemarkName;

                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[5];
                parameterTypes[0] = IdType;
                parameterTypes[1] = IsRejectType;
                parameterTypes[2] = Why_rejectType;                          
                parameterTypes[3] = successType;
                //New parameter                    
                parameterTypes[4] = Reject_RemarkType;

                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[5];
                parameterDirections[0] = ParameterDirection.Input;
                parameterDirections[1] = ParameterDirection.Input;
                parameterDirections[2] = ParameterDirection.Input;                                   
                parameterDirections[3] = ParameterDirection.Output;
                //New parameter
                parameterDirections[4] = ParameterDirection.Input; 

                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[5];
                parameterValues[0] = objDal.Sanitize_text(Id);
                parameterValues[1] = objDal.Sanitize_text(IsReject);
                parameterValues[2] = objDal.Sanitize_text(Why_reject);                            
                parameterValues[3] = DBNull.Value;
                //New parameter
                parameterValues[4] = objDal.Sanitize_text(Reject_Remark);

                db.ParameterValues = parameterValues;

                db.UpdateRecords();
                GetReturnValues(db);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void Updatetbl_job_apply_Accept_candidate()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[Updatetbl_job_apply_Accept_candidate]";

                string[] parameterNames = new string[4];
                parameterNames[0] = IdName;
                parameterNames[1] = IsRejectName;
                parameterNames[2] = Why_acceptName;
                parameterNames[3] = successName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[4];
                parameterTypes[0] = IdType;
                parameterTypes[1] = IsRejectType;
                parameterTypes[2] = Why_acceptType;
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
                parameterValues[1] = objDal.Sanitize_text(IsReject);
                parameterValues[2] = objDal.Sanitize_text(Why_accept);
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

        public void Inserttbl_job_apply_submit()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[uspInserttbl_job_apply_submit_apply]";

                string[] parameterNames = new string[151];
                parameterNames[0] = Job_idName;
                parameterNames[1] = Job_apply_idName;
                parameterNames[2] = Candidate_salutationName;
                parameterNames[3] = Candidate_full_nameName;
                parameterNames[4] = Father_salutationName;
                parameterNames[5] = Father_full_nameName;
                parameterNames[6] = Candidate_genderName;
                parameterNames[7] = Candidate_marital_statusName;
                parameterNames[8] = Husband_salutationName;
                parameterNames[9] = Candidate_husband_NameName;
                parameterNames[10] = Candidate_nationalityName;
                parameterNames[11] = State_of_domicileName;
                parameterNames[12] = Employment_exchane_noName;
                parameterNames[13] = Candidate_DOBName;
                parameterNames[14] = Age_as_onName;
                parameterNames[15] = Candidate_religionName;
                parameterNames[16] = Candidate_categoryName;
                parameterNames[17] = Physical_disability_ohName;
                parameterNames[18] = Physical_disability_hhName;
                parameterNames[19] = Physical_disability_vhName;
                parameterNames[20] = Physical_disability_percentName;
                parameterNames[21] = Ex_servicemanName;
                parameterNames[22] = Employee_of_mdlName;
                parameterNames[23] = Age_relaxation_soughtName;
                parameterNames[24] = Com_correspond_addressName;
                parameterNames[25] = Com_cityName;
                parameterNames[26] = Com_stateName;
                parameterNames[27] = Com_pin_codeName;
                parameterNames[28] = Com_contact_noName;
                parameterNames[29] = Com_office_noName;
                parameterNames[30] = Com_mobile_noName;
                parameterNames[31] = Com_near_railway_stationName;
                parameterNames[32] = Com_emailName;
                parameterNames[33] = Com_alternate_emailName;
                parameterNames[34] = Edu_ssc_instituteName;
                parameterNames[35] = Edu_ssc_degreeName;
                parameterNames[36] = Edu_ssc_specializationName;
                parameterNames[37] = Edu_ssc_year_passingName;
                parameterNames[38] = Edu_ssc_course_durationName;
                parameterNames[39] = Edu_ssc_type_courseName;
                parameterNames[40] = Edu_ssc_gradeName;
                parameterNames[41] = Edu_ssc_percentName;
                parameterNames[42] = Edu_hsc_instituteName;
                parameterNames[43] = Edu_hsc_degreeName;
                parameterNames[44] = Edu_hsc_specializationName;
                parameterNames[45] = Edu_hsc_year_passingName;
                parameterNames[46] = Edu_hsc_course_durationName;
                parameterNames[47] = Edu_hsc_type_courseName;
                parameterNames[48] = Edu_hsc_gradeName;
                parameterNames[49] = Edu_hsc_percentName;
                parameterNames[50] = Edu_degree_instituteName;
                parameterNames[51] = Edu_degree_degreeName;
                parameterNames[52] = Edu_degree_specializationName;
                parameterNames[53] = Edu_degree_year_passingName;
                parameterNames[54] = Edu_degree_course_durationName;
                parameterNames[55] = Edu_degree_type_courseName;
                parameterNames[56] = Edu_degree_gradeName;
                parameterNames[57] = Edu_degree_percentName;
                parameterNames[58] = Edu_post_graduation_instituteName;
                parameterNames[59] = Edu_post_graduation_degreeName;
                parameterNames[60] = Edu_post_graduation_specializationName;
                parameterNames[61] = Edu_post_graduation_year_passingName;
                parameterNames[62] = Edu_post_graduation_course_durationName;
                parameterNames[63] = Edu_post_graduation_type_courseName;
                parameterNames[64] = Edu_post_graduation_gradeName;
                parameterNames[65] = Edu_post_graduation_percentName;
                parameterNames[66] = Edu_any_otherName;
                parameterNames[67] = Edu_any_other_instituteName;
                parameterNames[68] = Edu_any_other_degreeName;
                parameterNames[69] = Edu_any_other_specializationName;
                parameterNames[70] = Edu_any_other_year_passingName;
                parameterNames[71] = Edu_any_other_course_durationName;
                parameterNames[72] = Edu_any_other_type_courseName;
                parameterNames[73] = Edu_any_other_gradeName;
                parameterNames[74] = Edu_any_other_percentName;
                parameterNames[75] = Edu_other_infoName;
                parameterNames[76] = Work_company_name1Name;
                parameterNames[77] = Work_type_company1Name;
                parameterNames[78] = Work_salary_payscale1Name;
                parameterNames[79] = Work_designation1Name;
                parameterNames[80] = Work_duraton_from1Name;
                parameterNames[81] = Work_duraton_to1Name;
                parameterNames[82] = Work_job_profile1Name;
                parameterNames[83] = Work_company_name2Name;
                parameterNames[84] = Work_type_company2Name;
                parameterNames[85] = Work_salary_payscale2Name;
                parameterNames[86] = Work_designation2Name;
                parameterNames[87] = Work_duraton_from2Name;
                parameterNames[88] = Work_duraton_to2Name;
                parameterNames[89] = Work_job_profile2Name;
                parameterNames[90] = Work_company_name3Name;
                parameterNames[91] = Work_type_company3Name;
                parameterNames[92] = Work_salary_payscale3Name;
                parameterNames[93] = Work_designation3Name;
                parameterNames[94] = Work_duraton_from3Name;
                parameterNames[95] = Work_duraton_to3Name;
                parameterNames[96] = Work_job_profile3Name;
                parameterNames[97] = Work_company_name4Name;
                parameterNames[98] = Work_type_company4Name;
                parameterNames[99] = Work_salary_payscale4Name;
                parameterNames[100] = Work_designation4Name;
                parameterNames[101] = Work_duraton_from4Name;
                parameterNames[102] = Work_duraton_to4Name;
                parameterNames[103] = Work_job_profile4Name;
                parameterNames[104] = Work_company_name5Name;
                parameterNames[105] = Work_type_company5Name;
                parameterNames[106] = Work_salary_payscale5Name;
                parameterNames[107] = Work_designation5Name;
                parameterNames[108] = Work_duraton_from5Name;
                parameterNames[109] = Work_duraton_to5Name;
                parameterNames[110] = Work_job_profile5Name;
                parameterNames[111] = Work_other_infoName;
                parameterNames[112] = Bank_nameName;
                parameterNames[113] = Bank_branch_nameName;
                parameterNames[114] = DD_numberName;
                parameterNames[115] = DD_dateName;
                parameterNames[116] = DD_amountName;
                parameterNames[117] = Added_byName;
                parameterNames[118] = Add_ipName;
                parameterNames[119] = successName;
                parameterNames[120] = PhotoName;
                parameterNames[121] = Turnover_company1Name;
                parameterNames[122] = Turnover_company2Name;
                parameterNames[123] = Turnover_company3Name;
                parameterNames[124] = Turnover_company4Name;
                parameterNames[125] = Turnover_company5Name;
                parameterNames[126] = Exserviceman_exprienceName;
                parameterNames[127] = Can_signatureName;
                parameterNames[128] = Current_companyName;
                parameterNames[129] = Gate_reg_noName;
                parameterNames[130] = Prev_job_apply_idName;
                parameterNames[131] = Prev_job_titleName;
                parameterNames[132] = success1Name;
                parameterNames[133] = MDL_empidName;
                //New Parameter
                parameterNames[134] = Work_company_name6Name;
                parameterNames[135] = Work_type_company6Name;
                parameterNames[136] = Work_salary_payscale6Name;
                parameterNames[137] = Work_designation6Name;
                parameterNames[138] = Work_duraton_from6Name;
                parameterNames[139] = Work_duraton_to6Name;
                parameterNames[140] = Work_job_profile6Name;
                parameterNames[141] = Turnover_company6Name;
                parameterNames[142] = Work_company_name7Name;
                parameterNames[143] = Work_type_company7Name;
                parameterNames[144] = Work_salary_payscale7Name;
                parameterNames[145] = Work_designation7Name;
                parameterNames[146] = Work_duraton_from7Name;
                parameterNames[147] = Work_duraton_to7Name;
                parameterNames[148] = Work_job_profile7Name;
                parameterNames[149] = Turnover_company7Name;
                parameterNames[150] = Test_CenterName;

                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[151];
                parameterTypes[0] = Job_idType;
                parameterTypes[1] = Job_apply_idType;
                parameterTypes[2] = Candidate_salutationType;
                parameterTypes[3] = Candidate_full_nameType;
                parameterTypes[4] = Father_salutationType;
                parameterTypes[5] = Father_full_nameType;
                parameterTypes[6] = Candidate_genderType;
                parameterTypes[7] = Candidate_marital_statusType;
                parameterTypes[8] = Husband_salutationType;
                parameterTypes[9] = Candidate_husband_NameType;
                parameterTypes[10] = Candidate_nationalityType;
                parameterTypes[11] = State_of_domicileType;
                parameterTypes[12] = Employment_exchane_noType;
                parameterTypes[13] = Candidate_DOBType;
                parameterTypes[14] = Age_as_onType;
                parameterTypes[15] = Candidate_religionType;
                parameterTypes[16] = Candidate_categoryType;
                parameterTypes[17] = Physical_disability_ohType;
                parameterTypes[18] = Physical_disability_hhType;
                parameterTypes[19] = Physical_disability_vhType;
                parameterTypes[20] = Physical_disability_percentType;
                parameterTypes[21] = Ex_servicemanType;
                parameterTypes[22] = Employee_of_mdlType;
                parameterTypes[23] = Age_relaxation_soughtType;
                parameterTypes[24] = Com_correspond_addressType;
                parameterTypes[25] = Com_cityType;
                parameterTypes[26] = Com_stateType;
                parameterTypes[27] = Com_pin_codeType;
                parameterTypes[28] = Com_contact_noType;
                parameterTypes[29] = Com_office_noType;
                parameterTypes[30] = Com_mobile_noType;
                parameterTypes[31] = Com_near_railway_stationType;
                parameterTypes[32] = Com_emailType;
                parameterTypes[33] = Com_alternate_emailType;
                parameterTypes[34] = Edu_ssc_instituteType;
                parameterTypes[35] = Edu_ssc_degreeType;
                parameterTypes[36] = Edu_ssc_specializationType;
                parameterTypes[37] = Edu_ssc_year_passingType;
                parameterTypes[38] = Edu_ssc_course_durationType;
                parameterTypes[39] = Edu_ssc_type_courseType;
                parameterTypes[40] = Edu_ssc_gradeType;
                parameterTypes[41] = Edu_ssc_percentType;
                parameterTypes[42] = Edu_hsc_instituteType;
                parameterTypes[43] = Edu_hsc_degreeType;
                parameterTypes[44] = Edu_hsc_specializationType;
                parameterTypes[45] = Edu_hsc_year_passingType;
                parameterTypes[46] = Edu_hsc_course_durationType;
                parameterTypes[47] = Edu_hsc_type_courseType;
                parameterTypes[48] = Edu_hsc_gradeType;
                parameterTypes[49] = Edu_hsc_percentType;
                parameterTypes[50] = Edu_degree_instituteType;
                parameterTypes[51] = Edu_degree_degreeType;
                parameterTypes[52] = Edu_degree_specializationType;
                parameterTypes[53] = Edu_degree_year_passingType;
                parameterTypes[54] = Edu_degree_course_durationType;
                parameterTypes[55] = Edu_degree_type_courseType;
                parameterTypes[56] = Edu_degree_gradeType;
                parameterTypes[57] = Edu_degree_percentType;
                parameterTypes[58] = Edu_post_graduation_instituteType;
                parameterTypes[59] = Edu_post_graduation_degreeType;
                parameterTypes[60] = Edu_post_graduation_specializationType;
                parameterTypes[61] = Edu_post_graduation_year_passingType;
                parameterTypes[62] = Edu_post_graduation_course_durationType;
                parameterTypes[63] = Edu_post_graduation_type_courseType;
                parameterTypes[64] = Edu_post_graduation_gradeType;
                parameterTypes[65] = Edu_post_graduation_percentType;
                parameterTypes[66] = Edu_any_otherType;
                parameterTypes[67] = Edu_any_other_instituteType;
                parameterTypes[68] = Edu_any_other_degreeType;
                parameterTypes[69] = Edu_any_other_specializationType;
                parameterTypes[70] = Edu_any_other_year_passingType;
                parameterTypes[71] = Edu_any_other_course_durationType;
                parameterTypes[72] = Edu_any_other_type_courseType;
                parameterTypes[73] = Edu_any_other_gradeType;
                parameterTypes[74] = Edu_any_other_percentType;
                parameterTypes[75] = Edu_other_infoType;
                parameterTypes[76] = Work_company_name1Type;
                parameterTypes[77] = Work_type_company1Type;
                parameterTypes[78] = Work_salary_payscale1Type;
                parameterTypes[79] = Work_designation1Type;
                parameterTypes[80] = Work_duraton_from1Type;
                parameterTypes[81] = Work_duraton_to1Type;
                parameterTypes[82] = Work_job_profile1Type;
                parameterTypes[83] = Work_company_name2Type;
                parameterTypes[84] = Work_type_company2Type;
                parameterTypes[85] = Work_salary_payscale2Type;
                parameterTypes[86] = Work_designation2Type;
                parameterTypes[87] = Work_duraton_from2Type;
                parameterTypes[88] = Work_duraton_to2Type;
                parameterTypes[89] = Work_job_profile2Type;
                parameterTypes[90] = Work_company_name3Type;
                parameterTypes[91] = Work_type_company3Type;
                parameterTypes[92] = Work_salary_payscale3Type;
                parameterTypes[93] = Work_designation3Type;
                parameterTypes[94] = Work_duraton_from3Type;
                parameterTypes[95] = Work_duraton_to3Type;
                parameterTypes[96] = Work_job_profile3Type;
                parameterTypes[97] = Work_company_name4Type;
                parameterTypes[98] = Work_type_company4Type;
                parameterTypes[99] = Work_salary_payscale4Type;
                parameterTypes[100] = Work_designation4Type;
                parameterTypes[101] = Work_duraton_from4Type;
                parameterTypes[102] = Work_duraton_to4Type;
                parameterTypes[103] = Work_job_profile4Type;
                parameterTypes[104] = Work_company_name5Type;
                parameterTypes[105] = Work_type_company5Type;
                parameterTypes[106] = Work_salary_payscale5Type;
                parameterTypes[107] = Work_designation5Type;
                parameterTypes[108] = Work_duraton_from5Type;
                parameterTypes[109] = Work_duraton_to5Type;
                parameterTypes[110] = Work_job_profile5Type;
                parameterTypes[111] = Work_other_infoType;
                parameterTypes[112] = Bank_nameType;
                parameterTypes[113] = Bank_branch_nameType;
                parameterTypes[114] = DD_numberType;
                parameterTypes[115] = DD_dateType;
                parameterTypes[116] = DD_amountType;
                parameterTypes[117] = Added_byType;
                parameterTypes[118] = Add_ipType;
                parameterTypes[119] = successType;
                parameterTypes[120] = PhotoType;
                parameterTypes[121] = Turnover_company1Type;
                parameterTypes[122] = Turnover_company2Type;
                parameterTypes[123] = Turnover_company3Type;
                parameterTypes[124] = Turnover_company4Type;
                parameterTypes[125] = Turnover_company5Type;
                parameterTypes[126] = Exserviceman_exprienceType;
                parameterTypes[127] = Can_signatureType;
                parameterTypes[128] = Current_companyType;
                parameterTypes[129] = Gate_reg_notype;
                parameterTypes[130] = Prev_job_apply_idtype;
                parameterTypes[131] = Prev_job_titletype;
                parameterTypes[132] = success1Type;
                parameterTypes[133] = MDL_empidType;
                //New Parameter
                parameterTypes[134] = Work_company_name6Type;
                parameterTypes[135] = Work_type_company6Type;
                parameterTypes[136] = Work_salary_payscale6Type;
                parameterTypes[137] = Work_designation6Type;
                parameterTypes[138] = Work_duraton_from6Type;
                parameterTypes[139] = Work_duraton_to6Type;
                parameterTypes[140] = Work_job_profile6Type;
                parameterTypes[141] = Turnover_company6Type;
                parameterTypes[142] = Work_company_name7Type;
                parameterTypes[143] = Work_type_company7Type;
                parameterTypes[144] = Work_salary_payscale7Type;
                parameterTypes[145] = Work_designation7Type;
                parameterTypes[146] = Work_duraton_from7Type;
                parameterTypes[147] = Work_duraton_to7Type;
                parameterTypes[148] = Work_job_profile7Type;
                parameterTypes[149] = Turnover_company7Type;
                parameterTypes[150] = Test_CenterType;

                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[151];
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
                parameterDirections[55] = ParameterDirection.Input;
                parameterDirections[56] = ParameterDirection.Input;
                parameterDirections[57] = ParameterDirection.Input;
                parameterDirections[58] = ParameterDirection.Input;
                parameterDirections[59] = ParameterDirection.Input;
                parameterDirections[60] = ParameterDirection.Input;
                parameterDirections[61] = ParameterDirection.Input;
                parameterDirections[62] = ParameterDirection.Input;
                parameterDirections[63] = ParameterDirection.Input;
                parameterDirections[64] = ParameterDirection.Input;
                parameterDirections[65] = ParameterDirection.Input;
                parameterDirections[66] = ParameterDirection.Input;
                parameterDirections[67] = ParameterDirection.Input;
                parameterDirections[68] = ParameterDirection.Input;
                parameterDirections[69] = ParameterDirection.Input;
                parameterDirections[70] = ParameterDirection.Input;
                parameterDirections[71] = ParameterDirection.Input;
                parameterDirections[72] = ParameterDirection.Input;
                parameterDirections[73] = ParameterDirection.Input;
                parameterDirections[74] = ParameterDirection.Input;
                parameterDirections[75] = ParameterDirection.Input;
                parameterDirections[76] = ParameterDirection.Input;
                parameterDirections[77] = ParameterDirection.Input;
                parameterDirections[78] = ParameterDirection.Input;
                parameterDirections[79] = ParameterDirection.Input;
                parameterDirections[80] = ParameterDirection.Input;
                parameterDirections[81] = ParameterDirection.Input;
                parameterDirections[82] = ParameterDirection.Input;
                parameterDirections[83] = ParameterDirection.Input;
                parameterDirections[84] = ParameterDirection.Input;
                parameterDirections[85] = ParameterDirection.Input;
                parameterDirections[86] = ParameterDirection.Input;
                parameterDirections[87] = ParameterDirection.Input;
                parameterDirections[88] = ParameterDirection.Input;
                parameterDirections[89] = ParameterDirection.Input;
                parameterDirections[90] = ParameterDirection.Input;
                parameterDirections[91] = ParameterDirection.Input;
                parameterDirections[92] = ParameterDirection.Input;
                parameterDirections[93] = ParameterDirection.Input;
                parameterDirections[94] = ParameterDirection.Input;
                parameterDirections[95] = ParameterDirection.Input;
                parameterDirections[96] = ParameterDirection.Input;
                parameterDirections[97] = ParameterDirection.Input;
                parameterDirections[98] = ParameterDirection.Input;
                parameterDirections[99] = ParameterDirection.Input;
                parameterDirections[100] = ParameterDirection.Input;
                parameterDirections[101] = ParameterDirection.Input;
                parameterDirections[102] = ParameterDirection.Input;
                parameterDirections[103] = ParameterDirection.Input;
                parameterDirections[104] = ParameterDirection.Input;
                parameterDirections[105] = ParameterDirection.Input;
                parameterDirections[106] = ParameterDirection.Input;
                parameterDirections[107] = ParameterDirection.Input;
                parameterDirections[108] = ParameterDirection.Input;
                parameterDirections[109] = ParameterDirection.Input;
                parameterDirections[110] = ParameterDirection.Input;
                parameterDirections[111] = ParameterDirection.Input;
                parameterDirections[112] = ParameterDirection.Input;
                parameterDirections[113] = ParameterDirection.Input;
                parameterDirections[114] = ParameterDirection.Input;
                parameterDirections[115] = ParameterDirection.Input;
                parameterDirections[116] = ParameterDirection.Input;
                parameterDirections[117] = ParameterDirection.Input;
                parameterDirections[118] = ParameterDirection.Input;
                parameterDirections[119] = ParameterDirection.Output;
                parameterDirections[120] = ParameterDirection.Input;
                parameterDirections[121] = ParameterDirection.Input;
                parameterDirections[122] = ParameterDirection.Input;
                parameterDirections[123] = ParameterDirection.Input;
                parameterDirections[124] = ParameterDirection.Input;
                parameterDirections[125] = ParameterDirection.Input;
                parameterDirections[126] = ParameterDirection.Input;
                parameterDirections[127] = ParameterDirection.Input;
                parameterDirections[128] = ParameterDirection.Input;
                parameterDirections[129] = ParameterDirection.Input;
                parameterDirections[130] = ParameterDirection.Input;
                parameterDirections[131] = ParameterDirection.Input;
                parameterDirections[132] = ParameterDirection.Output;
                parameterDirections[133] = ParameterDirection.Input;
                //New Parameter
                parameterDirections[134] = ParameterDirection.Input;
                parameterDirections[135] = ParameterDirection.Input;
                parameterDirections[136] = ParameterDirection.Input;
                parameterDirections[137] = ParameterDirection.Input;
                parameterDirections[138] = ParameterDirection.Input;
                parameterDirections[139] = ParameterDirection.Input;
                parameterDirections[140] = ParameterDirection.Input;
                parameterDirections[141] = ParameterDirection.Input;
                parameterDirections[142] = ParameterDirection.Input;
                parameterDirections[143] = ParameterDirection.Input;
                parameterDirections[144] = ParameterDirection.Input;
                parameterDirections[145] = ParameterDirection.Input;
                parameterDirections[146] = ParameterDirection.Input;
                parameterDirections[147] = ParameterDirection.Input;
                parameterDirections[148] = ParameterDirection.Input;
                parameterDirections[149] = ParameterDirection.Input;
                parameterDirections[150] = ParameterDirection.Input;

                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[151];
                parameterValues[0] = objDal.Sanitize_text(Job_id);
                parameterValues[1] = objDal.Sanitize_text(Job_apply_id);
                parameterValues[2] = objDal.Sanitize_text(Candidate_salutation);
                parameterValues[3] = objDal.Sanitize_text(Candidate_full_name);
                parameterValues[4] = objDal.Sanitize_text(Father_salutation);
                parameterValues[5] = objDal.Sanitize_text(Father_full_name);
                parameterValues[6] = objDal.Sanitize_text(Candidate_gender);
                parameterValues[7] = objDal.Sanitize_text(Candidate_marital_status);
                parameterValues[8] = objDal.Sanitize_text(Husband_salutation);
                parameterValues[9] = objDal.Sanitize_text(Candidate_husband_Name);
                parameterValues[10] = objDal.Sanitize_text(Candidate_nationality);
                parameterValues[11] = objDal.Sanitize_text(State_of_domicile);
                parameterValues[12] = objDal.Sanitize_text(Employment_exchane_no);
                parameterValues[13] = objDal.Sanitize_text(Candidate_DOB);
                parameterValues[14] = objDal.Sanitize_text(Age_as_on);
                parameterValues[15] = objDal.Sanitize_text(Candidate_religion);
                parameterValues[16] = objDal.Sanitize_text(Candidate_category);
                parameterValues[17] = objDal.Sanitize_text(Physical_disability_oh);
                parameterValues[18] = objDal.Sanitize_text(Physical_disability_hh);
                parameterValues[19] = objDal.Sanitize_text(Physical_disability_vh);
                parameterValues[20] = objDal.Sanitize_text(Physical_disability_percent);
                parameterValues[21] = objDal.Sanitize_text(Ex_serviceman);
                parameterValues[22] = objDal.Sanitize_text(Employee_of_mdl);
                parameterValues[23] = objDal.Sanitize_text(Age_relaxation_sought);
                parameterValues[24] = objDal.Sanitize_text(Com_correspond_address);
                parameterValues[25] = objDal.Sanitize_text(Com_city);
                parameterValues[26] = objDal.Sanitize_text(Com_state);
                parameterValues[27] = objDal.Sanitize_text(Com_pin_code);
                parameterValues[28] = objDal.Sanitize_text(Com_contact_no);
                parameterValues[29] = objDal.Sanitize_text(Com_office_no);
                parameterValues[30] = objDal.Sanitize_text(Com_mobile_no);
                parameterValues[31] = objDal.Sanitize_text(Com_near_railway_station);
                parameterValues[32] = objDal.Sanitize_text(Com_email);
                parameterValues[33] = objDal.Sanitize_text(Com_alternate_email);
                parameterValues[34] = objDal.Sanitize_text(Edu_ssc_institute);
                parameterValues[35] = objDal.Sanitize_text(Edu_ssc_degree);
                parameterValues[36] = objDal.Sanitize_text(Edu_ssc_specialization);
                parameterValues[37] = objDal.Sanitize_text(Edu_ssc_year_passing);
                parameterValues[38] = objDal.Sanitize_text(Edu_ssc_course_duration);
                parameterValues[39] = objDal.Sanitize_text(Edu_ssc_type_course);
                parameterValues[40] = objDal.Sanitize_text(Edu_ssc_grade);
                parameterValues[41] = objDal.Sanitize_text(Edu_ssc_percent);
                parameterValues[42] = objDal.Sanitize_text(Edu_hsc_institute);
                parameterValues[43] = objDal.Sanitize_text(Edu_hsc_degree);
                parameterValues[44] = objDal.Sanitize_text(Edu_hsc_specialization);
                parameterValues[45] = objDal.Sanitize_text(Edu_hsc_year_passing);
                parameterValues[46] = objDal.Sanitize_text(Edu_hsc_course_duration);
                parameterValues[47] = objDal.Sanitize_text(Edu_hsc_type_course);
                parameterValues[48] = objDal.Sanitize_text(Edu_hsc_grade);
                parameterValues[49] = objDal.Sanitize_text(Edu_hsc_percent);
                parameterValues[50] = objDal.Sanitize_text(Edu_degree_institute);
                parameterValues[51] = objDal.Sanitize_text(Edu_degree_degree);
                parameterValues[52] = objDal.Sanitize_text(Edu_degree_specialization);
                parameterValues[53] = objDal.Sanitize_text(Edu_degree_year_passing);
                parameterValues[54] = objDal.Sanitize_text(Edu_degree_course_duration);
                parameterValues[55] = objDal.Sanitize_text(Edu_degree_type_course);
                parameterValues[56] = objDal.Sanitize_text(Edu_degree_grade);
                parameterValues[57] = objDal.Sanitize_text(Edu_degree_percent);
                parameterValues[58] = objDal.Sanitize_text(Edu_post_graduation_institute);
                parameterValues[59] = objDal.Sanitize_text(Edu_post_graduation_degree);
                parameterValues[60] = objDal.Sanitize_text(Edu_post_graduation_specialization);
                parameterValues[61] = objDal.Sanitize_text(Edu_post_graduation_year_passing);
                parameterValues[62] = objDal.Sanitize_text(Edu_post_graduation_course_duration);
                parameterValues[63] = objDal.Sanitize_text(Edu_post_graduation_type_course);
                parameterValues[64] = objDal.Sanitize_text(Edu_post_graduation_grade);
                parameterValues[65] = objDal.Sanitize_text(Edu_post_graduation_percent);
                parameterValues[66] = objDal.Sanitize_text(Edu_any_other);
                parameterValues[67] = objDal.Sanitize_text(Edu_any_other_institute);
                parameterValues[68] = objDal.Sanitize_text(Edu_any_other_degree);
                parameterValues[69] = objDal.Sanitize_text(Edu_any_other_specialization);
                parameterValues[70] = objDal.Sanitize_text(Edu_any_other_year_passing);
                parameterValues[71] = objDal.Sanitize_text(Edu_any_other_course_duration);
                parameterValues[72] = objDal.Sanitize_text(Edu_any_other_type_course);
                parameterValues[73] = objDal.Sanitize_text(Edu_any_other_grade);
                parameterValues[74] = objDal.Sanitize_text(Edu_any_other_percent);
                parameterValues[75] = objDal.Sanitize_text(Edu_other_info);
                parameterValues[76] = objDal.Sanitize_text(Work_company_name1);
                parameterValues[77] = objDal.Sanitize_text(Work_type_company1);
                parameterValues[78] = objDal.Sanitize_text(Work_salary_payscale1);
                parameterValues[79] = objDal.Sanitize_text(Work_designation1);
                parameterValues[80] = objDal.Sanitize_text(Work_duraton_from1);
                parameterValues[81] = objDal.Sanitize_text(Work_duraton_to1);
                parameterValues[82] = objDal.Sanitize_text(Work_job_profile1);
                parameterValues[83] = objDal.Sanitize_text(Work_company_name2);
                parameterValues[84] = objDal.Sanitize_text(Work_type_company2);
                parameterValues[85] = objDal.Sanitize_text(Work_salary_payscale2);
                parameterValues[86] = objDal.Sanitize_text(Work_designation2);
                parameterValues[87] = objDal.Sanitize_text(Work_duraton_from2);
                parameterValues[88] = objDal.Sanitize_text(Work_duraton_to2);
                parameterValues[89] = objDal.Sanitize_text(Work_job_profile2);
                parameterValues[90] = objDal.Sanitize_text(Work_company_name3);
                parameterValues[91] = objDal.Sanitize_text(Work_type_company3);
                parameterValues[92] = objDal.Sanitize_text(Work_salary_payscale3);
                parameterValues[93] = objDal.Sanitize_text(Work_designation3);
                parameterValues[94] = objDal.Sanitize_text(Work_duraton_from3);
                parameterValues[95] = objDal.Sanitize_text(Work_duraton_to3);
                parameterValues[96] = objDal.Sanitize_text(Work_job_profile3);
                parameterValues[97] = objDal.Sanitize_text(Work_company_name4);
                parameterValues[98] = objDal.Sanitize_text(Work_type_company4);
                parameterValues[99] = objDal.Sanitize_text(Work_salary_payscale4);
                parameterValues[100] = objDal.Sanitize_text(Work_designation4);
                parameterValues[101] = objDal.Sanitize_text(Work_duraton_from4);
                parameterValues[102] = objDal.Sanitize_text(Work_duraton_to4);
                parameterValues[103] = objDal.Sanitize_text(Work_job_profile4);
                parameterValues[104] = objDal.Sanitize_text(Work_company_name5);
                parameterValues[105] = objDal.Sanitize_text(Work_type_company5);
                parameterValues[106] = objDal.Sanitize_text(Work_salary_payscale5);
                parameterValues[107] = objDal.Sanitize_text(Work_designation5);
                parameterValues[108] = objDal.Sanitize_text(Work_duraton_from5);
                parameterValues[109] = objDal.Sanitize_text(Work_duraton_to5);
                parameterValues[110] = objDal.Sanitize_text(Work_job_profile5);
                parameterValues[111] = objDal.Sanitize_text(Work_other_info);
                parameterValues[112] = objDal.Sanitize_text(Bank_name);
                parameterValues[113] = objDal.Sanitize_text(Bank_branch_name);
                parameterValues[114] = objDal.Sanitize_text(DD_number);
                parameterValues[115] = objDal.Sanitize_text(DD_date);
                parameterValues[116] = objDal.Sanitize_text(DD_amount);
                parameterValues[117] = objDal.Sanitize_text(Added_by);
                parameterValues[118] = objDal.Sanitize_text(Add_ip);
                parameterValues[119] = DBNull.Value;
                parameterValues[120] = objDal.Sanitize_text(Photo);
                parameterValues[121] = objDal.Sanitize_text(Turnover_company1);
                parameterValues[122] = objDal.Sanitize_text(Turnover_company2);
                parameterValues[123] = objDal.Sanitize_text(Turnover_company3);
                parameterValues[124] = objDal.Sanitize_text(Turnover_company4);
                parameterValues[125] = objDal.Sanitize_text(Turnover_company5);
                parameterValues[126] = objDal.Sanitize_text(Exserviceman_exprience);
                parameterValues[127] = objDal.Sanitize_text(Can_signature);
                parameterValues[128] = objDal.Sanitize_text(Current_company);
                parameterValues[129] = objDal.Sanitize_text(Gate_reg_no);
                parameterValues[130] = objDal.Sanitize_text(Prev_job_apply_id);
                parameterValues[131] = objDal.Sanitize_text(Prev_job_title);
                parameterValues[132] = DBNull.Value;
                parameterValues[133] = objDal.Sanitize_text(MDL_empid);
                //New Parameter
                parameterValues[134] = objDal.Sanitize_text(Work_company_name6);
                parameterValues[135] = objDal.Sanitize_text(Work_type_company6);
                parameterValues[136] = objDal.Sanitize_text(Work_salary_payscale6);
                parameterValues[137] = objDal.Sanitize_text(Work_designation6);
                parameterValues[138] = objDal.Sanitize_text(Work_duraton_from6);
                parameterValues[139] = objDal.Sanitize_text(Work_duraton_to6);
                parameterValues[140] = objDal.Sanitize_text(Work_job_profile6);
                parameterValues[141] = objDal.Sanitize_text(Turnover_company6);
                parameterValues[142] = objDal.Sanitize_text(Work_company_name7);
                parameterValues[143] = objDal.Sanitize_text(Work_type_company7);
                parameterValues[144] = objDal.Sanitize_text(Work_salary_payscale7);
                parameterValues[145] = objDal.Sanitize_text(Work_designation7);
                parameterValues[146] = objDal.Sanitize_text(Work_duraton_from7);
                parameterValues[147] = objDal.Sanitize_text(Work_duraton_to7);
                parameterValues[148] = objDal.Sanitize_text(Work_job_profile7);
                parameterValues[149] = objDal.Sanitize_text(Turnover_company7);
                parameterValues[150] = objDal.Sanitize_text(Test_Center);

                db.ParameterValues = parameterValues;

                db.InsertRecords();
                GetReturnValues(db);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void Download_applicant_detailsbyjobid()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[uspDownload_applicant_detailsbyjobid]";

                string[] parameterNames = new string[1];
                parameterNames[0] = Job_idName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[1];
                parameterTypes[0] = Job_idType;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[1];
                parameterDirections[0] = ParameterDirection.Input;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[1];
                parameterValues[0] = objDal.Sanitize_text(Job_id);
                db.ParameterValues = parameterValues;

                Dstbl_job_apply = db.GetRecords();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void Search_candidate_by_emailid_regno_name()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[uspSearchtbl_search_candidate_details]";

                string[] parameterNames = new string[4];
                parameterNames[0] = Candidate_full_nameName;
                parameterNames[1] = Job_apply_idName;
                parameterNames[2] = Com_emailName;
                parameterNames[3] = Candidate_categoryName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[4];
                parameterTypes[0] = Candidate_full_nameType;
                parameterTypes[1] = Job_apply_idType;
                parameterTypes[2] = Com_emailType;
                parameterTypes[3] = Candidate_categoryType;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[4];
                parameterDirections[0] = ParameterDirection.Input;
                parameterDirections[1] = ParameterDirection.Input;
                parameterDirections[2] = ParameterDirection.Input;
                parameterDirections[3] = ParameterDirection.Input;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[4];
                parameterValues[0] = objDal.Sanitize_text(Candidate_full_name);
                parameterValues[1] = objDal.Sanitize_text(Job_apply_id);
                parameterValues[2] = objDal.Sanitize_text(Com_email);
                parameterValues[3] = objDal.Sanitize_text(Candidate_category);
                db.ParameterValues = parameterValues;

                Dstbl_job_apply = db.GetRecords();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void Updatetbl_job_apply_validation()
        {
          try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[uspUpdatetbl_job_apply_validation]";

                string[] parameterNames = new string[3];
                parameterNames[0] = Job_apply_idName;
                parameterNames[1] = Com_emailName;
                parameterNames[2] = successName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[3];
                parameterTypes[0] = Job_apply_idType;
                parameterTypes[1] = Com_emailType;
                parameterTypes[2] = successType;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[3];
                parameterDirections[0] = ParameterDirection.Input;
                parameterDirections[1] = ParameterDirection.Input;
                parameterDirections[2] = ParameterDirection.Output;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[3];
                parameterValues[0] = objDal.Sanitize_text(Job_apply_id);
                parameterValues[1] = objDal.Sanitize_text(Com_email);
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

        /// <summary>
        /// Retrives data from database
        /// <summary>
        public void Selecttbl_job_applyByRefID()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[uspSelect_tbl_job_apply]";

                string[] parameterNames = new string[2];
                parameterNames[0] = Job_apply_idName;
                parameterNames[1] = Com_emailName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[2];
                parameterTypes[0] = Job_apply_idType;
                parameterTypes[1] = Com_emailType;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[2];
                parameterDirections[0] = ParameterDirection.Input;
                parameterDirections[1] = ParameterDirection.Input;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[2];
                parameterValues[0] = objDal.Sanitize_text(Job_apply_id);
                parameterValues[1] = objDal.Sanitize_text(Com_email);
                db.ParameterValues = parameterValues;

                Dstbl_job_apply = db.GetRecords();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void Updatetbl_job_apply_by_Job_apply_id()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[uspUpdatetbl_job_apply_by_job_apply_id]";

                string[] parameterNames = new string[150];
                parameterNames[0] = IdName;
                parameterNames[1] = Job_idName;
                parameterNames[2] = Job_apply_idName;
                parameterNames[3] = Candidate_salutationName;
                parameterNames[4] = Candidate_full_nameName;
                parameterNames[5] = Father_salutationName;
                parameterNames[6] = Father_full_nameName;
                parameterNames[7] = Candidate_genderName;
                parameterNames[8] = Candidate_marital_statusName;
                parameterNames[9] = Husband_salutationName;
                parameterNames[10] = Candidate_husband_NameName;
                parameterNames[11] = Candidate_nationalityName;
                parameterNames[12] = State_of_domicileName;
                parameterNames[13] = Employment_exchane_noName;
                parameterNames[14] = Candidate_DOBName;
                parameterNames[15] = Age_as_onName;
                parameterNames[16] = Candidate_religionName;
                parameterNames[17] = Candidate_categoryName;
                parameterNames[18] = Physical_disability_ohName;
                parameterNames[19] = Physical_disability_hhName;
                parameterNames[20] = Physical_disability_vhName;
                parameterNames[21] = Physical_disability_percentName;
                parameterNames[22] = Ex_servicemanName;
                parameterNames[23] = Employee_of_mdlName;
                parameterNames[24] = Age_relaxation_soughtName;
                parameterNames[25] = Com_correspond_addressName;
                parameterNames[26] = Com_cityName;
                parameterNames[27] = Com_stateName;
                parameterNames[28] = Com_pin_codeName;
                parameterNames[29] = Com_contact_noName;
                parameterNames[30] = Com_office_noName;
                parameterNames[31] = Com_mobile_noName;
                parameterNames[32] = Com_near_railway_stationName;
                parameterNames[33] = Com_emailName;
                parameterNames[34] = Com_alternate_emailName;
                parameterNames[35] = Edu_ssc_instituteName;
                parameterNames[36] = Edu_ssc_degreeName;
                parameterNames[37] = Edu_ssc_specializationName;
                parameterNames[38] = Edu_ssc_year_passingName;
                parameterNames[39] = Edu_ssc_course_durationName;
                parameterNames[40] = Edu_ssc_type_courseName;
                parameterNames[41] = Edu_ssc_gradeName;
                parameterNames[42] = Edu_ssc_percentName;
                parameterNames[43] = Edu_hsc_instituteName;
                parameterNames[44] = Edu_hsc_degreeName;
                parameterNames[45] = Edu_hsc_specializationName;
                parameterNames[46] = Edu_hsc_year_passingName;
                parameterNames[47] = Edu_hsc_course_durationName;
                parameterNames[48] = Edu_hsc_type_courseName;
                parameterNames[49] = Edu_hsc_gradeName;
                parameterNames[50] = Edu_hsc_percentName;
                parameterNames[51] = Edu_degree_instituteName;
                parameterNames[52] = Edu_degree_degreeName;
                parameterNames[53] = Edu_degree_specializationName;
                parameterNames[54] = Edu_degree_year_passingName;
                parameterNames[55] = Edu_degree_course_durationName;
                parameterNames[56] = Edu_degree_type_courseName;
                parameterNames[57] = Edu_degree_gradeName;
                parameterNames[58] = Edu_degree_percentName;
                parameterNames[59] = Edu_post_graduation_instituteName;
                parameterNames[60] = Edu_post_graduation_degreeName;
                parameterNames[61] = Edu_post_graduation_specializationName;
                parameterNames[62] = Edu_post_graduation_year_passingName;
                parameterNames[63] = Edu_post_graduation_course_durationName;
                parameterNames[64] = Edu_post_graduation_type_courseName;
                parameterNames[65] = Edu_post_graduation_gradeName;
                parameterNames[66] = Edu_post_graduation_percentName;
                parameterNames[67] = Edu_any_otherName;
                parameterNames[68] = Edu_any_other_instituteName;
                parameterNames[69] = Edu_any_other_degreeName;
                parameterNames[70] = Edu_any_other_specializationName;
                parameterNames[71] = Edu_any_other_year_passingName;
                parameterNames[72] = Edu_any_other_course_durationName;
                parameterNames[73] = Edu_any_other_type_courseName;
                parameterNames[74] = Edu_any_other_gradeName;
                parameterNames[75] = Edu_any_other_percentName;
                parameterNames[76] = Edu_other_infoName;
                parameterNames[77] = Work_company_name1Name;
                parameterNames[78] = Work_type_company1Name;
                parameterNames[79] = Work_salary_payscale1Name;
                parameterNames[80] = Work_designation1Name;
                parameterNames[81] = Work_duraton_from1Name;
                parameterNames[82] = Work_duraton_to1Name;
                parameterNames[83] = Work_job_profile1Name;
                parameterNames[84] = Work_company_name2Name;
                parameterNames[85] = Work_type_company2Name;
                parameterNames[86] = Work_salary_payscale2Name;
                parameterNames[87] = Work_designation2Name;
                parameterNames[88] = Work_duraton_from2Name;
                parameterNames[89] = Work_duraton_to2Name;
                parameterNames[90] = Work_job_profile2Name;
                parameterNames[91] = Work_company_name3Name;
                parameterNames[92] = Work_type_company3Name;
                parameterNames[93] = Work_salary_payscale3Name;
                parameterNames[94] = Work_designation3Name;
                parameterNames[95] = Work_duraton_from3Name;
                parameterNames[96] = Work_duraton_to3Name;
                parameterNames[97] = Work_job_profile3Name;
                parameterNames[98] = Work_company_name4Name;
                parameterNames[99] = Work_type_company4Name;
                parameterNames[100] = Work_salary_payscale4Name;
                parameterNames[101] = Work_designation4Name;
                parameterNames[102] = Work_duraton_from4Name;
                parameterNames[103] = Work_duraton_to4Name;
                parameterNames[104] = Work_job_profile4Name;
                parameterNames[105] = Work_company_name5Name;
                parameterNames[106] = Work_type_company5Name;
                parameterNames[107] = Work_salary_payscale5Name;
                parameterNames[108] = Work_designation5Name;
                parameterNames[109] = Work_duraton_from5Name;
                parameterNames[110] = Work_duraton_to5Name;
                parameterNames[111] = Work_job_profile5Name;
                parameterNames[112] = Work_other_infoName;
                parameterNames[113] = Bank_nameName;
                parameterNames[114] = Bank_branch_nameName;
                parameterNames[115] = DD_numberName;
                parameterNames[116] = DD_dateName;
                parameterNames[117] = DD_amountName;
                parameterNames[118] = Added_byName;
                parameterNames[119] = Add_ipName;
                parameterNames[120] = PhotoName;
                parameterNames[121] = Turnover_company1Name;
                parameterNames[122] = Turnover_company2Name;
                parameterNames[123] = Turnover_company3Name;
                parameterNames[124] = Turnover_company4Name;
                parameterNames[125] = Turnover_company5Name;
                parameterNames[126] = Exserviceman_exprienceName;
                parameterNames[127] = Can_signatureName;
                parameterNames[128] = Current_companyName;
                parameterNames[129] = Gate_reg_noName;
                parameterNames[130] = Prev_job_apply_idName;
                parameterNames[131] = Prev_job_titleName;
                parameterNames[132] = successName;
                parameterNames[133] = MDL_empidName;
                //New Parameter
                parameterNames[134] = Work_company_name6Name;
                parameterNames[135] = Work_type_company6Name;
                parameterNames[136] = Work_salary_payscale6Name;
                parameterNames[137] = Work_designation6Name;
                parameterNames[138] = Work_duraton_from6Name;
                parameterNames[139] = Work_duraton_to6Name;
                parameterNames[140] = Work_job_profile6Name;
                parameterNames[141] = Turnover_company6Name;
                parameterNames[142] = Work_company_name7Name;
                parameterNames[143] = Work_type_company7Name;
                parameterNames[144] = Work_salary_payscale7Name;
                parameterNames[145] = Work_designation7Name;
                parameterNames[146] = Work_duraton_from7Name;
                parameterNames[147] = Work_duraton_to7Name;
                parameterNames[148] = Work_job_profile7Name;
                parameterNames[149] = Turnover_company7Name;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[150];
                parameterTypes[0] = IdType;
                parameterTypes[1] = Job_idType;
                parameterTypes[2] = Job_apply_idType;
                parameterTypes[3] = Candidate_salutationType;
                parameterTypes[4] = Candidate_full_nameType;
                parameterTypes[5] = Father_salutationType;
                parameterTypes[6] = Father_full_nameType;
                parameterTypes[7] = Candidate_genderType;
                parameterTypes[8] = Candidate_marital_statusType;
                parameterTypes[9] = Husband_salutationType;
                parameterTypes[10] = Candidate_husband_NameType;
                parameterTypes[11] = Candidate_nationalityType;
                parameterTypes[12] = State_of_domicileType;
                parameterTypes[13] = Employment_exchane_noType;
                parameterTypes[14] = Candidate_DOBType;
                parameterTypes[15] = Age_as_onType;
                parameterTypes[16] = Candidate_religionType;
                parameterTypes[17] = Candidate_categoryType;
                parameterTypes[18] = Physical_disability_ohType;
                parameterTypes[19] = Physical_disability_hhType;
                parameterTypes[20] = Physical_disability_vhType;
                parameterTypes[21] = Physical_disability_percentType;
                parameterTypes[22] = Ex_servicemanType;
                parameterTypes[23] = Employee_of_mdlType;
                parameterTypes[24] = Age_relaxation_soughtType;
                parameterTypes[25] = Com_correspond_addressType;
                parameterTypes[26] = Com_cityType;
                parameterTypes[27] = Com_stateType;
                parameterTypes[28] = Com_pin_codeType;
                parameterTypes[29] = Com_contact_noType;
                parameterTypes[30] = Com_office_noType;
                parameterTypes[31] = Com_mobile_noType;
                parameterTypes[32] = Com_near_railway_stationType;
                parameterTypes[33] = Com_emailType;
                parameterTypes[34] = Com_alternate_emailType;
                parameterTypes[35] = Edu_ssc_instituteType;
                parameterTypes[36] = Edu_ssc_degreeType;
                parameterTypes[37] = Edu_ssc_specializationType;
                parameterTypes[38] = Edu_ssc_year_passingType;
                parameterTypes[39] = Edu_ssc_course_durationType;
                parameterTypes[40] = Edu_ssc_type_courseType;
                parameterTypes[41] = Edu_ssc_gradeType;
                parameterTypes[42] = Edu_ssc_percentType;
                parameterTypes[43] = Edu_hsc_instituteType;
                parameterTypes[44] = Edu_hsc_degreeType;
                parameterTypes[45] = Edu_hsc_specializationType;
                parameterTypes[46] = Edu_hsc_year_passingType;
                parameterTypes[47] = Edu_hsc_course_durationType;
                parameterTypes[48] = Edu_hsc_type_courseType;
                parameterTypes[49] = Edu_hsc_gradeType;
                parameterTypes[50] = Edu_hsc_percentType;
                parameterTypes[51] = Edu_degree_instituteType;
                parameterTypes[52] = Edu_degree_degreeType;
                parameterTypes[53] = Edu_degree_specializationType;
                parameterTypes[54] = Edu_degree_year_passingType;
                parameterTypes[55] = Edu_degree_course_durationType;
                parameterTypes[56] = Edu_degree_type_courseType;
                parameterTypes[57] = Edu_degree_gradeType;
                parameterTypes[58] = Edu_degree_percentType;
                parameterTypes[59] = Edu_post_graduation_instituteType;
                parameterTypes[60] = Edu_post_graduation_degreeType;
                parameterTypes[61] = Edu_post_graduation_specializationType;
                parameterTypes[62] = Edu_post_graduation_year_passingType;
                parameterTypes[63] = Edu_post_graduation_course_durationType;
                parameterTypes[64] = Edu_post_graduation_type_courseType;
                parameterTypes[65] = Edu_post_graduation_gradeType;
                parameterTypes[66] = Edu_post_graduation_percentType;
                parameterTypes[67] = Edu_any_otherType;
                parameterTypes[68] = Edu_any_other_instituteType;
                parameterTypes[69] = Edu_any_other_degreeType;
                parameterTypes[70] = Edu_any_other_specializationType;
                parameterTypes[71] = Edu_any_other_year_passingType;
                parameterTypes[72] = Edu_any_other_course_durationType;
                parameterTypes[73] = Edu_any_other_type_courseType;
                parameterTypes[74] = Edu_any_other_gradeType;
                parameterTypes[75] = Edu_any_other_percentType;
                parameterTypes[76] = Edu_other_infoType;
                parameterTypes[77] = Work_company_name1Type;
                parameterTypes[78] = Work_type_company1Type;
                parameterTypes[79] = Work_salary_payscale1Type;
                parameterTypes[80] = Work_designation1Type;
                parameterTypes[81] = Work_duraton_from1Type;
                parameterTypes[82] = Work_duraton_to1Type;
                parameterTypes[83] = Work_job_profile1Type;
                parameterTypes[84] = Work_company_name2Type;
                parameterTypes[85] = Work_type_company2Type;
                parameterTypes[86] = Work_salary_payscale2Type;
                parameterTypes[87] = Work_designation2Type;
                parameterTypes[88] = Work_duraton_from2Type;
                parameterTypes[89] = Work_duraton_to2Type;
                parameterTypes[90] = Work_job_profile2Type;
                parameterTypes[91] = Work_company_name3Type;
                parameterTypes[92] = Work_type_company3Type;
                parameterTypes[93] = Work_salary_payscale3Type;
                parameterTypes[94] = Work_designation3Type;
                parameterTypes[95] = Work_duraton_from3Type;
                parameterTypes[96] = Work_duraton_to3Type;
                parameterTypes[97] = Work_job_profile3Type;
                parameterTypes[98] = Work_company_name4Type;
                parameterTypes[99] = Work_type_company4Type;
                parameterTypes[100] = Work_salary_payscale4Type;
                parameterTypes[101] = Work_designation4Type;
                parameterTypes[102] = Work_duraton_from4Type;
                parameterTypes[103] = Work_duraton_to4Type;
                parameterTypes[104] = Work_job_profile4Type;
                parameterTypes[105] = Work_company_name5Type;
                parameterTypes[106] = Work_type_company5Type;
                parameterTypes[107] = Work_salary_payscale5Type;
                parameterTypes[108] = Work_designation5Type;
                parameterTypes[109] = Work_duraton_from5Type;
                parameterTypes[110] = Work_duraton_to5Type;
                parameterTypes[111] = Work_job_profile5Type;
                parameterTypes[112] = Work_other_infoType;
                parameterTypes[113] = Bank_nameType;
                parameterTypes[114] = Bank_branch_nameType;
                parameterTypes[115] = DD_numberType;
                parameterTypes[116] = DD_dateType;
                parameterTypes[117] = DD_amountType;
                parameterTypes[118] = Added_byType;
                parameterTypes[119] = Add_ipType;
                parameterTypes[120] = PhotoType;
                parameterTypes[121] = Turnover_company1Type;
                parameterTypes[122] = Turnover_company2Type;
                parameterTypes[123] = Turnover_company3Type;
                parameterTypes[124] = Turnover_company4Type;
                parameterTypes[125] = Turnover_company5Type;
                parameterTypes[126] = Exserviceman_exprienceType;
                parameterTypes[127] = Can_signatureType;
                parameterTypes[128] = Current_companyType;
                parameterTypes[129] = Gate_reg_notype;
                parameterTypes[130] = Prev_job_apply_idtype;
                parameterTypes[131] = Prev_job_titletype;
                parameterTypes[132] = successType;
                parameterTypes[133] = MDL_empidType;
                //New Parameter
                parameterTypes[134] = Work_company_name6Type;
                parameterTypes[135] = Work_type_company6Type;
                parameterTypes[136] = Work_salary_payscale6Type;
                parameterTypes[137] = Work_designation6Type;
                parameterTypes[138] = Work_duraton_from6Type;
                parameterTypes[139] = Work_duraton_to6Type;
                parameterTypes[140] = Work_job_profile6Type;
                parameterTypes[141] = Turnover_company6Type;
                parameterTypes[142] = Work_company_name7Type;
                parameterTypes[143] = Work_type_company7Type;
                parameterTypes[144] = Work_salary_payscale7Type;
                parameterTypes[145] = Work_designation7Type;
                parameterTypes[146] = Work_duraton_from7Type;
                parameterTypes[147] = Work_duraton_to7Type;
                parameterTypes[148] = Work_job_profile7Type;
                parameterTypes[149] = Turnover_company7Type;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[150];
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
                parameterDirections[55] = ParameterDirection.Input;
                parameterDirections[56] = ParameterDirection.Input;
                parameterDirections[57] = ParameterDirection.Input;
                parameterDirections[58] = ParameterDirection.Input;
                parameterDirections[59] = ParameterDirection.Input;
                parameterDirections[60] = ParameterDirection.Input;
                parameterDirections[61] = ParameterDirection.Input;
                parameterDirections[62] = ParameterDirection.Input;
                parameterDirections[63] = ParameterDirection.Input;
                parameterDirections[64] = ParameterDirection.Input;
                parameterDirections[65] = ParameterDirection.Input;
                parameterDirections[66] = ParameterDirection.Input;
                parameterDirections[67] = ParameterDirection.Input;
                parameterDirections[68] = ParameterDirection.Input;
                parameterDirections[69] = ParameterDirection.Input;
                parameterDirections[70] = ParameterDirection.Input;
                parameterDirections[71] = ParameterDirection.Input;
                parameterDirections[72] = ParameterDirection.Input;
                parameterDirections[73] = ParameterDirection.Input;
                parameterDirections[74] = ParameterDirection.Input;
                parameterDirections[75] = ParameterDirection.Input;
                parameterDirections[76] = ParameterDirection.Input;
                parameterDirections[77] = ParameterDirection.Input;
                parameterDirections[78] = ParameterDirection.Input;
                parameterDirections[79] = ParameterDirection.Input;
                parameterDirections[80] = ParameterDirection.Input;
                parameterDirections[81] = ParameterDirection.Input;
                parameterDirections[82] = ParameterDirection.Input;
                parameterDirections[83] = ParameterDirection.Input;
                parameterDirections[84] = ParameterDirection.Input;
                parameterDirections[85] = ParameterDirection.Input;
                parameterDirections[86] = ParameterDirection.Input;
                parameterDirections[87] = ParameterDirection.Input;
                parameterDirections[88] = ParameterDirection.Input;
                parameterDirections[89] = ParameterDirection.Input;
                parameterDirections[90] = ParameterDirection.Input;
                parameterDirections[91] = ParameterDirection.Input;
                parameterDirections[92] = ParameterDirection.Input;
                parameterDirections[93] = ParameterDirection.Input;
                parameterDirections[94] = ParameterDirection.Input;
                parameterDirections[95] = ParameterDirection.Input;
                parameterDirections[96] = ParameterDirection.Input;
                parameterDirections[97] = ParameterDirection.Input;
                parameterDirections[98] = ParameterDirection.Input;
                parameterDirections[99] = ParameterDirection.Input;
                parameterDirections[100] = ParameterDirection.Input;
                parameterDirections[101] = ParameterDirection.Input;
                parameterDirections[102] = ParameterDirection.Input;
                parameterDirections[103] = ParameterDirection.Input;
                parameterDirections[104] = ParameterDirection.Input;
                parameterDirections[105] = ParameterDirection.Input;
                parameterDirections[106] = ParameterDirection.Input;
                parameterDirections[107] = ParameterDirection.Input;
                parameterDirections[108] = ParameterDirection.Input;
                parameterDirections[109] = ParameterDirection.Input;
                parameterDirections[110] = ParameterDirection.Input;
                parameterDirections[111] = ParameterDirection.Input;
                parameterDirections[112] = ParameterDirection.Input;
                parameterDirections[113] = ParameterDirection.Input;
                parameterDirections[114] = ParameterDirection.Input;
                parameterDirections[115] = ParameterDirection.Input;
                parameterDirections[116] = ParameterDirection.Input;
                parameterDirections[117] = ParameterDirection.Input;
                parameterDirections[118] = ParameterDirection.Input;
                parameterDirections[119] = ParameterDirection.Input;
                parameterDirections[120] = ParameterDirection.Input;
                parameterDirections[121] = ParameterDirection.Input;
                parameterDirections[122] = ParameterDirection.Input;
                parameterDirections[123] = ParameterDirection.Input;
                parameterDirections[124] = ParameterDirection.Input;
                parameterDirections[125] = ParameterDirection.Input;
                parameterDirections[126] = ParameterDirection.Input;
                parameterDirections[127] = ParameterDirection.Input;
                parameterDirections[128] = ParameterDirection.Input;
                parameterDirections[129] = ParameterDirection.Input;
                parameterDirections[130] = ParameterDirection.Input;
                parameterDirections[131] = ParameterDirection.Input;
                parameterDirections[132] = ParameterDirection.Output;
                parameterDirections[133] = ParameterDirection.Input;
                //New Parameter
                parameterDirections[134] = ParameterDirection.Input;
                parameterDirections[135] = ParameterDirection.Input;
                parameterDirections[136] = ParameterDirection.Input;
                parameterDirections[137] = ParameterDirection.Input;
                parameterDirections[138] = ParameterDirection.Input;
                parameterDirections[139] = ParameterDirection.Input;
                parameterDirections[140] = ParameterDirection.Input;
                parameterDirections[141] = ParameterDirection.Input;
                parameterDirections[142] = ParameterDirection.Input;
                parameterDirections[143] = ParameterDirection.Input;
                parameterDirections[144] = ParameterDirection.Input;
                parameterDirections[145] = ParameterDirection.Input;
                parameterDirections[146] = ParameterDirection.Input;
                parameterDirections[147] = ParameterDirection.Input;
                parameterDirections[148] = ParameterDirection.Input;
                parameterDirections[149] = ParameterDirection.Input;

                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[150];
                parameterValues[0] = objDal.Sanitize_text(Id);
                parameterValues[1] = objDal.Sanitize_text(Job_id);
                parameterValues[2] = objDal.Sanitize_text(Job_apply_id);
                parameterValues[3] = objDal.Sanitize_text(Candidate_salutation);
                parameterValues[4] = objDal.Sanitize_text(Candidate_full_name);
                parameterValues[5] = objDal.Sanitize_text(Father_salutation);
                parameterValues[6] = objDal.Sanitize_text(Father_full_name);
                parameterValues[7] = objDal.Sanitize_text(Candidate_gender);
                parameterValues[8] = objDal.Sanitize_text(Candidate_marital_status);
                parameterValues[9] = objDal.Sanitize_text(Husband_salutation);
                parameterValues[10] = objDal.Sanitize_text(Candidate_husband_Name);
                parameterValues[11] = objDal.Sanitize_text(Candidate_nationality);
                parameterValues[12] = objDal.Sanitize_text(State_of_domicile);
                parameterValues[13] = objDal.Sanitize_text(Employment_exchane_no);
                parameterValues[14] = objDal.Sanitize_text(Candidate_DOB);
                parameterValues[15] = objDal.Sanitize_text(Age_as_on);
                parameterValues[16] = objDal.Sanitize_text(Candidate_religion);
                parameterValues[17] = objDal.Sanitize_text(Candidate_category);
                parameterValues[18] = objDal.Sanitize_text(Physical_disability_oh);
                parameterValues[19] = objDal.Sanitize_text(Physical_disability_hh);
                parameterValues[20] = objDal.Sanitize_text(Physical_disability_vh);
                parameterValues[21] = objDal.Sanitize_text(Physical_disability_percent);
                parameterValues[22] = objDal.Sanitize_text(Ex_serviceman);
                parameterValues[23] = objDal.Sanitize_text(Employee_of_mdl);
                parameterValues[24] = objDal.Sanitize_text(Age_relaxation_sought);
                parameterValues[25] = objDal.Sanitize_text(Com_correspond_address);
                parameterValues[26] = objDal.Sanitize_text(Com_city);
                parameterValues[27] = objDal.Sanitize_text(Com_state);
                parameterValues[28] = objDal.Sanitize_text(Com_pin_code);
                parameterValues[29] = objDal.Sanitize_text(Com_contact_no);
                parameterValues[30] = objDal.Sanitize_text(Com_office_no);
                parameterValues[31] = objDal.Sanitize_text(Com_mobile_no);
                parameterValues[32] = objDal.Sanitize_text(Com_near_railway_station);
                parameterValues[33] = objDal.Sanitize_text(Com_email);
                parameterValues[34] = objDal.Sanitize_text(Com_alternate_email);
                parameterValues[35] = objDal.Sanitize_text(Edu_ssc_institute);
                parameterValues[36] = objDal.Sanitize_text(Edu_ssc_degree);
                parameterValues[37] = objDal.Sanitize_text(Edu_ssc_specialization);
                parameterValues[38] = objDal.Sanitize_text(Edu_ssc_year_passing);
                parameterValues[39] = objDal.Sanitize_text(Edu_ssc_course_duration);
                parameterValues[40] = objDal.Sanitize_text(Edu_ssc_type_course);
                parameterValues[41] = objDal.Sanitize_text(Edu_ssc_grade);
                parameterValues[42] = objDal.Sanitize_text(Edu_ssc_percent);
                parameterValues[43] = objDal.Sanitize_text(Edu_hsc_institute);
                parameterValues[44] = objDal.Sanitize_text(Edu_hsc_degree);
                parameterValues[45] = objDal.Sanitize_text(Edu_hsc_specialization);
                parameterValues[46] = objDal.Sanitize_text(Edu_hsc_year_passing);
                parameterValues[47] = objDal.Sanitize_text(Edu_hsc_course_duration);
                parameterValues[48] = objDal.Sanitize_text(Edu_hsc_type_course);
                parameterValues[49] = objDal.Sanitize_text(Edu_hsc_grade);
                parameterValues[50] = objDal.Sanitize_text(Edu_hsc_percent);
                parameterValues[51] = objDal.Sanitize_text(Edu_degree_institute);
                parameterValues[52] = objDal.Sanitize_text(Edu_degree_degree);
                parameterValues[53] = objDal.Sanitize_text(Edu_degree_specialization);
                parameterValues[54] = objDal.Sanitize_text(Edu_degree_year_passing);
                parameterValues[55] = objDal.Sanitize_text(Edu_degree_course_duration);
                parameterValues[56] = objDal.Sanitize_text(Edu_degree_type_course);
                parameterValues[57] = objDal.Sanitize_text(Edu_degree_grade);
                parameterValues[58] = objDal.Sanitize_text(Edu_degree_percent);
                parameterValues[59] = objDal.Sanitize_text(Edu_post_graduation_institute);
                parameterValues[60] = objDal.Sanitize_text(Edu_post_graduation_degree);
                parameterValues[61] = objDal.Sanitize_text(Edu_post_graduation_specialization);
                parameterValues[62] = objDal.Sanitize_text(Edu_post_graduation_year_passing);
                parameterValues[63] = objDal.Sanitize_text(Edu_post_graduation_course_duration);
                parameterValues[64] = objDal.Sanitize_text(Edu_post_graduation_type_course);
                parameterValues[65] = objDal.Sanitize_text(Edu_post_graduation_grade);
                parameterValues[66] = objDal.Sanitize_text(Edu_post_graduation_percent);
                parameterValues[67] = objDal.Sanitize_text(Edu_any_other);
                parameterValues[68] = objDal.Sanitize_text(Edu_any_other_institute);
                parameterValues[69] = objDal.Sanitize_text(Edu_any_other_degree);
                parameterValues[70] = objDal.Sanitize_text(Edu_any_other_specialization);
                parameterValues[71] = objDal.Sanitize_text(Edu_any_other_year_passing);
                parameterValues[72] = objDal.Sanitize_text(Edu_any_other_course_duration);
                parameterValues[73] = objDal.Sanitize_text(Edu_any_other_type_course);
                parameterValues[74] = objDal.Sanitize_text(Edu_any_other_grade);
                parameterValues[75] = objDal.Sanitize_text(Edu_any_other_percent);
                parameterValues[76] = objDal.Sanitize_text(Edu_other_info);
                parameterValues[77] = objDal.Sanitize_text(Work_company_name1);
                parameterValues[78] = objDal.Sanitize_text(Work_type_company1);
                parameterValues[79] = objDal.Sanitize_text(Work_salary_payscale1);
                parameterValues[80] = objDal.Sanitize_text(Work_designation1);
                parameterValues[81] = objDal.Sanitize_text(Work_duraton_from1);
                parameterValues[82] = objDal.Sanitize_text(Work_duraton_to1);
                parameterValues[83] = objDal.Sanitize_text(Work_job_profile1);
                parameterValues[84] = objDal.Sanitize_text(Work_company_name2);
                parameterValues[85] = objDal.Sanitize_text(Work_type_company2);
                parameterValues[86] = objDal.Sanitize_text(Work_salary_payscale2);
                parameterValues[87] = objDal.Sanitize_text(Work_designation2);
                parameterValues[88] = objDal.Sanitize_text(Work_duraton_from2);
                parameterValues[89] = objDal.Sanitize_text(Work_duraton_to2);
                parameterValues[90] = objDal.Sanitize_text(Work_job_profile2);
                parameterValues[91] = objDal.Sanitize_text(Work_company_name3);
                parameterValues[92] = objDal.Sanitize_text(Work_type_company3);
                parameterValues[93] = objDal.Sanitize_text(Work_salary_payscale3);
                parameterValues[94] = objDal.Sanitize_text(Work_designation3);
                parameterValues[95] = objDal.Sanitize_text(Work_duraton_from3);
                parameterValues[96] = objDal.Sanitize_text(Work_duraton_to3);
                parameterValues[97] = objDal.Sanitize_text(Work_job_profile3);
                parameterValues[98] = objDal.Sanitize_text(Work_company_name4);
                parameterValues[99] = objDal.Sanitize_text(Work_type_company4);
                parameterValues[100] = objDal.Sanitize_text(Work_salary_payscale4);
                parameterValues[101] = objDal.Sanitize_text(Work_designation4);
                parameterValues[102] = objDal.Sanitize_text(Work_duraton_from4);
                parameterValues[103] = objDal.Sanitize_text(Work_duraton_to4);
                parameterValues[104] = objDal.Sanitize_text(Work_job_profile4);
                parameterValues[105] = objDal.Sanitize_text(Work_company_name5);
                parameterValues[106] = objDal.Sanitize_text(Work_type_company5);
                parameterValues[107] = objDal.Sanitize_text(Work_salary_payscale5);
                parameterValues[108] = objDal.Sanitize_text(Work_designation5);
                parameterValues[109] = objDal.Sanitize_text(Work_duraton_from5);
                parameterValues[110] = objDal.Sanitize_text(Work_duraton_to5);
                parameterValues[111] = objDal.Sanitize_text(Work_job_profile5);
                parameterValues[112] = objDal.Sanitize_text(Work_other_info);
                parameterValues[113] = objDal.Sanitize_text(Bank_name);
                parameterValues[114] = objDal.Sanitize_text(Bank_branch_name);
                parameterValues[115] = objDal.Sanitize_text(DD_number);
                parameterValues[116] = objDal.Sanitize_text(DD_date);
                parameterValues[117] = objDal.Sanitize_text(DD_amount);
                parameterValues[118] = objDal.Sanitize_text(Added_by);
                parameterValues[119] = objDal.Sanitize_text(Add_ip);
                parameterValues[120] = objDal.Sanitize_text(Photo);
                parameterValues[121] = objDal.Sanitize_text(Turnover_company1);
                parameterValues[122] = objDal.Sanitize_text(Turnover_company2);
                parameterValues[123] = objDal.Sanitize_text(Turnover_company3);
                parameterValues[124] = objDal.Sanitize_text(Turnover_company4);
                parameterValues[125] = objDal.Sanitize_text(Turnover_company5);
                parameterValues[126] = objDal.Sanitize_text(Exserviceman_exprience);
                parameterValues[127] = objDal.Sanitize_text(Can_signature);
                parameterValues[128] = objDal.Sanitize_text(Current_company);
                parameterValues[129] = objDal.Sanitize_text(Gate_reg_no);
                parameterValues[130] = objDal.Sanitize_text(Prev_job_apply_id);
                parameterValues[131] = objDal.Sanitize_text(Prev_job_title);
                parameterValues[132] = DBNull.Value;
                parameterValues[133] = objDal.Sanitize_text(MDL_empid);
                //New Parameter
                parameterValues[134] = objDal.Sanitize_text(Work_company_name6);
                parameterValues[135] = objDal.Sanitize_text(Work_type_company6);
                parameterValues[136] = objDal.Sanitize_text(Work_salary_payscale6);
                parameterValues[137] = objDal.Sanitize_text(Work_designation6);
                parameterValues[138] = objDal.Sanitize_text(Work_duraton_from6);
                parameterValues[139] = objDal.Sanitize_text(Work_duraton_to6);
                parameterValues[140] = objDal.Sanitize_text(Work_job_profile6);
                parameterValues[141] = objDal.Sanitize_text(Turnover_company6);
                parameterValues[142] = objDal.Sanitize_text(Work_company_name7);
                parameterValues[143] = objDal.Sanitize_text(Work_type_company7);
                parameterValues[144] = objDal.Sanitize_text(Work_salary_payscale7);
                parameterValues[145] = objDal.Sanitize_text(Work_designation7);
                parameterValues[146] = objDal.Sanitize_text(Work_duraton_from7);
                parameterValues[147] = objDal.Sanitize_text(Work_duraton_to7);
                parameterValues[148] = objDal.Sanitize_text(Work_job_profile7);
                parameterValues[149] = objDal.Sanitize_text(Turnover_company7);

                db.ParameterValues = parameterValues;

                //db.UpdateRecords();
                //db.updateApplication();
                //GetReturnValues(db);
                db.UpdateRecords();
                GetReturnValues(db);

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void Select_candidate_app_blk()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "dbo_mdl.[Search_candidate_app_blk]";

                string[] parameterNames = new string[2];
                parameterNames[0] = Job_idName;
                parameterNames[1] = statusName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[2];
                parameterTypes[0] = Job_idType;
                parameterTypes[1] = Statustype;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[2];
                parameterDirections[0] = ParameterDirection.Input;
                parameterDirections[1] = ParameterDirection.Input;

                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[4];
                parameterValues[0] = objDal.Sanitize_text(Job_id);
                parameterValues[1] = objDal.Sanitize_text(status);

                db.ParameterValues = parameterValues;

                Dstbl_job_apply = db.GetRecords();

            }
            catch (Exception ex)
            {
                throw ex;
            }

        }


        public void Downloaduspapp_blk_applicant_detailsbyjobid()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[uspDownload_app_blk_applicant_detailsbyjobid]";

                string[] parameterNames = new string[2];
                parameterNames[0] = Job_idName;
                parameterNames[1] = statusName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[2];
                parameterTypes[0] = Job_idType;
                parameterTypes[1] = Statustype;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[2];
                parameterDirections[0] = ParameterDirection.Input;
                parameterDirections[1] = ParameterDirection.Input;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[2];
                parameterValues[0] = objDal.Sanitize_text(Job_id);
                parameterValues[1] = objDal.Sanitize_text(status);
                db.ParameterValues = parameterValues;

                Dstbl_job_apply = db.GetRecords();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void Search_tbljobapply_candidate_reapplying()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[Search_candidate_application]";

                string[] parameterNames = new string[2];
                parameterNames[0] = Candidate_full_nameName;
                parameterNames[1] = Candidate_DOBName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[2];
                parameterTypes[0] = Candidate_full_nameType;
                parameterTypes[1] = Candidate_DOBType;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[2];
                parameterDirections[0] = ParameterDirection.Input;
                parameterDirections[1] = ParameterDirection.Input;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[2];
                parameterValues[0] = objDal.Sanitize_text(Candidate_full_name);
                parameterValues[1] = objDal.Sanitize_text(Candidate_DOB);
                db.ParameterValues = parameterValues;

                Dstbl_job_apply = db.GetRecords();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void Search_tbljobapply_candidate_response_details_filter()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[uspSearchtbl_search_response_details]";

                string[] parameterNames = new string[6];
                parameterNames[0] = IsRejectName;
                parameterNames[1] = Candidate_categoryName;
                parameterNames[2] = Apply_stsName;
                parameterNames[3] = From_dateName;
                parameterNames[4] = To_dateName;
                parameterNames[5] = Job_idName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[6];
                parameterTypes[0] = IsRejectType;
                parameterTypes[1] = Candidate_categoryType;
                parameterTypes[2] = Apply_stsType;
                parameterTypes[3] = From_dateType;
                parameterTypes[4] = To_dateType;
                parameterTypes[5] = Job_idType;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[6];
                parameterDirections[0] = ParameterDirection.Input;
                parameterDirections[1] = ParameterDirection.Input;
                parameterDirections[2] = ParameterDirection.Input;
                parameterDirections[3] = ParameterDirection.Input;
                parameterDirections[4] = ParameterDirection.Input;
                parameterDirections[5] = ParameterDirection.Input;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[6];
                parameterValues[0] = objDal.Sanitize_text(IsReject);
                parameterValues[1] = objDal.Sanitize_text(Candidate_category);
                parameterValues[2] = objDal.Sanitize_text(Apply_sts);
                parameterValues[3] = objDal.Sanitize_text(From_date);
                parameterValues[4] = objDal.Sanitize_text(To_Date);
                parameterValues[5] = objDal.Sanitize_text(Job_id);
                db.ParameterValues = parameterValues;

                Dstbl_job_apply = db.GetRecords();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public void Download_filtered_applicant_details()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[uspDownload_filtered_applicant_details]";

                string[] parameterNames = new string[6];
                parameterNames[0] = IsRejectName;
                parameterNames[1] = Candidate_categoryName;
                parameterNames[2] = Apply_stsName;
                parameterNames[3] = From_dateName;
                parameterNames[4] = To_dateName;
                parameterNames[5] = Job_idName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[6];
                parameterTypes[0] = IsRejectType;
                parameterTypes[1] = Candidate_categoryType;
                parameterTypes[2] = Apply_stsType;
                parameterTypes[3] = From_dateType;
                parameterTypes[4] = To_dateType;
                parameterTypes[5] = Job_idType;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[6];
                parameterDirections[0] = ParameterDirection.Input;
                parameterDirections[1] = ParameterDirection.Input;
                parameterDirections[2] = ParameterDirection.Input;
                parameterDirections[3] = ParameterDirection.Input;
                parameterDirections[4] = ParameterDirection.Input;
                parameterDirections[5] = ParameterDirection.Input;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[6];
                parameterValues[0] = objDal.Sanitize_text(IsReject);
                parameterValues[1] = objDal.Sanitize_text(Candidate_category);
                parameterValues[2] = objDal.Sanitize_text(Apply_sts);
                parameterValues[3] = objDal.Sanitize_text(From_date);
                parameterValues[4] = objDal.Sanitize_text(To_Date);
                parameterValues[5] = objDal.Sanitize_text(Job_id);
                db.ParameterValues = parameterValues;

                Dstbl_job_apply = db.GetRecords();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public void Searchtbl_job_applyByID_wo_date()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "dbo_mdl.uspGetJobApplicationDetailsOnId_wo_date";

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

                Dstbl_job_apply = db.GetRecords();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public void Searchtbl_job_applyByID_wo_date_validate()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "dbo_mdl.uspGetJobApplicationDetailsOnId_wo_date_validate";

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

                Dstbl_job_apply = db.GetRecords();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        #region New Code

        public void Updatetbl_tbl_job_apply_email_validation()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[uspUpdatetbl_tbl_job_apply_email_validation]";

                Dstbl_job_apply = db.GetRecords();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public void Updatetbl_tbl_job_apply_duplicate_delete()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[uspUpdatetbl_tbl_job_apply_duplicate_delete]";
     
                Dstbl_job_apply = db.GetRecords();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public void Updatetbl_tbl_job_apply_email_validation_search()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[uspUpdatetbl_tbl_job_apply_email_validation_search]";

                string[] parameterNames = new string[1];
                parameterNames[0] = Job_apply_idName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[1];
                parameterTypes[0] = Job_apply_idType;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[1];
                parameterDirections[0] = ParameterDirection.Input;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[1];
                parameterValues[0] = objDal.Sanitize_text(Job_apply_id);
                db.ParameterValues = parameterValues;

                Dstbl_job_apply = db.GetRecords();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public void Updatetbl_tbl_job_apply_duplicate_delete_search()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "[dbo_mdl].[uspUpdatetbl_tbl_job_apply_duplicate_delete_search]";

                string[] parameterNames = new string[1];
                parameterNames[0] = Job_apply_idName;
                db.ParameterNames = parameterNames;

                SqlDbType[] parameterTypes = new SqlDbType[1];
                parameterTypes[0] = Job_apply_idType;
                db.ParameterTypes = parameterTypes;

                ParameterDirection[] parameterDirections = new ParameterDirection[1];
                parameterDirections[0] = ParameterDirection.Input;
                db.ParameterDirections = parameterDirections;

                object[] parameterValues = new object[1];
                parameterValues[0] = objDal.Sanitize_text(Job_apply_id);
                db.ParameterValues = parameterValues;

                Dstbl_job_apply = db.GetRecords();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void Updatetbl_tbl_job_apply_duplicate_deleteById()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "dbo_mdl.uspUpdatetbl_tbl_job_apply_duplicate_deleteById";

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

                db.UpdateRecords();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public void Updatetbl_job_apply_validation_by_id()
        {
            try
            {
                SqlDataBaseConnections db = new SqlDataBaseConnections();
                db.UserQueryType = QueryType.StoredProcedure;
                db.StoredProcedure = "dbo_mdl.uspUpdatetbl_job_apply_validation_by_id";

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

                db.UpdateRecords();

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion
    }
}

