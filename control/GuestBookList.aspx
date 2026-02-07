<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/control/Admin.master" CodeFile="GuestBookList.aspx.cs" Inherits="control_GuestBookList" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
        <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div class="aboutSection">
        <div class="container_16">

            <div id="horizontalTab">
                <div class="titlePage">
                    <h2>Review GuestBook
                    </h2>
                    <div class="clear"></div>
                    <table width="100%" border="0" align="center" cellpadding="0" cellspacing="0">
                        <tr>
                            <td width="15%" align="left" valign="top">From Date:
                        <asp:TextBox ID="txtFromDate" MaxLength="32" autocomplete="off" CssClass="inputbox small" runat="server"></asp:TextBox>
                                  <cc1:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtFromDate"
                            Format="dd/MM/yyyy">
                        </cc1:CalendarExtender>
                            </td>
                            <td width="15%" align="left" valign="top">To Date:
                        <asp:TextBox ID="txtToDate" MaxLength="32" autocomplete="off" CssClass="inputbox small" runat="server"></asp:TextBox>
                                  <cc1:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtToDate"
                            Format="dd/MM/yyyy">
                        </cc1:CalendarExtender>
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td width="20%" align="left" valign="top">Search In:
                        <asp:DropDownList ID="ddl_SearchIn" CssClass="select small" runat="server"> 
                            <asp:ListItem Value="0" Selected="True">Select</asp:ListItem>
                            <asp:ListItem Value="1">Guest Name</asp:ListItem>
                            <asp:ListItem Value="2">Guest Designation</asp:ListItem>
                            <asp:ListItem Value="3">Guest Organization</asp:ListItem>
                            <asp:ListItem Value="4">Guest EmailID</asp:ListItem>
                            <%--<asp:ListItem Value="8">Approve</asp:ListItem>--%>
                            <%--<asp:ListItem Value="9">Block</asp:ListItem>--%>
                        </asp:DropDownList>


                            </td>
                            <td width="12%" align="left" valign="top">Keyword:
                        <asp:TextBox ID="reg_txt_search"  autocomplete="off" runat="server" CssClass="inputbox small" MaxLength="250"></asp:TextBox>
                            </td>
                            <td width="12%" align="center" valign="bottom" class="submit thsubtkppr">
                                 
                                <asp:Button ID="reg_search_go" runat="server" Text="Search" 
                                    OnClick="reg_search_go_Click"></asp:Button>
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                            <td>&nbsp;</td>
                            <td>&nbsp;</td>
                        </tr>
                    </table>
                </div>
                <div class="valid_box" runat="server" id="success" visible="false">
                    <asp:Label ID="lbl_success" runat="server"></asp:Label>
                </div>
                <div class="error_box" runat="server" id="error" visible="false">
                    <asp:Label ID="lbl_error" runat="server"></asp:Label>
                </div>
                <div class="container">
                    <fieldset runat="server" id="fieldset_gddetails" style="width: 100%">
                        <asp:HiddenField ID="hdnfieldArch" runat="server" />
                        <div class="tablewrap">
                            <asp:GridView ID="gvGuestBookList" runat="server" CellPadding="0"
                                CellSpacing="0" class="classic-table" AutoGenerateColumns="False">
                                <Columns>

                                    <asp:TemplateField HeaderText="#">
                                        <HeaderStyle />
                                        <ItemStyle />
                                        <ItemTemplate>
                                            <asp:Label ID="lblSrNo" Text='<%# Eval("Sr_No") %>' runat="server"></asp:Label>
                                            <asp:Label ID="lblGuest_ID" Visible="false" Text='<%# Eval("Guest_ID") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Guest Name">
                                        <ItemTemplate>
                                            <asp:Label ID="lblGuest_Name" Text='<%# Eval("Guest_Name") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Guest Designation">
                                        <ItemTemplate>
                                            <asp:Label ID="lblGuest_Designation" Text='<%# Eval("Guest_Designation") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Guest Organization">
                                        <ItemTemplate>
                                            <asp:Label ID="lblGuest_Organization" Text='<%# Eval("Guest_Organization") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle />
                                    </asp:TemplateField>

                                    <asp:TemplateField HeaderText="Guest EmailID">
                                        <ItemTemplate>
                                            <asp:Label ID="lblGuest_EmailID" Text='<%# Eval("Guest_EmailID") %>' runat="server"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle />
                                    </asp:TemplateField>

                                    <%--   <asp:TemplateField HeaderText="Form">
                                        <ItemTemplate>
                                         <a id="hrefForm" runat="server">Feedback Form</a>
                                        </ItemTemplate>
                                        <HeaderStyle />
                                    </asp:TemplateField>--%>

                                    <asp:TemplateField HeaderText="Form">
                                        <ItemTemplate>
                                            <asp:Button ID="btnForm" runat="server" Text="Feedback Form" OnClick="btnForm_Click" CommandArgument='<%#Eval("Guest_ID") %>' />
                                        </ItemTemplate>
                                        <HeaderStyle />
                                    </asp:TemplateField>
                                </Columns>
                                <EmptyDataTemplate>
                                    Record Not Found
                                </EmptyDataTemplate>
                            </asp:GridView>
                        </div>
                        <div class="table_pagination" runat="server" id="pagging">
                            <asp:LinkButton ID="lbtnFirst" CssClass="pagging" runat="server" CausesValidation="false"
                                OnClick="lbtnFirst_Click">&lt;&lt;</asp:LinkButton>
                            <asp:LinkButton ID="lbtnPrevious" CssClass="pagging" runat="server" CausesValidation="false"
                                OnClick="lbtnPrevious_Click"> &lt; </asp:LinkButton>
                            <asp:DataList ID="dlPaging" runat="server" RepeatDirection="Horizontal" OnItemCommand="dlPaging_ItemCommand"
                                RepeatLayout="Flow" OnItemDataBound="dlPaging_ItemDataBound">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lnkbtnPaging" runat="server" CommandArgument='<%# Eval("PageIndex") %>'
                                        CommandName="Paging" CssClass="pagging" Text='<%# Eval("PageText") %>'></asp:LinkButton>
                                </ItemTemplate>
                            </asp:DataList>
                            <asp:LinkButton ID="lbtnNext" runat="server" CssClass="pagging" CausesValidation="false"
                                OnClick="lbtnNext_Click"> &gt; </asp:LinkButton>
                            <asp:LinkButton ID="lbtnLast" runat="server" CssClass="pagging" CausesValidation="false"
                                OnClick="lbtnLast_Click">&gt;&gt;</asp:LinkButton>
                        </div>
                        <asp:Label ID="lblPageInfo" Visible="false" runat="server"></asp:Label>
                    </fieldset>
                </div>

            </div>

        </div>
    </div>
</asp:Content>



