<%@ Page Title="" Language="C#" MasterPageFile="~/EmployeePortal/Control/Admin.master" AutoEventWireup="true" CodeFile="PensionDetails_List.aspx.cs" Inherits="EmployeePortal_Control_PensionDetails_List" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <script type="text/javascript" src="../../js/Validation/Validation.js"></script>
    <cc1:ToolkitScriptManager ID="ScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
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
                    //elm[i].click();

                    if (elm[i].checked != xState)
                        elm[i].click();
                    //elm[i].checked=xState;
                }
        }       
    </script>
    <div id="div_All" runat="server" visible="true">
        <div class="title-grid">
            Pension Details List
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
                            <td> <strong>Employee ID</strong> </td>
                            <td><strong>Agency</strong> </td>
                             <td><strong>Policy No.</strong> </td>       
                            <td></td>
                        <tr>
                            <td>
                                <asp:TextBox ID="txt_EmployeeID" runat="server" placeholder="Employee ID"></asp:TextBox>
                            </td>
                            <td>
                                <asp:DropDownList ID="ddl_Agency" runat="server" style="width: 170px;height: 30px;"></asp:DropDownList>
                            </td>
                              <td>
                                <asp:TextBox ID="txtPolicy" maxlength="20" onkeypress="validateKeypressAllNumber()" runat="server" placeholder="Policy Number"></asp:TextBox>
                            </td>  
                            <td> <asp:Button ID="btn_search" runat="server" CausesValidation="false" class="button-sub marTop0"
                        Text="Search" OnClick="btn_search_Click" /></td>
                        </tr>
                    </table>
                  <%--  <asp:TextBox ID="txt_search" runat="server" CssClass="width300" placeholder="Enter Employee Id and Search..." Visible="false"></asp:TextBox>--%>
                </div>
                <hr style="color:gray;border:solid;" />
                <div>
                    <asp:Button ID="btn_delete" runat="server" CausesValidation="false" class="button-sub marTop0"
                        Text="Delete" OnClick="btn_delete_Click" />
                    &nbsp;  
                    
                    <div style="float: right;">
                           
                        </div>
                </div>
                
                <br />
                <asp:GridView ID="gd_pensiondetails" runat="server" Width="100%" border="1" CssClass="table-list" PageSize="100"
                    AutoGenerateColumns="False" AlternatingRowStyle-CssClass="odd" OnRowCommand="gd_pensiondetails_RowCommand">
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
                            <HeaderStyle HorizontalAlign="Center" Width="10%" />
                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Agency">
                            <ItemTemplate>
                                <asp:Label ID="lblAgency" runat="server" Text='<%#Eval("Agency_name")%>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="15%" />
                            <ItemStyle HorizontalAlign="Center" Width="15%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Policy No">
                            <ItemTemplate>
                                <asp:Label ID="lblpolicy" runat="server" Text='<%#Eval("Policy_number")%>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="15%" />
                            <ItemStyle HorizontalAlign="Center" Width="15%" />
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Custromer Id">
                            <ItemTemplate>
                                <asp:Label ID="lblCustromerId" runat="server" Text='<%#Eval("CustromerId")%>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="15%" />
                            <ItemStyle HorizontalAlign="Center" Width="15%" />
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Opening Balance">
                            <ItemTemplate>
                                <asp:Label ID="lblOpeningBalance" runat="server" Text='<%#Eval("OpeningBalance")%>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="15%" />
                            <ItemStyle HorizontalAlign="Center" Width="15%" />
                        </asp:TemplateField>
                        
                        <asp:TemplateField HeaderText="Closing Balance">
                            <ItemTemplate>
                                <asp:Label ID="lblClosingBalance" runat="server" Text='<%#Eval("ClosingBalance") %>' Style="cursor: none;"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Left" Width="15%" />
                            <ItemStyle HorizontalAlign="Left" Width="15%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="View Details">
                            <ItemTemplate>
                                <asp:LinkButton ID="lbtn_View" runat="server" CommandArgument='<%# Eval("Id")%>'
                                    CommandName="View"> View / Edit</asp:LinkButton>                                
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Left" Width="8%" />
                            <ItemStyle HorizontalAlign="Left" Width="8%" />
                            </asp:TemplateField>
                    </Columns>
                    <AlternatingRowStyle CssClass="odd" />
                </asp:GridView>
                <table width="100%" border="0" cellspacing="0" cellpadding="0">
                    <tr>
                        <td align="left" valign="top" width="60%">                            
                                <asp:Button ID="btn_delete1" runat="server" CausesValidation="false" class="button-sub marBot0" 
                                   Visible="false" Text="Delete" OnClick="btn_delete_Click" />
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

