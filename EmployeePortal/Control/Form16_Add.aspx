<%@ Page Title="" Language="C#" MasterPageFile="~/EmployeePortal/Control/Admin.master" AutoEventWireup="true" CodeFile="Form16_Add.aspx.cs" Inherits="EmployeePortal_Control_Form16_Add" %>

<%@ Register TagPrefix="FCKeditorV2" Namespace="FredCK.FCKeditorV2" Assembly="FredCK.FCKeditorV2" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <script type="text/javascript" src="../../js/Validation/Validation.js"></script>
    <script src="jquery.MultiFile.js" type="text/javascript"></script>
    <div id="main-content">
        <div id="main-content-inner" style="padding: 30px 0 50px 0;">
            <div class="batterlogs">

                <h3>
                    <asp:Label ID="lbl_message" runat="server" Text="Form 16"></asp:Label></h3>
                <div class="holdlogsin">

                    <asp:Label ID="lblmsg1" runat="server" Font-Bold="true"></asp:Label>
                    <ul>
                        <li>
                            <asp:Label ID="lblmsg" runat="server" Font-Bold="True" Font-Size="Small" ForeColor="#993333"></asp:Label></li>
                        <li>
                            <label>Create Financial Year</label>
                            <asp:TextBox MaxLength="10" autocomplete="off" onkeypress="validateKeypressFinyear();" ID="txt_Financial" placeholder="Financial Year" runat="server" class="width200"></asp:TextBox>
                            <asp:RequiredFieldValidator ID="rfv_txt_Financial" runat="server" ErrorMessage="Please enter Financial Year" ValidationGroup="submit"
                                ControlToValidate="txt_Financial"></asp:RequiredFieldValidator>
                        </li>
                        <li>
                            <asp:Button ID="btn_Submit" runat="server" class="button" Text="Submit" OnClick="btn_Submit_Click" align="right" ValidationGroup="submit" />
                        </li>
                        <li>
                            <label>Select Financial Year</label>
                            <asp:DropDownList ID="ddl_FinancialYear" runat="server" class="width200"></asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" InitialValue="0" ErrorMessage=" Select Financial Year" ValidationGroup="Upload" ControlToValidate="ddl_FinancialYear"></asp:RequiredFieldValidator>
                        </li>
                        <li>
                            <label>Select File(s)</label>
                            <asp:FileUpload ID="file_upload" class="multi" runat="server" AllowMultiple="true" Multiple="Multiple" />
                            <asp:Label ID="lblMessage" runat="server" ForeColor="Green" />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="file_upload" ValidationGroup="Upload" ErrorMessage="Please Select File"></asp:RequiredFieldValidator>
                        </li>
                        <li>
                            <asp:Button ID="btn_upload_file" runat="server" class="button" Text="Upload File" OnClick="btn_upload_file_Click" align="right" ValidationGroup="Upload" />
                        </li>
                        <li>
                            <asp:ValidationSummary ID="ValidationSummary1" runat="server" ShowMessageBox="True"
                                ShowSummary="False" />
                        </li>
                    </ul>
                </div>
            </div>

        </div>
    </div>
</asp:Content>