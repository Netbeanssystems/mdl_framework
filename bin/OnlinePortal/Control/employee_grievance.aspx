<%@ Page Title="" Language="C#" MasterPageFile="~/OnlinePortal/Control/Admin.master" AutoEventWireup="true" CodeFile="employee_grievance.aspx.cs" Inherits="OnlinePortal_Control_employee_grievance" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
      <!-- Remember to include jQuery :) -->
    <script type="text/javascript" src="../js/bootstrap.min.js"></script>
    <link rel="stylesheet" href="../css/bootstrap.min.css" />
    <link href="../css/ui-lightness/jquery-ui-1.8.19.custom.css" rel="stylesheet" type="text/css" />
    <script src="../js/jquery-ui-1.8.19.custom.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        function openModal() {
            $('[id*=myModal]').modal('show');
        }
    </script>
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
            /*padding-left: 10px;*/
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
            input#ctl00_ContentPlaceHolder1_btnCancel {
                -webkit-appearance: button;
                cursor: pointer;
                top: 0;
                font-size: 0;;
                right: 0;
                height: 30px;
                width: 30px;
                z-index: 10;
                padding: 0;
                position: absolute;
                border: none;
                background: url(../images/close.svg)!important;
            }

            div#ctl00_ContentPlaceHolder1_Panel2 {
    height: auto;
            }

    </style>
    <div id="div_All" runat="server" visible="true">
        <div class="title-grid">
            Employee Grievance List
        </div>
        <div>
            <label>The average no. of days of the replies:</label>
            <asp:Label ID="lbl_averagedays" runat="server"></asp:Label>
        </div>
        <div style="padding-left: 80%">
            <strong><a href="Archieve_grievance.aspx" class="button">Archieve Grievance</a></strong>
        </div>
        <div class="content-grid accordian-wrapper master-pages">
            <div align="center">
                <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;" Font-Bold="true" ForeColor="Red"></asp:Label>
                <br />
                <asp:Label Font-Bold="true" ID="lbl_count" runat="server" Visible="false"></asp:Label>
            </div>
            <h2 data-id="basic-info" class="accordian-heading">सूची / Grievance List</h2>
            <div class="accordian-content" id="datetails" runat="server">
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
                                <asp:TextBox ID="txt_EmailId" runat="server" style="width:100%" placeholder="Email ID"></asp:TextBox>
                            </td>
                            <td>
                                <asp:TextBox ID="txt_MobileNo" runat="server" style="width:100%" placeholder="Mobile No"></asp:TextBox>
                            </td>
                            <td>
                                <asp:TextBox ID="txt_DateOfGrievanceFrom" runat="server" style="width:100%" placeholder="Grievance Raised Date From"></asp:TextBox>
                            </td>
                            <td>
                                <asp:TextBox ID="txt_DateOfGrievanceTo" runat="server" style="width:100%" placeholder="Grievance Raised Date To"></asp:TextBox>
                            </td>
                            <td>
                                <asp:Button ID="btn_search" runat="server" CausesValidation="false" class="button-sub marTop0"
                                    Text="खोज / Search" OnClick="btn_search_Click" /></td>
                        </tr>
                    </table>
                    <%--  <asp:TextBox ID="txt_search" runat="server" CssClass="width300" placeholder="Enter Employee Id and Search..." Visible="false"></asp:TextBox>--%>
                </div>
                <hr style="color: gray; border: solid;" />
                <asp:GridView ID="gd_employee_grievance_list" runat="server" Width="100%" border="1" CssClass="table-list" PageSize="20" AllowPaging="true"
                    AutoGenerateColumns="False" AlternatingRowStyle-CssClass="odd" OnRowCommand="gd_employee_grievance_list_RowCommand"
                    OnRowDataBound="gd_employee_grievance_list_RowDataBound" DataKeyNames="Grievance_Id" OnRowCreated="gd_employee_grievance_list_RowCreated">
                    <EmptyDataTemplate>
                        <label>No Record Found</label>
                    </EmptyDataTemplate>
                    <Columns>
                        <asp:TemplateField HeaderText="क्र. सं. / Sr.No">
                            <ItemTemplate>
                                <asp:Label ID="lbl_Sr_No" runat="server" Text='<%#Eval("Sr_No")%>' Visible="true"></asp:Label>
                                <asp:Label ID="lbl_GrievanceId" runat="server" Text='<%#Eval("Grievance_Id")%>' Visible="false"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Left" Width="2%" />
                            <ItemStyle HorizontalAlign="Left" Width="2%" />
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
                            <HeaderStyle HorizontalAlign="Left" Width="15%" />
                            <ItemStyle HorizontalAlign="Left" Width="15%" />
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
                            <HeaderStyle HorizontalAlign="Left" Width="10%" />
                            <ItemStyle HorizontalAlign="Left" Width="10%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Reply" Visible="false">
                            <ItemTemplate>
                                <asp:Label ID="lblReply" runat="server" Text='<%#Eval("Grievance_reply")%>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Left" Width="25%" />
                            <ItemStyle HorizontalAlign="Left" Width="25%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Grievance Closed Date" Visible="false">
                            <ItemTemplate>
                                <asp:Label ID="lbl_closed_date" runat="server" Text='<%#Eval("Grievance_closed_date1")%>'></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Left" Width="10%" />
                            <ItemStyle HorizontalAlign="Left" Width="10%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="View">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnK_btn_View" Text="View" OnCommand="lnK_btn_View_Command" runat="server" CommandArgument='<%#Eval("Grievance_Id")%>'
                                    CommandName="View"></asp:LinkButton>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Left" Width="5%" />
                            <ItemStyle HorizontalAlign="Left" Width="5%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Reply">
                            <ItemTemplate>
                                <asp:Label ID="lbl_reply_Sts" runat="server" Text='<%#Eval("Grievance_reply_sts")%>' Visible="false"></asp:Label>
                                <asp:LinkButton ID="lnl_btn_Reply" Text="Reply" OnCommand="lnl_btn_Reply_Command" runat="server" CommandArgument='<%#Eval("Grievance_Id")%>'
                                    CommandName="reply"></asp:LinkButton>
                                <asp:LinkButton ID="lnk_btn_replygiven" Text="Reply given" OnCommand="lnk_btn_replygiven_Command" runat="server" CommandArgument='<%#Eval("Grievance_Id")%>'
                                    CommandName="reply" Visible="false"></asp:LinkButton>
                                <%-- <a id="hrfReply" runat="server" href="#" onclick="ReplyPopup(this.id);">Open Modal</a>
                                <asp:Label ID="lblGrievance_Id" runat="server" Text='<%#Eval("Grievance_Id")%>'></asp:Label>--%>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="7%" />
                            <ItemStyle HorizontalAlign="Center" Width="7%" />
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Status">
                            <ItemTemplate>                                
                                <asp:Label ID="lbl_openclose" runat="server"></asp:Label>
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="7%" />
                            <ItemStyle HorizontalAlign="Center" Width="7%" />
                        </asp:TemplateField>                        
                                <asp:TemplateField HeaderText="Close" Visible="false">
                            <ItemTemplate>
                                <asp:Label ID="lbl_closed_Sts" runat="server" Text='<%#Eval("Grievance_closed_sts")%>' Visible="false"></asp:Label>
                                <asp:LinkButton ID="lnK_btn_Close" Text="Close" OnCommand="lnK_btn_Close_Command" runat="server" CommandArgument='<%#Eval("Grievance_Id")%>'
                                    CommandName="Close"></asp:LinkButton>                                
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Center" Width="7%" />
                            <ItemStyle HorizontalAlign="Center" Width="7%" />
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
        <asp:HiddenField ID="hfGrievance_Id" runat="server" />
        <br />
        <asp:Button ID="Button1" runat="server" Text="Button" Style="display: none;" />
        <cc1:ModalPopupExtender ID="ModalPopupExtender1" runat="server"
            TargetControlID="Button1" PopupControlID="Panel2" BackgroundCssClass="modalBackground">
        </cc1:ModalPopupExtender>
        <asp:Panel ID="Panel2" runat="server" CssClass="modalPopup2" align="center" Style="display: none">
            <div class="content-grid accordian-wrapper master-pages" style="padding: 0px 10px 10px 10px;">
                <h2 data-id="basic-info" class="accordian-heading">Reply</h2>
                <div class="accordian-content" id="Div2" runat="server">
                    <br />
                    <br />
                    <table>
                        <tr id="tr_reply" runat="server">
                            <td style="width: 150px; text-align: center; padding: 5px">
                                <div class="notification msgerror" runat="server" id="div1" visible="false">
                                </div>
                                <label>विवरण / Details <span class="star">*</span></label>
                            </td>
                            <td style="width: 150px; text-align: center; padding: 5px">
                                <asp:TextBox ID="txt_Reply" runat="server" class="width460" cols="45"
                                    Rows="5" TextMode="MultiLine" MaxLength="3000"  ></asp:TextBox>                                
                                <asp:RegularExpressionValidator runat="server" ID="valInput" ControlToValidate="txt_Reply" ValidationExpression="^[\s\S]{0,3000}$"
                                    ErrorMessage="Please enter maximum of 3000 characters" Display="Dynamic"  ValidationGroup="submit">
                                </asp:RegularExpressionValidator>
                                <asp:RequiredFieldValidator ID="rqfv_txt_reply" runat="server"
                                    ControlToValidate="txt_Reply" ErrorMessage="Please Enter Reply" ValidationGroup="submit">
                                </asp:RequiredFieldValidator>
                            </td>
                        </tr>
