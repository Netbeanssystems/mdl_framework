<%@ Page Language="C#" MasterPageFile="~/MDLApprentice/User.master" AutoEventWireup="true"
    CodeFile="DocumentUpload.aspx.cs" Inherits="MDLJobPortal2016_DocumentUpload" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor"
    TagPrefix="HTMLEditor" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <link href="css/bootstrap.min.css" rel="stylesheet">
    <link rel="stylesheet" href="css/jquery.fancybox.css">
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="js/jquery.min.js"></script>
    <script src="js/jquery.fancybox.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            $(".fancybox").fancybox(
			{
			    'titleShow': false,
			    'transitionIn': 'none',
			    'transitionOut': 'none'
			}
			);
        });
    </script>
    <script type="text/javascript" src="js/jquery.tools.min.js"> 
    </script>
    <script type="text/javascript">
        function preventBack() { window.history.forward(); }
        setTimeout("preventBack()", 0);
        window.onunload = function () { null };
    </script>
    <style type="text/css">
        body {
            font-family: Arial;
            font-size: 10pt;
        }

        .ErrorControl {
            background-color: #ffffff;
            border: solid 1px Red;
        }
    </style>
    <script type="text/javascript">
        function WebForm_OnSubmit() {
            if (typeof (ValidatorOnSubmit) == "function" && ValidatorOnSubmit() == false) {
                for (var i in Page_Validators) {
                    try {
                        var control = document.getElementById(Page_Validators[i].controltovalidate);
                        if (!Page_Validators[i].isvalid) {
                            control.className = "ErrorControl";
                        } else {
                            control.className = "";
                        }
                    } catch (e) { }
                }
                return false;
            }
            return true;
        }
    </script>
    <cc1:ToolkitScriptManager ID="ScriptManager1" runat="server" EnableHistory="true"
        EnablePartialRendering="true" EnablePageMethods="true">
    </cc1:ToolkitScriptManager>
	    <title>Edit Profile::Job Application Status:: Apprentice Portal :: Mazagon Dock Limited</title>
    <div id="main-content">
        <div id="main-content-inner">
            <div class="title-grid">
                Job Application -
                <asp:Label ID="lblJobName" runat="server"></asp:Label>
            </div>
            <asp:Label ID="lbl_ErrorMsg" runat="server" Visible="false" ForeColor="Red"></asp:Label>
            <div class="tab-content">
                <ul class="tab-list">
                    <li class="completed"><a id="ancPI" runat="server">Personal Information</a></li>
                    <li class="completed" id="liEQ" runat="server"><a id="ancEQ" runat="server">Educational Qualification</a></li>
                    <li class="completed" id="liPaI" runat="server"><a id="ancPaI" runat="server">Parent Info</a></li>
                    <li class="completed" id="liPS" runat="server"><a id="ancPS" runat="server">Upload Photo &amp; Signature</a></li>
                    <li class="active" id="liUD" runat="server"><a id="ancUD" runat="server">Upload Documents</a></li>
                </ul>
                <div class="content-grid accordian-wrapper master-pages">
                    <div class="accordian-content" style="border: 0; padding: 0; margin-bottom: 20px;">
                        <div>
                            <span style="color:red">Note : Upload all document in pdf format only.</span>
                        </div>
                        <fieldset>
                            <legend>Educational Documents</legend>
                            <asp:Label ID="lbl_msg" runat="server" Font-Bold="True" ForeColor="#CC0000"></asp:Label>
                            <div class="tablewrap">
                                <asp:GridView CssClass="classic-table" ID="gvBindUserDocuments" runat="server" OnRowDataBound="gvBindUserDocuments_RowDataBound" Width="100%"
                                    OnRowCommand="gvBindUserDocuments_RowCommand" AutoGenerateColumns="false">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Document Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_Documents_ID1" Text='<%# Eval("Documents_ID") %>' runat="server"
                                                    Visible="false"></asp:Label>
                                                <asp:Label ID="lbl_document_Idmaster" Text='<%# Eval("Id") %>' runat="server" Visible="false"></asp:Label>
                                                <asp:Label ID="lblUserdocumentName" Text='<%# Eval("Document_Name") %>' runat="server"></asp:Label> <span style="color:red">*</span>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Left" Width="35%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Document Title">
                                            <ItemTemplate>
                                                <asp:FileUpload ID="fuTitleFile1" runat="server" Visible="false" />
                                                <strong>
                                                    <asp:Label ID="lblMaximumSize" runat="server" Visible="false">( Maximum upload size is 700KB )</asp:Label>
                                                </strong>
                                                <asp:Label ID="lblUserdocument_fileName" Text='<%# Eval("Document_file_name") %>'
                                                    runat="server" Visible="false">
                                                </asp:Label>
                                                <a id="hrefFile" data-fancybox-type="iframe" runat="server" target="_blank" class="fancybox"
                                                    rel="group">Click here To view document</a>
                                                <asp:LinkButton ID="lbtn_userDocument" runat="server" Text='<%#Eval("Document_file_name")%>'
                                                    CommandArgument='<%#Eval("Document_file_name") %>' CommandName="DisplayDocument"
                                                    Visible="false"></asp:LinkButton>
                                                <br />
                                                <asp:RegularExpressionValidator ID="revrfvfuTitleFile1" runat="server" ControlToValidate="fuTitleFile1" Display="Dynamic" ErrorMessage="Select only pdf file." SetFocusOnError="true" ValidationExpression="([a-zA-Z0-9\s_\\.\-:])+(.pdf|.PDF)$" ValidationGroup="upload" />
                                                <asp:RequiredFieldValidator ID="rfvfuTitleFile1" ControlToValidate="fuTitleFile1" runat="server" Display="Dynamic" SetFocusOnError="true" Enabled="false" ValidationGroup="upload" ErrorMessage="Select File">*</asp:RequiredFieldValidator>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Left" Width="45%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Edit Document">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lbtn_EditDocument" runat="server" Text="Edit" Visible="true"
                                                    CommandArgument='<%# Eval("Documents_ID") %>'></asp:LinkButton>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Left" Width="20%" />
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                            <div class="tablewrap">
                                <asp:GridView ID="gvDocuments" runat="server" AutoGenerateColumns="false" Width="100%" CssClass="classic-table">
                                    <Columns>
                                        <asp:BoundField DataField="RowNumber" HeaderText="RowNumber" Visible="false" />
                                        <asp:TemplateField HeaderText="Document Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDocuments_ID" runat="server" Visible="true"></asp:Label>
                                                <asp:Label ID="lbl_document_Id" Text='<%# Eval("document_Id") %>' runat="server" Visible="false"></asp:Label>
                                                <asp:Label ID="lbl_document_name" Text='<%# Eval("document_Name") %>' runat="server"></asp:Label> <span style="color:red">*</span>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Left" Width="40%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Document Title">
                                            <ItemTemplate>
                                                <asp:FileUpload ID="fuTitleFile" runat="server" />
                                                <strong>( Maximum upload size is 700KB )</strong>
                                                <br />
                                                <asp:RegularExpressionValidator ID="revfuTitleFile" runat="server" ControlToValidate="fuTitleFile" Display="Dynamic" ErrorMessage="Select only pdf file." SetFocusOnError="true" ValidationExpression="([a-zA-Z0-9\s_\\.\-:])+(.pdf|.PDF)$" ValidationGroup="upload" />
                                                <asp:RequiredFieldValidator ID="rfvfuTitleFile" ControlToValidate="fuTitleFile" runat="server" Display="Dynamic" SetFocusOnError="true" ValidationGroup="upload" ErrorMessage="Select File">*</asp:RequiredFieldValidator>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Left" Width="60%" />
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </fieldset>
                    </div>
                    <div id="DivAddDoc" runat="server" class="accordian-content" style="border: 0; padding: 0; margin-bottom: 20px;">
                        <fieldset>
                            <legend>Additional Documents</legend>
                            <div class="tablewrap">
                                <table class="classic-table" cellspacing="0" rules="all" border="1" id="ctl00_ContentPlaceHolder1_gvDocuments" style="width: 100%; border-collapse: collapse;">
                                    <tbody>
                                        <tr>
                                            <th align="center" scope="col">Document Name</th>
                                            <th align="center" scope="col">Document Title</th>
                                        </tr>
                                        <tr id="tr_Birth" runat="server">
                                            <td align="left" style="width: 40%;"><label for="ContentPlaceHolder1_fu_BirthCert">Birth Certificate / Valid Photo Id Proof</label>
                                                  <span style="color:red">*</span>
                                            </td>
                                            <td align="left" style="width: 60%;">
                                                <asp:FileUpload ID="fu_BirthCert" runat="server" />
                                                <strong>( Maximum upload size is 700KB )</strong>
                                                <br />
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator4" runat="server" ControlToValidate="fu_BirthCert" Display="Dynamic" ErrorMessage="Select only pdf file." SetFocusOnError="true" ValidationExpression="([a-zA-Z0-9\s_\\.\-:])+(.pdf|.PDF)$" ValidationGroup="upload" />
                                                <asp:RequiredFieldValidator ID="rfvfu_BirthCert" ControlToValidate="fu_BirthCert" runat="server" Display="Dynamic" SetFocusOnError="true" ValidationGroup="upload" ErrorMessage="Select File">*</asp:RequiredFieldValidator>
                                                <asp:Label ID="lbl_BirthCertificate" runat="server" Visible="false"></asp:Label>
                                                <a id="a_BirthCert" runat="server" target="_blank">Click here to view document </a>
                                            </td>
                                        </tr>
                                        <tr id="tr_Caste" runat="server" visible="false">
                                            <td align="left" style="width: 40%;">Caste Certificate <span style="color:red">*</span>
                                            </td>
                                            <td align="left" style="width: 60%;">
                                                <asp:FileUpload ID="fu_CasteCert" runat="server" />
                                                <strong>( Maximum upload size is 700KB )</strong>
                                                <br />
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator5" runat="server" ControlToValidate="fu_CasteCert" Display="Dynamic" ErrorMessage="Select only pdf file." SetFocusOnError="true" ValidationExpression="([a-zA-Z0-9\s_\\.\-:])+(.pdf|.PDF)$" ValidationGroup="upload" />
                                                <asp:RequiredFieldValidator ID="rfvfu_CasteCert" ControlToValidate="fu_CasteCert" runat="server" Display="Dynamic" SetFocusOnError="true" ValidationGroup="upload" ErrorMessage="Select File">*</asp:RequiredFieldValidator>
                                                <asp:Label ID="lbl_CasteCertificate" runat="server" Visible="false"></asp:Label>
                                                <a id="a_CasteCert" runat="server" target="_blank">Click here to view document </a>
                                            </td>
                                        </tr>
                                        <tr id="tr_NonCreamyLayer" runat="server" visible="false">
                                            <td align="left" style="width: 40%;">Non Creamy Layer Certificate <span style="color:red">*</span>
                                            </td>
                                            <td align="left" style="width: 60%;">
                                                <asp:FileUpload ID="fu_NonCreamyLayerCert" runat="server" />
                                                <strong>( Maximum upload size is 700KB )</strong>
                                                <br />
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="fu_NonCreamyLayerCert" Display="Dynamic" ErrorMessage="Select only pdf file." SetFocusOnError="true" ValidationExpression="([a-zA-Z0-9\s_\\.\-:])+(.pdf|.PDF)$" ValidationGroup="upload" />
                                                <asp:RequiredFieldValidator ID="rfvfu_NonCreamyLayerCert" ControlToValidate="fu_NonCreamyLayerCert" runat="server" Display="Dynamic" SetFocusOnError="true" ValidationGroup="upload" ErrorMessage="Select File">*</asp:RequiredFieldValidator>
                                                <asp:Label ID="lbl_NonCreamyLayerCert" runat="server" Visible="false"></asp:Label>
                                                <a id="a_NonCreamyLayerCert" runat="server" target="_blank">Click here to view document </a>
                                            </td>
                                        </tr>
                                        <tr id="tr_AFC" runat="server" visible="false">
                                            <td align="left" style="width: 40%;">AFC Certificate / Parent Service Certificate <span style="color:red">*</span>
                                            </td>
                                            <td align="left" style="width: 60%;">
                                                <asp:FileUpload ID="fu_AFC" runat="server" />
                                                <strong>( Maximum upload size is 700KB )</strong>
                                                <br />
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator3" runat="server" ControlToValidate="fu_AFC" Display="Dynamic" ErrorMessage="Select only pdf file." SetFocusOnError="true" ValidationExpression="([a-zA-Z0-9\s_\\.\-:])+(.pdf|.PDF)$" ValidationGroup="upload" />
                                                <asp:RequiredFieldValidator ID="rfv_AFC" ControlToValidate="fu_AFC" runat="server" Display="Dynamic" SetFocusOnError="true" ValidationGroup="upload" ErrorMessage="Select File">*</asp:RequiredFieldValidator>
                                                <asp:Label ID="lblAFC" runat="server" Visible="false"></asp:Label>
                                                <a id="a_AFC" runat="server" target="_blank">Click here to view document</a>
                                            </td>
                                        </tr>
                                        <tr id="tr_exservice" runat="server" visible="false">
                                            <td align="left" style="width: 40%;">Ex-Servicemen Certificate <span style="color:red">*</span>
                                            </td>
                                            <td align="left" style="width: 60%;">
                                                <asp:FileUpload ID="fu_exservice" runat="server" />
                                                <strong>( Maximum upload size is 700KB )</strong>
                                                <br />
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator7" runat="server" ControlToValidate="fu_exservice" Display="Dynamic" ErrorMessage="Select only pdf file." SetFocusOnError="true" ValidationExpression="([a-zA-Z0-9\s_\\.\-:])+(.pdf|.PDF)$" ValidationGroup="upload" />
                                                <asp:RequiredFieldValidator ID="rfv_exservice" ControlToValidate="fu_exservice" runat="server" Display="Dynamic" SetFocusOnError="true" ValidationGroup="upload" ErrorMessage="Select File" Enabled="false">*</asp:RequiredFieldValidator>
                                                <asp:Label ID="lblexservice" runat="server" Visible="false"></asp:Label>
                                                <a id="a_exservice" runat="server" target="_blank">Click here to view document</a>
                                            </td>
                                        </tr>
                                        <%------%>
                                         <tr id="tr_Relevant" runat="server" visible="false">
                                            <td align="left" style="width: 40%;">First Attempt Certificate <span style="color:red">*</span>
                                            </td>
                                            <td align="left" style="width: 60%;">
                                                <asp:FileUpload ID="fu_Relevant" runat="server" />
                                                <strong>( Maximum upload size is 700KB )</strong>
                                                <br />
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator6" runat="server" ControlToValidate="fu_Relevant" Display="Dynamic" ErrorMessage="Select only pdf file." SetFocusOnError="true" ValidationExpression="([a-zA-Z0-9\s_\\.\-:])+(.pdf|.PDF)$" ValidationGroup="upload" />
                                                <asp:RequiredFieldValidator ID="rfv_Relevant" ControlToValidate="fu_Relevant" runat="server" Display="Dynamic" SetFocusOnError="true" ValidationGroup="upload" ErrorMessage="Select File">*</asp:RequiredFieldValidator>
                                                <asp:Label ID="lbl_Relevant_Certificate" runat="server" Visible="false"></asp:Label>
                                                <a id="a_Relevant" runat="server" target="_blank" visible="false">Click here to view document</a>
                                            </td>
                                        </tr>

                                          <tr id="tr_PWD" runat="server" visible="false">
                                            <td align="left" style="width: 40%;">PWD Certificate <span style="color:red">*</span>
                                            </td>
                                            <td align="left" style="width: 60%;">
                                                <asp:FileUpload ID="fu_PWD_Certificate" runat="server" />
                                                <strong>( Maximum upload size is 700KB )</strong>
                                                <br />
                                                <asp:RegularExpressionValidator ID="rev_PWD_Certificate" runat="server" ControlToValidate="fu_PWD_Certificate" Display="Dynamic" ErrorMessage=" Select only jpg ,jpeg ,doc, docx ,pdf, gif, png file." SetFocusOnError="true" ValidationExpression="([a-zA-Z0-9\s_\\.\-:])+(.pdf|.PDF)$" ValidationGroup="upload" />
                                                <asp:RequiredFieldValidator ID="rfv_PWD_Certificate" ControlToValidate="fu_PWD_Certificate" runat="server" Display="Dynamic" SetFocusOnError="true" ValidationGroup="upload" ErrorMessage="Select File">*</asp:RequiredFieldValidator>
                                                <asp:Label ID="lbl_PWD_Certificate" runat="server" Visible="false"></asp:Label>
                                                <a id="a_PWD_Certificate" runat="server" target="_blank">Click here to view document</a>
                                            </td>
                                        </tr>
                                        <%------%>


                                </table>
                            </div>
                        </fieldset>
                    </div>
                    <div>
                        <fieldset>
                            <legend>Extra Documents (If Any)</legend>
                            <div class="tablewrap">
                                <table class="classic-table" cellspacing="0" rules="all" border="1" id="ctl00_ContentPlaceHolder1_gvDocuments" style="width: 100%; border-collapse: collapse;">
                                    <tbody>
                                        <tr>
                                            <th align="center" scope="col">Document Name</th>
                                            <th align="center" scope="col">Document Title</th>
                                        </tr>
                                        <tr>
                                            <td align="left" style="width: 40%;">
                                             <label for="ContentPlaceHolder1_fuAdditionalDocument1">   <asp:TextBox ID="txt_AdditionalDocument1" runat="server" ></asp:TextBox></label>
                                            </td>
                                            <td align="left" style="width: 60%;">
                                                <asp:FileUpload ID="fuAdditionalDocument1" runat="server" />
                                                <strong>( Maximum upload size is 700KB )</strong>
                                                <br />
                                                <asp:RegularExpressionValidator ID="revfuAdditionalDocument1" runat="server" ControlToValidate="fuAdditionalDocument1" Display="Dynamic" ErrorMessage=" Select only jpg ,jpeg ,doc, docx ,pdf, gif, png file." SetFocusOnError="true" ValidationExpression="([a-zA-Z0-9\s_\\.\-:])+(.pdf|.PDF)$" ValidationGroup="upload" />
                                                <a id="a_AdditionalDocument1" runat="server" target="_blank">Click here to view document</a>
                                                <asp:Label ID="lblAdditionalDocument1" runat="server" Visible="false"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="left" style="width: 40%;">
                                            <label for="ContentPlaceHolder1_fuAdditionalDocument2">    <asp:TextBox ID="txt_AdditionalDocument2" runat="server"></asp:TextBox></label>
                                            </td>
                                            <td align="left" style="width: 60%;">
                                                <asp:FileUpload ID="fuAdditionalDocument2" runat="server" />
                                                <strong>( Maximum upload size is 700KB )</strong>
                                                <br />
                                                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="fuAdditionalDocument2" Display="Dynamic" ErrorMessage=" Select only jpg ,jpeg ,doc, docx ,pdf, gif, png file." SetFocusOnError="true" ValidationExpression="([a-zA-Z0-9\s_\\.\-:])+(.pdf|.PDF)$" ValidationGroup="upload" />
                                                <a id="a_AdditionalDocument2" runat="server" target="_blank">Click here to view document</a>
                                                <asp:Label ID="lblAdditionalDocument2" runat="server" Visible="false"></asp:Label>
                                            </td>
                                        </tr>
                                </table>
                            </div>
                        </fieldset>
                        <asp:HiddenField ID="hfExtraRowCount" runat="server" />
                             <asp:HiddenField ID="hf_Person_With_Disability" runat="server" />
                    </div>
                    <asp:ValidationSummary ID="ValidationSummary3" ValidationGroup="NEXT" runat="server"
                        ShowMessageBox="True" ShowSummary="False" HeaderText="Below fields are mandatory to process your application" />
                    <asp:Button ID="btn_PreviousProcessingFees" runat="server" Text="Previous" CssClass="button"
                        OnClick="btn_PreviousProcessingFees_Click" />
                    <asp:Button ID="btn_UploadDocument" runat="server" Text="Next" ValidationGroup="upload"
                        CssClass="button" OnClick="btn_UploadDocument_Click" />
                    <br />
                </div>
            </div>
        </div>
    </div>
</asp:Content>
