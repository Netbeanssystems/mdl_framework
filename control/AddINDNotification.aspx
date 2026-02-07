<%@ Page Title="" Language="C#" MasterPageFile="~/control/Admin.master" AutoEventWireup="true" CodeFile="AddINDNotification.aspx.cs" Inherits="control_AddINDNotification" ValidateRequest="false" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register TagPrefix="FCKeditorV2" Namespace="FredCK.FCKeditorV2" Assembly="FredCK.FCKeditorV2" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server"></asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
     

    <div class="container_16">
        <div class="thenotationbox">
            <h1>Add IND Notification</h1>
            <div class="grid_8">

                <div id="divSuccess" runat="server" visible="false" class="notification msgsuccess"></div>
                <div id="divError" runat="server" visible="false" class="notification msgerror"></div>
                <div id="divForm" runat="server" class="formholder">
                    <div class="fullview">
                        <ul>
                            <li style="display:none;">
                                <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                    <ContentTemplate>
                                        <label class="formLabel" for="normal">Tender Category<span class="star"></span> </label>
                                        <asp:DropDownList ID="ddlCategory" runat="server">
                                            <asp:ListItem Value="11" Selected="True">Indigenisation</asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:RequiredFieldValidator ID="rfdtenderCategory" ControlToValidate="ddlCategory" runat="server" InitialValue="0" ErrorMessage="Please Enter Tender Category." Display="Dynamic"> </asp:RequiredFieldValidator>
                                    </ContentTemplate>
                                </asp:UpdatePanel>
                            </li>
                            <li>
                                <label class="formLabel" for="normal">Tender No. <span class="star"></span></label>
                              <%--  <asp:TextBox ID="txtTenderNo" runat="server"></asp:TextBox>--%>
                                 <FCKeditorV2:FCKeditor ID="txtTenderNo" runat="server" BasePath="~/control/fckeditor/"
                                    Height="300px" SkinPath="skins/office2007/">
                                </FCKeditorV2:FCKeditor>
                               <%-- <asp:RequiredFieldValidator ID="rfd1" ControlToValidate="txtTenderNo" runat="server" ErrorMessage="Please Enter Tender No." Display="Dynamic"> </asp:RequiredFieldValidator>--%>
                            </li> 
                            <li>
                                <label class="formLabel" for="normal">Tender No. (More Info.) <span class="star"></span></label>
                                 <FCKeditorV2:FCKeditor ID="txtTenderMoreInfo" runat="server" BasePath="~/control/fckeditor/"
                                    Height="300px" SkinPath="skins/office2007/">
                                </FCKeditorV2:FCKeditor>
                               <%-- <asp:TextBox ID="txtTenderMoreInfo" runat="server"></asp:TextBox>--%>
                            </li> 
                            <li>
                                <label class="formLabel" for="normal">Work Description <span class="star"></span></label>
                                <FCKeditorV2:FCKeditor ID="txtWorkDescription" runat="server" BasePath="~/control/fckeditor/"
                                    Height="300px" SkinPath="skins/office2007/">
                                </FCKeditorV2:FCKeditor>
                            </li>
                            <li>
                                <label class="formLabel" for="normal">Work Description Hindi <span class="star"></span></label>
                                <FCKeditorV2:FCKeditor ID="txtworkdescHindi" runat="server" BasePath="~/control/fckeditor/"
                                    Height="300px" SkinPath="skins/office2007/">
                                </FCKeditorV2:FCKeditor>
                            </li>
                            <li>
                                <label class="formLabel" for="normal">
                                    <asp:Label ID="lblTenderDate" runat="server"></asp:Label>
                                    <span class="star"></span>
                                </label>
                               <%-- <asp:TextBox ID="txtTenderDateTime" MaxLength="20" autocomplete="off" runat="server"></asp:TextBox>
                                <cc1:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtTenderDateTime"
                                    Format="dd/MM/yyyy">
                                </cc1:CalendarExtender>--%>

                                <asp:TextBox
                                    ID="txtTenderDateTime"
                                    runat="server"
                                    MaxLength="10"
                                    placeholder="DD/MM/YYYY"
                                    onkeyup="formatDate(this)">
                                </asp:TextBox>

                                <asp:RequiredFieldValidator
                                    runat="server"
                                    ControlToValidate="txtTenderDateTime"
                                    ValidationGroup="submit"
                                    ErrorMessage="Please enter Tender Date"
                                    Display="Dynamic" />

                                <asp:RegularExpressionValidator
                                    runat="server"
                                    ControlToValidate="txtTenderDateTime"
                                    ValidationGroup="submit"
                                    ErrorMessage="Date must be DD/MM/YYYY"
                                    ValidationExpression="^(0[1-9]|[12][0-9]|3[01])/(0[1-9]|1[0-2])/\d{4}$"
                                    Display="Dynamic" />
                            </li>

                            <li>
                                <label class="formLabel" for="normal">Tender Closing Date<span class="star"></span></label>
                              <%--  <asp:TextBox ID="txt_Closing_date" MaxLength="10" autocomplete="off" runat="server"></asp:TextBox>
                                <cc1:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txt_Closing_date"
                                    Format="dd/MM/yyyy">
                                </cc1:CalendarExtender>--%>


                                <asp:TextBox
                                    ID="txt_Closing_date"
                                    runat="server"
                                    MaxLength="10"
                                    placeholder="DD/MM/YYYY"
                                    onkeyup="formatDate(this)">
                                </asp:TextBox>

                                <asp:RequiredFieldValidator
                                    runat="server"
                                    ControlToValidate="txt_Closing_date"
                                    ValidationGroup="submit"
                                    ErrorMessage="Enter Closing Date"
                                    Display="Dynamic" />

                                <asp:RegularExpressionValidator
                                    runat="server"
                                    ControlToValidate="txt_Closing_date"
                                    ValidationGroup="submit"
                                    ErrorMessage="Format must be DD/MM/YYYY"
                                    ValidationExpression="^(0[1-9]|[12][0-9]|3[01])/(0[1-9]|1[0-2])/\d{4}$"
                                    Display="Dynamic" />
                            </li>

                            <li>
                                <label class="formLabel" for="normal">Tender Closing Time<span class="star"></span></label>
                                 <asp:TextBox ID="txtTenderClosingTime" onkeypress="validateKeypressAllTime();" MaxLength="6" autocomplete="off" runat="server"></asp:TextBox>
                              <%--  <asp:TextBox
                                    ID="txtTenderClosingTime"
                                    runat="server"
                                    MaxLength="5"
                                    placeholder="HH:MM"
                                    onkeyup="formatTime(this)">
                                </asp:TextBox>

                                <asp:RequiredFieldValidator
                                    runat="server"
                                    ControlToValidate="txtTenderClosingTime"
                                    ValidationGroup="submit"
                                    ErrorMessage="Enter Closing Time"
                                    Display="Dynamic" />

                                <asp:RegularExpressionValidator
                                    runat="server"
                                    ControlToValidate="txtTenderClosingTime"
                                    ValidationGroup="submit"
                                    ErrorMessage="Time must be HH:MM (24-hr)"
                                    ValidationExpression="^([01]?[0-9]|2[0-3]):[0-5][0-9]$"
                                    Display="Dynamic" />--%>

                            </li>
                            <li>
                                <label class="formLabel" for="normal">Tender Archive Date<span class="star"></span></label>
                                <%--  <asp:TextBox ID="txtarchivedate" MaxLength="10" autocomplete="off" runat="server"></asp:TextBox>
                                <cc1:CalendarExtender ID="CalendarExtender3" runat="server" TargetControlID="txtarchivedate"
                                    Format="dd/MM/yyyy">
                                </cc1:CalendarExtender>--%>

                                <asp:TextBox
                                    ID="txtarchivedate"
                                    runat="server"
                                    MaxLength="10"
                                    placeholder="DD/MM/YYYY"
                                    onkeyup="formatDate(this)">
                                </asp:TextBox>

                                <asp:RequiredFieldValidator
                                    runat="server"
                                    ControlToValidate="txtarchivedate"
                                    ValidationGroup="submit"
                                    ErrorMessage="Enter Archive Date"
                                    Display="Dynamic" />

                                <asp:RegularExpressionValidator
                                    runat="server"
                                    ControlToValidate="txtarchivedate"
                                    ValidationGroup="submit"
                                    ErrorMessage="Format must be DD/MM/YYYY"
                                    ValidationExpression="^(0[1-9]|[12][0-9]|3[01])/(0[1-9]|1[0-2])/\d{4}$"
                                    Display="Dynamic" />
                            </li>
                            <li>
                                <label class="formLabel" for="normal">Tender Fee <span class="star"></span></label>
                                <asp:TextBox ID="txtTenderFee" MaxLength="32" onkeypress="validateKeypressAllmoney();" autocomplete="off" runat="server"></asp:TextBox>
                            </li>
                            <li>
                                <label class="formLabel" for="normal">EMD <span class="star"></span></label>
                                <asp:TextBox ID="txtEMD" onkeypress="validateKeypressAllSymbol();" MaxLength="64" autocomplete="off" runat="server"></asp:TextBox>
                            </li>
                            

                             <li>
                                <label class="formLabel" for="normal"> Link Name (If Any) <span class="star"></span></label>
                                <asp:TextBox ID="txtLinkName" onkeypress="validateKeypressAllSymbol();" MaxLength="64" autocomplete="off" runat="server" ></asp:TextBox>
                            </li>
                            <li>
                                <label class="formLabel" for="normal"> Link URL (If Any) <span class="star"></span></label>
                                <asp:TextBox ID="txtLinkURL" MaxLength="64" autocomplete="off" runat="server"></asp:TextBox>
                            </li>



                            <li>
                                <div class="tablewrap">
                                    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                        <ContentTemplate>
                                            <asp:GridView ID="GvBindDocuments" runat="server" AutoGenerateColumns="false" Visible="false" class="classic-table">
                                                <Columns>
                                                    <asp:TemplateField HeaderText="Document Title">
                                                        <ItemTemplate>
                                                            <asp:TextBox ID="txtDocumentTitle" Text='<%#Eval("Document_Name") %>' MaxLength="6" autocomplete="off" runat="server"></asp:TextBox>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Documemt File">
                                                        <ItemTemplate>
                                                            <div class="pdfspoorty">
                                                                <asp:Label ID="lblDocument_PDF" runat="server" Text='<%#Eval("Document_PDF") %>'></asp:Label>
                                                            </div>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Remove">
                                                        <ItemTemplate>
                                                            <asp:ImageButton ID="imgbtndelete" runat="server" CommandArgument='<%# Eval("Document_id") %>'
                                                                ImageUrl="images/delete.png" OnClientClick="return confirm('Are you sure you want to remove this file?')"
                                                                OnClick="imgbtndelete_Click" />
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>
                                        </ContentTemplate>
                                    </asp:UpdatePanel>
                                </div>
                            </li>
                            <li class="thefilesupplier">
                                <label>Enter Numbers of documents you want</label>
                                <asp:TextBox ID="txtNumbsers" MaxLength="6" autocomplete="off"  onkeypress="validateKeypressAllNumber();" runat="server" />
                                <asp:Button ID="btnGenerateRow" runat="server" OnClick="GenerateRows" Text="Generate Rows" />
                                <div class="tablewrap">
                                    <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="false" class="classic-table">
                                        <Columns>
                                            <asp:TemplateField HeaderText="Document Title">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="txtTitle" MaxLength="6" autocomplete="off" runat="server"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Documemt File <br/> (Allowed only PDF file)">
                                                <ItemTemplate>
                                                    <asp:FileUpload ID="fuTitleFile" runat="server" onchange="validatefile(this.id)" />
                                                    <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ErrorMessage="Invalid File!"
                                        ValidationExpression="^[^.]+([.]PDF|[.]pdf)$" ControlToValidate="fuTitleFile"></asp:RegularExpressionValidator>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                    </asp:GridView>
                                </div>

                            </li>
                        </ul>
                    </div>
                </div>
            </div>
            <div class="grid_8" runat="server" id="divUpdate">
                <div class="formholder">
                    <div class="fullview">
                        <ul>
                            
                            <li class="fullswdthis">
                                <label class="formLabel" for="normal">Add more Work Description <span class="star"></span></label>
                                <FCKeditorV2:FCKeditor ID="txtUpdatedWordDescription" runat="server" BasePath="~/control/fckeditor/"
                                    Height="300px" SkinPath="skins/office2007/">
                                </FCKeditorV2:FCKeditor>
                            </li>
                            <li>
                                <label class="formLabel" for="normal">Extended Tender Closing Date & Time <span class="star"></span></label>
                                 <FCKeditorV2:FCKeditor ID="txtUpdatedClosingDate" runat="server" BasePath="~/control/fckeditor/"
                                    Height="300px" SkinPath="skins/office2007/">
                                </FCKeditorV2:FCKeditor>
                            </li>
                        </ul>
                    </div>
                </div>
            </div>
        </div>
        <div class="clear"></div>
        <ul class="centeredalgnbtn">
            <li>
                <asp:Button ID="btnUpload" runat="server" Text="Upload" OnClick="btnUpload_Click" /></li>
        </ul>
    </div>

    <script>
        function validatefile(id) {
            var uploadField = document.getElementById(id);
            var filePath = uploadField.value;
            var fileSize = uploadField.files[0].size
            var allowedExtensions = /(\.pdf|\.pdf)$/i;
            if (!allowedExtensions.exec(filePath)) {
                alert("Only '.pdf' formats are allowed.");
                uploadField.value = '';
            }
            else {
                if (fileSize > 2000000) {
                    alert("Maximum file size limit is 2 MB.");
                    uploadField.value = "";
                };
            }
        }
    </script>

    <script>
        function formatDate(input) {
            let v = input.value.replace(/\D/g, '');

            if (v.length >= 3 && v.length <= 4)
                input.value = v.substring(0, 2) + '/' + v.substring(2);
            else if (v.length > 4)
                input.value = v.substring(0, 2) + '/' + v.substring(2, 4) + '/' + v.substring(4, 8);
            else
                input.value = v;
        }
    </script>




</asp:Content>