<%--                        <tr id="tr_replyattachment" runat="server">
                            <td style="width: 150px; text-align: center; padding: 5px">
                                <label>Attachment <span class="star"></span></label>
                            </td>
                            <td style="width: 150px; padding: 5px">                                    
                                <asp:FileUpload ID="FileUpload1" runat="server" />
                                <span style="color: #cc1919">Only pdf, jpg,png files are allowed.</span><br />    
                                  <asp:RegularExpressionValidator ID="RegularExpressionValidator2" CssClass="error-msg" runat="server" ErrorMessage="Invalid file format." 
                                    ValidationGroup="submit" ValidationExpression="^[^.]+([.]PDF|[.]pdf|[.]png|[.]jpg||[.]jpeg)$" ControlToValidate="FileUpload1"></asp:RegularExpressionValidator>                              
                                <asp:Label ID="lbl_msg" runat="server" Visible="false"></asp:Label>

                            </td>
                        </tr>
                        <tr id="tr_additionalreplyattachment" runat="server">
                            <td style="width: 150px; text-align: center; padding: 5px">
                                <label> Additional Attachment <span class="star"></span></label>
                            </td>
                            <td style="width: 150px; padding: 5px">                                    
                                <asp:FileUpload ID="FileUpload2" runat="server" />
                                <span style="color: #cc1919">Only pdf, jpg,png files are allowed.</span><br />                                  
                                <asp:Label ID="lbl_msg1" runat="server" Visible="false"></asp:Label>

                            </td>
                        </tr>--%>
                        <tr id="tr_replyattachment" runat="server">
                            <td style="width: 150px; text-align: center; padding: 5px">
                                <label>Attachment <span class="star"></span></label>
                            </td>
                            <td style="width: 150px; padding: 5px">                                    
                                <asp:FileUpload ID="FileUpload1" runat="server" />
                                <span style="color: #cc1919">Only pdf, jpg,png files are allowed.</span><br />    
                                  <asp:RegularExpressionValidator ID="RegularExpressionValidator2" CssClass="error-msg" runat="server" ErrorMessage="Invalid file format." 
                                    ValidationGroup="submit" ValidationExpression="^[^.]+([.]PDF|[.]pdf|[.]png|[.]jpg||[.]jpeg|[.]PNG|[.]JPG||[.]JPEG)$" ControlToValidate="FileUpload1"></asp:RegularExpressionValidator>                              
                                <asp:Label ID="lbl_msg" runat="server" Visible="false"></asp:Label>

                            </td>
                        </tr>
                        <tr id="tr_additionalreplyattachment" runat="server">
                            <td style="width: 150px; text-align: center; padding: 5px">
                                <label> Additional Attachment <span class="star"></span></label>
                            </td>
                            <td style="width: 150px; padding: 5px">                                    
                                <asp:FileUpload ID="FileUpload2" runat="server" />
                                <span style="color: #cc1919">Only pdf, jpg,png files are allowed.</span><br /> 
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" CssClass="error-msg" runat="server" ErrorMessage="Invalid file format." 
                                    ValidationGroup="submit" ValidationExpression="^[^.]+([.]PDF|[.]pdf|[.]png|[.]jpg||[.]jpeg|[.]PNG|[.]JPG||[.]JPEG)$" ControlToValidate="FileUpload1"></asp:RegularExpressionValidator>                              
                                <asp:Label ID="lbl_msg1" runat="server" Visible="false"></asp:Label>

                            </td>
                        </tr>
                        <tr id="tr_replygiven" runat="server" visible="false">
                            <td style="width: 150px; text-align: center; padding: 5px; vertical-align:top">                                
                                <label>विवरण / Details </label>
                            </td>
                            <td style="width: 150px; text-align: left; padding: 5px">                               
                                <asp:Label ID="lbl_reply" runat="server" ></asp:Label>                                
                            </td>
                        </tr>
                        <tr id="tr_replyfile" runat="server" visible="false">
                            <td style="width: 150px; text-align: center; padding: 5px">
                                <label>Attachment <span class="star"></span></label>
                            </td>
                            <td style="width: 150px; padding: 5px; text-align: left;">
                                <a id="anc_reply_filename" runat="server" target="_blank">
                            <asp:Label ID="lbl_reply_filename" runat="server" Text="View"></asp:Label>
                            </a>                   
                                <asp:Label ID="lbl_reply_filename1" runat="server" Text="View"></asp:Label>
                            </td>
                        </tr>  
                        <tr id="tr_additionalFile" runat="server" visible="false">
                            <td style="width: 150px; text-align: center; padding: 5px">
                                <label>Additional Attachment <span class="star"></span></label>
                            </td>
                            <td style="width: 150px; padding: 5px; text-align: left;">
                                <a id="anc_additional_filename" runat="server" target="_blank">
                            <asp:Label ID="lbl_additional_filename" runat="server" Text="View"></asp:Label>
                            </a>                   
                                <asp:Label ID="lbl_additional_filename1" runat="server" Text="" Visible="false"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td></td>
                            <td>
                                <asp:Button ID="btnSubmit" Text="जमा करें / Submit" runat="server" OnClick="btnSubmit_Click"
                                    CssClass="button1" ValidationGroup="submit" />
                                <asp:Button ID="btnCancel" runat="server" Text="रद्द करना / Cancel" OnClick="btnCancel_Click" CssClass="button1" />
                            </td>
                        </tr>
                    </table>                    
                </div>
            </div>
        </asp:Panel>

        <!-- Link to open the modal -->
        <asp:Button ID="Button2" runat="server" Text="Button" Style="display: none;" />
        <cc1:ModalPopupExtender ID="ModalPopupExtender2" runat="server" CancelControlID="Button3"
            TargetControlID="Button2" PopupControlID="Panel1" BackgroundCssClass="modalBackground">
        </cc1:ModalPopupExtender>
        <asp:Panel ID="Panel1" runat="server" CssClass="modalPopup2" align="center" Style="display: none">
            <div class="content-grid accordian-wrapper master-pages" style="padding: 0px 10px 10px 10px;">
                <h2 data-id="basic-info" class="accordian-heading">Employee Grievance</h2>
                <div class="accordian-content" id="Div3" runat="server">
                    <br />
                    <div class="keepmeleft" id="RegForm" runat="server">
                        <table>
                            <tr>
                                <td style="width: 30%">
                                    <label>विषय / Subject <span class="star"></span></label>
                                </td>
                                <td style="width: 70%">
                                    <asp:Label ID="lbl_subject" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 30%">
                                    <label>मोबाइल नंबर / Mobile No. <span class="star"></span></label>
                                </td>
                                <td style="width: 70%">
                                    <asp:Label ID="lbl_mobileNo" runat="server"></asp:Label><br />
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 30%">
                                    <label>ईमेल आईडी / Email ID <span class="star"></span></label>
                                </td>
                                <td style="width: 70%">
                                    <asp:Label ID="lbl_emailId" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 30%">
                                    <label>विवरण / Details <span class="star"></span></label>
                                </td>
                                <td style="width: 70%">
                                    <asp:Label ID="lbl_Details" runat="server"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 30%">
                                    <label>Grievance File <span class="star"></span></label>
                                </td>
                                <td style="width: 70%">
                                    <a id="anc_FileUpload1" runat="server" target="_blank">
                                        <asp:Label ID="lbl_FileUpload1" runat="server" Text="View"></asp:Label>
                                    </a>
                                    <asp:Label ID="lbl_FileUpload2" runat="server" Text="" Visible="false"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" style="padding-left: 40%">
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

        tr[name='pending'] td {
            background: #f7d6dc !important;
        }
    </style>
</asp:Content>

