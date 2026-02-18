<%@ Page Title="" Language="C#" MasterPageFile="~/EmployeePortal/Control/Admin.master" AutoEventWireup="true" CodeFile="Form16_List.aspx.cs" Inherits="EmployeePortal_Control_Form16_List" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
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
                    //elm[i].click();

                    if (elm[i].checked != xState)
                        elm[i].click();
                    //elm[i].checked=xState;
                }
        }
    </script>
    <div id="div_All" runat="server" visible="true">
    <div class="title-grid">
        User List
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

                    <asp:TextBox MaxLength="10" autocomplete="off" onkeypress="validateKeypressFinyear();" ID="txt_search" runat="server" CssClass="width300" placeholder="Enter Employee ID and Search..."></asp:TextBox>
                &nbsp;
                  <asp:DropDownList ID="ddl_FinancialYear" runat="server" class="width200"></asp:DropDownList>

                    <asp:Button ID="btn_search" runat="server" CausesValidation="false" class="button-sub marTop0"
                        Text="Search" OnClick="btn_search_Click" />
            </div>
             <hr style="color:gray;border:solid;" />
             <div>  
                    <asp:Button ID="btn_delete" runat="server" CausesValidation="false" class="button-sub marTop0"
                       OnClientClick="return confirm('Are you sure to delete this record?')" Text="हटाएं / Delete" OnClick="btn_Delete_Click" />
                </div>                
            <br />
            <asp:GridView ID="gd_job_details_list" runat="server" Width="100%" border="1" CssClass="table-list" PageSize="20"
                AutoGenerateColumns="False" AlternatingRowStyle-CssClass="odd" 
                OnRowDataBound="gd_job_details_list_RowDataBound">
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
                    <asp:TemplateField HeaderText="Financial Year">
                        <ItemTemplate>
                            <asp:Label ID="lblFile_Id" Visible="false" runat="server" Text='<%#Eval("File_Id")%>'></asp:Label>
                            <asp:Label ID="lblFinancial_Year_Folder_Name" runat="server" Text='<%#Eval("Financial_Year_Folder_Name")%>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" Width="12%" />
                        <ItemStyle HorizontalAlign="Left" Width="12%" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Employee ID">
                        <ItemTemplate>
                            <asp:Label ID="lblEmployeeID" runat="server" Text='<%#Eval("Employee_id")%>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" Width="10%" />
                        <ItemStyle HorizontalAlign="Left" Width="10%" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Part Type">
                        <ItemTemplate>
                            <asp:Label ID="lblPartType" runat="server" Text='<%#Eval("PartType")%>'></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" Width="20%" />
                        <ItemStyle HorizontalAlign="Left" Width="20%" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="File">
                        <ItemTemplate>
                              <a id="a_LC" runat="server" target="_blank" style="cursor:pointer"></a>
                            <asp:Label ID="lblFile_Name" runat="server" Text='<%#Eval("File_Name")%>' Visible="false"></asp:Label>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Left" Width="20%" />
                        <ItemStyle HorizontalAlign="Left" Width="20%" />
                    </asp:TemplateField>
                </Columns>
                <AlternatingRowStyle CssClass="odd" />
            </asp:GridView>
            <table width="100%" border="0" cellspacing="0" cellpadding="0">
                <tr>
                    <td align="left" valign="top" width="60%">
                                <asp:Button ID="btn_delete1" runat="server" CausesValidation="false" class="button-sub marBot0" OnClientClick="return confirm('Are you sure to delete this record?')" Visible="false"
                                    Text="Delete" OnClick="btn_Delete_Click" />
                         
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
    <script type="text/javascript">
         $(document).ready(function () {

             $(document).on("click", ".document", function () {                 
                 $filename = $(this).attr("data-file");                 
                 $document_name = $(this).attr("data-document");
                 window.open(window.location.origin + "/app/EmployeePortal/Control/ControlDocumentHandler.ashx?filename=" + $filename +"&DocumentName="+$document_name);
             })
         })
     </script>
</asp:Content>

