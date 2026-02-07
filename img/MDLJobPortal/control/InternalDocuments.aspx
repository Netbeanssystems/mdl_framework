<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MDLJobPortal/control/Admin.master" CodeFile="InternalDocuments.aspx.cs" Inherits="MDLJobPortal2016_control_InternalDocuments" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
                <div class="content-grid" align="center">
                    <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
                    <br />
                    <asp:HiddenField ID="hf_chk1" runat="server" />
                    <asp:HiddenField ID="hf_chk" runat="server" />
                    <asp:HiddenField ID="hf_id" runat="server" />
                </div>
                <div class="content-grid accordian-wrapper master-pages">

                    <asp:Panel ID="Panel1" runat="server">
                        <h2 data-id="basic-info" class="accordian-heading">आंतरिक दस्तावेज़ / Internal Documets</h2>
                        <div class="accordian-content" id="datetails" runat="server">

                            <div class="clear">
                            </div>
                            <asp:GridView ID="GvBindDocuments" runat="server" Width="100%" border="1" CssClass="table-list colored-table" OnRowDataBound="GvBindDocuments_OnRowDataBound"
                                AutoGenerateColumns="False" AlternatingRowStyle-CssClass="odd">
                                <Columns>
                                        <asp:TemplateField HeaderText="क्र.सं. / Sr.NO.">
                                        <ItemTemplate>
                                            <asp:Label ID="lbl_srno" Text='<%#Eval("Sr_No") %>' runat="server"
                                                Enabled="false"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="आंतरिक दस्तावेज़ का नाम  / Internal Document Title">
                                        <ItemTemplate>
                                            <asp:Label ID="txtDocumentTitle" Text='<%#Eval("Internal_Documents_Name") %>' runat="server"
                                                Enabled="false"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="आंतरिक दस्तावेज़ फ़ाइल / Internal Documemt File">
                                        <ItemTemplate>
                                              <a id="hrefFile" data-fancybox-type="iframe"  runat="server" target="_blank" class="fancybox" rel="group">Click here To see Document</a>
                                            <asp:Label ID="lblInternal_Documents_id" runat="server" Text='<%#Eval("Internal_Documents_id") %>'
                                                Visible="false"></asp:Label>
                                            <asp:Label ID="lblInternalDocumentPdf" Visible="false" Text='<%#Eval("Internal_Documents_PDF") %>' runat="server"
                                                Enabled="false"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                </Columns>
                                <AlternatingRowStyle CssClass="odd" />
                            </asp:GridView>
                            <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                <tr>
                                    <td align="left" valign="top" width="26%">&nbsp; &nbsp;
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </asp:Panel>
                </div>
</asp:Content>

 