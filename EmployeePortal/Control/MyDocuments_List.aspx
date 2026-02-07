<%@ Page Title="" Language="C#" MasterPageFile="~/EmployeePortal/Control/Admin.master" AutoEventWireup="true" CodeFile="MyDocuments_List.aspx.cs" Inherits="EmployeePortal_Control_MyDocuments_List" %>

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
                    //elm[i].click();

                    if (elm[i].checked != xState)
                        elm[i].click();
                    //elm[i].checked=xState;
                }
        }


        function pageLoad() {
        }

        function CheckSelectAll() {
            //get reference of GridView control
            var grid = document.getElementById("<%=gd_mydocument_Uploaded_details_list.ClientID %>");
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
    <div id="div_All" runat="server" visible="true">
        <div class="title-grid">
            Document List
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
                            <td><strong>Email ID</strong> </td>
                            <td><strong>Year</strong> </td>
                            <td><strong>Document Type</strong> </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:TextBox autocomplete="off" MaxLength="10" onkeypress="validateKeypressAllNumber();" ID="txt_EmployeeID" runat="server" placeholder="Employee ID"></asp:TextBox>
                            </td>
                            <td>
                                <asp:TextBox autocomplete="off" MaxLength="64" ID="txt_EmailId" onkeypress="validateKeypressemail();" runat="server" placeholder="Email ID"></asp:TextBox>
                            </td>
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
                                <asp:TextBox autocomplete="off" ID="txt_FirstName" MaxLength="30" onkeypress="validateKeypressAlpha();" runat="server" placeholder="First Name"></asp:TextBox>
                            </td>
                            <td>
                                <asp:TextBox autocomplete="off" ID="txt_MiddleName" MaxLength="30" onkeypress="validateKeypressAlpha();" runat="server" placeholder="Middle Name"></asp:TextBox>
                            </td>
                            <td>
                                <asp:TextBox autocomplete="off" ID="txt_LastName" MaxLength="30" onkeypress="validateKeypressAlpha();" runat="server" placeholder="Last Name"></asp:TextBox>
                            </td>
                            <td>
                                <asp:Button ID="btn_search" runat="server" CausesValidation="false" class="button-sub marTop0"
                                    Text="Search" OnClick="btn_search_Click" /></td>
                        </tr>
                    </table>
                    <%--  <asp:TextBox ID="txt_search" runat="server" CssClass="width300" placeholder="Enter Employee Id and Search..." Visible="false"></asp:TextBox>--%>
                </div>
                <hr style="color: gray; border: solid;" />
                <div>
                    <asp:Button ID="btn_delete" runat="server" CausesValidation="false" class="button-sub marBot0"
                        Text="Delete" OnClick="btn_delete_Click" OnClientClick="if(!btnDeleteConfirm()){ return false}" />
                </div>

                <br />
                <asp:GridView ID="gd_mydocument_Uploaded_details_list" runat="server" Width="100%" border="1" CssClass="table-list" PageSize="100"
                    AutoGenerateColumns="False" AlternatingRowStyle-CssClass="odd" OnRowDataBound="gd_Payslip_Uploaded_details_list_RowDataBound">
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
                                <asp:Label ID="lblMydocument_Id" runat="server" Text='<%# Eval("Mydocument_Id")%>' Visible="false"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="2%" />
                            <ItemStyle HorizontalAlign="Center" Width="2%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Emp. Payslip No." HeaderStyle-HorizontalAlign="Left">
                            <ItemTemplate>
                                <asp:Label ID="lblEmp_PNO" runat="server" Text='<%#Eval("Emp_PNO")%>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Left" Width="10%" />
                            <ItemStyle HorizontalAlign="Left" Width="10%" />
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Name" HeaderStyle-HorizontalAlign="Left">
                            <ItemTemplate>
                                <asp:Label ID="lblFullName" runat="server" Text='<%#Eval("Full_Name")%>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Left" Width="15%" />
                            <ItemStyle HorizontalAlign="Left" Width="15%" />
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Document Type">
                            <ItemTemplate>
                                <asp:Label ID="lblType" runat="server" Text='<%#Eval("Document_Type")%>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="15%" />
                            <ItemStyle HorizontalAlign="Center" Width="15%" />
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Year">
                            <ItemTemplate>
                                <asp:Label ID="lblYear" runat="server" Text='<%#Eval("Year")%>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="10%" />
                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Upload File" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left">
                            <ItemTemplate>
                                <asp:Label ID="lblFile_Name" runat="server" Visible="false" Text='<%#Eval("File_Name") %>'></asp:Label>
                                <a id="hrefFile" runat="server" target="_blank" visible="false" style="cursor:pointer"></a>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" />
                        </asp:TemplateField>
                    </Columns>
                    <AlternatingRowStyle CssClass="odd" />
                </asp:GridView>
                <table width="100%" border="0" cellspacing="0" cellpadding="0">
                    <tr>
                        <td align="left" valign="top" width="60%">
                            <asp:Button ID="btn_delete1" runat="server" CausesValidation="false" class="button-sub marBot0"
                                Text="Delete" OnClick="btn_delete_Click"   OnClientClick="if(!btnDeleteConfirm()){ return false}" />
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
