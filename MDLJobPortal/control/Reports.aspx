<%@ Page Title="" Language="C#" MasterPageFile="~/MDLJobPortal/control/Admin.master" AutoEventWireup="true" CodeFile="Reports.aspx.cs" Inherits="MDLJobPortal_control_Reports" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <link href="../css/ui-lightness/jquery-ui-1.8.19.custom.css" rel="stylesheet" type="text/css" />
    <script src="../js/jquery-ui-1.8.19.custom.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        function pageLoad() {
            var cal = $('#<%= txtFrom_date.ClientID %>');
            $(cal).datepicker({
                changeMonth: true,
                dateFormat: 'dd/mm/yy',
                changeYear: true,
                yearRange: '1960:2050'
            });
            var cal = $('#<%= txtTo_date.ClientID %>');
            $(cal).datepicker({
                changeMonth: true,
                dateFormat: 'dd/mm/yy',
                changeYear: true,
                yearRange: '1960:2050'
            });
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

        .auto-style1 {
            width: 429px;
        }

        .auto-style2 {
            width: 411px;
        }

        .auto-style3 {
            width: 358px;
        }
    </style>
    <%--<script type="text/javascript">
        function validateComment() {
            var y = document.getElementById('<%=rbYes.ClientID%>');
            var n = document.getElementById('<%=rbNo.ClientID%>');
            if (y.checked == false && n.checked == false) {

                alert("Select Accept and Reject Status");
                return false;
            }
            return true;
        }
    </script>--%>
    <div id="main-content">
        <div id="main-content-inner">
            <div class="title-grid">
                रिपोर्ट / Reports
            </div>
            <div class="content-grid" align="center">
                <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
            </div>
            <div>
                <div class="content-grid accordian-wrapper master-pages">
                    <h2 data-id="basic-info" class="accordian-heading">रिपोर्ट / Reports</h2>
                    <div class="accordian-content" id="div_reports" runat="server">
                        <table width="100%">
                            <tr>
                                <td valign="top" class="auto-style3">
                                    <strong>रिपोर्ट का प्रकार: / Report Type:<span class="star">*</span></strong><br />
                                </td>
                                <td class="auto-style2">
                                    <asp:DropDownList ID="ddl_Reports" runat="server" Width="85%" Style="height: auto; padding: 4px;"
                                        AutoPostBack="true" OnSelectedIndexChanged="ddl_Reports_SelectedIndexChanged">
                                        <asp:ListItem Value="0" Text="Select" runat="server"></asp:ListItem>
                                        <asp:ListItem Value="1" Text="No.Of Advertisement-Post wise/Discipline wise" runat="server"></asp:ListItem>
                                        <asp:ListItem Value="2" Text="Shortlisted Candidate for Written Test" runat="server"></asp:ListItem>
                                        <asp:ListItem Value="3" Text="Rejected Candidate for Written Test" runat="server"></asp:ListItem>
                                        <asp:ListItem Value="4" Text="Shortlisted Candidate For Personal Interview" runat="server"></asp:ListItem>
                                        <asp:ListItem Value="5" Text="Rejected Candidate For Personal Interview" runat="server"></asp:ListItem>
                                        <asp:ListItem Value="6" Text="Reported for Medical" runat="server"></asp:ListItem>
                                        <asp:ListItem Value="7" Text="Not reported for Medical" runat="server"></asp:ListItem>
                                        <asp:ListItem Value="8" Text="Joined" runat="server"></asp:ListItem>
                                        <asp:ListItem Value="9" Text="Not Joined" runat="server"></asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfv_ddlReports" ControlToValidate="ddl_Reports" ValidationGroup="submit"
                                        InitialValue="0" runat="server" ErrorMessage="Please select Report type" Display="Dynamic">*</asp:RequiredFieldValidator>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">&nbsp;</td>
                            </tr>
                            <tr>
                                <td valign="top" class="auto-style3">
                                    <strong>श्रेणी / Category: <span class="star">*</span></strong>
                                </td>
                                <td class="auto-style2">
                                    <asp:DropDownList ID="ddl_category" runat="server" Width="85%" Style="height: auto; padding: 4px;"
                                        AutoPostBack="True" OnSelectedIndexChanged="ddl_category_SelectedIndexChanged">
                                        <asp:ListItem Value="0" Text="Select"></asp:ListItem>
                                        <asp:ListItem Value="Y" Text="Executive"></asp:ListItem>
                                        <asp:ListItem Value="N" Text="NonExecutive"></asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rfvddl_Category" ControlToValidate="ddl_category" ValidationGroup="submit"
                                        InitialValue="0" runat="server" ErrorMessage="Please select Categary" Display="Dynamic">*</asp:RequiredFieldValidator>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">&nbsp;</td>
                            </tr>
                            <tr id="tr_joblist" runat="server" visible="true">
                                <td valign="top" class="auto-style3">
                                    <strong>जॉब सूची / Job List : <span id="span_job" runat="server" class="star">*</span></strong>
                                </td>
                                <td class="auto-style2">
                                    <asp:DropDownList ID="ddlJobList" runat="server" Width="85%" Style="height: auto; padding: 4px;">
                                    </asp:DropDownList>
                                    <asp:RequiredFieldValidator ID="rqfv_ddlJobList" ControlToValidate="ddlJobList" ValidationGroup="submit"
                                        InitialValue="0" runat="server" ErrorMessage="Please select Job" Display="Dynamic" Enabled="true">*</asp:RequiredFieldValidator>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">&nbsp;</td>
                            </tr>
                            <tr style="display: none">
                                <td valign="top" class="auto-style3">
                                    <strong>विज्ञापन संदर्भ संख्या / Advertisement Reference No :</strong><br />
                                    <br />
                                    <asp:TextBox ID="txtAdvertiseNo" runat="server" Width="85%" placeholder="Advertisement Reference No" Style="padding: 4px;"></asp:TextBox>
                                </td>
                                <%--<td valign="top" class="auto-style3">
                                    <strong>नौकरी का नाम / Job Title :</strong><br />
                                    <br />
                                    <asp:TextBox ID="TextBox1" runat="server" Width="85%" placeholder="Job Title" Style="padding: 4px;"></asp:TextBox>
                                </td>--%>
                                <td valign="top" class="auto-style1">
                                    <strong>नौकरी पंजीकरण संख्या / Job Registration Number :</strong>
                                    <br />
                                    <br />
                                    <asp:TextBox ID="txt_job_reg_no" runat="server" Width="85%" placeholder="Job Registration Number" Style="padding: 4px;"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">&nbsp;</td>
                            </tr>
                            <tr>
                                <td valign="top" class="auto-style2">
                                    <strong>जाति-श्रेणी के अनुसार फ़िल्टर / Filter By Caste-Category:</strong><br />
                                    <br />
                                    <asp:DropDownList ID="ddl_castecategory" runat="server" Width="85%" Style="padding: 4px;">
                                        <asp:ListItem Value="Select" Text="Select"></asp:ListItem>
                                        <asp:ListItem Value="General" Text="General"></asp:ListItem>
                                        <asp:ListItem Value="OBC" Text="OBC"></asp:ListItem>
                                        <asp:ListItem Value="SC" Text="SC"></asp:ListItem>
                                        <asp:ListItem Value="ST" Text="ST"></asp:ListItem>
                                        <asp:ListItem Value="EWS" Text="EWS"></asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                                <td valign="top" class="auto-style3">
                                    <strong>तिथि से / From Date:</strong><br />
                                    <br />
                                    <asp:TextBox ID="txtFrom_date" runat="server" Width="85%" placeholder="From Date"></asp:TextBox>
                                    <br />
                                    <span class="smltxt">(DD/MM/YYYY)</span>
                                </td>
                                <td valign="top" class="auto-style2">
                                    <strong>तिथि तक / To Date: </strong>
                                    <br />
                                    <br />
                                    <asp:TextBox ID="txtTo_date" runat="server" Width="85%" placeholder="To Date"></asp:TextBox>
                                    <br />
                                    <span class="smltxt">(DD/MM/YYYY)</span>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">&nbsp;</td>
                            </tr>
                            <tr>
                                <td colspan="4" align="center">
                                    <asp:Button ID="btn_submit" runat="server" class="button" Text="डाउनलोड / Download to XLS" ValidationGroup="submit"
                                        OnClick="btn_submit_Click" />
                                </td>
                            </tr>
                            <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                                ValidationGroup="search" ShowSummary="false" HeaderText="Please fill data in correct format" />
                        </table>
                    </div>
                    <div class="clear">
                    </div>
                    <%--<asp:GridView ID="gd_job_applicant_list" runat="server" Width="100%" border="1" CssClass="table-list colored-table"
                        PageSize="20" AutoGenerateColumns="False" OnRowDataBound="gd_job_applicant_list_RowDataBound"
                        AllowPaging="true">
                        <PagerSettings Mode="NumericFirstLast" Position="TopAndBottom" PageButtonCount="5" />
                        <PagerStyle BackColor="LightBlue" HorizontalAlign="Right" />
                        <Columns>
                            <asp:TemplateField HeaderText="Sr.No">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_Sr_No" Text='<%# Eval("Sr_No")%>' runat="server"></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="2%" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Reg_No">
                                <ItemTemplate>
                                    <asp:Label ID="lblReg_No" runat="server" Text='<%# Eval("reg_Id")%>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="24%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Unique Reg No">
                                <ItemTemplate>
                                    <asp:Label ID="lblReg_No" runat="server" Text='<%# Eval("Unique_reg_Id")%>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="24%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Job Reg No">
                                <ItemTemplate>
                                    <asp:Label ID="lblJobReg_No" runat="server" Text='<%# Eval("Job_reg_No")%>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="24%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Job title">
                                <ItemTemplate>
                                    <asp:Label ID="lblJob_title" runat="server" Text='<%# Eval("Job_title")%>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="24%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Candidate Full Name">
                                <ItemTemplate>
                                    <asp:Label ID="lblfullName" runat="server" Text='<%# Eval("")%>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="24%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Date of Birth">
                                <ItemTemplate>
                                    <asp:Label ID="lblDob" runat="server" Text='<%# Eval("date_of_birth")%>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="24%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Age">
                                <ItemTemplate>
                                    <asp:Label ID="lblAge" runat="server" Text='<%# Eval("Age_As_On")%>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="24%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Email">
                                <ItemTemplate>
                                    <asp:Label ID="lblEmail" runat="server" Text='<%# Eval("primary_email")%>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="24%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Alternate Email Id">
                                <ItemTemplate>
                                    <asp:Label ID="lblAltEmail" runat="server" Text='<%# Eval("alternate_email")%>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="24%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Mobile No">
                                <ItemTemplate>
                                    <asp:Label ID="lblMobile" runat="server" Text='<%# Eval("mobile_no")%>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="24%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Alternate Mobile No">
                                <ItemTemplate>
                                    <asp:Label ID="lblAltMobile" runat="server" Text='<%# Eval("Job_title")%>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="24%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Gender">
                                <ItemTemplate>
                                    <asp:Label ID="lblGender" runat="server" Text='<%# Eval("gender")%>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="24%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Marital Status">
                                <ItemTemplate>
                                    <asp:Label ID="lblMarital_Status" runat="server" Text='<%# Eval("Marital_Status")%>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="24%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Category">
                                <ItemTemplate>
                                    <asp:Label ID="lblCategory" runat="server" Text='<%# Eval("Category")%>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="24%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Physical Disability">
                                <ItemTemplate>
                                    <asp:Label ID="lblPhysDisability" runat="server" Text='<%# Eval("Person_With_Disability")%>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="24%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Disability Type">
                                <ItemTemplate>
                                    <asp:Label ID="lblDisability_Type" runat="server" Text='<%# Eval("Disability_Type")%>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="24%" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="% Disability">
                                <ItemTemplate>
                                    <asp:Label ID="lblDisability_Percentage" runat="server" Text='<%# Eval("Disability_Percentage")%>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" Width="24%" />
                            </asp:TemplateField>
                        </Columns>
                        <AlternatingRowStyle CssClass="odd" />
                    </asp:GridView>--%>
                </div>
            </div>
            <asp:HiddenField ID="hfISExecutive" runat="server" />
        </div>
    </div>
</asp:Content>

