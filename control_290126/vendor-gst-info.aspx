<%@ Page Title="" Language="C#" MasterPageFile="~/control/Admin.master" AutoEventWireup="true" CodeFile="vendor-gst-info.aspx.cs" Inherits="control_vendor_gst_info" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <div class="container_16">
        <div class="titlePage">
            <h2>Vendor GST
            </h2>
            <div class="clear">
            </div>
        </div>
        <div class="valid_box" runat="server" id="success" visible="false">
            <h3>
                <asp:Label ID="lbl_success" Style="color: green" runat="server"></asp:Label></h3>
        </div>
        <div class="error_box" runat="server" id="error" visible="false">
            <h3>
                <asp:Label ID="lbl_error" runat="server" Style="color: red"></asp:Label></h3>
        </div>
        <div class="container formholder therootkeeper">
            <div class="fullview">

                <asp:HiddenField ID="hfID" runat="server" />
                <ul>
                    <li>
                        <label class="formLabel" for="normal">
                            <asp:Label ID="lbl_VenderCode" runat="server" Text="Vendor Code" CssClass="lblclass"></asp:Label>
                            <span class="star">*</span>
                        </label>
                        <asp:TextBox ID="txt_VenderCode"  Enabled="false" MaxLength="64" autocomplete="off" runat="server" onkeypress="validateKeypressAllNumber();"></asp:TextBox><br />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" ControlToValidate="txt_VenderCode"
                            runat="server" ErrorMessage="Please Enter Vendor Code" Display="Dynamic"  ValidationGroup="SubmitGST"
                            SetFocusOnError="true"> </asp:RequiredFieldValidator>
                           <asp:RegularExpressionValidator runat="server" ID="RegularExpressionValidator2" ControlToValidate="txt_VenderCode"
                                     ValidationExpression="^(?!.*<[^>]+>).*" ErrorMessage="Enter Valid Details"  ValidationGroup="SubmitGST"
                                    SetFocusOnError="true" Display="Dynamic"  />
                    </li>
                    <li>
                        <label class="formLabel" for="normal">
                            <asp:Label ID="lblVenderName" runat="server" Text="Vendor Name"  CssClass="lblclass"></asp:Label>
                            <span class="star">*</span>
                        </label>
                        <asp:TextBox ID="txt_VenderName" MaxLength="64" autocomplete="off" onkeypress="validateKeypressAlpha();" runat="server"></asp:TextBox><br />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator2" ControlToValidate="txt_VenderName"
                            runat="server" ErrorMessage="Please Enter Vendor Name" Display="Dynamic"  ValidationGroup="SubmitGST"
                            SetFocusOnError="true"> </asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator runat="server" ID="RegularExpressionValidator4" ControlToValidate="txt_VenderName"
                                     ValidationExpression="^(?!.*<[^>]+>).*" ErrorMessage="Enter Valid Details"  ValidationGroup="SubmitGST"
                                    SetFocusOnError="true" Display="Dynamic"  />
                    </li>
                    <li>
                        <label class="formLabel" for="normal">
                            <asp:Label ID="lblAddress" runat="server" Text="Address" CssClass="lblclass"></asp:Label>
                            <span class="star">*</span>
                        </label>
                        <asp:TextBox ID="txt_Address" MaxLength="64" onkeypress="validateKeypressAllSymbol();" autocomplete="off" runat="server"></asp:TextBox><br />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" ControlToValidate="txt_Address"
                            runat="server" ErrorMessage="Please Enter Address" Display="Dynamic"  ValidationGroup="SubmitGST"
                            SetFocusOnError="true"> </asp:RequiredFieldValidator>

                             <asp:RegularExpressionValidator runat="server" ID="RegularExpressionValidator1" ControlToValidate="txt_Address"
                                     ValidationExpression="^(?!.*<[^>]+>).*" ErrorMessage="Enter Valid Details"  ValidationGroup="SubmitGST"
                                    SetFocusOnError="true" Display="Dynamic"  />
                    </li>
                    <li>
                        <label class="formLabel" for="normal">
                            <asp:Label ID="lblPANNo" runat="server" Text="PAN Number" CssClass="lblclass"></asp:Label>
                            <span class="star">*</span>
                        </label>
                        <asp:TextBox ID="txt_PANNo" MaxLength="64" onkeypress="validateKeypressAllSymbol();" autocomplete="off" runat="server"></asp:TextBox><br />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator4" ControlToValidate="txt_PANNo"
                            runat="server" ErrorMessage="Please Enter PAN Number" Display="Dynamic"  ValidationGroup="SubmitGST"
                            SetFocusOnError="true"> </asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator runat="server" ID="RegularExpressionValidator5" ControlToValidate="txt_PANNo"
                                     ValidationExpression="^(?!.*<[^>]+>).*" ErrorMessage="Enter Valid Details"  ValidationGroup="SubmitGST"
                                    SetFocusOnError="true" Display="Dynamic"  />
                    </li>
                    <li>
                        <label class="formLabel" for="normal">
                            <asp:Label ID="lblEmailID" runat="server" Text="Email ID" CssClass="lblclass"></asp:Label>
                            <span class="star">*</span>
                        </label>
                        <asp:TextBox ID="txt_EmailID" MaxLength="64" onkeypress="validateKeypressemail();" autocomplete="off" runat="server"></asp:TextBox><br />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator5" ControlToValidate="txt_EmailID"  ValidationGroup="SubmitGST"
                            runat="server" ErrorMessage="Please Enter Email ID" Display="Dynamic"
                            SetFocusOnError="true"> </asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator runat="server" ID="RegularExpressionValidator6" ControlToValidate="txt_EmailID"  ValidationGroup="SubmitGST"
                                     ValidationExpression="^(?!.*<[^>]+>).*" ErrorMessage="Enter Valid Details" 
                                    SetFocusOnError="true" Display="Dynamic"  />
                    </li>
                    <li>
                        <label class="formLabel" for="normal">
                            <asp:Label ID="lblGSTNo" runat="server" Text="GST No" CssClass="lblclass"></asp:Label>
                            <span class="star">*</span>
                        </label>
                        <asp:TextBox ID="txtGSTNo" MaxLength="64" onkeypress="validateKeypressAllSymbol();" autocomplete="off" runat="server"></asp:TextBox><br />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator6" ControlToValidate="txtGSTNo"  ValidationGroup="SubmitGST"
                            runat="server" ErrorMessage="Please Enter GST No" Display="Dynamic"
                            SetFocusOnError="true"> </asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator runat="server" ID="RegularExpressionValidator7" ControlToValidate="txtGSTNo"  ValidationGroup="SubmitGST"
                                     ValidationExpression="^(?!.*<[^>]+>).*" ErrorMessage="Enter Valid Details" 
                                    SetFocusOnError="true" Display="Dynamic"  />
                    </li>

                </ul>

                <ul>

                    <li id="liFileUpload" runat="server">
                        <label class="formLabel" for="normal">
                            File Upload <br />(PDF File Allowed only)
                        </label>
                        <asp:HyperLink ID="hyperFileName" runat="server"></asp:HyperLink>
                        <asp:FileUpload ID="fileupGST" runat="server" onchange="validatefile(this.id)"/>
   <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ErrorMessage="<br/>PDF File Allowed Only!"
                                        ValidationExpression="^[^.]+([.]PDF|[.]pdf)$" ControlToValidate="fileupGST"></asp:RegularExpressionValidator>
                    </li>

                    <li class="submit thsubtkppr">

                        <asp:Button ID="btnSubmitGST" runat="server" Text="Update" OnClick="btnSubmitGST_Click" ValidationGroup="SubmitGST" />
                    </li>
                </ul>
            </div>
        </div>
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
</asp:Content>







