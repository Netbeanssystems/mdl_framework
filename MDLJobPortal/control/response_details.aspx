<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MDLJobPortal/control/Admin.master" ValidateRequest="true" CodeFile="response_details.aspx.cs" Inherits="control_response_details" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <link href="../css/ui-lightness/jquery-ui-1.8.19.custom.css" rel="stylesheet" type="text/css" />
    <script src="../js/jquery-ui-1.8.19.custom.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        function pageLoad() {
            var cal = $('#<%= txtFrom_date.ClientID %>');
            $(cal).datepicker({
                changeMonth: true,
                changeYear: true,
                yearRange: '1960:2050'
            });
            var cal = $('#<%= txtTo_date.ClientID %>');
            $(cal).datepicker({
                changeMonth: true,
                changeYear: true,
                yearRange: '1960:2050'
            });
        }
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
    <script language="javascript" type="text/javascript">
        function SelectAllCheckboxes(spanChk) {
            var oItem = spanChk.children;
            var theBox = (spanChk.type == "checkbox") ? spanChk : spanChk.children.item[0];
            xState = theBox.checked;
            elm = theBox.form.elements;
            for (i = 0; i < elm.length; i++)
                if (elm[i].type == "checkbox" &&
              elm[i].id != theBox.id) {
                    if (elm[i].checked != xState)
                        elm[i].click();
                }
        }
    </script>
    <style type="text/css">
        .ajax__calendar {
            z-index: 9999000 !important;
        }
    </style>
    <style type="text/css">
        .modalBackground {
            background-color: Black;
            filter: alpha(opacity=90);
            opacity: 0.8;
        }

        .modalPopup {
            background-color: #FFFFFF;
            border-width: 3px;
            border-style: solid;
            border-color: black;
            padding-top: 10px;
            padding-left: 10px;
            width: 600px;
            height: auto;
            overflow: auto;
        }

        .modalPopup2 {
            background-color: #FFFFFF;
            border-width: 3px;
            border-style: solid;
            border-color: black;
            padding-top: 10px;
            padding-left: 10px;
            width: 600px;
            height: 400px;
            overflow: auto;
        }

        .Approve {
            cursor: pointer;
            background: #2f54a1;
            border-radius: 6px 4px 4px 4px;
            color: #FFFFFF;
            padding: 6px 5px;
            width: 99px;
            display: inline-block;
            text-shadow: 0 1px 0 #999;
            font-weight: bold;
            border: 1px solid #4e7917;
        }

            .Approve:hover {
                background: #2f54a1;
            }
    </style>
    <script type="text/javascript">
        function validateComment() {
            var y = document.getElementById('<%=rbYes.ClientID%>');
            var n = document.getElementById('<%=rbNo.ClientID%>');
            if (y.checked == false && n.checked == false) {

                alert("Select Accept and Reject Status");
                return false;
            }
            return true;
        }
    </script>
    <div id="main-content">
        <div id="main-content-inner">
            <div class="title-grid">
            </div>
            <div class="content-grid" align="center">
                <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
            </div>
            <div>
                <div id="DivJob" runat="server">
                    <table width="50%">
                        <tr>
                            <td valign="top" align="left">
                                <strong>जॉब / Job:</strong>
                            </td>
                            <td valign="top" align="left">
                                <strong>
                                    <asp:Label ID="lbl_title" runat="server"></asp:Label></strong>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top">
                                <strong>वर्तमान स्थिति / Current Status: </strong>
                            </td>
                            <td align="left">
                                <strong>
                                    <asp:Label ID="lblJobsts" runat="server"></asp:Label>
                                    <asp:Label ID="lbljoblastdate" runat="server" Visible="true"></asp:Label></strong>
                            </td>
                        </tr>
                    </table>
                </div>
                <div id="divWtSchedule" runat="server" visible="false">
                    <table width="81%">
                        <tr>
                            <td valign="top" align="left"></td>
                            <td valign="top" align="left">
                                <strong>
                                    <asp:Label ID="lblSchedule" runat="server" Text="Written Test Schedule"></asp:Label></strong>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" align="left">
                                <strong>Venue: </strong>
                            </td>
                            <td>
                                <strong>
                                    <asp:Label ID="lblwtvenue" runat="server"></asp:Label>
                                </strong>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" align="left">
                                <strong>Date: </strong>
                            </td>
                            <td>
                                <strong>
                                    <asp:Label ID="lblwtdate" runat="server"></asp:Label>
                                </strong>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" align="left">
                                <strong>Time: </strong>
                            </td>
                            <td>
                                <strong>
                                    <asp:Label ID="lblwttime" runat="server"></asp:Label>
                                </strong>
                            </td>
                        </tr>
                    </table>
                </div>
                <div id="piSchedule" runat="server" visible="false">
                    <table width="100%">
                        <tr>
                            <td valign="top" align="left"></td>
                            <td>
                                <strong>
                                    <asp:Label ID="Label2" runat="server" Text="Personal Interview Schedule"></asp:Label></strong>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" align="left">
                                <strong>Venue: </strong>
                            </td>
                            <td>
                                <strong>
                                    <asp:Label ID="lblpiVenue" runat="server"></asp:Label>
                                </strong>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" align="left">
                                <strong>Date: </strong>
                            </td>
                            <td>
                                <strong>
                                    <asp:Label ID="lblpiDate" runat="server"></asp:Label>
                                </strong>
                            </td>
                        </tr>
                        <tr>
                            <td valign="top" align="left">
                                <strong>Time: </strong>
                            </td>
                            <td>
                                <strong>
                                    <asp:Label ID="lblpiTime" runat="server"></asp:Label>
                                </strong>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
            <div class="content-grid accordian-wrapper master-pages">
                <h2 data-id="basic-info" class="accordian-heading">फ़िल्टर / Filter</h2>
                <div class="accordian-content" id="filter_details" runat="server">
                    <table width="100%">
                        <tr>
                            <td valign="top">
                                <strong>योग्यता के अनुसार फिल्टर / Filter By Status:</strong><br />
                                <br />
                                <asp:DropDownList ID="ddlsearchbyAcceptanceStatus" runat="server" Width="97%" Style="height: auto; padding: 4px;">
                                    <asp:ListItem Value="0" Text="Select"></asp:ListItem>
                                    <asp:ListItem Value="1" Text="Rejected Candidate"></asp:ListItem>
                                    <asp:ListItem Value="2" Text="Accepted Candidate"></asp:ListItem>
                                    <asp:ListItem Value="3" Text="Shortlisted Candidate For Written Test"></asp:ListItem>
                                    <asp:ListItem Value="4" Text="Shortlisted Candidate For Personal Interview"></asp:ListItem>
                                    <asp:ListItem Value="10" Text="Shortlist For PEME"></asp:ListItem>
                                    <asp:ListItem Value="11" Text="Final Shortlist"></asp:ListItem>
                                    <asp:ListItem Value="5" Text="Physical Disability Candidate"></asp:ListItem>
                                    <asp:ListItem Value="6" Text="Male Candidate"></asp:ListItem>
                                    <asp:ListItem Value="7" Text="Female Candidate"></asp:ListItem>
                                    <asp:ListItem Value="8" Text="Form Complete"></asp:ListItem>
                                    <asp:ListItem Value="9" Text="Form InComplete"></asp:ListItem>
                                </asp:DropDownList>
                            </td>
                            <td valign="top">
                                <strong>श्रेणी के अनुसार फिल्टर / Filter By Category:</strong><br />
                                <br />
                                <asp:DropDownList ID="ddlcategory" runat="server" Width="97%" Style="height: auto; padding: 4px;">
                                    <asp:ListItem Value="Select" Text="Select"></asp:ListItem>
                                    <asp:ListItem Value="General" Text="General"></asp:ListItem>
                                    <asp:ListItem Value="OBC" Text="OBC"></asp:ListItem>
                                    <asp:ListItem Value="SC" Text="SC"></asp:ListItem>
                                    <asp:ListItem Value="ST" Text="ST"></asp:ListItem>
                                    <asp:ListItem Value="EWS" Text="EWS"></asp:ListItem>
                                </asp:DropDownList>
                            </td>
                            <td valign="top">
                                <strong>तिथि से / From Date:</strong><br />
                                <br />
                                <asp:TextBox ID="txtFrom_date" runat="server" Width="92%" placeholder="From Date"></asp:TextBox>
                                <br />
                                <span class="smltxt">(DD/MM/YYYY)</span>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server" ControlToValidate="txtFrom_date"
                                    ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                    Display="Dynamic" ValidationGroup="search" SetFocusOnError="true">*</asp:RegularExpressionValidator>
                            </td>
                            <td valign="top">
                                <strong>तिथि तक / To Date: </strong>
                                <br />
                                <br />
                                <asp:TextBox ID="txtTo_date" runat="server" Width="92%" placeholder="To Date"></asp:TextBox>
                                <br />
                                <span class="smltxt">(DD/MM/YYYY)</span>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtTo_date"
                                    ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                    Display="Dynamic" ValidationGroup="search" SetFocusOnError="true">*</asp:RegularExpressionValidator>
                            </td>
                        </tr>
                        <tr>
                            <td> 
                                <br />  
                                <strong>Job Registration Number </strong>
                                <br />
                                <asp:TextBox ID="txt_job_reg_no" runat="server" Width="92%" placeholder="Job Registration Number"></asp:TextBox>
                            </td>
                            <td> 
                                <br />  
                                <strong>First Name</strong>
                                <br />
                                <asp:TextBox ID="txt_FirstName" runat="server" Width="92%" placeholder="First Name"></asp:TextBox>
                            </td>
                            <td><br />
                                   <strong>Middle Name</strong>
                                <br />
                                <asp:TextBox ID="txt_MiddleName" runat="server" Width="92%" placeholder="Middle Name"></asp:TextBox>
                            </td>
                            <td> <br />  
                                <strong>Last Name</strong>
                                <br />
                                <asp:TextBox ID="txt_LastName" runat="server" Width="92%" placeholder="Last Name"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4">&nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4" align="center">
                                <asp:Button ID="btn_submit" runat="server" class="button" Text="खोज / Search" ValidationGroup="search"
                                    OnClick="btn_submit_Click" />
                            </td>
                        </tr>
                        <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                            ValidationGroup="search" ShowSummary="false" HeaderText="Please fill data in correct format" />
                    </table>
                </div>
                <asp:Panel ID="Panel1" runat="server">
                    <h2 data-id="basic-info" class="accordian-heading">सूची / List</h2>
                    <div class="accordian-content" id="datetails" runat="server">
                        <table width="100%" border="0" cellspacing="0" cellpadding="0">
                            <tr>
                                <td align="right" colspan="2">
                                    <strong>
                                        <asp:LinkButton ID="lbtnback" runat="server" class="jobdiscription" OnClick="lbtnback_Click">वापस / Back To Job List</asp:LinkButton>
                                    </strong>
                                </td>
                            </tr>
                            <tr id="trEmailTemplate" runat="server">
                                <td align="center" valign="top" width="50%" colspan="2">
                                    <strong>टेंप्लेट ईमेल करे / Email Template:</strong>
                                    <asp:DropDownList ID="ddl_email_template" runat="server" Width="40%">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator_email_template" runat="server"
                                        ControlToValidate="ddl_email_template" ErrorMessage="Select Email Template" InitialValue="0"
                                        ValidationGroup="email_template">*</asp:RequiredFieldValidator>&nbsp;&nbsp;&nbsp;
                                    <asp:Button ID="btn_email_template" Text="जमा करें / Submit" runat="server" ValidationGroup="email_template"
                                        class="button-sub marTop0 marBot0" OnClick="btn_email_template_Click" />
                                </td>
                            </tr>
                            <tr>
                                <td>&nbsp;
                                </td>
                            </tr>
                            <tr>
                                <td width="24%" valign="top">
                                    <asp:Button ID="btn_delete" runat="server" CausesValidation="false" class="button-sub marTop0"
                                        Text="मिटाना / Delete" OnClick="btn_delete_Click" />
                                </td>
                                <td align="right" width="15%" valign="middle">
                                    <a href="written-test-count.aspx">Click here to See Written Upload Count</a>
                                    <br />
                                    <br />

                                    <span class="download" id="spn_downloadExcel" runat="server">
                                        <asp:LinkButton ID="lbtn_download_excel" runat="server" OnClick="lbtn_download_excel_Click"><strong>डाउनलोड / Download to XLS</strong></asp:LinkButton></span>

                                </td>
                            </tr>
                        </table>
                        <div class="clear">
                        </div>
                        <asp:GridView ID="gd_job_response_list" runat="server" Width="100%" border="1" CssClass="table-list colored-table"
                            PageSize="20" AutoGenerateColumns="False" OnRowDataBound="gd_job_response_list_RowDataBound"
                            AllowPaging="true">
                            <PagerSettings Mode="NumericFirstLast" Position="TopAndBottom" PageButtonCount="5" />
                            <PagerStyle BackColor="LightBlue" HorizontalAlign="Right" />
                            <Columns>
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        <asp:CheckBox ID="chkAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chk" runat="server" />
                                        <asp:Label ID="lblregid" Text='<%# Eval("reg_Id")%>' runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lblid" runat="server" Text='<%# Eval("id")%>' Visible="false"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="2%" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="क्र.सं./ Sr.No">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_Sr_No" Text='<%# Eval("Sr_No")%>' runat="server"></asp:Label>
                                        <asp:Label ID="lbl_AddedComment_By" Text='<%# Eval("AddedComment_By")%>' Visible="false" runat="server"></asp:Label>
                                        <asp:Label ID="lbl_AddedTechCommentBy" Text='<%# Eval("AddedTechCommentBy")%>' Visible="false" runat="server"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="2%" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="नाम / पंजीकरण संख्या / श्रेणी / लिंग | Name / Registration No. / Category / Gender">
                                    <ItemTemplate>
                                        <asp:Label ID="lblIsExecutive" runat="server" Visible="false" Text='<%# Eval("IsExecutive")%>'></asp:Label>
                                        <a id="hrefFile" runat="server" target="_blank">
                                            <asp:Label ID="lbl_full_name" runat="server" Text='<%#Eval("salutation")+ " " + Eval("first_name")+" " + Eval("middle_name")+" "+Eval("last_name") %>'
                                                CommandName="View" CommandArgument='<%# Eval("reg_Id")%>' Visible="true"></asp:Label>
                                        </a>
                                        /
                                         <asp:Label ID="lbl_job_reg_no" runat="server" Text='<%#Eval("Job_reg_No") %>'></asp:Label>
                                        /
                                         <asp:Label ID="lbl_category" runat="server" Text='<%#Eval("Category") %>'></asp:Label>
                                        /
                                        <asp:Label ID="lbl_gender" runat="server" Text='<%#Eval("gender") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="24%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="दिव्यांग  उम्मीदवार / Physical Disability">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPerson_With_Disability" runat="server" Text='<%#Eval("Person_With_Disability") %>'
                                            Visible="false"></asp:Label>
                                        <asp:Label ID="lbl_pd" runat="server" Text='<%#Eval("Disability_Type") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="फॉर्म स्थिति / Form Status">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_status" runat="server" Text='<%#Eval("IsCompleted") %>' Visible="false"></asp:Label>
                                        <asp:Label ID="lbl_IsCompleted" runat="server"></asp:Label>
                                        <asp:Label ID="lbl_IsCompleted1" runat="server" Text='<%#Eval("IsCompleted") %>'
                                            Visible="false"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="भुगतान राशि / Amount Paid">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTransaction_Amount" Visible="false" runat="server" Text='<%#Eval("Transaction_Amount") %>'></asp:Label>
                                        <asp:LinkButton ID="lbtnPaymentDetail" runat="server" CommandArgument='<%#Eval("ProcessingFees_Id") %>'
                                            OnClick="lbtnPaymentDetail_OnClick" Text="View Detail" Visible="true" />
                                        <asp:Label ID="lblPayementStatus" runat="server" Visible="true"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="भुगतान पावती / Payment Receipt">
                                    <ItemTemplate>
                                        <asp:Label ID="lblChalanFileName" runat="server" Visible="false" Text='<%#Eval("ChalanFileName") %>'></asp:Label>
                                        <!--<a id="hrefChalanFileName1" runat="server" target="_blank" visible="false"></a>-->
										<asp:LinkButton ID="hrefChalanFileName" Visible="false" runat="server"  CommandArgument='<%# String.Format("{0},{1},{2}", Eval("Id"), Eval("reg_Id"), Eval("Job_reg_No")) %>' OnCommand="ProcessingFees_Click"></asp:LinkButton>
                                        <asp:Label ID="lblpaymentReceiptmsg" runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lblPayment_Mode" runat="server" Visible="false" Text='<%#Eval("Payment_Mode") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="चयन स्थिति / Shortlisted Status">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_Allow_PI" Text='<%# Eval("Allow_PI") %>' runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lblFinal_reject_sts" Text='<%# Eval("Final_reject_sts") %>' runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lblFinal_reject_date" Text='<%# Eval("Final_reject_date") %>' runat="server" Visible="false"></asp:Label>

                                        <asp:Label ID="lblwt_date" Text='<%# Eval("wt_date") %>' runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lblPI_date" Text='<%# Eval("PI_date") %>' runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lblLast_date_apply" Text='<%# Eval("Last_date_apply1") %>' runat="server"
                                            Visible="false"></asp:Label>
                                        <asp:Label ID="lblPEME_SH_Sts" Text='<%# Eval("PEME_SH_Sts") %>' runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lblsh_final" Text='<%# Eval("sh_final") %>' runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lbl_roll_no" Text='<%# Eval("roll_no") %>' runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lbl_login_id" Text='<%# Eval("login_id") %>' runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lbl_password" Text='<%# Eval("password") %>' runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lblPI_City" Text='<%# Eval("PI_City") %>' runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lblPI_venue" Text='<%# Eval("PI_venue") %>' runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lblPI_street1" Text='<%# Eval("PI_street1") %>' runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lblApp_statuswt" Text='<%# Eval("sh_wt") %>' runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lblApp_statusPI" Text='<%# Eval("sh_PI") %>' runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lblAppStatus" runat="server" Visible="false"></asp:Label><br />
                                        <asp:Label ID="lblPI_Attendance" Text='<%# Eval("PI_Attendance") %>' runat="server"
                                            Visible="false"></asp:Label>
                                        <asp:Label ID="lblwt_Attendance" Text='<%# Eval("wt_Attendance") %>' runat="server"
                                            Visible="false"></asp:Label>

                                        <asp:Label ID="lblPEME_upload_u_sts" Text='<%# Eval("PEME_upload_u_sts") %>' runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lblPEME_Doc_Verify_Sts" Text='<%# Eval("PEME_Doc_Verify_Sts") %>' runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lblwt_result_status" Text='<%# Eval("wt_resrult_status") %>' runat="server" Visible="false"></asp:Label>

                                        <a id="hrefwrittentestresult" class="button1" target="_blank" runat="server" visible="false"></a>
                                        <asp:Label ID="lblUserAttestation_UploadStatus" Text='<%# Eval("UserAttestation_UploadStatus") %>' runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lblUserAttestation_Verify_Status" Text='<%# Eval("UserAttestation_Verify_Status") %>' runat="server" Visible="false"></asp:Label>

                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="स्वीकार स्थिति / Accept Status">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_IsAccepted" runat="server" Text='<%#Eval("IsAccepted") %>' Visible="false"></asp:Label>
                                        <asp:Label ID="lbl_IsAccepted_Status" runat="server"></asp:Label><br />
                                        <asp:Label ID="lblcommment" runat="server" Text='<%#Eval("comment") %>' Visible="false"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="स्वीकार / अस्वीकार / Accept/Reject">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_reject_sts" runat="server" Visible="false" Text='<%#Eval("IsCompleted") %>'></asp:Label>
                                        <asp:ImageButton ID="ImageButton1" runat="server" CommandArgument='<%#Eval("reg_Id") %>'
                                            ToolTip="Reject" OnClick="lnkAcceptReject_Click1" ImageUrl="../images/icon_deactive.png"
                                            Visible="false" Style="padding: 0;" />
                                        <asp:ImageButton ID="imgbtn_active" runat="server" CommandArgument='<%#Eval("reg_Id") %>'
                                            OnClick="lnkAcceptReject_Click1" ImageUrl="../images/icon_active.png" Visible="false"
                                            ToolTip="Accept" Style="padding: 0;" />
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                            </Columns>
                            <AlternatingRowStyle CssClass="odd" />
                        </asp:GridView>

                        <%------%>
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
                        <%------%>



                        <asp:HiddenField ID="hdreg_id" runat="server" />
                        <br />
                        <asp:Button ID="Button1" runat="server" Text="Button" Style="display: none;" />
                        <cc1:ModalPopupExtender ID="ModalPopupExtender1" runat="server" CancelControlID="btnCancel"
                            TargetControlID="Button1" PopupControlID="Panel2" BackgroundCssClass="modalBackground">
                        </cc1:ModalPopupExtender>
                        <asp:Panel ID="Panel2" runat="server" CssClass="modalPopup2" align="center" Style="display: none">
                            <label>
                                टिप्पणियाँ / Comment</label>
                            <br />
                            <ul>
                                <li>
                                    <div class="notification msgerror" runat="server" id="div1" visible="false">
                                    </div>
                                    स्थिति / Status:&nbsp;&nbsp;&nbsp;<asp:RadioButton ID="rbYes" runat="server" Text="स्वीकार / Accept"
                                        GroupName="g" />
                                    <asp:RadioButton ID="rbNo" runat="server" Text="अस्वीकार / Reject" GroupName="g" />
                                    <br />
                                    <br />
                                </li>
                                <li>
                                    <asp:Label ID="lblhr" runat="server">मा. सं. की संवीक्षा टिप्पणिया / HR Scrutiny Comments:&nbsp;&nbsp;</asp:Label>
                                    <asp:TextBox ID="txt_Comment" runat="server"></asp:TextBox>
                                </li>
                                <br />
                                <li>तकनीकी संवीक्षा टिप्पणिया / Technical Scrutiny Comments:
                                    <asp:TextBox ID="txt_technical_comment" runat="server"></asp:TextBox>
                                </li>
                                <br />
                                <li>मानक टिप्पणी / Standard Comment:&nbsp;&nbsp;&nbsp;
                                    <asp:DropDownList ID="ddlStdComments" runat="server">
                                    </asp:DropDownList>
                                </li>
                            </ul>
                            <asp:Button ID="btnSubmit" Text="जमा करें / Submit" runat="server" OnClientClick="return validateComment();"
                                CssClass="btnSubmit" OnClick="btnSubmit_Click" />
                            &nbsp;&nbsp;
                            <asp:Button ID="btnCancel" runat="server" Text="रद्द करना / Cancel" />
                        </asp:Panel>
                        <asp:Button ID="Button2" runat="server" Text="Button2" Style="display: none;" />
                        <cc1:ModalPopupExtender ID="ModalPopupExtender2" runat="server" PopupControlID="Panel5"
                            TargetControlID="Button2" CancelControlID="btnclose1" BackgroundCssClass="modalBackground">
                        </cc1:ModalPopupExtender>
                        <asp:Panel ID="Panel5" runat="server" CssClass="modalPopup2" align="center" Style="display: none">
                            <div class="notification msgerror" runat="server" id="div2" visible="false">
                            </div>
                            <br />
                            <label>
                                Reason For Rejection</label>
                            <br />
                            <ul>
                                <li>
                                    <asp:Label ID="lblreason" runat="server"></asp:Label>
                                </li>
                            </ul>
                            <asp:Button ID="btnclose1" runat="server" Text="Close" />
                        </asp:Panel>
                        <div>
                            <asp:Button ID="Button3" runat="server" Text="Button" Style="display: none;" />
                            <cc1:ModalPopupExtender ID="ModalPopupExtender3" runat="server" CancelControlID="btnCancelViewPayment"
                                TargetControlID="Button3" PopupControlID="panalPaymentDetail" BackgroundCssClass="modalBackground">
                            </cc1:ModalPopupExtender>
                            <asp:Panel ID="panalPaymentDetail" runat="server" CssClass="modalPopup" align="center" Style="display: none">
                                <strong>
                                    <label>Payment Detail</label></strong><br />
                                <table width="98%" border="1" cellpadding="10" cellspacing="0" style="margin-right: auto">
                                    <tr width="100%">
                                        <td width="50%">Full Name :</td>
                                        <td width="50%">
                                            <asp:Label ID="lblFullName" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>Job Registration Number : </td>
                                        <td>
                                            <asp:Label ID="lblJobRegiNumber" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>Job Title :</td>
                                        <td>
                                            <asp:Label ID="lblJobTitle" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>Payment Mode:</td>
                                        <td>
                                            <asp:Label ID="lbl_payment_mode" runat="server" Text=""></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                                <div id="divOffline" runat="server">
                                    <table width="98%" border="1" cellpadding="10" cellspacing="0" style="margin-right: auto">
                                        <tr width="100%">
                                            <td width="50%">Bank Branch :</td>
                                            <td width="50%">
                                                <asp:Label ID="lblBankBranch" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>Bank Code :</td>
                                            <td>
                                                <asp:Label ID="lblBankCode" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>Journal Number :</td>
                                            <td>
                                                <asp:Label ID="lblJournal_number" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>Date Remitance :</td>
                                            <td>
                                                <asp:Label ID="lblDateRemitance" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>Transaction Amount :</td>
                                            <td>
                                                <asp:Label ID="lblTransaction_Amount" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                                <div id="divOnline" runat="server" visible="false">
                                    <table width="98%" border="1" cellpadding="10" cellspacing="0" style="margin-right: auto">
                                        <tr width="100%">
                                            <td width="50%">Transaction Number :</td>
                                            <td width="50%">
                                                <asp:Label ID="lbl_payment_referenceOnline" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>Payment Detail:</td>
                                            <td>
                                                <asp:Label ID="lbl_payment_detailOnline" runat="server"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>Transaction Amount:</td>
                                            <td>
                                                <asp:Label ID="lbl_Transaction_AmountOnline" runat="server"></asp:Label>&nbsp;INR
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>Transaction Date:</td>
                                            <td>
                                                <asp:Label ID="lbl_payment_dateOnline" runat="server" Text=""></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>Payment Type:</td>
                                            <td>
                                                <asp:Label ID="lbl_payment_typeOnline" runat="server" Text=""></asp:Label>
                                            </td>
                                        </tr>

                                    </table>

                                </div>

                                <br />
                                <asp:Button ID="btnCancelViewPayment" runat="server" Text="Close" />
                            </asp:Panel>
                        </div>
                        <table width="100%" border="0" cellspacing="0" cellpadding="0">
                            <tr>
                                <td align="left" valign="top" width="26%">
                                    <asp:Button ID="btn_delete1" runat="server" CausesValidation="false" Visible="false"
                                        class="button-sub" Text="Delete" OnClick="btn_delete_Click" />
                                </td>
                            </tr>
                        </table>
                    </div>
                </asp:Panel>
            </div>
        </div>
        <asp:HiddenField ID="hfISExecutive" runat="server" />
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
			   <p style="font-size: 20px; margin-left: 100px; Font-Family: 'Roboto';">This is computer generated payment receipt. No signature is required.</p>
            </div>
	
	
    <asp:ValidationSummary ID="ValidationSummary2" runat="server" ShowSummary="false"
        ValidationGroup="email_template" ShowMessageBox="true" />
    <style>
        tr[name='accept'] td {
            background: #c4dccd !important;
        }

        tr[name='reject'] td {
            background: #f7d6dc !important;
        }

        tr[name='noaction'] td {
            background: #FFFFFF !important;
        }
    </style>
</asp:Content>
