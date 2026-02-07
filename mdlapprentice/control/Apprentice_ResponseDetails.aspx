<%@ Page Title="" Language="C#" MasterPageFile="~/MDLApprentice/control/Admin.master"
    AutoEventWireup="true" CodeFile="Apprentice_ResponseDetails.aspx.cs" Inherits="MDLApprentice_control_Apprentice_ResponseDetails" %>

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
    <script type="text/javascript">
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
            height: 400px;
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

        .rbl input[type="radio"] {
            margin-left: 10px;
            margin-right: 1px;
        }
    </style>
    <div id="main-content">
        <div id="main-content-inner">
            <div>
                &nbsp;
            </div>
            <div class="content-grid" align="center">
                <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
                <br />
                <asp:Label Font-Bold="true" ID="lbl_count" runat="server"></asp:Label>
            </div>
            <div>
                <div>
                    <table width="100%">
                        <tr>
                            <td valign="top" align="left" width="15%">
                                <strong>पद का नाम / Name of Post : </strong>
                            </td>
                            <td valign="top" align="left" width="85%">
                                <strong>
                                    <asp:Label ID="lbl_title" runat="server"></asp:Label></strong>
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
                                    <asp:ListItem Value="8" Text="Form Complete"></asp:ListItem>
                                    <asp:ListItem Value="9" Text="Form InComplete"></asp:ListItem>
                                    <asp:ListItem Value="1" Text="Rejected Candidate"></asp:ListItem>
                                    <asp:ListItem Value="2" Text="Accepted Candidate"></asp:ListItem>
                                    <asp:ListItem Value="3" Text="Shortlisted Candidate For Written Test"></asp:ListItem>
                                    <asp:ListItem Value="4" Text="Shortlisted Candidate For Personal Interview"></asp:ListItem>
                                    <asp:ListItem Value="10" Text="Shortlist For PEME"></asp:ListItem>
                                    <asp:ListItem Value="11" Text="Final Shortlist"></asp:ListItem>
                                    <asp:ListItem Value="5" Text="Physical Disability Candidate"></asp:ListItem>
                                    <asp:ListItem Value="6" Text="Male Candidate"></asp:ListItem>
                                    <asp:ListItem Value="7" Text="Female Candidate"></asp:ListItem>
                                </asp:DropDownList>
                            </td>
                            <td valign="top">
                                <strong>श्रेणी के अनुसार फिल्टर / Filter By Category:</strong><br />
                                <br />
                                <asp:DropDownList ID="ddlcategory" runat="server" Width="97%" Style="height: auto; padding: 4px;">
                                    <asp:ListItem Value="Select" Text="Select"></asp:ListItem>
                                    <asp:ListItem Value="General" Text="General"></asp:ListItem>
                                    <asp:ListItem Value="OBC(CL)" Text="OBC(CL)"></asp:ListItem>
                                    <asp:ListItem Value="OBC(NCL)" Text="OBC(NCL)"></asp:ListItem>
                                    <asp:ListItem Value="SC" Text="SC"></asp:ListItem>
                                    <asp:ListItem Value="ST" Text="ST"></asp:ListItem>
                                    <asp:ListItem Value="EWS" Text="EWS"></asp:ListItem>
                                    <asp:ListItem Value="SEBC" Text="SEBC"></asp:ListItem>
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
                            <td colspan="4">&nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4" align="center">
                                <asp:Button ID="btnSearch" runat="server" class="button" Text="खोज / Search" ValidationGroup="search" OnClick="btnSearch_Click" />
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
                            <tr id="trEmailTemplate" runat="server" visible="false">
                                <td align="center" valign="top" width="50%" colspan="2">
                                    <strong>टेंप्लेट ईमेल करे / Email Template:</strong>
                                    <asp:DropDownList ID="ddl_email_template" runat="server" Width="40%">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator_email_template" runat="server"
                                        ControlToValidate="ddl_email_template" ErrorMessage="Select Email Template" InitialValue="0"
                                        ValidationGroup="email_template">*</asp:RequiredFieldValidator>&nbsp;&nbsp;&nbsp;
                                    <asp:Button ID="btn_email_template" Text="जमा करें / Submit" runat="server" ValidationGroup="email_template"
                                        class="button-sub marTop0 marBot0" />
                                </td>
                            </tr>
                            <tr>
                                <td>&nbsp;
                                </td>
                            </tr>
                            <tr>
                                <td width="24%" valign="top">
                                    <asp:Button ID="btn_delete" runat="server" CausesValidation="false" class="button-sub marTop0" Visible="false"
                                        Text="मिटाना / Delete" OnClick="btn_delete_Click" />
                                </td>
                                <td align="right" width="15%" valign="middle">
                                    <%--  <span class="download">--%>
                                    <span>
                                        <asp:LinkButton ID="lbtndownload_excel" runat="server" OnClick="lbtndownload_excel_Click"><strong>डाउनलोड / Download to XLS</strong></asp:LinkButton></span>
                                </td>
                            </tr>
                        </table>
                        <div class="clear">
                        </div>
                        <asp:GridView ID="gd_job_response_list" runat="server" Width="100%" border="1" CssClass="table-list colored-table"
                            PageSize="20" AutoGenerateColumns="False" AlternatingRowStyle-CssClass="odd" OnRowDataBound="gd_job_response_list_RowDataBound"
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
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="2%" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="नाम / Name <br>पंजीकरण संख्या / श्रेणी / लिंग / Registration No. / Category / Gender">
                                    <ItemTemplate>
                                        <a id="hrefFile" runat="server" target="_blank">
                                            <asp:Label ID="lbl_full_name" runat="server" Text='<%#Eval("salutation")+ " " + Eval("first_name")+" " + Eval("middle_name")+" "+Eval("last_name") %>'
                                                CommandName="View" CommandArgument='<%# Eval("reg_Id")%>' Visible="true"></asp:Label>
                                        </a>
                                        <br />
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
                                        <asp:Label ID="lbl_status" runat="server" Text='<%#Eval("IsCompleted") %>'></asp:Label>
                                        <asp:Label ID="lblWt_File_Upload_Sts" Text='<%# Eval("Wt_File_Upload_Sts") %>' runat="server"
                                            Visible="false"></asp:Label>
                                        <asp:Label ID="lblPI_File_Upload_Sts" Text='<%# Eval("PI_File_Upload_Sts") %>' runat="server"
                                            Visible="false"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="चयन स्थिति / Shortlisted Status">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_Trade_File_Upload_Sts" Text='<%# Eval("Trade_File_Upload_Sts") %>' runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lbl_Trade_File_Upload_Date" Text='<%# Eval("Trade_File_Upload_Date") %>' runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lbl_Trade_sts" Text='<%# Eval("Trade_sts") %>' runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lbl_TradeName" Text='<%# Eval("TradeName") %>' runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lbl_Trade_Added_on" Text='<%# Eval("Trade_Added_on") %>' runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lbl_Document_Verification_sts" Text='<%# Eval("Document_Verification_sts") %>' runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lbl_MedicalExamSts" Text='<%# Eval("MedicalExamSts") %>' runat="server" Visible="false"></asp:Label>

                                        <asp:Label ID="lbl_Allow_PI" Text='<%# Eval("Allow_PI") %>' runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lblFinal_reject_sts" Text='<%# Eval("Final_reject_sts") %>' runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lblFinal_reject_date" Text='<%# Eval("Final_reject_date") %>' runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lblwt_date" Text='<%# Eval("wt_date") %>' runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lblPI_date" Text='<%# Eval("PI_date") %>' runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lblLast_date_apply" Text='<%# Eval("Last_date_apply1") %>' runat="server" Visible="false"></asp:Label>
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
                                        <asp:Label ID="lbl_ME_Date" Text='<%# Eval("ME_Date") %>' runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lbl_ME_Shortlist_Sts" Text='<%# Eval("ME_Shortlist_Sts") %>' runat="server" Visible="false"></asp:Label>


                                        <asp:Label ID="lblAppStatus" runat="server" Visible="false"></asp:Label><br />
                                        <asp:Label ID="lblPI_Attendance" Text='<%# Eval("PI_Attendance") %>' runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lblwt_Attendance" Text='<%# Eval("wt_Attendance") %>' runat="server" Visible="false"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="12%" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="परीक्षा शुल्क / भुगतान स्थिति / Exam Fee / Payment Status">
                                    <ItemTemplate>
                                        <asp:Label ID="lblAmount" Visible="false" Text='<%# Eval("Exam_Fee") %>' runat="server"></asp:Label>
                                        <asp:Label ID="lblIsPaid" Text='<%# Eval("IsPaid") %>' runat="server"></asp:Label>
                                        <asp:Label ID="lblRemitance_Date" Text='<%# Eval("Remitance_Date") %>' runat="server"></asp:Label>
                                        <asp:LinkButton ID="lnkbtnPaymentSts" runat="server" Text="Click Here"
                                            CommandArgument='<%#Eval("reg_Id") %>' OnClick="lnkbtnPaymentSts_Click"></asp:LinkButton>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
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
                                        <asp:ImageButton ID="ImageButton1" runat="server" CommandArgument='<%#Eval("reg_Id") %>'
                                            ToolTip="Reject" ImageUrl="../images/icon_deactive.png" Visible="false" Style="padding: 0;" OnClick="lnkAcceptReject_Click" />
                                        <asp:ImageButton ID="imgbtn_active" runat="server" CommandArgument='<%#Eval("reg_Id") %>'
                                            ImageUrl="../images/icon_active.png" Visible="false" ToolTip="Accept" Style="padding: 0;" OnClick="lnkAcceptReject_Click" />
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                            </Columns>
                            <AlternatingRowStyle CssClass="odd" />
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
                            <br />
                            <ul>
                                <li>
                                    <div class="notification msgerror" runat="server" id="div1" visible="false">
                                    </div>
                                    स्थिति / Status<span class="star">*</span>
                                    <br />
                                    <asp:RadioButtonList ID="rbtnlstAccept" runat="server" RepeatDirection="Horizontal" CssClass="rbl">
                                        <asp:ListItem Value="Y" Text="स्वीकार / Accept"></asp:ListItem>
                                        <asp:ListItem Value="R" Text="अस्वीकार / Reject"></asp:ListItem>
                                    </asp:RadioButtonList>
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="rbtnlstAccept"
                                        ErrorMessage="Please select Accept or Reject Status" Display="Dynamic" SetFocusOnError="true"
                                        ValidationGroup="comment"></asp:RequiredFieldValidator>
                                    <br />
                                </li>
                                <li id="liHRComment" runat="server" visible="false">मा. सं. की संवीक्षा टिप्पणिया / HR Scrutiny Comments<span class="star">*</span><br />
                                    <asp:TextBox ID="txt_Comment" runat="server"></asp:TextBox>
                                    <br />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txt_Comment"
                                        ErrorMessage="Please enter comment" Display="Dynamic" SetFocusOnError="true" ValidationGroup="comment"></asp:RequiredFieldValidator>
                                </li>
                                <br />
                                <li id="liTechComment" runat="server" visible="false">तकनीकी संवीक्षा टिप्पणिया / Technical Scrutiny Comments<span class="star">*</span>
                                    <br />
                                    <asp:TextBox ID="txt_technical_comment" runat="server"></asp:TextBox>
                                    <br />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txt_technical_comment"
                                        ErrorMessage="Please enter comment" Display="Dynamic" SetFocusOnError="true" ValidationGroup="comment"></asp:RequiredFieldValidator>
                                </li>
                                <br />
                                <li>मानक टिप्पणी / Standard Comment<span class="star">*</span><br />
                                    <asp:DropDownList ID="ddlStdComments" runat="server" Width="150px">
                                    </asp:DropDownList>
                                    <br />
                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="ddlStdComments" InitialValue="0"
                                        ErrorMessage="Please select standard comment" Display="Dynamic" SetFocusOnError="true" ValidationGroup="comment"></asp:RequiredFieldValidator>
                                </li>
                                <br />
                            </ul>
                            <asp:Button ID="btnSubmit" Text="जमा करें / Submit" runat="server" CssClass="btnSubmit"
                                OnClick="btnSubmit_Click" ValidationGroup="comment" />
                            &nbsp;&nbsp;
                            <asp:Button ID="btnCancel" runat="server" Text="रद्द करना / Cancel" />
                        </asp:Panel>
                        <div>
                            <asp:Button ID="Button3" runat="server" Text="Button" Style="display: none;" />
                            <cc1:ModalPopupExtender ID="ModalPopupExtender2" runat="server" CancelControlID="btnCancelViewPayment"
                                TargetControlID="Button3" PopupControlID="panalPaymentDetail" BackgroundCssClass="modalBackground">
                            </cc1:ModalPopupExtender>
                            <asp:Panel ID="panalPaymentDetail" runat="server" CssClass="modalPopup" align="center"
                                Style="display: none">
                                <strong>
                                    <label>
                                        Payment Detail</label></strong><br />
                                <br />
                                <br />
                                <table border="1" width="80%" cellpadding="4" cellspacing="4">
                                    <tr>
                                        <td width="30%">Payment Mode
                                        </td>
                                        <td width="50%"><strong>
                                            <asp:Label ID="lblPaymentMode" runat="server"></asp:Label></strong>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>Transaction Amount
                                        </td>
                                        <td><strong>
                                            <asp:Label ID="lblTransaction_Amount" runat="server"></asp:Label></strong>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>Date Remitance
                                        </td>
                                        <td><strong>
                                            <asp:Label ID="lblDateRemitance" runat="server"></asp:Label></strong>
                                        </td>
                                    </tr>
                                    <tr id="trOrderID" runat="server" visible="false">
                                        <td>Order ID
                                        </td>
                                        <td><strong>
                                            <asp:Label ID="lblOrderId" runat="server"></asp:Label></strong>
                                        </td>
                                    </tr>
                                    <tr id="trBankBranch" runat="server" visible="false">
                                        <td>Bank Branch
                                        </td>
                                        <td><strong>
                                            <asp:Label ID="lblBankBranch" runat="server"></asp:Label></strong>
                                        </td>
                                    </tr>
                                    <tr id="trBankCode" runat="server" visible="false">
                                        <td>Bank Code
                                        </td>
                                        <td><strong>
                                            <asp:Label ID="lblBankCode" runat="server"></asp:Label></strong>
                                        </td>
                                    </tr>
                                    <tr id="trJournal_number" runat="server" visible="false">
                                        <td>Journal Number
                                        </td>
                                        <td><strong>
                                            <asp:Label ID="lblJournal_number" runat="server"></asp:Label></strong>
                                        </td>
                                    </tr>
                                    <tr id="trChallan" runat="server" visible="false">
                                        <td>Challan
                                        </td>
                                        <td><strong>
                                            <asp:HyperLink ID="hyperChallan" runat="server"></asp:HyperLink>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>Status
                                        </td>
                                        <td><strong>
                                            <asp:Label ID="lblPaymentSts" runat="server"></asp:Label></strong>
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
                                        class="button-sub" Text="मिटाना / Delete" OnClick="btn_delete_Click" />
                                </td>
                            </tr>
                        </table>
                    </div>
                </asp:Panel>
            </div>
        </div>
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
