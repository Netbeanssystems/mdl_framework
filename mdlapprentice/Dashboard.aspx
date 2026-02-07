<%@ Page Title="" Language="C#" MasterPageFile="~/MDLApprentice/notificationMaster.master" AutoEventWireup="true"
    CodeFile="Dashboard.aspx.cs" Inherits="MDLJobPortal2016_Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript">
        function CheckOtherIsCheckedByGVID(spanChk) {
            var IsChecked = spanChk.checked;
            if (IsChecked) {
                spanChk.parentElement.parentElement.style.backgroundColor = '#EAEAEA';
                spanChk.parentElement.parentElement.style.color = 'green';
            }
            var CurrentRdbID = spanChk.id;
            var Chk = spanChk;
            Parent = document.getElementById("<%=gd_viewjob_list.ClientID%>");
            var items = Parent.getElementsByTagName('input');

            for (i = 0; i < items.length; i++) {
                if (items[i].id != CurrentRdbID && items[i].type == "radio") {
                    if (items[i].checked) {
                        items[i].checked = false;
                        items[i].parentElement.parentElement.style.backgroundColor = 'grey'
                        items[i].parentElement.parentElement.style.color = 'black';
                    }
                }
            }
        }
        $(document).ready(function () {
            $('#dashboard-tab .tab-list > li > .active').parent().addClass('active');
        });
    </script>

    <link href="css/ui-lightness/jquery-ui-1.8.19.custom.css" rel="stylesheet" type="text/css" />
	<!--<script src="https://cdnjs.cloudflare.com/ajax/libs/jquery/3.6.4/jquery.min.js" integrity="sha512-pumBsjNRGGqkPzKHndZMaAG+bir374sORyzM3uulLV14lN5LyykqNk8eEeUlUkB3U0M4FApyaHraT65ihJhDpQ==" crossorigin="anonymous" referrerpolicy="no-referrer"></script>
	<script src="https://code.jquery.com/jquery-migrate-1.3.0.js" type="text/javascript"></script>
    <script src="js/jquery-ui-1.8.19.custom.min.js" type="text/javascript"></script> -->
    <script type="text/javascript">
        $(function () {
            $('.date').datepicker(
            {
                changeMonth: true,
                changeYear: true,
                minDate: '0',
                yearRange: '2017:2020'
            });
        });
    </script>
    <script type="text/javascript" language="javascript">
        function CallPrint(strid) {
            debugger;
            var prtContent = document.getElementById(strid);
            var WinPrint = window.open('', '', 'left=0,top=0,width=1000,height=1000,toolbar=1,scrollbars=1,status=0');
            WinPrint.document.write(prtContent.innerHTML);
            WinPrint.document.close();
            WinPrint.focus();
            WinPrint.print();
            WinPrint.close();
        }
    </script>
    <div>
        <br />
        <h2>
            <label>
                Welcome</label>
            <asp:Label ID="lblUsername" runat="server"></asp:Label><label>&nbsp;&nbsp;Your User Name
                 is
            </label>
            <asp:Label ID="lblUnique_Reg_Id" runat="server"></asp:Label></h2>
        <br />
        <h3 class="style-h3">
            <asp:Label ID="lblAppliedJob" runat="server">Applied Job Post</asp:Label></h3>
    </div>
    <div class="tablewrap">
        <asp:GridView ID="gvApplied_Job" runat="server" AutoGenerateColumns="false" CssClass="classic-table" PageSize="10"
            OnRowDataBound="gvApplied_RowDataBound">
            <Columns>
                <asp:TemplateField HeaderText="Applied Job Post">
                    <ItemTemplate>
                        <asp:Label ID="lbl_reg_id" Text='<%# Eval("reg_Id") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblId" Text='<%# Eval("Id") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lbl_Job_title" Text='<%# Eval("Job_title") %>' runat="server" Visible="true"></asp:Label><br />
                        (
                        <asp:Label ID="Label1" Text='<%# Eval("Advertisement_no") %>' runat="server" Visible="true"></asp:Label>
                        )
                        <asp:Label ID="lblStage" Text='<%# Eval("Stage") %>' runat="server" Visible="false"></asp:Label>
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Center" Width="15%" />
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Application Number">
                    <HeaderStyle HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Center" Width="12%" />
                    <ItemTemplate>
                        <asp:Label ID="lblJob_reg_No" Text='<%# Eval("Job_reg_No") %>' runat="server" Visible="true"></asp:Label>
                        <asp:Label ID="lbl_IsAccepted" runat="server" Text='<%#Eval("IsAccepted") %>' Visible="false"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Application submission status">
                    <HeaderStyle HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Center" Width="10%" />
                    <ItemTemplate>
                        <asp:Label ID="lbl_iscompleted" Text='<%# Eval("IsCompleted") %>' runat="server"
                            Visible="false"></asp:Label>
                        <asp:Label ID="lblStatus" runat="server" Visible="true"></asp:Label>
                        <asp:Label ID="lblWt_File_Upload_Sts" Text='<%# Eval("Wt_File_Upload_Sts") %>' runat="server"
                            Visible="false"></asp:Label>
                        <asp:Label ID="lblPI_File_Upload_Sts" Text='<%# Eval("PI_File_Upload_Sts") %>' runat="server"
                            Visible="false"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Application Status">
                    <HeaderStyle HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Center" Width="12%" />
                    <ItemTemplate>
                        <asp:Label ID="lbl_Trade_File_Upload_Sts" Text='<%# Eval("Trade_File_Upload_Sts") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lbl_Trade_File_Upload_Date" Text='<%# Eval("Trade_File_Upload_Date") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lbl_Trade_sts" Text='<%# Eval("Trade_sts") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lbl_TradeName" Text='<%# Eval("TradeName") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lbl_Trade_Added_on" Text='<%# Eval("Trade_Added_on") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lbl_Document_Verification_sts" Text='<%# Eval("Document_Verification_sts") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lbl_MedicalExamSts" Text='<%# Eval("MedicalExamSts") %>' runat="server" Visible="false"></asp:Label>

                        <asp:Label ID="lbl_Allow_PI" Text='<%# Eval("Allow_PI") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblstdComment_name" Text='<%# Eval("Comment_Name") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblFinal_reject_sts" Text='<%# Eval("Final_reject_sts") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblFinal_reject_date" Text='<%# Eval("Final_reject_date") %>' runat="server" Visible="false"></asp:Label>

                        <asp:Label ID="lbl_ME_Date" Text='<%# Eval("ME_Date") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lbl_ME_Shortlist_Sts" Text='<%# Eval("ME_Shortlist_Sts") %>' runat="server" Visible="false"></asp:Label>

                        <asp:Label ID="lblwt_date" Text='<%# Eval("wt_date") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblPI_date" Text='<%# Eval("PI_date") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblPI_marks" Text='<%# Eval("PI_marks") %>' runat="server" Visible="false"></asp:Label>

                        <asp:Label ID="lblApp_statuswt" Text='<%# Eval("sh_wt") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblApp_statusPI" Text='<%# Eval("sh_PI") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblsh_final" Text='<%# Eval("sh_final") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblPEME_SH_Sts" Text='<%# Eval("PEME_SH_Sts") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblAppointment_Letter" Text='<%# Eval("Appointment_Letter") %>' runat="server" Visible="false"></asp:Label>

                        <asp:Label ID="lblUserSignedAppointment_Letter" Text='<%# Eval("UserSignedAppointment_Letter") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblUploadDateA_L" Text='<%# Eval("UploadDateA_L") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblAppStatus" runat="server" Visible="false"></asp:Label><br />

                        <asp:Label ID="lbl_roll_no" Text='<%# Eval("roll_no") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lbl_login_id" Text='<%# Eval("login_id") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lbl_password" Text='<%# Eval("password") %>' runat="server" Visible="false"></asp:Label>

                        <asp:Label ID="lblPI_City" Text='<%# Eval("PI_City") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblPI_venue" Text='<%# Eval("PI_venue") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblPI_street1" Text='<%# Eval("PI_street1") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblPEME_File" Text='<%# Eval("PEME_File") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblPolice_VerificationFile" Text='<%# Eval("Police_VerificationFile") %>' runat="server" Visible="false"></asp:Label>

                        <asp:Label ID="lblPI_Attendance" Text='<%# Eval("PI_Attendance") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblwt_Attendance" Text='<%# Eval("wt_Attendance") %>' runat="server" Visible="false"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Download / Uplaod Document">
                    <HeaderStyle HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Center" Width="23%" />
                    <ItemTemplate>
                        <asp:Label ID="lblPEME_Verification_Sts" runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblRe_Invite_PEME_Sts" Text='<%# Eval("Re_Invite_PEME_Sts") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblPEME_Doc_Verify_Sts" Text='<%# Eval("PEME_Doc_Verify_Sts") %>' runat="server" Visible="false"></asp:Label>
                        <asp:TextBox ID="txt_PEMEDate" placeholder="PEME Re-Appearance Date" autocomplete="off" runat="server" Class="date" Visible="false"></asp:TextBox>

                        <asp:RegularExpressionValidator ID="revtxtPEMEExamDate" runat="server" ControlToValidate="txt_PEMEDate" ValidationGroup="ReInvite"
                            ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                            Display="Dynamic">*</asp:RegularExpressionValidator>

                        <asp:Label ID="lblPEME_Re_Invite_Count" Text='<%# Eval("PEME_Re_Invite_Count") %>' runat="server" Visible="false"></asp:Label>

                        <asp:Label ID="lblDownloadUplaoadSts" runat="server" Text="NA"></asp:Label>
                        <a id="hrefDownloadApp_letter" runat="server" visible="false"></a>
                        <a id="hrefPoliceverification" runat="server" visible="false"></a>
                        <a id="hrefUploadSignedAppointment" runat="server" class="button1" visible="false">Upload Your Signed Appointment Letter</a>
                        <asp:Label ID="lblAttestationSts" runat="server" Visible="false"></asp:Label>
                        <a id="hrefAttestation" runat="server" visible="false">Download Attestation form </a>
                        <a id="hrefUploadAttestation" runat="server" class="button1" visible="false">Upload Attestation form </a>
                        <asp:Label ID="lbluserAttestation_File_Name" Text='<%# Eval("userAttestation_File_Name") %>' runat="server" Visible="false"></asp:Label>
                        <asp:Label ID="lblUserAttestation_Verify_Status" Text='<%# Eval("UserAttestation_Verify_Status") %>' runat="server" Visible="false"></asp:Label>
                        <a id="hrefCallletter" runat="server" class="button1" visible="false" target="_blank" style="margin-bottom: 5px">Download Call Letter</a>
                        <a id="hrefUploadForm" runat="server" class="button1" visible="false">Upload PEME & Police Verification Form</a>

                        <a id="hrefInstruction_File_name" runat="server" target="_blank" class="button1" visible="false">Download Instructions for Personal Interview </a>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="View Form">
                    <HeaderStyle HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Center" Width="11%" />
                    <ItemTemplate>
                        <a target="_blank" id="hrefFile" runat="server">Click here</a>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Payment Status">
                    <HeaderStyle HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Center" Width="11%" />
                    <ItemTemplate>
                        <asp:LinkButton ID="lbl_ProcessingFees_Id" runat="server"  CommandArgument='<%# String.Format("{0},{1},{2}", Eval("Id"), Eval("reg_Id"), Eval("Job_reg_No")) %>' OnCommand="ProcessingFees_Click"></asp:LinkButton>
                        <asp:Label ID="lbl_PaymentDate" Text='<%# Eval("PaymentDate") %>' runat="server"
                            Visible="false"></asp:Label>
                        <asp:Label ID="lbl_IsPaid" Text='<%# Eval("IsPaid") %>' runat="server"
                            Visible="false"></asp:Label>
                        <asp:Label ID="lblExam_Fee" Text='<%# Eval("Exam_Fee") %>' runat="server"
                            Visible="false"></asp:Label>
                        <a id="hrefPay" class="button" runat="server" visible="false">Pay Now</a>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Last Date to Apply">
                    <HeaderStyle HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Center" Width="11%" />
                    <ItemTemplate>
                        <asp:Label ID="lblLast_date_apply" Text='<%# Eval("Last_date_apply") %>' runat="server"
                            Visible="true"></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
        <table id="tblPaging" runat="server" visible="false" width="100%" border="0" cellspacing="0" cellpadding="0">
            <tr>
                <td align="left" valign="top" width="30%">
                    <br />
                    <br />
                </td>
                <td align="right" valign="middle">
                    <div class="table_pagination">
                        <table border="0" cellspacing="0" cellpadding="0">
                            <tr>
                                <td>
                                    <asp:LinkButton ID="lbtnFirst" CssClass="prev" runat="server" CausesValidation="false"
                                        OnClick="lbtnFirst_Click">First</asp:LinkButton>
                                    <asp:LinkButton ID="lbtnPrevious" CssClass="prev" runat="server" CausesValidation="false"
                                        OnClick="lbtnPrevious_Click"> &lt;&lt; </asp:LinkButton>
                                </td>
                                <td>
                                    <asp:DataList ID="dlPaging" runat="server" RepeatDirection="Horizontal" OnItemCommand="dlPaging_ItemCommand"
                                        OnItemDataBound="dlPaging_ItemDataBound">
                                        <ItemTemplate>
                                            <asp:LinkButton ID="lnkbtnPaging" runat="server" CommandArgument='<%# Eval("PageIndex") %>'
                                                CommandName="Paging" CssClass="active" Text='<%# Eval("PageText") %>'></asp:LinkButton>
                                        </ItemTemplate>
                                    </asp:DataList>
                                </td>
                                <td>
                                    <asp:LinkButton ID="lbtnNext" runat="server" CssClass="next" CausesValidation="false"
                                        OnClick="lbtnNext_Click"> &gt;&gt; </asp:LinkButton>
                                    <asp:LinkButton ID="lbtnLast" runat="server" CssClass="next" CausesValidation="false"
                                        OnClick="lbtnLast_Click">Last</asp:LinkButton>
                                </td>
                            </tr>
                        </table>
                    </div>
                    <asp:Label ID="lblPageInfo" Visible="false" runat="server"></asp:Label>
                </td>
            </tr>
        </table>
    </div>
    <div>
        <h3 class="style-h3" id="search1">Other Current Active Jobs

            <div class="dashsearch">
                <asp:TextBox ID="txtSearch" runat="server" Width="200px" Height="20px"  aria-describedby="search1" ></asp:TextBox>
                <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="button" OnClick="btnSearch_Click" />
            </div>

        </h3>


        <div class="tab-content" id="dashboard-tab">
            <ul class="tab-list">
                <li>
                    <asp:Button ID="btnExecutive" runat="server" OnClick="btnExecutive_OnClick" CssClass="btn" Text="Apprentice" Enabled="false" /></li>
                <%--<li>
                    <asp:Button ID="btnNonExecutive" runat="server" OnClick="btnNonExecutive_OnClick" CssClass="btn" Text="Non-Executive" /></li>--%>
            </ul>
            <div class="content-grid accordian-wrapper master-pages">
                <div style="text-align: center;">
                    <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
                </div>
                <div class="accordian-content" style="border: 0; padding: 0;">
                    <asp:GridView ID="gd_viewjob_list" Width="100%" class="joblist colored-table" Style="border-color: #ccc;"
                        CellPadding="8" runat="server" AutoGenerateColumns="False" AlternatingRowStyle-CssClass="odd">
                        <Columns>
                            <asp:TemplateField HeaderText="#">
                                <ItemTemplate>
                                    <asp:RadioButton ID="rbtnSelect" runat="server" onclick="javascript:CheckOtherIsCheckedByGVID(this);" />
                                    <asp:Label ID="lblJobId" runat="server" Text='<%#Eval("Id") %>' Visible="false"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Name of the Post">
                                <ItemTemplate>
                                    <asp:Label ID="lblJobName" runat="server" Text='<%#Eval("Job_title") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Adv Ref No">
                                <ItemTemplate>
                                    <asp:Label ID="lblAdvertisement_no" runat="server" Text='<%#Eval("Advertisement_no") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Last Date of Application">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_last_date" runat="server" Text='<%# string.Format("{0:dd MMM yyyy} upto {1:HH:mm}",Eval("Last_date_apply"),Eval("Last_date_apply")) %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Left" />
                                <ItemStyle HorizontalAlign="Left" />
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                    <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                        ValidationGroup="ReInvite" ShowSummary="false" HeaderText="Please fill data in correct format" />


                    <div class="clear"></div>
                    <br />
                    <div style="float: left;">
                        <asp:Button ID="btn_Eligibility" runat="server" class="button" Text="View Eligibility Criteria" OnClick="btn_Eligibility_Click" />
                    </div>
                    <div class="clear"></div>
                </div>
            </div>
        </div>
        <br />
        <br />
    </div>

    <div id="divApplicantData" style="width: 60%; border: 2px solid #999999; margin: auto;" runat="server" hidden="hidden"  >
               <%--<div id="watermark" runat="server">
                  <p align="center">Payment Reciept</p>
               </div>--%>
               <div style=" padding: 20px; border-bottom: 2px solid #b7b7ee; ">
                  <p style="font-size: 26px; margin-left: 200px; Font-Family: 'Roboto';"><strong>Mazagon Dock Shipbuilders Limited.<br />
                                                Dockyard Road, Mumbai - 400010</strong></p>
               </div>
               <div style=" padding: 20px;  ">
                  <h1 style=" margin-left: 300px; font-size: 20px;">Fee Receipt</h1>
               </div>
               <table border="1" cellpadding="5" cellspacing="0" style="Font-Family: 'Roboto'; font-size: 14px;  width: 85%; border: 2px solid #999999; margin: auto; margin-top: 20px; margin-bottom: 20px;">
                  <tr>
                     <td width="27%" align="right"><strong>Transaction ID </strong>
                     </td>
                     <td width="25%" align="left">
                        <asp:Label ID="lbltransactionid" runat="server" ></asp:Label>
                     </td>
                  </tr>
                  <tr>
                     <td align="right"><strong>Transaction Date and Time </strong>
                     </td>
                     <td align="left">
                        <asp:Label ID="lbltrandate" runat="server"></asp:Label>
                     </td>
                  </tr>
                  <tr id="tr_physicalDisabilityType" runat="server"  >
                     <td align="right"><strong>Bank Reference Number </strong>
                     </td>
                     <td align="left">
                        <asp:Label ID="lblbankrefrence" runat="server" ></asp:Label>
                     </td>
                  </tr>
                  <tr id="tr_percentageDisability" runat="server"  >
                     <td align="right"><strong>Amount </strong>
                     </td>
                     <td align="left">
                        <asp:Label ID="lblamount1" runat="server" ></asp:Label>
                     </td>
                  </tr>
                  <tr>
                     <td align="right" class="style1"><strong>Advertisement No. </strong>
                     </td>
                     <td colspan="3" align="left" class="style1">
                        <asp:Label ID="lbladvertisementnumber" runat="server" ></asp:Label>
                     </td>
                  </tr>
                  <tr>
                     <td align="right"><strong>Name of Applicant </strong>
                     </td>
                     <td align="left">
                        <asp:Label ID="lblapplicantname" runat="server" ></asp:Label>
                     </td>
                  </tr>
                  <tr>
                     <td align="right"><strong>Post Applied For </strong>
                     </td>
                     <td align="left">
                        <asp:Label ID="lblpostappiedfor" runat="server" ></asp:Label>
                     </td>
                  </tr>
                  <tr>
                     <td align="right"><strong>Job Registration Number </strong>
                     </td>
                     <td align="left">
                        <asp:Label ID="lbljobregisnum" runat="server" ></asp:Label>
                     </td>
                  </tr>
                  <tr>
                     <td align="right"><strong>Category </strong>
                     </td>
                     <td align="left">
                        <asp:Label ID="lblcategory" runat="server" ></asp:Label>
                     </td>
                  </tr>
                  <tr>
                     <td align="right"><strong>Date of Birth </strong>
                     </td>
                     <td align="left">
                        <asp:Label ID="lbldateofbirth" runat="server" ></asp:Label>
                     </td>
                  </tr>
                  <tr>
                     <td align="right"><strong>Application Submission Date & Time </strong>
                     </td>
                     <td align="left">
                        <asp:Label ID="lblapplicationsubmissiondate" runat="server" ></asp:Label>
                     </td>
                  </tr>
                  <tr>
                     <td align="right"><strong>Mobile No. </strong>
                     </td>
                     <td align="left">
                        <asp:Label ID="lblmobile" runat="server" ></asp:Label>
                     </td>
                  </tr>
                  <tr>
                     <td align="right"><strong>Email ID </strong>
                     </td>
                     <td align="left">
                        <asp:Label ID="lblemailid" runat="server" ></asp:Label>
                     </td>
                  </tr>
                  
               </table>
              <p style="font-size: 20px; margin-left: 60px;">Please take a printout of this receipt and retain it for your own record and future reference.</p>
			  <br/>
			  <br/>
			  <br/>
			  <br/>
			  <br/>
			  <br/>
			  <br/>
			   <p style="font-size: 20px; margin-left: 100px; Font-Family: 'Roboto';">This is computer generated payment receipt. No signature is requiered.</p>
            </div>


</asp:Content>
