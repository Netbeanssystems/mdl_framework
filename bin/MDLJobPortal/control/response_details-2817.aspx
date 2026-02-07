<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MDLJobPortal2016/control/Admin.master"
    ValidateRequest="true" CodeFile="response_details.aspx.cs" Inherits="control_response_details" %>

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
            width: 450px;
            height: 350px;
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
                                </asp:DropDownList>
                            </td>
                            <td valign="top">
                                <strong>तिथि से / From Date:</strong><br />
                                <br />
                                <asp:TextBox ID="txtFrom_date" runat="server" Width="92%"></asp:TextBox>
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
                                <asp:TextBox ID="txtTo_date" runat="server" Width="92%"></asp:TextBox>
                                <br />
                                <span class="smltxt">(DD/MM/YYYY)</span>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txtTo_date"
                                    ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                    Display="Dynamic" ValidationGroup="search" SetFocusOnError="true">*</asp:RegularExpressionValidator>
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
                                    <span class="download">
                                        <asp:LinkButton ID="lbtn_download_excel" runat="server" OnClick="lbtn_download_excel_Click"><strong>डाउनलोड / Download to XLS</strong></asp:LinkButton></span>
                                </td>
                            </tr>
                        </table>
                        <div class="clear">
                        </div>
                        <asp:GridView ID="gd_job_response_list" runat="server" Width="100%" border="1" CssClass="table-list colored-table"
                            PageSize="20" AutoGenerateColumns="False" AlternatingRowStyle-CssClass="odd" OnRowDataBound="gd_job_response_list_RowDataBound"
                            AllowPaging="true" OnPageIndexChanging="gd_job_response_list_PageIndexChanging">
                            <PagerSettings Mode="NumericFirstLast" Position="TopAndBottom" PageButtonCount="5" />
                            <PagerStyle BackColor="LightBlue" HorizontalAlign="Right" />
                            <Columns>
                                <asp:TemplateField HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                    <HeaderTemplate>
                                        <asp:CheckBox ID="chkAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chk" runat="server" />
                                        <asp:Label ID="lblregid" Text='<%# Eval("reg_Id")%>' runat="server" Visible="false"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="id" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblid" runat="server" Text='<%# Eval("id")%>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="क्र. सं./ Sr.No" HeaderStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <%# Container.DataItemIndex + 1 %>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="उम्मेदवार का पूरा नाम / Candidate Full Name" HeaderStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblIsExecutive" runat="server" Visible="false" Text='<%# Eval("IsExecutive")%>'></asp:Label>
                                        <asp:Label ID="lbl_full_name" runat="server" Text='<%#Eval("salutation")+ " " + Eval("first_name")+" " + Eval("middle_name")+" "+Eval("last_name") %>'
                                            CommandName="View" CommandArgument='<%# Eval("reg_Id")%>' Visible="false"></asp:Label>
                                        <a id="hrefFile" runat="server" target="_blank"></a>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Registration Number" HeaderStyle-HorizontalAlign="Center"
                                    Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_Unique_Reg_Id" runat="server" Text='<%#Eval("Unique_Reg_Id") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="जॉब पंजीकरण संख्या / Job Registration Number" HeaderStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_job_reg_no" runat="server" Text='<%#Eval("Job_reg_No") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="लिंग / Gender" HeaderStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_gender" runat="server" Text='<%#Eval("gender") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="श्रेणी / Category" HeaderStyle-Width="11%" HeaderStyle-HorizontalAlign="left"
                                    SortExpression="Candidate_category">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_category" runat="server" Text='<%#Eval("Category") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="दिव्यांग  उम्मीदवार / Physical Disability" HeaderStyle-HorizontalAlign="Center"
                                    SortExpression="pd">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPerson_With_Disability" runat="server" Text='<%#Eval("Person_With_Disability") %>'
                                            Visible="false"></asp:Label>
                                        <asp:Label ID="lbl_pd" runat="server" Text='<%#Eval("Disability_Type") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="फॉर्म स्थिति / Form Status" HeaderStyle-HorizontalAlign="Center"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_status" runat="server" Text='<%#Eval("IsCompleted") %>' Visible="false"></asp:Label>
                                        <asp:Label ID="lbl_IsCompleted" runat="server"></asp:Label>
                                        <asp:Label ID="lbl_IsCompleted1" runat="server" Text='<%#Eval("IsCompleted") %>'
                                            Visible="false"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="भुगतान राशि / Amount Paid" HeaderStyle-Width="11%"
                                    HeaderStyle-HorizontalAlign="left">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTransaction_Amount" Visible="false" runat="server" Text='<%#Eval("Transaction_Amount") %>'></asp:Label>
                                        <asp:LinkButton ID="lbtnPaymentDetail" runat="server" CommandArgument='<%#Eval("ProcessingFees_Id") %>'
                                            OnClick="lbtnPaymentDetail_OnClick" Text="View Detail" Visible="true" />
                                        <asp:Label ID="lblPayementStatus" runat="server" Visible="true"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="भुगतान पावती / Payment Receipt" HeaderStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lblChalanFileName" runat="server" Visible="false" Text='<%#Eval("ChalanFileName") %>'></asp:Label>
                                        <a id="hrefChalanFileName" runat="server" target="_blank" visible="false"></a>
                                        <asp:Label ID="lblpaymentReceiptmsg" runat="server" Visible="false"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="चयन स्थिति / Shortlisted Status" HeaderStyle-HorizontalAlign="Center"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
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
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Status" Visible="false" HeaderStyle-HorizontalAlign="Center"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_status_user" runat="server" Text='<%#Eval("Status") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Email-Validation" HeaderStyle-HorizontalAlign="Center"
                                    ItemStyle-HorizontalAlign="Center" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_validate" runat="server" Text='<%#Eval("IsValidate") %>'></asp:Label>
                                        <br />
                                        <asp:LinkButton ID="lnkValidate" runat="server" Text="Validate" CommandArgument='<%#Eval("Id") %>'
                                            CommandName="Validate"></asp:LinkButton>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="स्वीकार स्थिति / Accept Status" HeaderStyle-HorizontalAlign="Center"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_IsAccepted" runat="server" Text='<%#Eval("IsAccepted") %>' Visible="false"></asp:Label>
                                        <asp:Label ID="lbl_IsAccepted_Status" runat="server"></asp:Label><br />
                                        <asp:Label ID="lblcommment" runat="server" Text='<%#Eval("comment") %>' Visible="false"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="dob" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lbldob" runat="server" Text='<%# Eval("date_of_birth")%>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="स्वीकार / अस्वीकार / Accept/Reject" HeaderStyle-HorizontalAlign="Center"
                                    ItemStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_reject_sts" runat="server" Visible="false" Text='<%#Eval("IsCompleted") %>'></asp:Label>
                                        <asp:ImageButton ID="ImageButton1" runat="server" CommandArgument='<%#Eval("reg_Id") %>'
                                            ToolTip="Reject" OnClick="lnkAcceptReject_Click1" ImageUrl="../images/icon_deactive.png"
                                            Visible="false" Style="padding: 0;" />
                                        <asp:ImageButton ID="imgbtn_active" runat="server" CommandArgument='<%#Eval("reg_Id") %>'
                                            OnClick="lnkAcceptReject_Click1" ImageUrl="../images/icon_active.png" Visible="false"
                                            ToolTip="Accept" Style="padding: 0;" />
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                            </Columns>
                            <AlternatingRowStyle CssClass="odd" />
                        </asp:GridView>
                        <asp:HiddenField ID="hdreg_id" runat="server" />
                        <br />
                        <asp:Button ID="Button1" runat="server" Text="Button" Style="display: none;" />
                        <cc1:ModalPopupExtender ID="ModalPopupExtender1" runat="server" CancelControlID="btnCancel"
                            TargetControlID="Button1" PopupControlID="Panel2" BackgroundCssClass="modalBackground">
                        </cc1:ModalPopupExtender>
                        <asp:Panel ID="Panel2" runat="server" CssClass="modalPopup" align="center" Style="display: none">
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
                        <asp:Panel ID="Panel5" runat="server" CssClass="modalPopup" align="center" Style="display: none">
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
                            <asp:Panel ID="panalPaymentDetail" runat="server" CssClass="modalPopup" align="center"
                                Style="display: none">
                                <strong>
                                    <label>
                                        Payment Detail</label></strong><br />
                                <br />
                                <br />
                                <table>
                                    <tr>
                                        <td>Full Name
                                        </td>
                                        <td>
                                            <asp:Label ID="lblFullName" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>Job Registration Number
                                        </td>
                                        <td>
                                            <asp:Label ID="lblJobRegiNumber" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>Job Title
                                        </td>
                                        <td>
                                            <asp:Label ID="lblJobTitle" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>Bank Branch
                                        </td>
                                        <td>
                                            <asp:Label ID="lblBankBranch" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>Bank Code
                                        </td>
                                        <td>
                                            <asp:Label ID="lblBankCode" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>Journal Number
                                        </td>
                                        <td>
                                            <asp:Label ID="lblJournal_number" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>Date Remitance
                                        </td>
                                        <td>
                                            <asp:Label ID="lblDateRemitance" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>Transaction Amount
                                        </td>
                                        <td>
                                            <asp:Label ID="lblTransaction_Amount" runat="server"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                                <br />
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
    <asp:ValidationSummary ID="ValidationSummary2" runat="server" ShowSummary="false"
        ValidationGroup="email_template" ShowMessageBox="true" />
</asp:Content>
