<%@ Page Title="" Language="C#" MasterPageFile="~/MDLJobPortal/control/Admin.master" AutoEventWireup="true" CodeFile="final_merit_list.aspx.cs" Inherits="MDLJobPortal2016_control_final_merit_list" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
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
            function CheckSelectAll(id) {
            //get reference of GridView control
            var grid = document.getElementById("<%= gvShortlisted_list.ClientID %>");
            //variable to contain the cell of the grid
            var cell;

            if (grid.rows.length > 0) {
                //loop starts from 1. rows[0] points to the header.
                for (i = 1; i < grid.rows.length; i++) {
                    //get the reference of first column
                    cell = grid.rows[i].cells[0];

                    //loop according to the number of childNodes in the cell
                    for (j = 0; j < cell.childNodes.length; j++) {
                        //if childNode type is CheckBox                 
                        if (cell.childNodes[j].type == "checkbox") {
                            //assign the status of the Select All checkbox to the cell checkbox within the grid
                            //cell.childNodes[j].checked = document.getElementById(id).checked;
                            if (cell.childNodes[j].checked == true) {

                                return true;
                            }
                        }
                    }
                }
            }
            alert("Please select atleast one record.");
            return false;
        }
    </script>
    <style>
        .wrapmeupintable {
            overflow-x: auto;
        }
    </style>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div class="title-grid">
        अंतिम चयनित सूची / Final Merit List
        <asp:Label ID="lbl_title" runat="server"></asp:Label>
    </div>
    <div class="content-grid" align="center">
        <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
        <br/>
    </div>
    <div class="content-grid accordian-wrapper master-pages">
        <h2 data-id="basic-info" class="accordian-heading">अंतिम चयनित सूची / Final Merit List</h2>
        <div class="accordian-content" id="filter_details" runat="server">
            <table width="100%" class="whitetable">
                <tr>
                    <td valign="top" width="30%">
                        <strong>श्रेणी / Category: </strong>
                    </td>
                    <td width="70%">
                        <asp:DropDownList ID="ddlCategory" runat="server" Width="50%" Style="height: auto; padding: 4px;"
                            AutoPostBack="True" OnSelectedIndexChanged="ddlCategory_SelectedIndexChanged">
                            <asp:ListItem Value="0" Text="Select"></asp:ListItem>
                            <asp:ListItem Value="Y" Text="Executive"></asp:ListItem>
                            <asp:ListItem Value="N" Text="NonExecutive"></asp:ListItem>
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvddlCategory" runat="server" ControlToValidate="ddlCategory"
                            ErrorMessage="Please Select Category" SetFocusOnError="true" Display="Dynamic"
                            InitialValue="0" ForeColor="Red" ValidationGroup="Manual"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <strong>जॉब सूची / Job List : </strong>
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlJobList" runat="server" Width="50%" Style="height: auto; padding: 4px;">
                        </asp:DropDownList>
                        <asp:RequiredFieldValidator ID="rfvddlJobList" runat="server" ControlToValidate="ddlJobList"
                            ErrorMessage="Please Select Job Title" SetFocusOnError="true" Display="Dynamic"
                            InitialValue="0" ForeColor="Red" ValidationGroup="Manual"></asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <strong>उम्मेदवार का नाम / Candidate Name : </strong>
                    </td>
                    <td>
                        <asp:TextBox ID="txt_first_name" onkeypress="validateKeypressAlpha();" runat="server" placeholder="First Name"></asp:TextBox>
                        <asp:TextBox ID="txt_middle_name" onkeypress="validateKeypressAlpha();" runat="server" placeholder="Middle Name"></asp:TextBox>
                        <asp:TextBox ID="txt_last_name" onkeypress="validateKeypressAlpha();" runat="server" placeholder="Last Name"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td valign="top">
                        <strong>उम्मेदवार का जॉब पंजीकरण संख्या / Candidate Job Registration Number : </strong>
                    </td>
                    <td>
                        <asp:TextBox ID="txt_Registration_no" runat="server" placeholder="Job Registration Number"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">&nbsp;
                    </td>
                </tr>
                <tr>
                    <td colspan="2" align="center" style="height: 40px">
                        <asp:Button ID="btnManual" runat="server" class="button" Text="खोज / Search" OnClick="btnManual_Click"
                            ValidationGroup="Manual" />
                    </td>
                </tr>

            </table>
            <table class="tbl-search">
                <tr>
                    <td colspan="5">
                        <br />
                    </td>
                </tr>
                <tr id="trcategary1" runat="server" visible="false">
                    <td><strong class="lb-search">Search By Category : </strong>
                        <asp:DropDownList ID="ddlUserCategary" runat="server" OnSelectedIndexChanged="ddlUserCategary_SelectedIndexChanged"
                            AutoPostBack="True">
                            <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                            <asp:ListItem Value="General" Text="General"></asp:ListItem>
                            <asp:ListItem Value="OBC" Text="OBC"></asp:ListItem>
                            <asp:ListItem Value="SC" Text="SC"></asp:ListItem>
                            <asp:ListItem Value="ST" Text="ST"></asp:ListItem>
                            <asp:ListItem Value="EWS" Text="EWS"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td>
                        <strong class="lb-search">Search By Shortlist Status : </strong>
                        <asp:DropDownList ID="ddlShortlistStatus" runat="server" OnSelectedIndexChanged="ddlShortlistStatus_SelectedIndexChanged"
                            AutoPostBack="True">
                            <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                            <asp:ListItem Value="F" Text="Fit"></asp:ListItem>
                            <asp:ListItem Value="U" Text="UnFit"></asp:ListItem>
                            <asp:ListItem Value="H" Text="Hold"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td colspan="3">
                    </td>
                </tr>
                <tr id="trcategary" runat="server" visible="false">
                    <td>
                        <asp:Button ID="btnFinalShortlist" runat="server" class="button" Text="अंतिम चयन करे / Final Shortlist"
                            OnClick="btnFinalShortlist_Click" />
                    </td>
                    <td>
                        <asp:Button ID="btnActivateJoiningLink" runat="server" class="button" Text="Activate Joining Form Link"
                            OnClick="btnActivateJoiningLink_Click" OnClientClick="if(CheckSelectAll(this)){return confirm('Do you want to Activate Joining Form Link? \n\n Note : Make Sure Candidate has Uploaded Signed Appointment Letter. ');} else return false" />
                    </td>
                    <td>
                        <asp:Button ID="btnApproveJoining" runat="server" class="button" Text="Approve Joining Form"
                            OnClick="btnApproveJoining_Click" />
                    </td>
                    <td colspan="2">
                         <asp:LinkButton ID="lbtn_download_excel" runat="server" OnClick="lbtn_download_excel_Click"><strong>डाउनलोड / Download to XLS</strong></asp:LinkButton>
                    </td>

                </tr>
                <tr>
                    <td colspan="5">
                        <br />
                    </td>
                </tr>
            </table>
            <div class="wrapmeupintable">
                <table width="100%">
                    <tr>
                        <td>
                            <asp:GridView ID="gvShortlisted_list" runat="server" Width="100%" border="1" CssClass="table-list colored-table" PageSize="20"
                                AutoGenerateColumns="False" AlternatingRowStyle-CssClass="odd" OnRowCommand="gvShortlisted_list_RowCommand" OnRowDataBound="gvShortlisted_list_RowDataBound" OnRowCreated="gvShortlisted_list_RowCreated">
                                <EmptyDataRowStyle Font-Bold="true" ForeColor="Red" />
                                <EmptyDataTemplate>
                                    <div id="divgridError" runat="server" visible="true">
                                        <p id="error" class="info">
                                            <span class="info_inner">
                                                <asp:Label ID="lbl_divError" runat="server" Text="No Record Found....."></asp:Label>
                                            </span>
                                        </p>
                                    </div>
                                </EmptyDataTemplate>
                                <Columns>
                                    <asp:TemplateField HeaderStyle-HorizontalAlign="Center">
                                        <HeaderTemplate>
                                            <asp:CheckBox ID="chkAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                        </HeaderTemplate>
                                        <ItemTemplate>
                                            <asp:CheckBox ID="selectchk" runat="server" />
                                            <asp:Label ID="lblApplicantID" Text='<%# Eval("Applicant_Id")%>' runat="server" Visible="false"></asp:Label>
                                            <asp:Label ID="lblregid" Text='<%# Eval("reg_Id")%>' runat="server" Visible="false"></asp:Label>
                                            <asp:Label ID="lblid" runat="server" Visible="false" Text='<%# Eval("id")%>'></asp:Label>
                                            <asp:Label ID="lblSr_No" runat="server" Text='<%#Eval("Sr_No") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="2%" />
                                        <ItemStyle HorizontalAlign="Center" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="नाम / पंजीकरण संख्या / श्रेणी / लिंग  Name / Registration No. / Category / Gender">
                                        <ItemTemplate>
                                            <asp:Label ID="lblIsExecutive" runat="server" Visible="false" Text='<%# Eval("IsExecutive")%>'></asp:Label>
                                            <a id="hrefFile" runat="server" target="_blank">
                                                <asp:Label ID="lbl_full_name" runat="server" Text='<%#Eval("salutation")+ " " + Eval("first_name")+" " + Eval("middle_name")+" "+Eval("last_name") %>'
                                                    CommandName="View" CommandArgument='<%# Eval("reg_Id")%>'></asp:Label>
                                            </a>/<br />
                                            <asp:Label ID="lbl_job_reg_no" runat="server" Text='<%#Eval("Job_reg_No") %>'></asp:Label>
                                            / 
                                              <asp:Label ID="lblCategory" runat="server" Text='<%#Eval("Category") %>'></asp:Label>
                                            / 
                                              <asp:Label ID="lbl_gender" runat="server" Text='<%#Eval("gender") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="22%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Document Verify Status">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPEME_Doc_Verify_Sts" runat="server" Text='<%#Eval("PEME_Doc_Verify_Sts") %>' Visible="true"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="पिईएमई परीक्षा तारीख / PEME Exam Date">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPEME_Date" runat="server" Text='<%#Eval("PEME_Date") %>' Visible="true"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="8%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="पिईएमई उपस्थिति स्थिति / PEME Exam Attendance Status">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPEME_Exam_Attendance" runat="server" Text='<%#Eval("PEME_Exam_Attendance") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="6%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="फिट / अन-फ़िट / होल्ड करें / Fit /Un-Fit/ Hold">
                                        <ItemTemplate>
                                            <asp:RadioButtonList ID="rbtnFitUnfit" runat="server" RepeatDirection="Horizontal">
                                                <asp:ListItem Value="F">Fit</asp:ListItem>
                                                <asp:ListItem Value="U">UnFit</asp:ListItem>
                                                <asp:ListItem Value="H">Hold</asp:ListItem>
                                            </asp:RadioButtonList>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="NotSet" Width="12%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="अंतिम चयनित स्थिति / Final Shortlist Status">
                                        <ItemTemplate>
                                            <asp:Label ID="lblPEME_SH_Sts" runat="server" Text='<%#Eval("PEME_SH_Sts") %>' Visible="true"></asp:Label>
                                            <asp:Label ID="lblPEME" runat="server" Text='<%#Eval("PEME_SH_Sts") %>' Visible="false"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="4%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="नियुक्ति पत्र डाउनलोड करें / Download Appointment Letter">
                                        <ItemTemplate>
                                            <a id="hrefDownloadAppointment" target="_blank" runat="server" visible="false">Download</a>
                                            <asp:Label ID="lblNotAvailSts" runat="server" Visible="false"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="5%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="नियुक्ति पत्र अपलोड करें / Upload Appointment Letter">
                                        <ItemTemplate>
                                            <a id="hrefAppointment" target="_blank" runat="server" visible="false">View Appointment Letter</a>
                                            <asp:FileUpload ID="fuUploadAppointmentLetter" runat="server" Visible="true" />
                                            <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ErrorMessage="Files with multiple dots are not allowed!"
                                                ValidationExpression="^[^.]+([.]jpg|[.]jpeg|[.]JPG|[.]JPEG|[.]PNG|[.]png|[.]XPS|[.]xps|[.]bmp|[.]BMP|[.]doc|[.]DOC|[.]docx|[.]DOCX|[.]PDF|[.]pdf)$" ControlToValidate="fuUploadAppointmentLetter"></asp:RegularExpressionValidator>
                                            <asp:Button ID="btnUploadAppointmentLetter" runat="server" CommandArgument='<%#Eval("Job_reg_No") %>' Text="Uplaod" CssClass="button1" />
                                            <asp:Label ID="lblAppointment_Letter" Text='<%#Eval("Appointment_Letter") %>' runat="server" Visible="false"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="उम्मेदवार का हस्ताक्षर नियुक्ति पत्र / User Signed Appointment Letter">
                                        <ItemTemplate>
                                            <asp:Label ID="lblUserSignedAppointment_Letter" Text='<%#Eval("UserSignedAppointment_Letter") %>' runat="server" Visible="false"></asp:Label>
                                            <a id="hrefviewSignedAppointment_Letter" target="_blank" runat="server" visible="false"></a>
                                            <asp:Label ID="lblTentative_Joining_Date" Text='<%#Eval("Tentative_Joining_Date") %>' runat="server" Visible="false"></asp:Label>
                                               <asp:Label ID="lblUploadDateA_L" Text='<%#Eval("UploadDateA_L") %>' runat="server" Visible="false"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Joining Form">
                                        <ItemTemplate>
                                            <asp:Label ID="lblActivateJoiningFormLink" Text='<%#Eval("ActivateJoiningFormLink") %>' runat="server" Visible="false"></asp:Label>
                                            <asp:Label ID="lblUserJoiningForm_UploadStatus" Text='<%# Eval("UserJoiningForm_UploadStatus") %>' runat="server" Visible="false"></asp:Label>
                                            <asp:Label ID="lblJoining_Id" Text='<%# Eval("Joining_Id") %>' runat="server" Visible="false"></asp:Label>
                                            <asp:Label ID="lblJoining_form_sts" Text='<%# Eval("Joining_form_sts") %>' runat="server" Visible="false"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="प्रतिस्थापन / Replacement">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_Replacement_User" Text='<%#Eval("Replacement_User") %>' runat="server" Visible="false"></asp:Label>
                                            <asp:Label ID="lbl_Replace_Sts" Text='<%#Eval("Replace_Sts") %>' runat="server" Visible="false"></asp:Label>
                                            <asp:Label ID="lblReplace_with" Text='<%#Eval("Replace_with") %>' runat="server" Visible="false"></asp:Label>
                                            <asp:DropDownList ID="ddlReplaceWith" runat="server"></asp:DropDownList>
                                            <asp:Label ID="lbl_Status" runat="server" Visible="false"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="8%" />
                                    </asp:TemplateField>
                                </Columns>
                                <AlternatingRowStyle CssClass="odd" />
                            </asp:GridView>
                        </td>
                    </tr>

                </table>
            </div>
            <table width="100%" border="0" cellspacing="0" cellpadding="0" id="tblpaging" runat="server" visible="false">
                <tr>
                    <td align="left" valign="top" width="30%"></td>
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
    </div>
    <style>
        table.tbl-search tbody tr td {
            padding-right: 20px;
        }

        .lb-search {
            padding-right: 2px;
        }

        select#ctl00_ContentPlaceHolder1_gvShortlisted_list_ctl03_ddlReplaceWith {
            width: 79px;
        }

        input#ctl00_ContentPlaceHolder1_gvShortlisted_list_ctl02_rbtnFitUnfit_2 {
            margin-right: 5px;
        }

        table.tbl-search tr td {
            padding: 7px;
        }
    </style>
</asp:Content>
