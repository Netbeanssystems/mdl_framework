using System;
using System.Web.UI;
using Com.MDL.Services;
public partial class Application_print : System.Web.UI.Page
{
    biztbl_job_apply obj_job_apply = new biztbl_job_apply();
    jobportal objdal = new jobportal();

    protected void Page_Load(object sender, EventArgs e)
    {
        try
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["id"] != null)
                {
                    Session["Job_id"] = objdal.Decode(Request.QueryString["id"].ToString());
                    int job_aap_id = Convert.ToInt32(objdal.Decode(Request.QueryString["id"].ToString()));
                    obj_job_apply.Id = job_aap_id;
                    obj_job_apply.Searchtbl_job_applyByID();
                    if (obj_job_apply.Dstbl_job_apply.Tables[0].Rows.Count > 0)
                    {
                        if (obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["DD_amount"].ToString() == "")
                        {
                            envelope.Visible = false;
                        }
                        else
                        {
                            envelope.Visible = true;
                        }
                        if (obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Bank_name"].ToString() == "")
                        {
                            bank.Visible = false;
                        }
                        else
                        {
                            bank.Visible = true;
                        }
                        Session["Advertisement_no"] = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Advertisement_no"].ToString();
                        Session["Job_title_new"] = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Job_title"].ToString();
                        Session["Job_apply_id"] = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Job_apply_id"].ToString();
                        Session["Candidate_full_name"] = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Candidate_full_name"].ToString();
                        Reg_no.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Job_apply_id"].ToString();
                        lbl_bank_name.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Bank_name"].ToString();
                        lbl_Adv_ref_no.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Advertisement_no"].ToString();
                        lbl_age_rex_sought.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Age_relaxation_sought"].ToString();
                        lbl_ageOn.Text = "( " + obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Age_as_on"].ToString() + " )";
                        if (obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Com_alternate_email"].ToString() == "")
                        {
                            lbl_alter_email.Text = "N.A.";
                        }
                        else
                        {
                            lbl_alter_email.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Com_alternate_email"].ToString();
                        }

                        lbl_branch_name.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Bank_branch_name"].ToString();
                        lbl_category.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Candidate_category"].ToString();
                        lbl_company_name1.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_company_name1"].ToString();
                        lbl_company_name2.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_company_name2"].ToString();
                        lbl_company_name3.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_company_name3"].ToString();
                        lbl_company_name4.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_company_name4"].ToString();
                        lbl_company_name5.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_company_name5"].ToString();
                        lbl_company_type1.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_type_company_1"].ToString();
                        lbl_company_type2.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_type_company_2"].ToString();
                        lbl_company_type3.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_type_company_3"].ToString();
                        lbl_company_type4.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_type_company_4"].ToString();
                        lbl_company_type5.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_type_company_5"].ToString();
                        lbl_turnover_company1.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Turnover_company1"].ToString();
                        lbl_turnover_company2.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Turnover_company2"].ToString();
                        lbl_turnover_company3.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Turnover_company3"].ToString();
                        lbl_turnover_company4.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Turnover_company4"].ToString();
                        lbl_turnover_company5.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Turnover_company5"].ToString();
                        lbl_corre_add.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Com_correspond_address"].ToString();
                        lbl_city.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Com_city"].ToString();

                        //New code start here
                        lbl_company_name6.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_company_name6"].ToString();
                        lbl_company_type6.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_type_company_6"].ToString();
                        lbl_turnover_company6.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Turnover_company6"].ToString();
                        lbl_designation6.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_designation6"].ToString();
                        lbl_from6.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_duraton_from_6"].ToString();
                        lbl_job_profile6.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_job_profile6"].ToString();
                        lbl_payscale6.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_salary_payscale6"].ToString();
                        lbl_to6.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_duraton_to_6"].ToString();

                        lbl_company_name7.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_company_name7"].ToString();
                        lbl_company_type7.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_type_company_7"].ToString();
                        lbl_turnover_company7.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Turnover_company7"].ToString();
                        lbl_designation7.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_designation7"].ToString();
                        lbl_from7.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_duraton_from_7"].ToString();
                        lbl_job_profile7.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_job_profile7"].ToString();
                        lbl_payscale7.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_salary_payscale7"].ToString();
                        lbl_to7.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_duraton_to_7"].ToString();
                        //New code end here

                        string curr_cmp = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Currentcompany"].ToString();
                        if (curr_cmp == lbl_company_name1.Text)
                        {
                            lbl_curr_emp1.Text = "YES";
                        }
                        else if (curr_cmp == lbl_company_name2.Text)
                        {
                            lbl_curr_emp2.Text = "YES";
                        }
                        else if (curr_cmp == lbl_company_name3.Text)
                        {
                            lbl_curr_emp3.Text = "YES";

                        }
                        else if (curr_cmp == lbl_company_name4.Text)
                        {
                            lbl_curr_emp4.Text = "YES";
                        }
                        else if (curr_cmp == lbl_company_name5.Text)
                        {
                            lbl_curr_emp5.Text = "YES";
                        }
                        else if (curr_cmp == lbl_company_name6.Text)
                        {
                            lbl_curr_emp6.Text = "YES";
                        }
                        else if (curr_cmp == lbl_company_name7.Text)
                        {
                            lbl_curr_emp7.Text = "YES";
                        }

                       
                        if (!string.IsNullOrEmpty(obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["DD_date"].ToString()))
                        {
                            lbl_dd_date.Text = Convert.ToDateTime(obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["DD_date"].ToString()).ToString("dd-MM-yyyy");
                        }
                        lbl_dd_no.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["DD_number"].ToString();
                        dd_amount.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["DD_amount"].ToString();
                        lbl_degree_univ.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Edu_degree_institute"].ToString();
                        lbl_designation1.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_designation1"].ToString();
                        lbl_designation2.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_designation2"].ToString();
                        lbl_designation3.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_designation3"].ToString();
                        lbl_designation4.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_designation4"].ToString();
                        lbl_designation5.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_designation5"].ToString();

                        if (obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Gate_reg_no"].ToString() == "")
                        {
                            lbl_Gate_reg.Visible = false;
                            lbl_Gate_reg_no.Visible = false;
                        }
                        else
                        {
                            lbl_Gate_reg.Visible = true;
                            lbl_Gate_reg_no.Visible = true;
                            lbl_Gate_reg_no.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Gate_reg_no"].ToString();
                        }

                        if (obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Physical_disability_percent"].ToString() == "")
                        {
                            lbl_dis_perc.Text = "N.A.";
                        }
                        else
                        {
                            lbl_dis_perc.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Physical_disability_percent"].ToString();
                        }
                        lbl_dob.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Candidatedob"].ToString();
                        lbl_edu_qua_other.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Edu_any_other"].ToString();
                        lbl_email.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Com_email"].ToString();
                        lbl_emp_exchange_no.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Employment_exchane_no"].ToString();
                        if (obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Ex_serviceman"].ToString() == "N")
                        {
                            lbl_ex_service.Text = "No";
                        }
                        else
                        {
                            lbl_ex_service.Text = "Yes";
                            lbl_exp.Visible = true;
                            lbl_exservicemanexprience.Visible = true;
                            lbl_exservicemanexprience.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Exserviceman_exprience"].ToString();
                        }
                        lbl_fname.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Father_salutation"].ToString() + " " + obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Father_full_name"].ToString();
                        lbl_from1.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_duraton_from_1"].ToString();
                        lbl_from2.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_duraton_from_2"].ToString();
                        lbl_from3.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_duraton_from_3"].ToString();
                        lbl_from4.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_duraton_from_4"].ToString();
                        lbl_from5.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_duraton_from_5"].ToString();
                        if (obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Candidate_gender"].ToString() == "M")
                            lbl_gender.Text = "Male";
                        else
                            lbl_gender.Text = "Female";
                        lbl_hsc_duration.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Edu_hsc_course_duration"].ToString();
                        lbl_hsc_grade.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Edu_hsc_grade"].ToString();
                        lbl_hsc_institute.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Edu_hsc_institute"].ToString();
                        lbl_hsc_name.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Edu_hsc_degree"].ToString();
                        lbl_hsc_pass_date.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["hscpassing"].ToString();
                        lbl_hsc_per.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Edu_hsc_percent"].ToString();
                        lbl_hsc_sp.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Edu_hsc_specialization"].ToString();
                        lbl_hsc_type.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["HSCCT"].ToString();
                        if (string.IsNullOrEmpty(obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Candidate_husband_Name"].ToString()))
                            tr_husband.Visible = false;
                        else
                        {
                            tr_husband.Visible = true;
                            lbl_husband_name.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Husband_salutation"].ToString() + " " + obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Candidate_husband_Name"].ToString();
                        }
                        lbl_job_profile1.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_job_profile1"].ToString();
                        lbl_job_profile2.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_job_profile2"].ToString();
                        lbl_job_profile3.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_job_profile3"].ToString();
                        lbl_job_profile4.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_job_profile4"].ToString();
                        lbl_job_profile5.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_job_profile5"].ToString();
                        lbl_marital_sts.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Candidate_marital_status"].ToString();
                        if (obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Employee_of_mdl"].ToString() == "Y")
                        {
                            lbl_mdl_emp.Text = "Yes";
                            if (obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["MDL_empid"].ToString().Trim() != "")
                                lbl_mdl_emp.Text += "(Employee No : " + obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["MDL_empid"].ToString().Trim() + ")";
                        }
                        else
                        {
                            lbl_mdl_emp.Text = "No";
                        }
                        lbl_mobile_no.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Com_mobile_no"].ToString();
                        lbl_Name.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Candidate_salutation"].ToString() + " " + obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Candidate_full_name"].ToString();
                        lbl_nationality.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Candidate_nationality"].ToString();
                        lbl_near_ralways.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Com_near_railway_station"].ToString();
                        lbl_office_no.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Com_office_no"].ToString();
                        lbl_others_duration.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Edu_any_other_course_duration"].ToString();
                        lbl_others_grade.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Edu_any_other_grade"].ToString();
                        lbl_others_name.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Edu_any_other_degree"].ToString();
                        lbl_others_pass_date.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["otherpassing"].ToString();
                        lbl_others_per.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Edu_any_other_percent"].ToString();
                        lbl_others_sp.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Edu_any_other_specialization"].ToString();
                        lbl_others_type.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["OthersCT"].ToString();
                        lbl_others_univ.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Edu_any_other_institute"].ToString();
                        lbl_payscale1.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_salary_payscale1"].ToString();
                        lbl_payscale2.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_salary_payscale2"].ToString();
                        lbl_payscale3.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_salary_payscale3"].ToString();
                        lbl_payscale4.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_salary_payscale4"].ToString();
                        lbl_payscale5.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_salary_payscale5"].ToString();
                        lbl_pg_duration.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Edu_post_graduation_course_duration"].ToString();
                        lbl_pg_grade.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Edu_post_graduation_grade"].ToString();
                        lbl_pg_name.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["pg"].ToString();
                        lbl_pg_pass_date.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["pgpassing"].ToString();
                        lbl_pg_per.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Edu_post_graduation_percent"].ToString();
                        lbl_pg_sp.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["pg_sp"].ToString();
                        lbl_pg_type.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["PGCT"].ToString();
                        lbl_pg_univ.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Edu_post_graduation_institute"].ToString();

                        if (obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Gate_reg_no"].ToString() == "")
                        {
                            lbl_Gate_reg.Visible = false;
                            lbl_Gate_reg_no.Visible = false;
                        }
                        else
                        {
                            lbl_Gate_reg.Visible = true;
                            lbl_Gate_reg_no.Visible = true;
                            lbl_Gate_reg_no.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Gate_reg_no"].ToString();
                        }

                        if (obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Physical_disability_oh"].ToString() == "Y")
                        {
                            lbl_phy_dis_OH.Text = "Yes";
                        }
                        else
                        {
                            lbl_phy_dis_OH.Text = "No";
                        }

                        if (obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Physical_disability_hh"].ToString() == "Y")
                        {
                            lbl_phy_disHH.Text = "Yes";
                        }
                        else
                        {
                            lbl_phy_disHH.Text = "No";
                        }

                        if (obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Physical_disability_vh"].ToString() == "Y")
                        {
                            lbl_phy_disVH.Text = "Yes";
                        }
                        else
                        {
                            lbl_phy_disVH.Text = "No";
                        }
                        lbl_pin.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Com_pin_code"].ToString();
                        lbl_post.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Job_title"].ToString();
                        lbl_religion.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Candidate_religion"].ToString();
                        lbl_resi_no.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Com_contact_no"].ToString();
                        lbl_ssc_duration.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Edu_ssc_course_duration"].ToString();
                        lbl_ssc_grade.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Edu_ssc_grade"].ToString();
                        lbl_ssc_institute.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Edu_ssc_institute"].ToString();
                        lbl_ssc_name.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Edu_ssc_degree"].ToString();
                        lbl_ssc_pass_date.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["sscpassing"].ToString();
                        lbl_ssc_per.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Edu_ssc_percent"].ToString();
                        lbl_ssc_sp.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Edu_ssc_specialization"].ToString();
                        lbl_ssc_type.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["SSCCT"].ToString();
                        lbl_state.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["state_com"].ToString();
                        lbl_stateOfDomicile.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["state"].ToString();
                        lbl_to1.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_duraton_to_1"].ToString();
                        lbl_to2.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_duraton_to_2"].ToString();
                        lbl_to3.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_duraton_to_3"].ToString();
                        lbl_to4.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_duraton_to_4"].ToString();
                        lbl_to5.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_duraton_to_5"].ToString();
                        lbl_ug_duration.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Edu_degree_course_duration"].ToString();
                        lbl_ug_grade.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Edu_degree_grade"].ToString();
                        lbl_ug_name.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["ug"].ToString();
                        lbl_ug_pass_date.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["ugpassing"].ToString();
                        lbl_ug_per.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Edu_degree_percent"].ToString();
                        lbl_ug_sp.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["ug_sp"].ToString();
                        lbl_ug_type.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["DegreeCT"].ToString();
                        if (obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Photo"].ToString() == null || obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Photo"].ToString() == "")
                        {
                            img_photo.ImageUrl = "images/no_photo_icon_big.gif";
                        }
                        else
                        {
                            img_photo.ImageUrl = "writereaddata/" + obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Photo"].ToString();

                        }

                        if (!string.IsNullOrEmpty(obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Can_signature"].ToString()))
                        {
                            img_sign.ImageUrl = "writereaddata/" + obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Can_signature"].ToString();
                        }
                        else
                        {
                            img_sign.ImageUrl = "images/no_photo_icon_big.gif";
                        }

                        lbl_work_other.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Work_other_info"].ToString();
                        lbl_edu_qua_other.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Edu_other_info"].ToString();

                        lbl_others_course.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["Edu_any_other"].ToString();
                        if (lbl_others_course.Text == "")
                        {
                            lbl_others_type.Text = "";
                        }
                        if (!string.IsNullOrEmpty(obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["app_sub_date"].ToString()))
                        {
                            lbl_app_sub_date.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["app_sub_date_date"].ToString() + " " + obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["app_sub_date_time"].ToString();
                        }
                        if (!string.IsNullOrEmpty(obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["city_name"].ToString()))
                        {
                            lblTest_Center.Text = obj_job_apply.Dstbl_job_apply.Tables[0].Rows[0]["city_name"].ToString();
                        }
                    }
                }
                else
                {
                    Response.Redirect("ApplicationReprint.aspx", false);
                }
            }
        }
        catch (Exception ex)
        {
            showError(ex.ToString());
        }
    }

    public void showError(string error)
    {
        jobportal.writeLog(error, Server.MapPath("~") + "/" + Page.ToString(), Server.MapPath("~/writedata") + "/error_log.txt");
    }
}
