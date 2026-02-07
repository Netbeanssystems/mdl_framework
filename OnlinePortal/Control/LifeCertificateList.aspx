<%@ Page Title="" Language="C#" MasterPageFile="~/OnlinePortal/Control/Admin.master" AutoEventWireup="true" CodeFile="LifeCertificateList.aspx.cs" Inherits="OnlinePortal_Control_LifeCertificateList" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <cc1:ToolkitScriptManager ID="ScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>

    <link href="../css/bootstrap.min.css" rel="stylesheet" />
    <script type="text/javascript" src="../js/jquery.min.js"></script>
    <script src="../js/bootstrap.min.js"></script>

    <script type="text/javascript">
        function CheckAll(id) {
            //get reference of GridView control
            var grid = document.getElementById("<%= gd_job_details_list.ClientID %>");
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
                            cell.childNodes[j].checked = document.getElementById(id).checked;
                        }
                    }
                }
            }
        }

        function CheckSelectAll(id) {
            //get reference of GridView control
            var grid = document.getElementById("<%= gd_job_details_list.ClientID %>");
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
            alert("Please select atleast one record.");
            return false;
        }
    </script>

    <div id="div_All" runat="server" visible="true">
        <%------%>
        <!-- Modal -->
        <div class="modal fade" id="myModal" role="dialog">
            <div class="modal-dialog modal-lg">
                <div class="modal-content">
                    <div class="modal-header">
                        <button type="button" class="close" data-dismiss="modal">&times;</button>
                    </div>
                    <div class="modal-body">
                        <p>
                            <strong>Remark </strong>
                        </p>
                        <span>
                            <asp:TextBox ID="txtRemark" runat="server" TextMode="MultiLine"></asp:TextBox>
                        </span>

                        <span>
                            <br />
                            <asp:Button ID="btnSubmit" runat="server" OnClick="btnSubmit_Click" Text="Submit" CssClass="button-sub marBot0" />
                        </span>
                    </div>
                    <div class="modal-footer">
                    </div>
                </div>
            </div>
        </div>
        <%------%>
        <div class="title-grid">
            Life Certificate List
        </div>
        <div class="content-grid accordian-wrapper master-pages">
            <div align="center">
                <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
                <br />
                <asp:Label Font-Bold="true" ID="lbl_count" runat="server" Visible="false"></asp:Label>
            </div>
            <h2 data-id="basic-info" class="accordian-heading">सूची / List</h2>
            <div class="accordian-content" id="datetails" runat="server">
                <div>
                    <asp:Button ID="btn_App_LC" runat="server" CausesValidation="false" class="button-sub marBot0"
                        Text="Approve Life Certificate" OnClick="btn_App_LC_Click" OnClientClick="if(CheckSelectAll(this)){return confirm('Do you want to approve?');} else return false" />
                    &nbsp;&nbsp;
                <%--  <asp:Button ID="btn_Rej_LC" runat="server" CausesValidation="false" class="button-sub marBot0"
                      Text="Reject Life Certificate" OnClick="btn_Rej_LC_Click" OnClientClick="if(CheckSelectAll(this)){return confirm('Do you want to reject?');} else return false" />--%>

                    <asp:Button ID="btn_Rej_LC" runat="server" CausesValidation="false" class="button-sub marBot0" data-toggle="modal"
                        Text="Reject Life Certificate" OnClick="btn_Rej_LC_Click" OnClientClick="if(CheckSelectAll(this)){Confirm();} else return false" />

                    <%--                    type="button" class="button-sub" data-toggle="modal" onclick="Confirm()"--%>
                    &nbsp;&nbsp;

                    <asp:TextBox ID="txt_search" runat="server" CssClass="width300" placeholder="Enter Employee Id and Search..."></asp:TextBox>
                    &nbsp;
                    <asp:DropDownList ID="ddl_LifeCertificate" runat="server">
                        <asp:ListItem Text="Select" Value="0"></asp:ListItem>
                        <asp:ListItem Text="Life Certificate Approval Pending" Value="N"></asp:ListItem>
                        <asp:ListItem Text="Life Certificate Approved" Value="Y"></asp:ListItem>
                        <asp:ListItem Text="Life Certificate Rejected" Value="R"></asp:ListItem>
                    </asp:DropDownList>
                    &nbsp;

                    <asp:Button ID="btn_search" runat="server" CausesValidation="false" class="button-sub marTop0"
                        Text="खोज / Search" OnClick="btn_search_Click" />
                </div>
                <br />
                <div style="float: right;">
                    <span class="download">
                        <asp:LinkButton ID="lbtn_download_excel" runat="server" OnClick="lbtn_download_excel_Click"><strong>डाउनलोड / Download to XLS</strong></asp:LinkButton></span>
                </div>
                <br />
                <br />
                <asp:GridView ID="gd_job_details_list" runat="server" Width="100%" border="1" CssClass="table-list" PageSize="20"
                    AutoGenerateColumns="False" AlternatingRowStyle-CssClass="odd" OnRowDataBound="gd_job_details_list_RowDataBound">
                    <EmptyDataTemplate>
                        <div>No Records Found</div>
                    </EmptyDataTemplate>
                    <Columns>
                        <asp:TemplateField>
                            <HeaderTemplate>
                                <asp:CheckBox ID="cbSelectAll" runat="server" />
                            </HeaderTemplate>
                            <ItemTemplate>
                                <asp:CheckBox ID="chk" runat="server" />
                            </ItemTemplate>
                            <%--  <HeaderStyle HorizontalAlign="Center" Width="3%" />--%>
                            <ItemStyle HorizontalAlign="Center" Width="3%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Sr.No">
                            <ItemTemplate>
                                <asp:Label ID="lbl_Sr_No" runat="server" Text='<%# Eval("Sr_No")%>' Visible="true"></asp:Label>
                                <asp:Label ID="lblreg_Id" runat="server" Text='<%# Eval("reg_Id")%>' Visible="false"></asp:Label>
                                <asp:Label ID="lblLife_certificate_ID" runat="server" Text='<%# Eval("Life_certificate_ID")%>' Visible="false"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="5%" />
                            <ItemStyle HorizontalAlign="Center" Width="5%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Employee ID">
                            <ItemTemplate>
                                <asp:Label ID="lblEmployee_Id" runat="server" Text='<%#Eval("Employee_Id")%>'></asp:Label>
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
                                <asp:Label ID="lblEmailID" runat="server" Text='<%#Eval("primary_email")%>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Left" Width="15%" />
                            <ItemStyle HorizontalAlign="Left" Width="15%" />
                        </asp:TemplateField>

                        <asp:TemplateField HeaderText="Mobile No">
                            <ItemTemplate>
                                <asp:Label ID="lblMobileNo" runat="server" Text='<%#Eval("mobile_no")%>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="10%" />
                            <ItemStyle HorizontalAlign="Center" Width="10%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Year">
                            <ItemTemplate>
                                <asp:Label ID="lblLife_Certificate_upload_year" runat="server" Text='<%#Eval("Life_Certificate_upload_year")%>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Left" Width="8%" />
                            <ItemStyle HorizontalAlign="Left" Width="8%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="View Life Certificate">
                            <ItemTemplate>
                                <a runat="server" target="_blank" id="a_Life_Certificate_File_name">Click Here To View </a>
                                <asp:Label ID="lblLife_Certificate_File_name" runat="server" Text='<%#Eval("Life_Certificate_File_name")%>' Visible="false"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="7%" />
                            <ItemStyle HorizontalAlign="Center" Width="7%" />

                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Remark">
                            <ItemTemplate>
                                <asp:Label ID="lblRemark" runat="server" Text='<%#Eval("Remark")%>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="12%" />
                            <ItemStyle HorizontalAlign="Center" Width="12%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Life Certificate Approval Status by HR Dept.">
                            <ItemTemplate>
                                <asp:Label ID="lblApproval_msg" runat="server"></asp:Label>
                                <asp:Label ID="lblApproval_sts" runat="server" Text='<%#Eval("Approval_sts")%>' Visible="false"></asp:Label>
                                <asp:Label ID="lblAdmin_approval_rejection_date" runat="server" Text='<%#Eval("Admin_approval_rejection_date")%>' Visible="false"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Left" Width="15%" />
                            <ItemStyle HorizontalAlign="Left" Width="15%" />
                        </asp:TemplateField>

                    </Columns>
                    <AlternatingRowStyle CssClass="odd" />
                </asp:GridView>
                <table width="100%" border="0" cellspacing="0" cellpadding="0">
                    <tr>
                        <td align="left" valign="top" width="60%"></td>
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
        tr[name='accept'] td {
            background: #c4dccd !important;
        }

        tr[name='reject'] td {
            background: #f7d6dc !important;
        }

        tr[name='noaction'] td {
            background: #e4effa !important;
        }

        #ctl00_ContentPlaceHolder1_txtRemark {
            width: 500px;
            height: 80px;
        }
        .table-list th {
            padding: 0px;
        }

        #ctl00_ContentPlaceHolder1_gd_job_details_list_ctl01_cbSelectAll {
            margin-left: 8px;
        }
    </style>

    <script>
        function Confirm() {
            $('#myModal').modal('show');
        }
    </script>
</asp:Content>




