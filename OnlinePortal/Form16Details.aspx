<%@ Page Title="" Language="C#" MasterPageFile="~/OnlinePortal/OnlineUser.master" AutoEventWireup="true" CodeFile="Form16Details.aspx.cs" Inherits="OnlinePortal_Form16Details" %>


<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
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
        Form 16
    </div>
    <div class="content-grid accordian-wrapper master-pages">
        <div align="center">
            <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
            <br />
            <asp:Label Font-Bold="true" ID="lbl_count" runat="server" Visible="false"></asp:Label>
        </div>
       <h2 data-id="basic-info" class="accordian-heading">Form 16</h2>
        <div class="accordian-content" id="datetails" runat="server">
            <div>
          <table style="width:100%">
              <tr>
                  <td style="width:20%"><label for="ContentPlaceHolder1_ddl_FinancialYear">Financial Year</label> </td>
                  <td style="width:80%">   <asp:DropDownList ID="ddl_FinancialYear" runat="server" class="width200"></asp:DropDownList>
                <asp:RequiredFieldValidator InitialValue="0" ErrorMessage="Select Financial Year" Display="Dynamic" runat="server" ControlToValidate="ddl_FinancialYear" ValidationGroup="search"></asp:RequiredFieldValidator></td>
              </tr>
            
              <tr>
                  <td><br /></td>
                  <td></td>
              </tr>
               <tr>
                  <td></td>
                  <td><asp:Button ID="btn_search" runat="server" class="button-sub marTop0" ValidationGroup="search"
                        Text="खोज / Search" OnClick="btn_search_Click" /></td>
              </tr>
          </table>
                    
            </div>
            <br />
            <asp:Label ID="lbl_Financial_Year" runat="server" Font-Size="Larger" Font-Bold="true"></asp:Label>
            <br />
             <br />
            <asp:GridView ID="gd_job_details_list" runat="server" Width="100%" border="1" CssClass="table-list" PageSize="20" ShowHeader="false"
                AutoGenerateColumns="False" AlternatingRowStyle-CssClass="odd" 
                OnRowDataBound="gd_job_details_list_RowDataBound">
                <EmptyDataTemplate>
                  <label>No Record Found</label>
                </EmptyDataTemplate>
                <Columns>
                    <asp:TemplateField HeaderText="Part Type">
                        <ItemTemplate>
                             <asp:Label ID="lblFile_Id" Visible="false" runat="server" Text='<%#Eval("File_Id")%>'></asp:Label>
                        <asp:Label ID="lbl_part" runat="server" Text="Part"></asp:Label>   <asp:Label ID="lblFinancial_Year_Folder_Name" runat="server" Text='<%#Eval("Financial_Year_Folder_Name")%>' Visible="false"></asp:Label>
                            <asp:Label ID="lblPartType" runat="server" Text='<%#Eval("PartType")%>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" Width="20%" />
                        <ItemStyle HorizontalAlign="Left" Width="20%" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="File">
                        <ItemTemplate>
                              <a id="a_LC" runat="server" target="_blank"></a>
                            <asp:Label ID="lblFile_Name" runat="server" Text='<%#Eval("File_Name")%>' Visible="false"></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" Width="80%" />
                        <ItemStyle HorizontalAlign="Left" Width="80%" />
                    </asp:TemplateField>
                </Columns>
                <AlternatingRowStyle CssClass="odd" />
            </asp:GridView>
            <table width="100%" border="0" cellspacing="0" cellpadding="0" style="display:none;">
                <tr>
                    <td align="left" valign="top" width="60%">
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
</asp:Content>