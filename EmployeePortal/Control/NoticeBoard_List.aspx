<%@ Page Title="" Language="C#" MasterPageFile="~/EmployeePortal/Control/Admin.master" AutoEventWireup="true" CodeFile="NoticeBoard_List.aspx.cs" Inherits="EmployeePortal_Control_NoticeBoard_List" %>


<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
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

           function CheckSelectAll() {
               //get reference of GridView control
               var grid = document.getElementById("<%=gv_Technical_panal_List.ClientID %>");
               //variable to contain the cell of the grid
               var cell;

               if (grid.rows.length > 0) {
                   //loop starts from 1. rows[0] points to the header.
                   for (i = 1; i < grid.rows.length; i++) {
                       //get the reference of first column
                       cell = grid.rows[i].cells[0];

                       //loop according to the number of childNodes in the cell
                       for (j = 0; j < cell.childNodes.length; j++) {
                           //if childNode type is CheckBox                 
                           if (cell.childNodes[j].type == "checkbox") {
                               //assign the status of the Select All checkbox to the cell checkbox within the grid
                               //cell.childNodes[j].checked = document.getElementById(id).checked;
                               if (cell.childNodes[j].checked == true) {
                                   return true;

                               }

                           }
                       }
                   }
               }
               alert("Please select atleast one record");
               return false;
           }
        
           function btnDeleteConfirm() {
               var checkresult = CheckSelectAll();
               var result;
               if (checkresult) {
                   result = confirm('Are you sure you want delete?');
                   return result;
               }
               return false;
           }
        
       </script>
    <asp:UpdatePanel ID="updatemain" runat="server">
        <ContentTemplate>
            <div class="title-grid">
                NoticeBoard List
            </div>
            <div class="content-grid accordian-wrapper master-pages">
                <div align="center">
                    <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
                    <br />
                    <asp:Label Font-Bold="true" ID="lbl_count" runat="server" Visible="false"></asp:Label>
                </div>
                <h2 data-id="basic-info" class="accordian-heading">List</h2>
                <div class="accordian-content" id="datetails" runat="server">
                    <asp:Button ID="btn_delete" runat="server" CausesValidation="false" class="button-sub marTop0"
                        Text="Delete" OnClick="btn_delete_Click" OnClientClick="if(!btnDeleteConfirm()){ return false}" />
                    <br />
                    <asp:GridView ID="gv_Technical_panal_List" runat="server" Width="100%" border="1" PageSize="100"
                        CssClass="table-list" AutoGenerateColumns="False" AlternatingRowStyle-CssClass="odd"
                        OnRowCommand="gv_Technical_panal_List_RowCommand" OnRowDataBound="gv_Technical_panal_List_RowDataBound">
                        <Columns>
                            <asp:TemplateField HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                                <HeaderTemplate>
                                    <asp:CheckBox ID="chkAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chk" runat="server" />
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="id" Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblid" runat="server" Text='<%# Eval("NoticeBoard_Id")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Sr.No" HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <%# Container.DataItemIndex + 1 %>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="NoticeBoard Content" HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblNoticeContent" runat="server" Text='<%#Eval("NoticeBoardContent") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Upload File" HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lblFileName" runat="server" Visible="false" Text='<%#Eval("FileName") %>'></asp:Label>
                                    <a id="hrefFile" runat="server" target="_blank" visible="false" style="cursor:pointer;"></a>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Edit" ItemStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:LinkButton ID="lbtn_Edit" runat="server" CommandArgument='<%# Eval("NoticeBoard_Id")%>'
                                        CommandName="Modify">Edit</asp:LinkButton>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>

                        </Columns>
                        <AlternatingRowStyle CssClass="odd" />
                    </asp:GridView>
                    <table id="tblPaging" width="100%" border="0" cellspacing="0" cellpadding="0" runat="server">
                        <tr>
                            <td align="left" valign="top" width="35%">
                                <asp:Button ID="btn_delete1" runat="server" CausesValidation="false" class="button-sub marBot0"
                                    Text="Delete" OnClick="btn_delete_Click" OnClientClick="if(!btnDeleteConfirm()){ return false}" Visible="false" />
                            </td>
                            <td align="right" valign="middle">
                                <div class="table_pagination" >
                                    <table border="0" cellspacing="0" cellpadding="0" runat="server" id="tblPagination">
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
        </ContentTemplate>
    </asp:UpdatePanel>
    <script type="text/javascript">
        $(document).ready(function () {

            $(document).on("click", ".document", function () {
                $filename = $(this).attr("data-file");
                $document_name = $(this).attr("data-document");
                window.open(window.location.origin + "/app/EmployeePortal/Control/ControlDocumentHandler.ashx?filename=" + $filename + "&DocumentName=" + $document_name);
            })
        })
    </script>
</asp:Content>



