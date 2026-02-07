<%@ Page Title="" Language="C#" MasterPageFile="~/EmployeePortal/Control/Admin.master" AutoEventWireup="true" CodeFile="Employee_List.aspx.cs" Inherits="EmployeePortal_Control_Employee_List" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <cc1:ToolkitScriptManager ID="ScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <script type="text/javascript" src="../../js/Validation/Validation.js"></script>
    <script language="javascript" type="text/javascript">
        function SelectAllCheckboxes(spanChk) {
            // Added as ASPX uses SPAN for checkbox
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

        function pageLoad() {
            var dob = $('#<%=txt_DateOfBirth.ClientID %>');
            $(dob).datepicker({
                changeMonth: true,
                dateFormat: 'dd/mm/yy',
                changeYear: true,
                yearRange: '1940:2050'
            });
        }
    </script>
    <div id="div_All" runat="server" visible="true">
        <div class="title-grid">
            Employee List
        </div>
        <div class="content-grid accordian-wrapper master-pages">
            <div align="center">
                <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
                <br />
                <asp:Label Font-Bold="true" ID="lbl_count" runat="server" Visible="false"></asp:Label>
            </div>
            <h2 data-id="basic-info" class="accordian-heading">List</h2>
            <div class="accordian-content" id="datetails" runat="server">
                <div>
                    <table class="tabelwrap">
                        <tr>
                            <td><strong>Employee ID</strong> </td>
                            <td><strong>Date of Birth</strong> </td>
                            <td><strong>Email ID</strong> </td>
                            <td><strong>Mobile Number</strong> </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:TextBox autocomplete="off" MaxLength="10" onkeypress="validateKeypressAllNumber();" ID="txt_EmployeeID" runat="server" placeholder="Employee ID"></asp:TextBox>
                            </td>
                            <td>
                                <asp:TextBox autocomplete="off" ID="txt_DateOfBirth" onkeypress="return false;" MaxLength="16" runat="server" placeholder="Date of Retirement"></asp:TextBox>
                            </td>
                            <td>
                                <asp:TextBox autocomplete="off" ID="txt_EmailId" MaxLength="64" onkeypress="validateKeypressemail();" runat="server" placeholder="Email ID"></asp:TextBox>
                            </td>
                            <td>
                                <asp:TextBox autocomplete="off" ID="txt_MobileNo" MaxLength="10" onkeypress="validateKeypressAllNumber();" runat="server" placeholder="Mobile No"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td><strong>First Name</strong> </td>
                            <td><strong>Middle Name</strong> </td>
                            <td><strong>Last Name</strong> </td>
                            <td></td>
                        </tr>

                        <tr>
                            <td>
                                <asp:TextBox autocomplete="off" ID="txt_FirstName" onkeypress="validateKeypressAlpha();" MaxLength="30" runat="server" placeholder="First Name"></asp:TextBox>
                            </td>
                            <td>
                                <asp:TextBox autocomplete="off" ID="txt_MiddleName" onkeypress="validateKeypressAlpha();" MaxLength="30" runat="server" placeholder="Middle Name"></asp:TextBox>
                            </td>
                            <td>
                                <asp:TextBox autocomplete="off" ID="txt_LastName" onkeypress="validateKeypressAlpha();" MaxLength="30" runat="server" placeholder="Last Name"></asp:TextBox>
                            </td>
                            <td>
                                <asp:Button ID="btn_search" runat="server" CausesValidation="false" class="button-sub marTop0"
                                    Text="Search" OnClick="btn_search_Click" /></td>
                        </tr>
                    </table>
                </div>
                <hr style="color: gray; border: solid;" />
                <div>
                    <asp:Button ID="btn_approve" runat="server" CausesValidation="false" class="button-sub marTop0"
                        Text="Approve" OnClick="btn_approve_Click" />
                    &nbsp;
                    <asp:Button ID="btn_block" runat="server" CausesValidation="false" class="button-sub marTop0"
                        Text="Block" OnClick="btn_block_Click" />
                    &nbsp;   
                    <asp:Button ID="btn_delete" runat="server" CausesValidation="false" class="button-sub marTop0" OnClientClick="return confirm('Are you sure to delete this record?')"
                        Text="Delete" OnClick="btn_delete_Click" />
                    &nbsp;  
                    
                    <div style="float: right;">
                        <span class="download">
                            <asp:LinkButton ID="lbtn_download_excel" runat="server" OnClick="lbtn_download_excel_Click"><strong>Download to XLS</strong></asp:LinkButton></span>
                    </div>
                </div>

                <br />
                <asp:GridView ID="gd_job_details_list" runat="server" Width="100%" border="1" CssClass="table-list" PageSize="100"
                    AutoGenerateColumns="False" AlternatingRowStyle-CssClass="odd" OnRowCommand="gd_job_details_list_RowCommand"
                    OnRowDataBound="gd_job_details_list_RowDataBound">
                    <EmptyDataTemplate>
                        <label>No Record Found</label>
                    </EmptyDataTemplate>
                    <Columns>
                        <asp:TemplateField>
                            <HeaderTemplate>
                                <asp:CheckBox ID="chkAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="chk" runat="server" />
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="2%" />
                            <ItemStyle HorizontalAlign="Center" Width="2%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Sr.No">
                            <ItemTemplate>
                                <asp:Label ID="lbl_Sr_No" runat="server" Text='<%# Eval("Sr_No")%>' Visible="true"></asp:Label>
                                <asp:Label ID="lblreg_Id" runat="server" Text='<%# Eval("Id")%>' Visible="false"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="2%" />
                            <ItemStyle HorizontalAlign="Center" Width="2%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Employee ID">
                            <ItemTemplate>
                                <asp:Label ID="lblEmployee_Id" runat="server" Text='<%#Eval("Emp_PNO")%>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Left" Width="10%" />
                            <ItemStyle HorizontalAlign="Left" Width="10%" />
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Name">
                            <ItemTemplate>
                                <asp:Label ID="lblFullName" runat="server" Text='<%#Eval("Full_Name")%>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Left" Width="15%" />
                            <ItemStyle HorizontalAlign="Left" Width="15%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Email ID">
                            <ItemTemplate>
                                <asp:Label ID="lblEmailID" runat="server" Text='<%#Eval("Emp_EmailID")%>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Left" Width="15%" />
                            <ItemStyle HorizontalAlign="Left" Width="15%" />
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Mobile No">
                            <ItemTemplate>
                                <asp:Label ID="lblMobileNo" runat="server" Text='<%#Eval("Emp_Mobile_no")%>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="10%" />
                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Date Of Birth">
                            <ItemTemplate>
                                <asp:Label ID="lblDateOfRetirement" runat="server" Text='<%#Eval("Emp_DOB")%>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="10%" />
                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Status">
                            <ItemTemplate>
                                <asp:Label ID="lbl_status" runat="server" Text='<%#Eval("Emp_Status") %>' Style="cursor: none;"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Left" Width="7%" />
                            <ItemStyle HorizontalAlign="Left" Width="7%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="View Details">
                            <ItemTemplate>
                                <asp:LinkButton ID="lbtn_View" runat="server" CommandArgument='<%# Eval("Id")%>'
                                    CommandName="View"> View / Edit</asp:LinkButton>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Left" Width="7%" />
                            <ItemStyle HorizontalAlign="Left" Width="7%" />
                        </asp:TemplateField>
                    </Columns>
                    <AlternatingRowStyle CssClass="odd" />
                </asp:GridView>
                <table width="100%" border="0" cellspacing="0" cellpadding="0">
                    <tr>
                        <td align="left" valign="top" width="60%">
                            <asp:Button ID="btn_approve1" runat="server" CausesValidation="false" class="button-sub marBot0" Visible="false"
                                Text="Approve" OnClick="btn_approve_Click" />
                            &nbsp;
                                <asp:Button ID="btn_block1" runat="server" CausesValidation="false" class="button-sub marBot0" Visible="false"
                                    Text="Block" OnClick="btn_block_Click" />
                            &nbsp;
                                <asp:Button ID="btn_delete1" runat="server" CausesValidation="false" class="button-sub marBot0" Visible="false" OnClientClick="return confirm('Are you sure to delete this record?')"
                                    Text="Approve Update Request" OnClick="btn_delete_Click" />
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
        </div>
    </div>
    <style>
        tr[name='request'] td {
            background: #f5ff00 !important;
        }

        .tabelwrap td {
            padding: 0px 40px 5px 0px;
        }
    </style>
</asp:Content>

