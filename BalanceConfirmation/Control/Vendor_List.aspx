<%@ Page Title="" Language="C#" MasterPageFile="~/BalanceConfirmation/Control/Admin.master" AutoEventWireup="true" CodeFile="Vendor_List.aspx.cs" Inherits="BalanceConfirmation_Control_Vendor_List" %>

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
        function FileSizeValidation(id) {
            var uploadField = document.getElementById(id);
            var filePath = uploadField.value;
            var fileSize = uploadField.files[0].size
            var allowedExtensions = /(\.xls|\.xlsx)$/i;
            if (!allowedExtensions.exec(filePath)) {
                alert('Please upload file having extensions .xls/.xlsx only.');
                uploadField.value = '';
            }
        }
    </script>
    <asp:UpdatePanel ID="updatemain" runat="server">
        <ContentTemplate>
            <div class="title-grid">विक्रेता / Vendors</div>
            <div class="content-grid accordian-wrapper master-pages">
                <div align="center">
                    <asp:Label ID="lblMessage" runat="server" Visible="false" Style="border: 1px solid; padding: 5px 15px; border-radius: 5px; margin-bottom: 10px; display: inline-block;"></asp:Label>
                    <br />
                  
                </div>
                <h2 data-id="basic-info" class="accordian-heading">Upload Vendor</h2>
                <div class="accordian-content">
                    <table width="100%" border="0" cellspacing="0" cellpadding="5">
                        <tr width="100%">
                            <td width="50%" valign="top">
                                <span class="download"><a id="href_download" runat="server">Download Vendor Sample Excel</a>
                            </td>
                            <td width="50%" valign="top"><a href="Dashboard.aspx" class="button" style="float: right">Back</a></td>
                        </tr>
                        <tr>
                            <td>
                                <br />
                            </td>
                        </tr>
                    </table>
                    <table width="100%" border="0" cellspacing="0" cellpadding="5">
                        <tr width="100%">
                            <td width="15%" valign="top">
                                <strong>Upload File</strong><span class="star">*</span>
                            </td>
                            <td width="25%" valign="top" align="left">
                                <asp:FileUpload ID="fu_file" runat="server" onchange="FileSizeValidation(this.id)"/>
                                <span style="color: #7a0a0a">Only XLS or XLSX File allowed.</span>
                                <br />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" Display="Dynamic" ValidationGroup="Add" ErrorMessage="Please upload file." ControlToValidate="fu_file"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" Display="Dynamic" ErrorMessage="Invalid File!"
                                    ValidationGroup="Add" ValidationExpression="^[^.]+([.]xls|[.]XLS|[.]xlsx|[.]XLSX)$"
                                    ControlToValidate="fu_file"></asp:RegularExpressionValidator>
                            </td>
                            <td width="20%" valign="top">
                                <asp:Button ID="btn_Submit" class="button" runat="server" ValidationGroup="Add" Text="Submit" OnClick="btn_submit_Click" /></td>
                            <td width="40%" valign="top"></td>
                        </tr>
                    </table>

                    <div>
                        <asp:HiddenField ID="hfflagXls" runat="server" />
                        <asp:HiddenField ID="hf_VendorId" runat="server" />
                         <asp:Label ID="lbl_SuccessCount" runat="server" Font-Bold="True" ForeColor="Green" Visible="false"></asp:Label>
                        <asp:Label ID="lbl_dup_Count" runat="server" Font-Bold="True" ForeColor="Red" Visible="false"></asp:Label>
                        <asp:Label ID="lbl_msg" runat="server" Font-Bold="True" ForeColor="Green" Visible="false"></asp:Label> 
                        <asp:Label ID="lbl_dupmsg" runat="server" Font-Bold="True" ForeColor="Red" Visible="false"></asp:Label> 
                    </div>
                </div>

                <h2 data-id="basic-info" class="accordian-heading">सूची / List</h2>
                <div class="accordian-content" id="details" runat="server">
                    <div>
                        <table width="100%">
                            <tr width="100%" style="margin-bottom: 10px">
                                <td width="20%"><strong>Vendor Code </strong></td>
                                <td width="30%">
                                    <asp:TextBox ID="txt_Vendor_Code" runat="server" MaxLength="20" onkeypress="validateKeypressAllNumber();" Width="200px"></asp:TextBox></td>
                                <td width="20%"><strong>Vendor Name  </strong></td>
                                <td width="30%">
                                    <asp:TextBox ID="txt_Vendor_Name" onkeypress="validateKeypressAllSymbol();" MaxLength="40" runat="server" Width="200px"></asp:TextBox></td>
                            </tr>
                            <tr style="margin-bottom: 10px">
                               <%-- <td><strong>Password  </strong></td>
                                <td>
                                    <asp:TextBox ID="txt_PAN_No" runat="server" Width="200px"></asp:TextBox></td>--%>
                                           <td><strong>Vendor Email ID  </strong></td>
                                <td>
                                    <asp:TextBox ID="txt_EmailID" runat="server" MaxLength="64"  onkeypress="validateKeypressemail();" Width="200px"></asp:TextBox></td>
                                <td><strong>Vendor Mobile No  </strong></td>
                                <td>
                                    <asp:TextBox ID="txt_MobileNo" onkeypress="validateKeypressAllNumber();" MaxLength="10" runat="server" Width="200px"></asp:TextBox></td>
                            </tr>
                            <tr style="margin-bottom: 10px">
                                <td><strong>MDL Vendor Email ID  </strong></td>
                                <td>
                                    <asp:TextBox ID="txt_MDL_VendorEmailID" runat="server" MaxLength="64"  onkeypress="validateKeypressemail();" Width="200px"></asp:TextBox></td>
                     
                            </tr>
                            <tr height="60px">
                                <td></td>
                                <td></td>
                                <td></td>
                                <td>
                                    <asp:Button ID="btnSearch" runat="server" Text="खोज / Search" CssClass="button" OnClick="btnSearch_Click" /></td>
                            </tr>
                        </table>
                    </div>

                    <div id="div_grid" runat="server">
                        <asp:Button ID="btn_approve" runat="server" class="button-sub marTop0" CausesValidation="false"
                            Text="अनुमोदन  / Approve" OnClick="btn_approve_Click" />
                        &nbsp;
                <asp:Button ID="btn_block" runat="server" class="button-sub marTop0" CausesValidation="false"
                    Text="ब्लॉक / Block" OnClick="btn_block_Click" />
                        &nbsp;
                <asp:Button ID="btn_delete" runat="server" class="button-sub marTop0" CausesValidation="false"
                    Text="मिटाना / Delete" OnClick="btn_delete_Click" />

                        <div style="float: right">
                            <span class="download">
                                <asp:LinkButton ID="lbtn_download_excel" runat="server" OnClick="lbtn_download_excel_Click"><strong>डाउनलोड / Download to XLS</strong></asp:LinkButton></span>
                        </div>
                        <br />
                        <label>Total No. Vendor  :</label> <asp:Label ID="lbl_count" runat="server"></asp:Label>
                        <br />
                        <asp:GridView ID="gd_trade_list" runat="server" Width="100%" border="1" PageSize="1000"
                            CellSpacing="0" CellPadding="0" CssClass="table-list colored-table" AlternatingRowStyle-CssClass="odd" AutoGenerateColumns="false"
                            OnRowDataBound="gd_trade_list_RowDataBound" OnRowCommand="gd_trade_list_RowCommand">
                            <Columns>
                                <asp:TemplateField>
                                    <HeaderTemplate>
                                        <asp:CheckBox ID="chkAll" onclick="javascript:SelectAllCheckboxes(this);" runat="server" />
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chk" runat="server" type="checkbox" />
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="3%" />
                                    <ItemStyle HorizontalAlign="Center" Width="3%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="क्र.सं. / Sr.No">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_Sr_No" runat="server" Text='<%#Eval("Sr_No") %>'></asp:Label>
                                        <asp:Label ID="lblid" runat="server" Text='<%# Eval("Vendor_Id")%>' Visible="false"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="3%" />
                                    <ItemStyle HorizontalAlign="Center" Width="3%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Vendor Code">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_Vendor_Code" runat="server" Text='<%#Eval("Vendor_Code") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Left" Width="12%" />
                                    <ItemStyle HorizontalAlign="Left" Width="12%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Vendor Name">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_Vendor_Name" runat="server" Text='<%#Eval("Vendor_Name") %>'></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Left" Width="14%" />
                                    <ItemStyle HorizontalAlign="Left" Width="14%" />
                                </asp:TemplateField>
                                <%--<asp:TemplateField HeaderText="Password">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_PAN_No" runat="server" Text='<%#Eval("PAN_No") %>' Style="cursor: none;"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Left" Width="10%" />
                                    <ItemStyle HorizontalAlign="Left" Width="10%" />
                                </asp:TemplateField>--%>
                                <asp:TemplateField HeaderText="MDL Vendor Email ID">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_Mdl_VendorEmailID" runat="server" Text='<%#Eval("Mdl_VendorEmailID") %>' Style="cursor: none;"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Left" Width="14%" />
                                    <ItemStyle HorizontalAlign="Left" Width="14%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Vendor Email ID">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_EmailID" runat="server" Text='<%#Eval("EmailID") %>' Style="cursor: none;"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Left" Width="14%" />
                                    <ItemStyle HorizontalAlign="Left" Width="14%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Vendor Mobile No">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_Mobile_no" runat="server" Text='<%#Eval("Mobile_no") %>' Style="cursor: none;"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Left" Width="10%" />
                                    <ItemStyle HorizontalAlign="Left" Width="10%" />
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="स्थिति / Status">
                                    <ItemTemplate>
                                        <asp:Label ID="lbl_status" runat="server" Text='<%#Eval("Status") %>' Style="cursor: none;"></asp:Label>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                    <ItemStyle HorizontalAlign="Center" Width="10%" />
                                </asp:TemplateField>

                                <asp:TemplateField HeaderText="एडिट करे / Edit">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lbtn_Edit" runat="server" CausesValidation="false" CommandArgument='<%# Eval("Vendor_Id")%>'
                                            CommandName="Modify"> Edit</asp:LinkButton>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="10%" />
                                    <ItemStyle HorizontalAlign="Center" Width="10%" />
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                        <table width="100%" border="0" cellspacing="0" cellpadding="0">
                            <tr>
                                <td align="left" valign="top">
                                </td>
                                <td align="right" valign="middle">
                                    <div class="table_pagination">
                                        <table width="100%" border="0" cellspacing="0" cellpadding="0">
                                            <tr>
                                                <td>
                                                    <asp:LinkButton ID="lbtnFirst" CssClass="prev" runat="server" CausesValidation="false"
                                                        OnClick="lbtnFirst_Click">First</asp:LinkButton>
                                                    <asp:LinkButton ID="lbtnPrevious" CssClass="prev" runat="server" CausesValidation="false"
                                                        OnClick="lbtnPrevious_Click"> &lt;&lt; </asp:LinkButton></td>
                                                <td>
                                                    <asp:DataList ID="dlPaging" runat="server" RepeatDirection="Horizontal" OnItemCommand="dlPaging_ItemCommand"
                                                        OnItemDataBound="dlPaging_ItemDataBound" Height="16px">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="lnkbtnPaging" runat="server" CommandArgument='<%# Eval("PageIndex") %>'
                                                                CommandName="Paging" CssClass="active" Text='<%# Eval("PageText") %>'></asp:LinkButton>
                                                        </ItemTemplate>
                                                    </asp:DataList></td>
                                                <td>
                                                    <asp:LinkButton ID="lbtnNext" runat="server" CssClass="next" CausesValidation="false"
                                                        OnClick="lbtnNext_Click"> &gt;&gt; </asp:LinkButton>
                                                    <asp:LinkButton ID="lbtnLast" runat="server" CssClass="next" CausesValidation="false"
                                                        OnClick="lbtnLast_Click">Last</asp:LinkButton></td>
                                            </tr>
                                        </table>
                                    </div>
                                    <asp:Label ID="lblPageInfo" Visible="false" runat="server"></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </div>
                    <div id="div_empty" runat="server" visible="false">
                        <asp:Label ID="Label1" runat="server" Style="color: red; font: bold 15px verdana;">No Record Found</asp:Label>
                    </div>
                </div>
            </div>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btn_Submit" />
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>

