<%@ Page Title="" Language="C#" MasterPageFile="~/OnlinePortal/OnlineUser.master" AutoEventWireup="true" CodeFile="Grievance_list.aspx.cs" Inherits="OnlinePortal_Grievance_list" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <!-- Remember to include jQuery :) -->
    <link href="../css/ui-lightness/jquery-ui-1.8.19.custom.css" rel="stylesheet" type="text/css" />
    <script src="../js/jquery-ui-1.8.19.custom.min.js" type="text/javascript"></script>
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
            background: url(images/close.svg);
            }
    </style>

    <div id="div_All" runat="server" visible="true" style="padding:0px;">
        <div>
            <asp:Label ID="lbl_alert" runat="server" ForeColor="Red" Font-Bold="true"   
                Text="Note* - Kindly close the grievance if satisfied.  In case of non-closure, the same will be done automatically after 30 days."></asp:Label>
        </div>
        <div class="content-grid accordian-wrapper master-pages">
            <h2 data-id="basic-info" class="accordian-heading">Add Grievance</h2>
            <div class="accordian-content" id="datetails" runat="server">
                <div align="center">
                <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;" Font-Bold="true" ForeColor="Red"></asp:Label>
                <br />
                    </div>
                <div id="div_Grievance" runat="server">
                    <div class="formholder keepmeleft" id="RegForm" runat="server" style="width: 100%; padding: 0;">
                        <asp:GridView ID="gd_grievance" runat="server" Width="100%" border="1" CssClass="table-list" PageSize="20"
                            AutoGenerateColumns="False" AlternatingRowStyle-CssClass="odd" OnRowDataBound="gd_grievance_RowDataBound">
                            <EmptyDataTemplate>
                                <label>No Record Found</label>
                            </EmptyDataTemplate>
                            <Columns>
                                <asp:TemplateField HeaderText="Sr.No" >
                                    <ItemTemplate>
                                           <asp:Label ID="lbl_Sr_No" runat="server" Text='<%#Eval("Sr_No")%>' Visible="true"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Left" Width="2%" />
                                    <ItemStyle HorizontalAlign="Left" Width="2%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Subject">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSubject" runat="server" Text='<%#Eval("Subject_name")%>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Left" Width="15%" />
                                    <ItemStyle HorizontalAlign="Left" Width="15%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Details">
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
                                <asp:TemplateField HeaderText="Grievance Closed Date">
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
                            <HeaderStyle HorizontalAlign="Left" Width="10%" />
                            <ItemStyle HorizontalAlign="Left" Width="10%" />
                        </asp:TemplateField>                                
                                 <asp:TemplateField HeaderText="Feedback">
                            <ItemTemplate>
                                <asp:Label ID="lbl_reply_Sts" runat="server" Text='<%#Eval("Grievance_reply_sts")%>' Visible="false"></asp:Label>
                                <asp:Label ID="lbl_feedback_Sts" runat="server" Text='<%#Eval("user_feedback_sts")%>' Visible="false"></asp:Label>
                                <asp:LinkButton ID="lnK_btn_feedback" Text="Feedback" OnCommand="lnK_btn_feedback_Command" runat="server" CommandArgument='<%#Eval("Grievance_Id")%>'
                                    CommandName="Feedback"></asp:LinkButton>                                
                            </ItemTemplate>
                            <HeaderStyle HorizontalAlign="Left" Width="10%" />
                            <ItemStyle HorizontalAlign="Left" Width="10%" />
                        </asp:TemplateField>
                                <asp:TemplateField HeaderText="Kindly click below and close the grievance if satisfied">
                            <ItemTemplate>                                
                                <asp:Label ID="lbl_closed_Sts" runat="server" Text='<%#Eval("Grievance_closed_sts")%>' Visible="false"></asp:Label>
                                <asp:Label ID="lbl_btn_close" runat="server" Visible="false"></asp:Label>
                                <asp:LinkButton ID="lnK_btn_Close" Text="Close" class="button" ForeColor="White" OnCommand="lnK_btn_Close_Command" runat="server" CommandArgument='<%#Eval("Grievance_Id")%>'
                                    CommandName="Close"></asp:LinkButton>                                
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
        </div>
        <div>
            <br />
            <asp:Label ID="Label1" runat="server" ForeColor="Red"
                Text="Note* - Kindly close the grievance if satisfied.  In case of non-closure, the same will be done automatically after 30 days."></asp:Label>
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
            <div class="keepmeleft" id="Div1" runat="server">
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
</asp:Content>

