<%@ Page Title="" Language="C#" MasterPageFile="~/EmployeePortal/Control/Admin.master" AutoEventWireup="true" CodeFile="MyDocuments_Add.aspx.cs" Inherits="EmployeePortal_Control_MyDocuments_Add" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <cc1:ToolkitScriptManager ID="ScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <div id="div_All" runat="server" visible="true">
        <div class="title-grid">
            Document Upload
        </div>
        <div class="content-grid accordian-wrapper master-pages">
            <div align="center">
                <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
                <br />
                <asp:Label Font-Bold="true" ID="lbl_count" runat="server" Visible="false"></asp:Label>
            </div>
            <h2 data-id="basic-info" class="accordian-heading">Add</h2>
            <div class="accordian-content" id="datetails" runat="server">
                <div>
                    <table class="tabelwrap">
                        <tr>
                            <td><strong>Select Year</strong> </td>  
                            <td><strong>Select Document Type <span class="star">*</span></strong></td>
                            <td><strong>Select Files <span class="star">*</span></strong> </td>
                            <td></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:DropDownList ID="ddlYearList" runat="server">
                                </asp:DropDownList>
                            </td>    
                             <td>
                                <asp:DropDownList ID="ddltype" runat="server">
                                    <asp:ListItem Value="0" Text="Select"></asp:ListItem>
                                    <asp:ListItem Value="1" Text="Confirmation Letter"></asp:ListItem>
                                    <asp:ListItem Value="2" Text="Increment Letter"></asp:ListItem>
                                    <asp:ListItem Value="3" Text="Payrevision Letter"></asp:ListItem>
                                </asp:DropDownList>
                                 <asp:RequiredFieldValidator ID="rfv_type" runat="server" InitialValue="0" ControlToValidate="ddltype" ErrorMessage="Select Document Type." Display="Dynamic" ValidationGroup="PayslipSubmit" ></asp:RequiredFieldValidator>
                            </td>
                            <td>
                                <asp:FileUpload ID="fu_UploadFile" runat="server" class="file" AllowMultiple="true" />
                                <span style="color: #7a0a0a">Only PDF File allowed.</span>
                                <asp:RequiredFieldValidator ID="rfvUploadFile" runat="server" ControlToValidate="fu_UploadFile" ValidationGroup="PayslipSubmit" ErrorMessage="Select File">*</asp:RequiredFieldValidator>
                            </td>
                            <td>
                                <asp:Button ID="btn_upload" runat="server" class="button-sub marTop0" Text="अपलोड करा / Upload" OnClick="btn_upload_Click" ValidationGroup="PayslipSubmit" />
                                <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True" ValidationGroup="PayslipSubmit" ShowSummary="false" HeaderText="Please fill data in correct format" />
                            </td>
                        </tr>
                    </table>
                </div>
                <hr style="color: gray; border: solid;" />
                <br />
                <asp:GridView ID="gd_documents_Uploaded_details_list" runat="server" Width="100%" border="1" CssClass="table-list" PageSize="100"
                    AutoGenerateColumns="False" AlternatingRowStyle-CssClass="odd">
                    <EmptyDataTemplate>
                        <label>No Record Found</label>
                    </EmptyDataTemplate>
                    <Columns>
                        <asp:TemplateField HeaderText="Sr.No">
                            <ItemTemplate>
                                <asp:Label ID="lbl_Sr_No" runat="server" Text='<%# Eval("Sr_No")%>' Visible="true"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="2%" />
                            <ItemStyle HorizontalAlign="Center" Width="2%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Emp. Payslip No.">
                            <ItemTemplate>
                                <asp:Label ID="lblEmp_PNO" runat="server" Text='<%#Eval("Emp_PNO")%>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Left" Width="10%" />
                            <ItemStyle HorizontalAlign="Left" Width="10%" />
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="File Name">
                            <ItemTemplate>
                                <asp:Label ID="lblPayslip_File_Name" runat="server" Text='<%#Eval("File_Name")%>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Left" Width="15%" />
                            <ItemStyle HorizontalAlign="Left" Width="15%" />
                        </asp:TemplateField>                       

                        <asp:TemplateField HeaderText="Year">
                            <ItemTemplate>
                                <asp:Label ID="lblYear" runat="server" Text='<%#Eval("Year")%>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="10%" />
                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Error Message">
                            <ItemTemplate>
                                <asp:Label ID="lblMessage" runat="server" Text='<%#Eval("Message")%>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Left" Width="10%" />
                            <ItemStyle HorizontalAlign="Left" Width="10%" />
                        </asp:TemplateField>
                    </Columns>
                    <AlternatingRowStyle CssClass="odd" />
                </asp:GridView>

                <table width="100%" border="0" cellspacing="0" cellpadding="0">
                    <tr>
                        <td align="right" valign="middle">
                            <div class="table_pagination" id="div_pagination" runat="server" visible="false">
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
                                                OnItemDataBound="dlPaging_ItemDataBound" Visible="false">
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
</asp:Content>

