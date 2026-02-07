<%@ Page Title="" Language="C#" MasterPageFile="~/OnlinePortal/Control/Admin.master" AutoEventWireup="true" CodeFile="Archieve_grievance.aspx.cs" Inherits="OnlinePortal_Control_Archieve_grievance" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <!-- Remember to include jQuery :) -->
      <!-- Remember to include jQuery :) -->
  <script type="text/javascript" src="../js/bootstrap.min.js"></script>
    <link rel="stylesheet" href="../css/bootstrap.min.css" />
    <link href="../css/ui-lightness/jquery-ui-1.8.19.custom.css" rel="stylesheet" type="text/css" />
    <script src="../js/jquery-ui-1.8.19.custom.min.js" type="text/javascript"></script>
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
            var dob = $('#<%=txt_DateOfGrievanceFrom.ClientID %>');
            $(dob).datepicker({
                changeMonth: true,
                changeYear: true,
                yearRange: '1940:2050'
            });

             var dob1 = $('#<%=txt_DateOfGrievanceTo.ClientID %>');
            $(dob1).datepicker({
                changeMonth: true,
                changeYear: true,
                yearRange: '1940:2050'
            });
        }
    </script>
    <style type="text/css">
        .modalBackground {
            background-color: Black;
            filter: alpha(opacity=90);
            opacity: 0.8;
        }

        .modalPopup {
            background-color: #FFFFFF;
            border-width: 3px;
            border-style: solid;
            border-color: black;
            padding-top: 10px;
            padding-left: 10px;
            width: 600px;
            height: auto;
            overflow: auto;
        }

        .modalPopup2 {
            background-color: #FFFFFF;
            border-width: 3px;
            border-style: solid;
            border-color: black;
            padding-top: 10px;
            padding-left: 10px;
            width: 700px;
            height: 400px;
            overflow: auto;
        }

        .Approve {
            cursor: pointer;
            background: #2f54a1;
            border-radius: 6px 4px 4px 4px;
            color: #FFFFFF;
            padding: 6px 5px;
            width: 99px;
            display: inline-block;
            text-shadow: 0 1px 0 #999;
            font-weight: bold;
            border: 1px solid #4e7917;
        }
       
            .Approve:hover {
                background: #2f54a1;
            }

            input#ctl00_ContentPlaceHolder1_Button3 {
            -webkit-appearance: button;
            cursor: pointer;
            top: 0;
            font-size: 0;
            right: 0;
            height: 30px;
            width:30px;
            z-index: 10;
            position: absolute;
            background: url(../images/close.svg);
            }
    </style>
    <div id="div_All" runat="server" visible="true">
        <div class="title-grid">
            Archieved Employee Grievance List
        </div>        
        <div style="padding-left:80%">
                    <strong><a href="employee_grievance.aspx" class="button">Pending Grievance</a></strong>
                </div>
        <div class="content-grid accordian-wrapper master-pages">
            <div align="center">
                <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
                <br />
                <asp:Label Font-Bold="true" ID="lbl_count" runat="server" Visible="false"></asp:Label>
            </div>
            <h2 data-id="basic-info" class="accordian-heading">सूची / List</h2>
            <div class="accordian-content" id="Div1" runat="server">
                <div>
                    <table class="tabelwrap">
                        <tr>
                            <td><strong>Email ID</strong> </td>
                            <td><strong>Mobile Number</strong> </td>
                            <td><strong>Grievance Raised Date From</strong> </td>
                            <td><strong>Grievance Raised Date To</strong> </td>
                            <td></td>
                        </tr>
                        <tr>
                            <td>
                                <asp:TextBox ID="txt_EmailId" runat="server" placeholder="Email ID"></asp:TextBox>
                            </td>
                            <td>
                                <asp:TextBox ID="txt_MobileNo" runat="server" placeholder="Mobile No"></asp:TextBox>
                            </td>
                            <td>
                                <asp:TextBox ID="txt_DateOfGrievanceFrom" runat="server" placeholder="Grievance Raised Date From"></asp:TextBox>
                            </td>
                            <td>
                                <asp:TextBox ID="txt_DateOfGrievanceTo" runat="server" placeholder="Grievance Raised Date To"></asp:TextBox>
                            </td>
                            <td>
                                <asp:Button ID="btn_search" runat="server" CausesValidation="false" class="button-sub marTop0"
                                    Text="खोज / Search" OnClick="btn_search_Click" /></td>
                        </tr>
                    </table>
                    <%--  <asp:TextBox ID="txt_search" runat="server" CssClass="width300" placeholder="Enter Employee Id and Search..." Visible="false"></asp:TextBox>--%>
                </div>
                <hr style="color: gray; border: solid;" />                  
                <asp:GridView ID="gd_employee_grievance_list" runat="server" Width="100%" border="1" CssClass="table-list" PageSize="20"
                    AutoGenerateColumns="False" AlternatingRowStyle-CssClass="odd" OnRowDataBound="gd_employee_grievance_list_RowDataBound">
                    <EmptyDataTemplate>
                        <label>No Record Found</label>
                    </EmptyDataTemplate>
                    <Columns>
                        <asp:TemplateField HeaderText="क्र. सं. / Sr.No">
                            <ItemTemplate>
                              <asp:Label ID="lbl_Sr_No" runat="server" Text='<%#Eval("Sr_No")%>' Visible="true"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Left" Width="4%" />
                            <ItemStyle HorizontalAlign="Left" Width="4%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Subject">
                            <ItemTemplate>
                                <asp:Label ID="lblSubject" runat="server" Text='<%#Eval("Subject_name")%>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Left" Width="16%" />
                            <ItemStyle HorizontalAlign="Left" Width="16%" />
                        </asp:TemplateField>
                         <asp:TemplateField HeaderText="Employee Id">
                            <ItemTemplate>
                                <asp:Label ID="lblEmployeeId" runat="server" Text='<%#Eval("Employee_Id")%>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Left" Width="11%" />
                            <ItemStyle HorizontalAlign="Left" Width="11%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Mobile No">
                            <ItemTemplate>
                                <asp:Label ID="lblMobno" runat="server" Text='<%#Eval("user_mob_no")%>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Left" Width="10%" />
                            <ItemStyle HorizontalAlign="Left" Width="10%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Email ID">
                            <ItemTemplate>
                                <asp:Label ID="lblEmailID" runat="server" Text='<%#Eval("user_email_id")%>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Left" Width="18%" />
                            <ItemStyle HorizontalAlign="Left" Width="18%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Details" Visible="false">
                            <ItemTemplate>
                                <asp:Label ID="lblDetails" runat="server" Text='<%#Eval("Grievance_Details")%>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Left" Width="25%" />
                            <ItemStyle HorizontalAlign="Left" Width="25%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Grievance Raised Date">
                            <ItemTemplate>
                                <asp:Label ID="lblRaisedDate" runat="server" Text='<%#Eval("Grievance_raised_date1")%>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Left" Width="12%" />
                            <ItemStyle HorizontalAlign="Left" Width="12%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Reply" Visible="false">
                            <ItemTemplate>
                                <asp:Label ID="lblReply" runat="server" Text='<%#Eval("Grievance_reply")%>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Left" Width="25%" />
                            <ItemStyle HorizontalAlign="Left" Width="25%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Grievance Closed Date">
                            <ItemTemplate>
                                <asp:Label ID="lbl_closed_date" runat="server" Text='<%#Eval("Grievance_closed_date1")%>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Left" Width="12%" />
                            <ItemStyle HorizontalAlign="Left" Width="12%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="View">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnK_btn_View" Text="View" OnCommand="lnK_btn_View_Command" runat="server" CommandArgument='<%#Eval("Grievance_Id")%>'
                                    CommandName="View"></asp:LinkButton>                                
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Left" Width="5%" />
                            <ItemStyle HorizontalAlign="Left" Width="5%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Close">
                            <ItemTemplate>
                                <asp:Label ID="lbl_closed_by" runat="server" Text='<%#Eval("Grievance_Closed_by")%>' Visible="false"></asp:Label>     
                                <asp:Label ID="lbl_close" runat="server"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Left" Width="12%" />
                            <ItemStyle HorizontalAlign="Left" Width="12%" />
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
    <div> 
        <!-- Link to open the modal -->
        <asp:Button ID="Button2" runat="server" Text="Button" Style="display: none;" />
        <cc1:ModalPopupExtender ID="ModalPopupExtender2" runat="server" CancelControlID="Button3"
            TargetControlID="Button2" PopupControlID="Panel1" BackgroundCssClass="modalBackground">
        </cc1:ModalPopupExtender>
        <asp:Panel ID="Panel1" runat="server" CssClass="modalPopup2" align="center" Style="display: none">
           <div class="content-grid accordian-wrapper master-pages" style="padding:0px 10px 10px 10px;">
                <h2 data-id="basic-info" class="accordian-heading">Grievance Details</h2>
                <div class="accordian-content" id="Div2" runat="server">
            <br />
            <div class="keepmeleft" id="RegForm" runat="server">
                    <table>
                        <tr>
                           <td style="width:30%">
                            <label>विषय / Subject <span class="star"></span></label>
                               </td>
                            <td style="width:70%">
                            <asp:Label ID="lbl_subject" runat="server"></asp:Label>                            
                                </td>
                        </tr>
                        <tr>
                            <td style="width:30%">
                            <label>मोबाइल नंबर / Mobile No. <span class="star"></span></label>
                                </td>
                            <td style="width:70%">
                            <asp:label ID="lbl_mobileNo" runat="server"></asp:label><br />
                                </td>
                        </tr>
                        <tr>
                            <td style="width:30%">
                            <label>ईमेल आईडी / Email ID <span class="star"></span></label>
                                </td>
                            <td style="width:70%">
                            <asp:Label ID="lbl_emailId" runat="server"></asp:Label>                            
                                </td>
                        </tr>
                        <tr>
                            <td style="width:30%">
                            <label>विवरण / Details <span class="star"></span></label>
                                </td>
                            <td style="width:70%">
                            <asp:Label ID="lbl_Details" runat="server"></asp:Label>                            
                                </td>
                        </tr>
                        <tr>
                            <td style="width:30%">
                            <label>शिकायत फाइल / Grievance File <span class="star"></span></label>
                                </td>
                            <td style="width:70%">
                           <a id="anc_FileUpload1" runat="server" target="_blank">
                            <asp:Label ID="lbl_FileUpload1" runat="server" Text="View"></asp:Label>
                        </a>
                                <asp:Label ID="lbl_FileUpload2" runat="server" Text="" Visible="false"></asp:Label>
                                </td>
                        </tr>
                        <tr>
                            <td style="width:30%">
                            <label>जवाब / Reply <span class="star"></span></label>                           
                                </td>
                            <td style="width:70%">
                            <asp:Label ID="lbl_reply" runat="server"></asp:Label>                        
                                </td>
                        </tr>
                        <tr>
                            <td style="width:30%">
                            <label>जवाब की तारीख/ Reply Date <span class="star"></span></label>                           
                                </td>
                            <td style="width:70%">
                            <asp:Label ID="lbl_replydate" runat="server"></asp:Label>                        
                                </td>
                        </tr>
                        <tr>
                            <td style="width:30%">
                            <label>जवाब फ़ाइल/ Reply file<span class="star"></span></label>                           
                                </td>
                            <td style="width:70%">
                            <a id="anc_reply_filename" runat="server" target="_blank">
                            <asp:Label ID="lbl_reply_filename" runat="server" Text="View"></asp:Label>
                        </a>     
                                <asp:Label ID="lbl_reply_filename1" runat="server" Text="" Visible="false"></asp:Label>
                                </td>
                        </tr>
                        <tr>
                            <td style="width:30%">
                            <label>अतिरिक्त फ़ाइल/ Additional file<span class="star"></span></label>                           
                                </td>
                            <td style="width:70%">
                            <a id="anc_additional_filename" runat="server" target="_blank">
                            <asp:Label ID="lbl_additional_filename" runat="server" Text="View"></asp:Label>
                        </a>     
                                <asp:Label ID="lbl_additional_filename1" runat="server" Text="" Visible="false"></asp:Label>
                                </td>
                        </tr>
                        <tr>
                            <td colspan="2" style="padding-left:40%">
                            <asp:Button ID="Button3" runat="server" Text="रद्द करना / Cancel" />                            
                                </td>
                        </tr>
                    </table>
                </div>
                    </div>
               </div>
        </asp:Panel>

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

