<%@ Page Title="" Language="C#" MasterPageFile="~/MDLJobPortal/control/Admin.master"
    AutoEventWireup="true" CodeFile="joining_candidate.aspx.cs" Inherits="MDLJobPortal2016_control_joining_candidate" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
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
    <script type="text/javascript" src="../js/jquery-1.5.1.min.js"></script>
    <link href="../css/ui-lightness/jquery-ui-1.8.19.custom.css" rel="stylesheet" type="text/css" />
    <script src="../js/jquery-ui-1.8.19.custom.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        $(function () {
            $('.date').datepicker(
            {
                changeMonth: true,
                    changeYear: true,
                    dateFormat: 'dd/mm/yy',
                minDate: '0',
                yearRange: '2017:2020'
            });
        });
    </script>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div class="title-grid">
    जॉइनिंग उम्मीदवारों की सूची / Joining Candidates List
        <asp:Label ID="lbl_title" runat="server"></asp:Label>
    </div>
    <div class="content-grid" align="center">
        <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid;
            padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
        <br />
    </div>
    <div class="content-grid accordian-wrapper master-pages">
        <h2 data-id="basic-info" class="accordian-heading">
           जॉइनिंग उम्मीदवारों की सूची / Joining Candidates List</h2>
        <div class="accordian-content" id="filter_details" runat="server">
            <table width="100%" class="whitetable">
                <tr>
                    <td valign="top" width="30%">
                        <strong>श्रेणी / Category: </strong>
                    </td>
                    <td width="70%">
                        <asp:DropDownList ID="ddlCategory" runat="server" Width="50%" Style="height: auto;
                            padding: 4px;" AutoPostBack="True" OnSelectedIndexChanged="ddlCategory_SelectedIndexChanged">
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
                        <strong>जॉब पंजीकरण संख्या / Job Registration Number: </strong>
                    </td>
                    <td>
                        <asp:TextBox ID="txt_JobRegistrationNumber" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        &nbsp;
                    </td>
                </tr>
                <tr>
                    <td colspan="2" align="center">
                        <asp:Button ID="btnManual" runat="server" class="button" Text="खोज / Search" OnClick="btnManual_Click"
                            ValidationGroup="Manual" />
                    </td>
                </tr>
                <tr id="trcategary" runat="server" visible="false">
                    <td>
                    </td>
                    <td>
                        Search By Categary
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
                        <asp:LinkButton ID="lbtn_download_excel" runat="server" OnClick="lbtn_download_excel_Click"><strong>Download to XLS</strong></asp:LinkButton></span>
                    </td>
                </tr>
            </table>
             <div class="wrapmeupintable">
 
            <table width="100%">
                <tr>
                    <td>
                        <asp:GridView ID="gvShortlisted_list" runat="server" Width="100%" border="1" CssClass="table-list colored-table"
                            AutoGenerateColumns="False" AlternatingRowStyle-CssClass="odd" OnRowDataBound="gvShortlisted_list_RowDataBound"
                            OnRowCommand="gvShortlisted_list_RowCommand">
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
                                <asp:TemplateField HeaderText="#">
                                    <ItemTemplate>
                                        <asp:Label ID="lblJob_reg_No" Text='<%# Eval("Job_reg_No")%>' runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lblApplicantID" Text='<%# Eval("Applicant_Id")%>' runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lblregid" Text='<%# Eval("reg_Id")%>' runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lblid" runat="server" Text='<%# Eval("id")%>' Visible="false"></asp:Label>
                                        <asp:Label ID="Label1" runat="server" Text='<%# Eval("Sr_No")%>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" Width="2%" />
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText="उम्मेदवार का पूरा नाम / Candidate Full Name">
                                    <ItemTemplate>
                                        <asp:Label ID="lblIsExecutive" runat="server" Visible="false" Text='<%# Eval("IsExecutive")%>'></asp:Label>
                                        <asp:Label ID="lbl_full_name" runat="server" Text='<%#Eval("salutation")+ " " + Eval("first_name")+" " + Eval("middle_name")+" "+Eval("last_name") %>'
                                            CommandName="View" CommandArgument='<%# Eval("reg_Id")%>' Visible="false"></asp:Label>
                                        <a id="hrefFile" runat="server" target="_blank"></a>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" Width="11%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="श्रेणी / Category">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCategory" runat="server" Text='<%#Eval("Category") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" Width="11%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="चिकित्सा स्वास्थ्य / Medical Fitness">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPEME_SH_Sts" runat="server" Text='<%#Eval("PEME_SH_Sts") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" Width="11%" />
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText="अस्थायी शामिल होने की तिथि / Tentative Joining Date">
                                    <ItemTemplate>
                                        <asp:Label ID="lblTentative_Joining_Date" runat="server" Text='<%#Eval("Tentative_Joining_Date") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" Width="11%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="हस्ताक्षरित नियुक्ति पत्र / अपलोड तिथि / Signed App. Letter/ Upload Date">
                                    <ItemTemplate>
                                        <asp:Label ID="lblUserSignedAppointment_Letter" runat="server" Text='<%#Eval("UserSignedAppointment_Letter") %>'
                                            Visible="false"></asp:Label>
                                        <a id="hrefUserSignedAppointment_Letter" runat="server" target="_blank" visible="true">
                                            View</a> <br />

                                        <asp:Label ID="lblUploadDateA_L" runat="server" Text='<%#Eval("UploadDateA_L1") %>'
                                            Visible="false"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" Width="11%" />

                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText="जॉइनिंग की वास्तविक तिथि / Actual Date of Joining">
                                    <ItemTemplate>
                                        <asp:Label ID="lblActual_Joining_Date" runat="server" Text='<%#Eval("Actual_Joining_Date") %>'></asp:Label>
                                        <asp:TextBox ID="txtActual_Joining_Date" autocomplete="off" runat="server" Class="date" Visible="false"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvtxtActual_Joining_Date" runat="server" ControlToValidate="txtActual_Joining_Date"
                                            ErrorMessage="Enter Actual Date of Joining" Display="Dynamic" SetFocusOnError="true"
                                            ValidationGroup="Update" Enabled="false">*</asp:RequiredFieldValidator>
                                        <asp:RegularExpressionValidator ID="revtxtActual_Joining_Date" runat="server" ControlToValidate="txtActual_Joining_Date"
                                            ErrorMessage="Date format in DD/MM/YYYY" ValidationExpression="^(0[1-9]|[12][0-9]|3[01])[-/.](0[1-9]|1[012])[-/.](19|20)\d\d$"
                                            Display="Dynamic" ValidationGroup="Update">*</asp:RegularExpressionValidator>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" Width="11%" />
                                </asp:TemplateField> 

                                <asp:TemplateField HeaderText="जॉइनिंग किस उम्मीदवार के खिलाफ / Categary Against Which Candidate Joining">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCategary_Against_Joining" runat="server" Text='<%#Eval("Categary_Against_Joining") %>'></asp:Label>
                                        <asp:TextBox ID="txtCategary_Against_Joining" runat="server" Visible="false"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvtxtCategary_Against_Joining" runat="server" ControlToValidate="txtCategary_Against_Joining"
                                            ErrorMessage="Enter Categary Against Joining" Display="Dynamic" SetFocusOnError="true"
                                            ValidationGroup="Update" Enabled="false">*</asp:RequiredFieldValidator>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" Width="11%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="निजी नंबर / Personal Number">
                                    <ItemTemplate>
                                        <asp:Label ID="lblPersonal_Number" runat="server" Text='<%#Eval("Personal_Number") %>'></asp:Label>
                                        <asp:TextBox ID="txtPersonal_Number" runat="server" Visible="false" MaxLength="15"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvtxtPersonal_Number" runat="server" ControlToValidate="txtPersonal_Number"
                                            ErrorMessage="Enter Personal Number" Display="Dynamic" SetFocusOnError="true"
                                            ValidationGroup="Update" Enabled="false">*</asp:RequiredFieldValidator>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" Width="11%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="जॉइनिंग प्रभाग / Joining division">
                                    <ItemTemplate>
                                        <asp:Label ID="lblJoining_Division" runat="server" Text='<%#Eval("Joining_Division") %>'></asp:Label>
                                        <asp:TextBox ID="txtJoining_Division" runat="server" Visible="false"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvtxtJoining_Division" runat="server" ControlToValidate="txtJoining_Division"
                                            ErrorMessage="Enter Joining Division" Display="Dynamic" SetFocusOnError="true"
                                            ValidationGroup="Update" Enabled="false">*</asp:RequiredFieldValidator>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" Width="11%" />
                                </asp:TemplateField> 
                                <asp:TemplateField HeaderText="जॉइनिंग डिसप्लन / Joining Dicipline">
                                    <ItemTemplate>
                                        <asp:Label ID="lblJoining_Discipline" runat="server" Text='<%#Eval("Joining_Discipline") %>'></asp:Label>
                                        <asp:TextBox ID="txtJoining_Discipline" runat="server" Visible="false"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvtxtJoining_Discipline" runat="server" ControlToValidate="txtJoining_Discipline"
                                            ErrorMessage="Enter Joining Dicipline" Display="Dynamic" SetFocusOnError="true"
                                            ValidationGroup="Update" Enabled="false">*</asp:RequiredFieldValidator>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" Width="11%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="कार्य / Action">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbtn_EditPI" runat="server" Text="Edit" Visible="true" CommandName="EditPI"
                                           CommandArgument='<%# Eval("Job_reg_No") %>'></asp:LinkButton>
                                        <asp:LinkButton ID="lbtn_UpdatePI" runat="server" Text="Update" Visible="false" 
                                            CommandName="UpdatePI" ValidationGroup="Update" CommandArgument='<%# Eval("Job_reg_No") %>'></asp:LinkButton>
                                        &nbsp;&nbsp;
                                        <asp:LinkButton ID="lbtnCancelPI" runat="server" Text="Cancel" Visible="false"
                                            CommandName="CancelPI" CommandArgument='<%# Eval("Job_reg_No") %>'></asp:LinkButton>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Center" Width="11%" />
                                </asp:TemplateField>
                            </Columns>
                            <AlternatingRowStyle CssClass="odd" />
                        </asp:GridView>
                        <asp:ValidationSummary ID="ValidationSummary2" runat="server" ShowSummary="false"
                            ValidationGroup="Update" ShowMessageBox="true" />
                    </td>
                </tr>
            </table>
                 </div>
        </div>
    </div>
</asp:Content>
