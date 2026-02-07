<%@ Page Title="Verify Attestation Form :: Mazagon Dock Shipbuilders Limited" Language="C#" MasterPageFile="~/MDLJobPortal/control/Admin.master" AutoEventWireup="true" CodeFile="verify_attestation_form.aspx.cs" Inherits="MDLJobPortal2016_control_verify_attestation_form" %>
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
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div class="title-grid">
        सत्यापन फॉर्म को सत्यापित करें / Verify Attestation Form
        <asp:Label ID="lbl_title" runat="server"></asp:Label>
    </div>
    <div class="content-grid" align="center">
        <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
        <br />
    </div>
    <div class="content-grid accordian-wrapper master-pages">
        <h2 data-id="basic-info" class="accordian-heading">सत्यापन फॉर्म को सत्यापित करें / Verify Attestation Form</h2>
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
                    <td colspan="2">&nbsp;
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
                        <asp:Button ID="btn_AttestationForm_Verify" runat="server" class="button" Text="अनुमोदन / Approve"
                            OnClick="btn_AttestationForm_Verify_Click" Visible="false"/>&nbsp;
                         <asp:Button ID="btn_Reject" runat="server" class="button" Text="अस्वीकार / Reject"
                             OnClick="btn_Reject_Click" Visible="false" />
                    </td>

                    <td>Search By Categary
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
                        <asp:LinkButton ID="lbtn_download_excel" runat="server" OnClick="lbtn_download_excel_Click"><strong>डाउनलोड / Download to XLS</strong></asp:LinkButton>
                    </td>

                </tr>
            </table>
            <table width="100%">
                <tr>
                    <td>
                        <asp:GridView ID="gvShortlisted_list" runat="server" Width="100%" border="1" CssClass="table-list colored-table"
                            AutoGenerateColumns="False" AlternatingRowStyle-CssClass="odd" OnRowDataBound="gvShortlisted_list_RowDataBound">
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
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        <asp:CheckBox ID="chkAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="selectchk" runat="server" />
                                        <asp:Label ID="lblApplicantID" Text='<%# Eval("Applicant_Id")%>' runat="server" Visible="false"></asp:Label>
                                        <asp:Label ID="lblregid" Text='<%# Eval("reg_Id")%>' runat="server" Visible="false"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="2%" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="#">
                                    <ItemTemplate>
                                        <%# Container.DataItemIndex + 1 %>
                                        <asp:Label ID="lblid" runat="server" Text='<%# Eval("id")%>' Visible="false"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="3%" />
                                    <ItemStyle HorizontalAlign="Center" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="नाम / पंजीकरण संख्या | Name / Registration No.">
                                    <ItemTemplate>
                                        <asp:Label ID="lblIsExecutive" runat="server" Visible="false" Text='<%# Eval("IsExecutive")%>'></asp:Label>
                                        <a id="hrefFile" runat="server" target="_blank">
                                            <asp:Label ID="lbl_full_name" runat="server" Text='<%#Eval("salutation")+ " " + Eval("first_name")+" " + Eval("middle_name")+" "+Eval("last_name") %>'
                                                CommandName="View" CommandArgument='<%# Eval("reg_Id")%>'></asp:Label>
                                        </a>/<br />
                                        <asp:Label ID="lbl_job_reg_no" runat="server" Text='<%#Eval("Job_reg_No") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="20%" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="श्रेणी / Category">
                                    <ItemTemplate>
                                        <asp:Label ID="lblCategory" runat="server" Text='<%#Eval("Category") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="लिंग / Gender">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_gender" runat="server" Text='<%#Eval("gender") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="सत्यापन फॉर्म देखें / View Attestation Form">
                                    <ItemTemplate>
                                        <asp:Label ID="lbluserAttestation_File_Name" runat="server" Text='<%#Eval("userAttestation_File_Name") %>' Visible="false"></asp:Label>

                                        <a id="href_AttestationForm" runat="server" target="_blank" visible="false">View</a>

                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="सत्यापन फॉर्म अपलोड की तिथि / Attestation Form Upload date">
                                    <ItemTemplate>
                                        <asp:Label ID="lblUserAttestation_UploadDate" runat="server" Text='<%#Eval("UserAttestation_UploadDate") %>' Visible="true"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="सत्यापन स्थिति / Verify Status" Visible="false">
                                    <ItemTemplate>
                                        <asp:Label ID="lblUserAttestation_Verify_Status" runat="server" Text='<%#Eval("UserAttestation_Verify_Status") %>' Visible="true"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="15%" />
                                </asp:TemplateField>
                            </Columns>
                            <AlternatingRowStyle CssClass="odd" />
                        </asp:GridView>
                    </td>
                </tr>
            </table>
        </div>
    </div>
</asp:Content>



