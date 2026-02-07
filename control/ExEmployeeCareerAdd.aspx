<%@ Page Title="" Language="C#" MasterPageFile="~/control/Admin.master" AutoEventWireup="true"
    CodeFile="ExEmployeeCareerAdd.aspx.cs" Inherits="control_ExEmployeeCareerAdd" %>

<%@ Register Assembly="FredCK.FCKeditorV2" Namespace="FredCK.FCKeditorV2" TagPrefix="FCKeditorV2" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div class="container_16">
        <div class="titlePage">
            <h2>
                Add ExEmployee Career
            </h2>
            <div class="clear">
            </div>
        </div>
        <div id="divSuccess" runat="server" visible="false" class="notification msgsuccess">
        </div>
        <div id="divError" runat="server" visible="false" class="notification msgerror">
        </div>
        <div class="valid_box" runat="server" id="success" visible="false">
            <asp:Label ID="lbl_success" runat="server"></asp:Label>
        </div>
        <div class="error_box" runat="server" id="error" visible="false">
            <asp:Label ID="lbl_error" runat="server"></asp:Label>
        </div>
        <div class="container formholder therootkeeper">
            <div class="fullview">
                <ul>
                    <li>
                        <label class="formLabel" for="normal">
                            <asp:Label ID="lblCategory" runat="server" Text="Select Category" CssClass="lblclass"></asp:Label>
                            <span class="star">*</span>
                        </label>
                        <asp:DropDownList ID="ddl_Category" runat="server">
                        </asp:DropDownList>
                        <br />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" ControlToValidate="ddl_Category"
                            runat="server" ErrorMessage="Please Select Category" Display="Dynamic" SetFocusOnError="true"
                            InitialValue="0"></asp:RequiredFieldValidator>
                    </li>
                    <li>
                        <label class="formLabel" for="normal">
                            <asp:Label ID="lblDateOfPosting" runat="server" Text="Date of Posting" CssClass="lblclass"></asp:Label>
                            <span class="star">*</span>
                        </label>
                       <%-- <asp:TextBox ID="txtDateOfPosting" runat="server"></asp:TextBox><br />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ControlToValidate="txtDateOfPosting"
                            runat="server" ErrorMessage="Please Select Date of Posting" Display="Dynamic"
                            SetFocusOnError="true"> </asp:RequiredFieldValidator>
                        <cc1:CalendarExtender ID="CalendarExtender1" runat="server" TargetControlID="txtDateOfPosting"
                            Format="dd/MM/yyyy">
                        </cc1:CalendarExtender>--%>


                         <asp:TextBox ID="txtDateOfPosting"
                             runat="server"
                             MaxLength="10"
                             placeholder="DD/MM/YYYY"
                             onkeyup="formatDate(this)">
                         </asp:TextBox>

                        <asp:RequiredFieldValidator
                            runat="server"
                            ControlToValidate="txtDateOfPosting"
                            ValidationGroup="submit"
                            ErrorMessage="Please enter Date of Posting"
                            Display="Dynamic" />

                        <asp:RegularExpressionValidator
                            runat="server"
                            ControlToValidate="txtDateOfPosting"
                            ValidationGroup="submit"
                            ErrorMessage="Date must be DD/MM/YYYY"
                            ValidationExpression="^(0[1-9]|[12][0-9]|3[01])/(0[1-9]|1[0-2])/\d{4}$"
                            Display="Dynamic" />
                    </li>
                     <li>
                        <label class="formLabel" for="normal">
                            <asp:Label ID="Label2" runat="server" Text="Date of Closing" CssClass="lblclass"></asp:Label>
                            <span class="star">*</span>
                        </label>
                      <%--  <asp:TextBox ID="txtclosingdate" runat="server"></asp:TextBox><br />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ControlToValidate="txtclosingdate"
                            runat="server" ErrorMessage="Please Select Date of Posting" Display="Dynamic"
                            SetFocusOnError="true"> </asp:RequiredFieldValidator>
                        <cc1:CalendarExtender ID="CalendarExtender2" runat="server" TargetControlID="txtclosingdate"
                            Format="dd/MM/yyyy">
                        </cc1:CalendarExtender>--%>

                          <asp:TextBox ID="txtclosingdate"
                              runat="server"
                              MaxLength="10"
                              placeholder="DD/MM/YYYY"
                              onkeyup="formatDate(this)">
                          </asp:TextBox>

                         <asp:RequiredFieldValidator
                             runat="server"
                             ControlToValidate="txtclosingdate"
                             ValidationGroup="submit"
                             ErrorMessage="Please enter Closing Date"
                             Display="Dynamic" />

                         <asp:RegularExpressionValidator
                             runat="server"
                             ControlToValidate="txtclosingdate"
                             ValidationGroup="submit"
                             ErrorMessage="Date must be DD/MM/YYYY"
                             ValidationExpression="^(0[1-9]|[12][0-9]|3[01])/(0[1-9]|1[0-2])/\d{4}$"
                             Display="Dynamic" />

                     </li>
                     <li>
                        <label class="formLabel" for="normal">
                            <asp:Label ID="Label3" runat="server" Text="Date of Archive" CssClass="lblclass"></asp:Label>
                            <span class="star">*</span>
                        </label>
                      <%--  <asp:TextBox ID="txtarchivedate" runat="server"></asp:TextBox><br />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ControlToValidate="txtarchivedate"
                            runat="server" ErrorMessage="Please Select Date of Posting" Display="Dynamic"
                            SetFocusOnError="true"> </asp:RequiredFieldValidator>
                        <cc1:CalendarExtender ID="CalendarExtender3" runat="server" TargetControlID="txtarchivedate"
                            Format="dd/MM/yyyy">
                        </cc1:CalendarExtender>--%>

                           <asp:TextBox ID="txtarchivedate"
        runat="server"
        MaxLength="10"
        placeholder="DD/MM/YYYY"
        onkeyup="formatDate(this)">
    </asp:TextBox>

    <asp:RequiredFieldValidator
        runat="server"
        ControlToValidate="txtarchivedate"
        ValidationGroup="submit"
        ErrorMessage="Please enter Archive Date"
        Display="Dynamic" />

    <asp:RegularExpressionValidator
        runat="server"
        ControlToValidate="txtarchivedate"
        ValidationGroup="submit"
        ErrorMessage="Date must be DD/MM/YYYY"
        ValidationExpression="^(0[1-9]|[12][0-9]|3[01])/(0[1-9]|1[0-2])/\d{4}$"
        Display="Dynamic" />

                    </li>
                    <li>
                        <label class="formLabel hightadjuster" for="normal">
                            <asp:Label ID="lblNotification" runat="server" Text="Notification" CssClass="lblclass"></asp:Label>
                        </label>
                        <FCKeditorV2:FCKeditor ID="txtNotification" runat="server" BasePath="~/control/fckeditor/"
                            Height="300px" SkinPath="skins/office2007/">
                        </FCKeditorV2:FCKeditor>
                    </li>
                    <li>
                        <label class="formLabel hightadjuster" for="normal">
                            <asp:Label ID="Label1" runat="server" Text="Notification Hindi" CssClass="lblclass"></asp:Label>
                        </label>
                        <FCKeditorV2:FCKeditor ID="txtnotiHindi" runat="server" BasePath="~/control/fckeditor/"
                            Height="300px" SkinPath="skins/office2007/">
                        </FCKeditorV2:FCKeditor>
                    </li>
                    <li>
                        <label class="formLabel" for="normal">
                            Select Type
                        </label>
                        <asp:RadioButtonList ID="rbtnFile_Link" runat="server" RepeatDirection="Horizontal"
                            OnSelectedIndexChanged="rbtnFile_Link_SelectedIndexChanged" AutoPostBack="true">
                            <asp:ListItem Value="File" Text="File Upload"></asp:ListItem>
                            <asp:ListItem Value="Link" Text="Link"></asp:ListItem>
                        </asp:RadioButtonList>
                    </li>
                    <li id="liFileUpload" runat="server" visible="false">
                        <label class="formLabel" for="normal">
                            File Upload
                        </label>
                        <asp:FileUpload ID="fileuploadJobs" runat="server" accept="application/pdf,application/vnd.ms-excel" />
                        <asp:Label ID="lblFileLink" runat="server" Visible="false"></asp:Label>
                        <asp:ImageButton ID="imgbtnFiledelete" runat="server" ImageUrl="images/delete.png"
                            ToolTip="Delete File" OnClientClick="return confirm('Are you sure you want to remove this file?')"
                            OnClick="imgbtnFiledelete_Click" Visible="false" />
                    </li>
                    <li id="lilink" runat="server" visible="false">
                        <label class="formLabel" for="normal">
                            Link
                        </label>
                        <asp:TextBox ID="txtLink" runat="server"></asp:TextBox>
                    </li>
                    <li class="submit thsubtkppr">
                        <asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClick="btnSubmit_Click" />
                    </li>
            </div>
        </div>
    </div>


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
