<%@ Page Title="Vendor List :: Vendor Discrepancy :: Mazagon Dock Limited" Language="C#" MasterPageFile="~/Publish_MDL_E_Vendor/control/MasterPage.master" AutoEventWireup="true" CodeFile="ViewDiscrepancy.aspx.cs" Inherits="Publish_MDL_E_Vendor_control_ViewDiscrepancy" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Vendor List :: Vendor Discrepancy :: Mazagon Dock Limited</title>
    <link href="../css/mdl.css" rel="stylesheet" type="text/css" />
    <link href="../css/according.css" rel="stylesheet" type="text/css" />
    <link href="../css/datepicker.css" rel="stylesheet" type="text/css" />
    <link href="../css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="../js/jquery.min.js"></script>
    <script src="../js/jqueryslidemenu_control.js" type="text/javascript"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <!--#include file="inc/menu_control.asp" -->
    <div id="main-content">
        <div id="main-content-inner">
            <div class="content-grid">
                <div class="valid_box" runat="server" id="success" visible="false">
                    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
                    </cc1:ToolkitScriptManager>
                    <asp:Label ID="lbl_success" runat="server"></asp:Label>
                </div>
                <fieldset>
                    <legend>Vendor Discrepancy</legend>

                    <div>
                        <table>
                            <tr>
                                <td><strong> Vendor Name   :</strong></td>
                                <td><asp:Label ID="lbl_login_vendor_company_name" runat="server"></asp:Label></td>
                            </tr>
                             <tr>
                                <td><strong>Login Email Id  :</strong></td>
                                <td><asp:Label ID="lbl_login_user_name" runat="server"></asp:Label></td>
                            </tr>
                               <tr>
                                <td><strong>Vendor Code  :</strong></td>
                                <td><asp:Label ID="lbl_vendor_code" runat="server"></asp:Label></td>
                            </tr>
                        </table>
                        <br />
                        <br />
                        <br />
                    </div>

                    <div runat="server" id="divRecordFind" visible="false" style="color: #ff0000">
                    </div>
                    <div class="clear">
                    </div>

                    <asp:UpdatePanel ID="updatepanel111" runat="server">
                        <ContentTemplate>
                            <asp:GridView ID="Gd_vendor_details" runat="server" Width="100%" CellSpacing="0" OnRowDataBound="Gd_vendor_details_RowDataBound"
                                CellPadding="5" class="table-list" AutoGenerateColumns="False">
                                <EmptyDataTemplate>
                                    <asp:Label ID="lbl_NoRecords" runat="server" Text="No records found"></asp:Label>
                                </EmptyDataTemplate>
                                <Columns>
                                    <asp:TemplateField HeaderText="Sr.No">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_Sr_No" runat="server" Text='<%#Eval("Sr_No") %>' Visible="true"></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="3%" />
                                        <ItemStyle HorizontalAlign="Center" Width="3%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Discrepancy Description">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_Discrepancy_Desc" runat="server" Text='<%#Eval("Discrepancy_Desc") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="57%" />
                                        <ItemStyle HorizontalAlign="Left" Width="57%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Raise Date">
                                        <ItemTemplate>
                                               <asp:Label ID="lbl_Added_On" runat="server" Text='<%#Eval("Added_On") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Reply Date">
                                        <ItemTemplate>
                                               <asp:Label ID="lbl_Discrepancy_ReplyDate" runat="server" Text='<%#Eval("Discrepancy_ReplyDate") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                    </asp:TemplateField>
                                      <asp:TemplateField HeaderText="Close Date">
                                        <ItemTemplate>
                                               <asp:Label ID="lbl_Discrepancy_CloseDate" runat="server" Text='<%#Eval("Discrepancy_CloseDate") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                    </asp:TemplateField>

                                     <asp:TemplateField HeaderText="Status">
                                        <ItemTemplate>
                                               <asp:Label ID="lbl_Discrepancy_Status" runat="server" Text='<%#Eval("Discrepancy_Status") %>'></asp:Label>
                                        </ItemTemplate>
                                        <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                        <ItemStyle HorizontalAlign="Center" Width="10%" />
                                    </asp:TemplateField>
                                </Columns>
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
                        </ContentTemplate>
                    </asp:UpdatePanel>
                    <a id="hrefback" href="Vendor_DiscrepancyDetails.aspx" runat="server" style="float:right">Back</a>
                </fieldset>
            </div>
        </div>
    </div>
</asp:Content>

