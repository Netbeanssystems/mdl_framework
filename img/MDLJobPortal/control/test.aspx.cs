using System;
using System.Data;
using System.Linq;
using System.Web.UI.WebControls;
using System.Text;
using System.Text.RegularExpressions;

public partial class control_test : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["xlxData"] != null)
        {
            //ExportToExcel();
            if (System.IO.File.Exists(Server.MapPath("../writereaddata/") + "test.txt"))
            {
                System.IO.File.Delete(Server.MapPath("../writereaddata/") + "test.txt");
            }
            DataSet ds = (DataSet)Session["xlxData"];
            int cnt = ds.Tables[0].Rows.Count;

            if (cnt < 5000)
            {
                int i = 0;
                for (i = 5000; i < cnt; i = i + 5000)
                {
                    LinkButton lnk = new LinkButton();
                    lnk.ID = "lnk_" + i;
                    lnk.Text = "Part " + ((i / 5000));
                    lnk.Click += new System.EventHandler(lnk_Click);
                    this.form1.Controls.Add(lnk);
                    Literal ltr = new Literal();
                    ltr.Text = "<br/>";
                    this.form1.Controls.Add(ltr);
                }
                LinkButton lnk1 = new LinkButton();
                lnk1.ID = "lnk_" + i;
                lnk1.Text = "Part " + ((i / 5000));
                lnk1.Click += new System.EventHandler(lnk_Click);
                this.form1.Controls.Add(lnk1);
                Literal ltr1 = new Literal();
                ltr1.Text = "<br/>";
                this.form1.Controls.Add(ltr1);
            }
            else
            {
                LinkButton lnk = new LinkButton();
                lnk.ID = "lnk_0";
                lnk.Text = "Part 1";
                lnk.Click += new System.EventHandler(lnk_Click);
                this.form1.Controls.Add(lnk);
            }
        }
    }



    protected void lnk_Click(object sender, EventArgs e)
    {
        LinkButton lnk = sender as LinkButton;
        if (lnk != null)
        {
            if (Session["xlxData"] != null)
            {
                DataTable dt = getDataTable(lnk.ID);
                if (dt != null)
                    DownloadToExcel1(dt, lnk.Text);
            }
            else
            {
                Response.Write("Session Expired.");
            }
        }
        //Response.Redirect("../writereaddata/MDL Applicant Details.xls");
    }

    private DataTable getDataTable(string lnkid)
    {
        string[] id = lnkid.Split('_');
        int cnt = int.Parse(id[1]);
        if (Session["xlxData"] != null)
        {
            DataSet ds = (DataSet)Session["xlxData"];
            if (cnt == 0)
                return ds.Tables[0];
            else if(cnt == 5000)
                return ds.Tables[0].AsEnumerable().Take(5000).CopyToDataTable();
            else
                return ds.Tables[0].AsEnumerable().Skip(cnt-5000).Take(5000).CopyToDataTable();
        }
        else
        {
            Response.Write("Session Expired.");
            return null;
        }
    }

    private void DownloadToExcel(DataTable dt, string name)
    {
        try
        {
            string filename = Server.MapPath("../writereaddata/");
            filename += name;
            filename += ".xls";
            string sTableStart = @"<HTML><BODY><TABLE Border=1>";
            string sTableEnd = @"</TABLE></BODY></HTML>";
            string sTHead = "<TR>";
            sTHead += @"<TH colspan=122 style=text-align:left;color:Red;>" + "MDL Applicant Details (Note:- Following list contains Only Validated Candidate)" + "<br/>Job Id : " + dt.Rows[0]["Job_id"].ToString() + ",&nbsp;&nbsp;&nbsp Advertisement No : " + dt.Rows[0]["Advertisement_no"].ToString() + ",&nbsp;&nbsp;&nbsp Job Title : " + dt.Rows[0]["Job_title"].ToString() + "<br/></TH>";
            sTHead += @"</TR>";
            sTHead += "<TR>";
            StringBuilder sTableData = new StringBuilder();
            sTHead += @"<TH>Sr.No.</TH>";
            sTHead += @"<TH>Job Apply Id</TH>";
            sTHead += @"<TH>Candidate Salutation</TH>";
            sTHead += @"<TH>Candidate Full Name</TH>";
            sTHead += @"<TH>Father Salutation</TH>";
            sTHead += @"<TH>Father Full Name</TH>";
            sTHead += @"<TH>Candidate Gender</TH>";
            sTHead += @"<TH>Candidate Marital Status</TH>";
            sTHead += @"<TH>Husband Salutation</TH>";
            sTHead += @"<TH>Candidate Husband Name</TH>";
            sTHead += @"<TH>Candidate Nationality</TH>";
            sTHead += @"<TH>State of Domicile</TH>";
            sTHead += @"<TH>Employment Exchange No</TH>";
            sTHead += @"<TH>Candidate DOB</TH>";
            sTHead += @"<TH>Age As On</TH>";
            sTHead += @"<TH>Candidate Religion</TH>";
            sTHead += @"<TH>Candidate Category</TH>";
            sTHead += @"<TH>Physical Disability OH</TH>";
            sTHead += @"<TH>Physical Disability HH</TH>";
            sTHead += @"<TH>Physical Disability VH</TH>";
            sTHead += @"<TH>Physical Disability Percent</TH>";
            sTHead += @"<TH>Ex Serviceman</TH>";
            sTHead += @"<TH>Employee Of MDL</TH>";
            sTHead += @"<TH>MDL Employee No</TH>";
            sTHead += @"<TH>Age Relaxation Sought</TH>";
            sTHead += @"<TH>Correspond Address</TH>";
            sTHead += @"<TH>City</TH>";
            sTHead += @"<TH>State</TH>";
            sTHead += @"<TH>Pin Code</TH>";
            sTHead += @"<TH>Contact No</TH>";
            sTHead += @"<TH>Office No</TH>";
            sTHead += @"<TH>Mobile No</TH>";
            sTHead += @"<TH>Near Railway Station</TH>";
            sTHead += @"<TH>Email</TH>";
            sTHead += @"<TH>Alternate Email</TH>";
            sTHead += @"<TH>SSC/10th Institute</TH>";
            sTHead += @"<TH>SSC/10th Degree</TH>";
            sTHead += @"<TH>SSC/10th Specialization</TH>";
            sTHead += @"<TH>SSC/10th Year Passing</TH>";
            sTHead += @"<TH>SSC/10th Course Duration</TH>";
            sTHead += @"<TH>SSC/10th Type Course</TH>";
            sTHead += @"<TH>SSC/10th Grade</TH>";
            sTHead += @"<TH>SSC/10th Percentage</TH>";
            sTHead += @"<TH>HSC/12th/Diploma Institute</TH>";
            sTHead += @"<TH>HSC/12th/Diploma</TH>";
            sTHead += @"<TH>HSC/12th/Diploma Specialization</TH>";
            sTHead += @"<TH>HSC/12th/Diploma Year Passing</TH>";
            sTHead += @"<TH>HSC/12th/Diploma Course Duration</TH>";
            sTHead += @"<TH>HSC/12th/Diploma Type Course</TH>";
            sTHead += @"<TH>HSC/12th/Diploma Grade</TH>";
            sTHead += @"<TH>HSC/12th/Diploma Percentage</TH>";
            sTHead += @"<TH>Degree Institute</TH>";
            sTHead += @"<TH>Degree Degree</TH>";
            sTHead += @"<TH>Degree Specialization</TH>";
            sTHead += @"<TH>Degree Year Passing</TH>";
            sTHead += @"<TH>Degree Course Duration</TH>";
            sTHead += @"<TH>Degree Type Course</TH>";
            sTHead += @"<TH>Degree Grade</TH>";
            sTHead += @"<TH>Degree Percentage</TH>";
            sTHead += @"<TH>Post-Graduation Institute</TH>";
            sTHead += @"<TH>Post-Graduation Degree</TH>";
            sTHead += @"<TH>Post-Graduation Specialization</TH>";
            sTHead += @"<TH>Post-Graduation Year Passing</TH>";
            sTHead += @"<TH>Post-Graduation Course Duration</TH>";
            sTHead += @"<TH>Post-Graduation Type Course</TH>";
            sTHead += @"<TH>Post-Graduation Grade</TH>";
            sTHead += @"<TH>Post-Graduation Percentage</TH>";
            sTHead += @"<TH>Any Other</TH>";
            sTHead += @"<TH>Any Other Institute</TH>";
            sTHead += @"<TH>Any Other Degree</TH>";
            sTHead += @"<TH>Any Other Specialization</TH>";
            sTHead += @"<TH>Any Other Year Passing</TH>";
            sTHead += @"<TH>Any Other Course Duration</TH>";
            sTHead += @"<TH>Any Other Type Course</TH>";
            sTHead += @"<TH>Any Other Grade</TH>";
            sTHead += @"<TH>Any Other Percentage</TH>";
            sTHead += @"<TH>Other Information</TH>";
            sTHead += @"<TH>Work Company Name1</TH>";
            sTHead += @"<TH>Work Type company1</TH>";
            sTHead += @"<TH>Turnover company1</TH>";
            sTHead += @"<TH>Work Salary Payscale1</TH>";
            sTHead += @"<TH>Work Designation1</TH>";
            sTHead += @"<TH>Work Duration From1</TH>";
            sTHead += @"<TH>Work Duration To1</TH>";
            sTHead += @"<TH>Work Job Profile1</TH>";
            sTHead += @"<TH>Work Company Name2</TH>";
            sTHead += @"<TH>Work Type Company2</TH>";
            sTHead += @"<TH>Turnover company2</TH>";
            sTHead += @"<TH>Work Salary Payscale2</TH>";
            sTHead += @"<TH>Work Designation2</TH>";
            sTHead += @"<TH>Work Duration From2</TH>";
            sTHead += @"<TH>Work Duration To2</TH>";
            sTHead += @"<TH>Work Job Profile2</TH>";
            sTHead += @"<TH>Work Company Name3</TH>";
            sTHead += @"<TH>Work Type Company3</TH>";
            sTHead += @"<TH>Turnover company3</TH>";
            sTHead += @"<TH>Work Salary Payscale3</TH>";
            sTHead += @"<TH>Work Designation3</TH>";
            sTHead += @"<TH>Work Duration From3</TH>";
            sTHead += @"<TH>Work Duration To3</TH>";
            sTHead += @"<TH>Work Job Profile3</TH>";
            sTHead += @"<TH>Work Company Name4</TH>";
            sTHead += @"<TH>Work Type Company4</TH>";
            sTHead += @"<TH>Turnover company4</TH>";
            sTHead += @"<TH>Work Salary Payscale4</TH>";
            sTHead += @"<TH>Work Designation4</TH>";
            sTHead += @"<TH>Work Duration From4</TH>";
            sTHead += @"<TH>Work Duration To4</TH>";
            sTHead += @"<TH>Work Job Profile4</TH>";
            sTHead += @"<TH>Work Company Name5</TH>";
            sTHead += @"<TH>Work Type Company5</TH>";
            sTHead += @"<TH>Turnover company5</TH>";
            sTHead += @"<TH>Work Salary Payscale5</TH>";
            sTHead += @"<TH>Work Designation5</TH>";
            sTHead += @"<TH>Work Duration From5</TH>";
            sTHead += @"<TH>Work Duration To5</TH>";
            sTHead += @"<TH>Work Job Profile5</TH>";
            //New code start here
            sTHead += @"<TH>Work Company Name6</TH>";
            sTHead += @"<TH>Work Type Company6</TH>";
            sTHead += @"<TH>Turnover company6</TH>";
            sTHead += @"<TH>Work Salary Payscale6</TH>";
            sTHead += @"<TH>Work Designation6</TH>";
            sTHead += @"<TH>Work Duration From6</TH>";
            sTHead += @"<TH>Work Duration To6</TH>";
            sTHead += @"<TH>Work Job Profile6</TH>";
            sTHead += @"<TH>Work Company Name7</TH>";
            sTHead += @"<TH>Work Type Company7</TH>";
            sTHead += @"<TH>Turnover company7</TH>";
            sTHead += @"<TH>Work Salary Payscale7</TH>";
            sTHead += @"<TH>Work Designation7</TH>";
            sTHead += @"<TH>Work Duration From7</TH>";
            sTHead += @"<TH>Work Duration To7</TH>";
            sTHead += @"<TH>Work Job Profile7</TH>";
            //New code end here
            sTHead += @"<TH>Total Experience</TH>";
            sTHead += @"<TH>Work Other Information</TH>";
            sTHead += @"<TH>Bank Name</TH>";
            sTHead += @"<TH>Bank Branch Name</TH>";
            sTHead += @"<TH>DD Number</TH>";
            sTHead += @"<TH>DD Date</TH>";
            sTHead += @"<TH>DD Amount</TH>";
            sTHead += @"<TH>Ex-serviceman Experience</TH>";
            sTHead += @"<TH>Why Reject</TH>";
            //New code start
            sTHead += @"<TH>Reject Remark</TH>";
            //New code end
            sTHead += @"<TH>Why Accept</TH>";
            sTHead += @"<TH>Email Validation</TH>";
            sTHead += @"<TH>Current Company</TH>";
            sTHead += @"<TH>GATE Registration No.</TH>";
            sTHead += @"<TH>Previous Job apply Id</TH>";
            sTHead += @"<TH>Previous Job applied title</TH>";
            sTHead += @"<TH style='border:1px solid #FF0000'>Date of written test Call letter (dd/mm/yyyy)</TH>";
            sTHead += @"<TH style='border:1px solid #FF0000'>Date of written test (dd/mm/yyyy)</TH>";
            sTHead += @"<TH style='border:1px solid #FF0000'>Reporting Time for written test (HH:MM (AM/PM))</TH>";
            sTHead += @"<TH style='border:1px solid #FF0000'>Duration for written test (HH:MM (AM/PM)) TO (HH:MM (AM/PM))</TH>";
            sTHead += @"<TH style='border:1px solid #FF0000'>Roll No</TH>";
            sTHead += @"<TH style='border:1px solid #FF0000'>Venue address line 1 for written test</TH>";
            sTHead += @"<TH style='border:1px solid #FF0000'>Venue address line 2 for written test</TH>";
            sTHead += @"<TH style='border:1px solid #FF0000'>Venue address line 3 for written test</TH>";
            sTHead += @"<TH style='border:1px solid #FF0000'>Venue address line 4 for written test</TH>";
            sTHead += @"<TH style='border:1px solid #0000FF'>Date of Personal interview Call letter (dd/mm/yyyy)</TH>";
            sTHead += @"<TH style='border:1px solid #0000FF'>Date of Personal interview (dd/mm/yyyy)</TH>";
            sTHead += @"<TH style='border:1px solid #0000FF'>Reporting time for personal interview (HH:MM (AM/PM))</TH>";
            sTHead += @"<TH style='border:1px solid #0000FF'>Venue address line 1 for personal interview</TH>";
            sTHead += @"<TH style='border:1px solid #0000FF'>Venue address line 2 for personal interview</TH>";
            sTHead += @"<TH style='border:1px solid #0000FF'>Eligibility for Travel</TH>";
            sTHead += @"</TR>";
            #region Data
            DataRow[] rows = dt.Select();
            int i = 0;
            int cnt = 1;
            for (i = 0; i <= rows.Length - 1; i++)
            {
                sTableData.Append(@"<TR>");
                sTableData.Append(@"<TD vAlign=middle align=center><b>" + cnt.ToString() + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Job_apply_id"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Candidate_salutation"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Candidate_full_name"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Father_salutation"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Father_full_name"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Candidate_gender"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Candidate_marital_status"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Husband_salutation"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Candidate_husband_Name"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Candidate_nationality"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["State_per"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Employment_exchane_no"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Candidatedob"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Age_as_on"] + "</TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Candidate_religion"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Candidate_category"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Physical_disability_oh"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Physical_disability_hh"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Physical_disability_vh"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Physical_disability_percent"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Ex_serviceman"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Employee_of_mdl"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["MDL_empid"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Age_relaxation_sought"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Com_correspond_address"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Com_city"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["state_com"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Com_pin_code"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Com_contact_no"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Com_office_no"] + "</TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Com_mobile_no"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Com_near_railway_station"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Com_email"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Com_alternate_email"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Edu_ssc_institute"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Edu_ssc_degree"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Edu_ssc_specialization"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["sscpassing"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Edu_ssc_course_duration"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["SSCCT"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Edu_ssc_grade"] + " </b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Edu_ssc_percent"] + "%</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Edu_hsc_institute"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Edu_hsc_degree"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Edu_hsc_specialization"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["hscpassing"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Edu_hsc_course_duration"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["HSCCT"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Edu_hsc_grade"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Edu_hsc_percent"] + "%</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Edu_degree_institute"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["ug"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["ug_sp"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["ugpassing"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Edu_degree_course_duration"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["DegreeCT"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Edu_degree_grade"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Edu_degree_percent"] + "%</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Edu_post_graduation_institute"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["pg"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["pg_sp"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["pgpassing"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Edu_post_graduation_course_duration"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["PGCT"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Edu_post_graduation_grade"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Edu_post_graduation_percent"] + "%</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Edu_any_other"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Edu_any_other_institute"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Edu_any_other_degree"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Edu_any_other_specialization"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["otherpassing"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Edu_any_other_course_duration"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["OthersCT"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Edu_any_other_grade"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Edu_any_other_percent"] + "%</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Edu_other_info"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_company_name1"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_type_company_1"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Turnover_company1"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_salary_payscale1"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_designation1"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_duraton_from_1"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_duraton_to_1"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_job_profile1"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_company_name2"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_type_company_2"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Turnover_company2"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_salary_payscale2"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_designation2"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_duraton_from_2"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_duraton_to_2"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_job_profile2"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_company_name3"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_type_company_3"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Turnover_company3"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_salary_payscale3"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_designation3"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_duraton_from_3"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_duraton_to_3"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_job_profile3"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_company_name4"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_type_company_4"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Turnover_company4"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_salary_payscale4"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_designation4"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_duraton_from_4"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_duraton_to_4"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_job_profile4"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_company_name5"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_type_company_5"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Turnover_company5"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_salary_payscale5"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_designation5"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_duraton_from_5"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_duraton_to_5"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_job_profile5"] + "</b></TD>");
                //New code start here
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_company_name6"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_type_company_6"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Turnover_company6"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_salary_payscale6"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_designation6"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_duraton_from_6"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_duraton_to_6"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_job_profile6"] + "</b></TD>");

                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_company_name7"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_type_company_7"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Turnover_company7"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_salary_payscale7"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_designation7"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_duraton_from_7"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_duraton_to_7"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_job_profile7"] + "</b></TD>");
                //New code end here
                DateTime expdt = new DateTime(1900, 1, 1);
                DateTime expdt1 = expdt.AddDays(Convert.ToInt32(rows[i]["exprience"]));
                string Total_exprience = (expdt1.Year - expdt.Year).ToString() + " Years " + (expdt1.Month - 1).ToString() + " Months " + (expdt1.Day - 1).ToString() + " Days";
                //int Expirence = Convert.ToInt32(rows[i]["exprience"]) / 12;
                //int Exprience_in_month = Convert.ToInt32(rows[i]["exprience"]) % 12;
                //string Total_exprience = Convert.ToString(Expirence) + " Years " + Convert.ToString(Exprience_in_month) + " months";
                sTableData.Append(@"<TD vAlign=middle><b>" + Total_exprience + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Work_other_info"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Bank_name"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Bank_branch_name"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["DD_number"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["DD_date"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["DD_amount"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Exserviceman_exprience"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Why_reject"] + "</b></TD>");
                //New code start
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Reject_Remark"] + "</b></TD>");
                //New code end
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Why_accept"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Validate"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Currentcompany"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Gate_reg_no"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Prev_job_apply_id"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle><b>" + rows[i]["Prev_job_title"] + "</b></TD>");
                sTableData.Append(@"<TD vAlign=middle style='border:1px solid #FF0000'><b> </b></TD>");
                sTableData.Append(@"<TD vAlign=middle style='border:1px solid #FF0000'><b> </b></TD>");
                sTableData.Append(@"<TD vAlign=middle style='border:1px solid #FF0000'><b> </b></TD>");
                sTableData.Append(@"<TD vAlign=middle style='border:1px solid #FF0000'><b> </b></TD>");
                sTableData.Append(@"<TD vAlign=middle style='border:1px solid #FF0000'><b> </b></TD>");
                sTableData.Append(@"<TD vAlign=middle style='border:1px solid #FF0000'><b> </b></TD>");
                sTableData.Append(@"<TD vAlign=middle style='border:1px solid #FF0000'><b> </b></TD>");
                sTableData.Append(@"<TD vAlign=middle style='border:1px solid #FF0000'><b> </b></TD>");
                sTableData.Append(@"<TD vAlign=middle style='border:1px solid #FF0000'><b> </b></TD>");
                sTableData.Append(@"<TD vAlign=middle style='border:1px solid #0000FF'><b> </b></TD>");
                sTableData.Append(@"<TD vAlign=middle style='border:1px solid #0000FF'><b> </b></TD>");
                sTableData.Append(@"<TD vAlign=middle style='border:1px solid #0000FF'><b> </b></TD>");
                sTableData.Append(@"<TD vAlign=middle style='border:1px solid #0000FF'><b> </b></TD>");
                sTableData.Append(@"<TD vAlign=middle style='border:1px solid #0000FF'><b> </b></TD>");
                sTableData.Append(@"<TD vAlign=middle style='border:1px solid #0000FF'><b> </b></TD>");
                cnt++;
                sTableData.Append(@"</TR>");
            }
            #endregion
            if (System.IO.File.Exists(filename))
            {
                System.IO.File.Delete(filename);
            }
            string sTable = sTableStart + sTHead + sTableData.ToString() + sTableEnd;
            //string s_path = Server.MapPath("../writereaddata/");
            //System.IO.StreamWriter oExcelWriter = System.IO.File.CreateText(filename.ToString());
            //oExcelWriter.WriteLine(sTable);
            //oExcelWriter.Close();
            //Response.Redirect("../writereaddata/"+name+".xls");
            Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment;filename=GridViewExport.xls");
            Response.Charset = "";
            Response.ContentType = "application/vnd.ms-excel";
            Response.Write(sTable.ToString());
            Response.Flush();
            Response.End();
        }
        catch (Exception ex)
        {

        }
    }



    private void DownloadToExcel1(DataTable dt, string name)
    {
        try
        {
            Response.Clear();
            string filename = Server.MapPath("../writereaddata/");
            filename += name;
            filename += ".xls";
            string sTableStart = "";
            string sTableEnd = "";
            string sTHead = "";
            StringBuilder sTableData = new StringBuilder();
            sTHead += "Sr.No.\t";
            sTHead += "Job Apply Id\t";
            sTHead += "Candidate Salutation\t";
            sTHead += "Candidate Full Name\t";
            sTHead += "Father Salutation\t";
            sTHead += "Father Full Name\t";
            sTHead += "Candidate Gender\t";
            sTHead += "Candidate Marital Status\t";
            sTHead += "Husband Salutation\t";
            sTHead += "Candidate Husband Name\t";
            sTHead += "Candidate Nationality\t";
            sTHead += "State of Domicile\t";
            sTHead += "Employment Exchange No\t";
            sTHead += "Candidate DOB\t";
            sTHead += "Age As On\t";
            sTHead += "Candidate Religion\t";
            sTHead += "Candidate Category\t";
            sTHead += "Physical Disability OH\t";
            sTHead += "Physical Disability HH\t";
            sTHead += "Physical Disability VH\t";
            sTHead += "Physical Disability Percent\t";
            sTHead += "Ex Serviceman\t";
            sTHead += "Employee Of MDL\t";
            sTHead += "MDL Employee No\t";
            sTHead += "Age Relaxation Sought\t";
            sTHead += "Correspond Address\t";
            sTHead += "City\t";
            sTHead += "State\t";
            sTHead += "Pin Code\t";
            sTHead += "Contact No\t";
            sTHead += "Office No\t";
            sTHead += "Mobile No\t";
            sTHead += "Near Railway Station\t";
            sTHead += "Email\t";
            sTHead += "Alternate Email\t";
            sTHead += "SSC/10th Institute\t";
            sTHead += "SSC/10th Degree\t";
            sTHead += "SSC/10th Specialization\t";
            sTHead += "SSC/10th Year Passing\t";
            sTHead += "SSC/10th Course Duration\t";
            sTHead += "SSC/10th Type Course\t";
            sTHead += "SSC/10th Grade\t";
            sTHead += "SSC/10th Percentage\t";
            sTHead += "HSC/12th/Diploma Institute\t";
            sTHead += "HSC/12th/Diploma\t";
            sTHead += "HSC/12th/Diploma Specialization\t";
            sTHead += "HSC/12th/Diploma Year Passing\t";
            sTHead += "HSC/12th/Diploma Course Duration\t";
            sTHead += "HSC/12th/Diploma Type Course\t";
            sTHead += "HSC/12th/Diploma Grade\t";
            sTHead += "HSC/12th/Diploma Percentage\t";
            sTHead += "Degree Institute\t";
            sTHead += "Degree Degree\t";
            sTHead += "Degree Specialization\t";
            sTHead += "Degree Year Passing\t";
            sTHead += "Degree Course Duration\t";
            sTHead += "Degree Type Course\t";
            sTHead += "Degree Grade\t";
            sTHead += "Degree Percentage\t";
            sTHead += "Post-Graduation Institute\t";
            sTHead += "Post-Graduation Degree\t";
            sTHead += "Post-Graduation Specialization\t";
            sTHead += "Post-Graduation Year Passing\t";
            sTHead += "Post-Graduation Course Duration\t";
            sTHead += "Post-Graduation Type Course\t";
            sTHead += "Post-Graduation Grade\t";
            sTHead += "Post-Graduation Percentage\t";
            sTHead += "Any Other\t";
            sTHead += "Any Other Institute\t";
            sTHead += "Any Other Degree\t";
            sTHead += "Any Other Specialization\t";
            sTHead += "Any Other Year Passing\t";
            sTHead += "Any Other Course Duration\t";
            sTHead += "Any Other Type Course\t";
            sTHead += "Any Other Grade\t";
            sTHead += "Any Other Percentage\t";
            sTHead += "Other Information\t";
            sTHead += "Work Company Name1\t";
            sTHead += "Work Type company1\t";
            sTHead += "Turnover company1\t";
            sTHead += "Work Salary Payscale1\t";
            sTHead += "Work Designation1\t";
            sTHead += "Work Duration From1\t";
            sTHead += "Work Duration To1\t";
            sTHead += "Work Job Profile1\t";
            sTHead += "Work Company Name2\t";
            sTHead += "Work Type Company2\t";
            sTHead += "Turnover company2\t";
            sTHead += "Work Salary Payscale2\t";
            sTHead += "Work Designation2\t";
            sTHead += "Work Duration From2\t";
            sTHead += "Work Duration To2\t";
            sTHead += "Work Job Profile2\t";
            sTHead += "Work Company Name3\t";
            sTHead += "Work Type Company3\t";
            sTHead += "Turnover company3\t";
            sTHead += "Work Salary Payscale3\t";
            sTHead += "Work Designation3\t";
            sTHead += "Work Duration From3\t";
            sTHead += "Work Duration To3\t";
            sTHead += "Work Job Profile3\t";
            sTHead += "Work Company Name4\t";
            sTHead += "Work Type Company4\t";
            sTHead += "Turnover company4\t";
            sTHead += "Work Salary Payscale4\t";
            sTHead += "Work Designation4\t";
            sTHead += "Work Duration From4\t";
            sTHead += "Work Duration To4\t";
            sTHead += "Work Job Profile4\t";
            sTHead += "Work Company Name5\t";
            sTHead += "Work Type Company5\t";
            sTHead += "Turnover company5\t";
            sTHead += "Work Salary Payscale5\t";
            sTHead += "Work Designation5\t";
            sTHead += "Work Duration From5\t";
            sTHead += "Work Duration To5\t";
            sTHead += "Work Job Profile5\t";
            //New code start here
            sTHead += "Work Company Name6\t";
            sTHead += "Work Type Company6\t";
            sTHead += "Turnover company6\t";
            sTHead += "Work Salary Payscale6\t";
            sTHead += "Work Designation6\t";
            sTHead += "Work Duration From6\t";
            sTHead += "Work Duration To6\t";
            sTHead += "Work Job Profile6\t";
            sTHead += "Work Company Name7\t";
            sTHead += "Work Type Company7\t";
            sTHead += "Turnover company7\t";
            sTHead += "Work Salary Payscale7\t";
            sTHead += "Work Designation7\t";
            sTHead += "Work Duration From7\t";
            sTHead += "Work Duration To7\t";
            sTHead += "Work Job Profile7\t";
            //New code end here
            sTHead += "Total Experience\t";
            sTHead += "Work Other Information\t";
            sTHead += "Bank Name\t";
            sTHead += "Bank Branch Name\t";
            sTHead += "DD Number\t";
            sTHead += "DD Date\t";
            sTHead += "DD Amount\t";
            sTHead += "Ex-serviceman Experience\t";
            sTHead += "Why Reject\t";
            //New code start
            sTHead += "Reject Remark\t";
            //New code end
            sTHead += "Why Accept\t";
            sTHead += "Email Validation\t";
            sTHead += "Current Company\t";
            sTHead += "GATE Registration No.\t";
            sTHead += "Previous Job apply Id\t";
            sTHead += "Previous Job applied title\t";
            sTHead += "Date of written test Call letter (dd/mm/yyyy)\t";
            sTHead += "Date of written test (dd/mm/yyyy)\t";
            sTHead += "Reporting Time for written test (HH:MM (AM/PM))\t";
            sTHead += "Duration for written test (HH:MM (AM/PM)) TO (HH:MM (AM/PM))\t";
            sTHead += "Roll No\t";
            sTHead += "Venue address line 1 for written test\t";
            sTHead += "Venue address line 2 for written test\t";
            sTHead += "Venue address line 3 for written test\t";
            sTHead += "Venue address line 4 for written test\t";
            sTHead += "Date of Personal interview Call letter (dd/mm/yyyy)\t";
            sTHead += "Date of Personal interview (dd/mm/yyyy)\t";
            sTHead += "Reporting time for personal interview (HH:MM (AM/PM))\t";
            sTHead += "Venue address line 1 for personal interview\t";
            sTHead += "Venue address line 2 for personal interview\t";
            sTHead += "Eligibility for Travel\t";
            Response.Write(sTHead);
            #region Data
            DataRow[] rows = dt.Select();
            int i = 0;
            int cnt = (((int.Parse(name.Replace("Part", "").Trim()))*5000)-5000)+1;
            //int cnt = 1;
            for (i = 0; i <= rows.Length - 1; i++)
            {
                //sTableData.Append("" + Regex.Replace(rows[i]["Com_correspond_address"].ToString(), @"\t|\n|\r", "") + "\t");
                Response.Write("\n");
                sTableData.Append("" + cnt.ToString() + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Job_apply_id"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Candidate_salutation"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Candidate_full_name"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Father_salutation"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Father_full_name"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Candidate_gender"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Candidate_marital_status"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Husband_salutation"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Candidate_husband_Name"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Candidate_nationality"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["State_per"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Employment_exchane_no"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Candidatedob"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Age_as_on"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Candidate_religion"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Candidate_category"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Physical_disability_oh"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Physical_disability_hh"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Physical_disability_vh"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Physical_disability_percent"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Ex_serviceman"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Employee_of_mdl"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["MDL_empid"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Age_relaxation_sought"].ToString(), @"\t|\n|\r", "") + "\t");


                sTableData.Append("" + Regex.Replace(rows[i]["Com_correspond_address"].ToString(), @"\t|\n|\r", "") + "\t");
                //sTableData.Append("" + rows[i]["Com_correspond_address"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Com_city"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["state_com"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Com_pin_code"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Com_contact_no"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Com_office_no"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Com_mobile_no"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Com_near_railway_station"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Com_email"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Com_alternate_email"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Edu_ssc_institute"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Edu_ssc_degree"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Edu_ssc_specialization"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["sscpassing"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Edu_ssc_course_duration"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["SSCCT"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Edu_ssc_grade"].ToString(), @"\t|\n|\r", "") + " \t");
                sTableData.Append("" + Regex.Replace(rows[i]["Edu_ssc_percent"].ToString(), @"\t|\n|\r", "") + "%\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Edu_hsc_institute"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Edu_hsc_degree"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Edu_hsc_specialization"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["hscpassing"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Edu_hsc_course_duration"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["HSCCT"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Edu_hsc_grade"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Edu_hsc_percent"].ToString(), @"\t|\n|\r", "") + "%\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Edu_degree_institute"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["ug"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["ug_sp"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["ugpassing"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Edu_degree_course_duration"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["DegreeCT"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Edu_degree_grade"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Edu_degree_percent"].ToString(), @"\t|\n|\r", "") + "%\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Edu_post_graduation_institute"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["pg"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["pg_sp"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["pgpassing"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Edu_post_graduation_course_duration"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["PGCT"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Edu_post_graduation_grade"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Edu_post_graduation_percent"].ToString(), @"\t|\n|\r", "") + "%\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Edu_any_other"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Edu_any_other_institute"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Edu_any_other_degree"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Edu_any_other_specialization"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["otherpassing"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Edu_any_other_course_duration"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["OthersCT"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Edu_any_other_grade"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Edu_any_other_percent"].ToString(), @"\t|\n|\r", "") + "%\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Edu_other_info"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Work_company_name1"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Work_type_company_1"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Turnover_company1"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Work_salary_payscale1"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Work_designation1"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Work_duraton_from_1"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Work_duraton_to_1"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Work_job_profile1"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Work_company_name2"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Work_type_company_2"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Turnover_company2"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Work_salary_payscale2"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Work_designation2"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Work_duraton_from_2"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Work_duraton_to_2"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Work_job_profile2"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Work_company_name3"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Work_type_company_3"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Turnover_company3"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Work_salary_payscale3"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Work_designation3"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Work_duraton_from_3"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Work_duraton_to_3"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Work_job_profile3"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Work_company_name4"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Work_type_company_4"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Turnover_company4"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Work_salary_payscale4"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Work_designation4"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Work_duraton_from_4"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Work_duraton_to_4"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Work_job_profile4"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Work_company_name5"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Work_type_company_5"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Turnover_company5"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Work_salary_payscale5"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Work_designation5"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Work_duraton_from_5"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Work_duraton_to_5"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Work_job_profile5"].ToString(), @"\t|\n|\r", "") + "\t");
                //New code start here
                sTableData.Append("" + Regex.Replace(rows[i]["Work_company_name6"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Work_type_company_6"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Turnover_company6"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Work_salary_payscale6"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Work_designation6"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Work_duraton_from_6"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Work_duraton_to_6"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Work_job_profile6"].ToString(), @"\t|\n|\r", "") + "\t");

                sTableData.Append("" + Regex.Replace(rows[i]["Work_company_name7"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Work_type_company_7"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Turnover_company7"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Work_salary_payscale7"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Work_designation7"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Work_duraton_from_7"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Work_duraton_to_7"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Work_job_profile7"].ToString(), @"\t|\n|\r", "") + "\t");
                //New code end here
                DateTime expdt = new DateTime(1900, 1, 1);
                DateTime expdt1 = expdt.AddDays(Convert.ToInt32(Regex.Replace(rows[i]["exprience"].ToString(), @"\t|\n|\r", "")));
                string Total_exprience = (expdt1.Year - expdt.Year).ToString() + " Years " + (expdt1.Month - 1).ToString() + " Months " + (expdt1.Day - 1).ToString() + " Days";
                //int Expirence = Convert.ToInt32(Regex.Replace(rows[i]["exprience"].ToString(), @"\t|\n|\r", "")) / 12;
                //int Exprience_in_month = Convert.ToInt32(Regex.Replace(rows[i]["exprience"].ToString(), @"\t|\n|\r", "")) % 12;
                //string Total_exprience = Convert.ToString(Expirence) + " Years " + Convert.ToString(Exprience_in_month) + " months";
                sTableData.Append("" + Total_exprience + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Work_other_info"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Bank_name"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Bank_branch_name"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["DD_number"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["DD_date"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["DD_amount"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Exserviceman_exprience"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Why_reject"].ToString(), @"\t|\n|\r", "") + "\t");
                //New code start
                sTableData.Append("" + Regex.Replace(rows[i]["Reject_Remark"].ToString(), @"\t|\n|\r", "") + "\t");
                //New code end
                sTableData.Append("" + Regex.Replace(rows[i]["Why_accept"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Validate"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Currentcompany"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Gate_reg_no"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Prev_job_apply_id"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append("" + Regex.Replace(rows[i]["Prev_job_title"].ToString(), @"\t|\n|\r", "") + "\t");
                sTableData.Append(" \t");
                sTableData.Append(" \t");
                sTableData.Append(" \t");
                sTableData.Append(" \t");
                sTableData.Append(" \t");
                sTableData.Append(" \t");
                sTableData.Append(" \t");
                sTableData.Append(" \t");
                sTableData.Append(" \t");
                sTableData.Append(" \t");
                sTableData.Append(" \t");
                sTableData.Append(" \t");
                sTableData.Append(" \t");
                sTableData.Append(" \t");
                sTableData.Append(" \t");
                cnt++;
                Response.Write(sTableData);
                sTableData.Clear();
            }
            #endregion
            if (System.IO.File.Exists(filename))
            {
                System.IO.File.Delete(filename);
            }
            string sTable = sTableStart + sTHead + sTableData.ToString() + sTableEnd;
            //string s_path = Server.MapPath("../writereaddata/");
            //System.IO.StreamWriter oExcelWriter = System.IO.File.CreateText(filename.ToString());
            //oExcelWriter.WriteLine(sTable);
            //oExcelWriter.Close();
            //Response.Redirect("../writereaddata/"+name+".xls");
            //Response.Clear();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment;filename=GridViewExport.xls");
            Response.Charset = "";
            Response.ContentType = "application/vnd.ms-excel";
            //Response.Write(sTable.ToString());
            //Response.Flush();
            Response.End();
        }
        catch (Exception ex)
        {

        }
    }


}