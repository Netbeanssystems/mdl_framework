<%@ Page Language="C#" MasterPageFile="~/MDLJobPortal/User.master" AutoEventWireup="true"
    CodeFile="DocumentUpload.aspx.cs" Inherits="MDLJobPortal2016_DocumentUpload" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor" TagPrefix="HTMLEditor" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <link href="css/bootstrap.min.css" rel="stylesheet">
    <link rel="stylesheet" href="css/jquery.fancybox.css">
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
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
    <script type="text/javascript" src="js/jquery.tools.min.js"></script>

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
    <title>Edit Profile::Job Application Status:: Job Portal :: Mazagon Dock Limited</title>
    <div id="main-content">
        <div id="main-content-inner">
            <div class="title-grid">
                Job Application -
                <asp:Label ID="lblJobName" runat="server"></asp:Label>
            </div>
            <asp:Label ID="lbl_ErrorMsg" runat="server" Visible="false" ForeColor="Red"></asp:Label>
            <div class="tab-content">
                <ul class="tab-list">
                    <li class="completed"><a id="ancPI" runat="server">व्यक्तिगत सूचना /
                        <br />
                        Personal Information</a></li>
                    <li class="completed"><a id="ancEQ" runat="server">शैक्षिक योग्यता /
                        <br />
                        Educational Qualification</a></li>
                    <li class="completed"><a id="ancWE" runat="server">कार्य अनुभव /<br />
                        Work Experience</a></li>
                    <li class="completed"><a id="ancPS" runat="server">फोटो एवं हस्ताक्षर अपलोड करें /<br />
                        Upload Photo &amp; Signature</a></li>
                    <li class="active"><a href="javascript:void(0)">दस्तावेज अपलोड करें /<br />
                        Upload Documents</a></li>
                </ul>
                <div class="content-grid accordian-wrapper master-pages">
                    <div class="accordian-content" style="border: 0; padding: 0; margin-bottom: 20px;">
                        <fieldset>
                            <legend>दस्तावेज / Documents</legend>
                            <asp:Label ID="lbl_msg" runat="server" Font-Bold="True" ForeColor="#CC0000"></asp:Label>
                            <div class="tablewrap">
                                <asp:GridView CssClass="classic-table" ID="gvBindUserDocuments" runat="server" OnRowDataBound="gvBindUserDocuments_RowDataBound" Width="100%"
                                    OnRowCommand="gvBindUserDocuments_RowCommand" AutoGenerateColumns="false">
                                    <Columns>
                                        <asp:TemplateField HeaderText="दस्तावेज का नाम / Document Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lbl_Documents_ID1" Text='<%# Eval("Documents_ID") %>' runat="server"
                                                    Visible="false"></asp:Label>
                                                <asp:Label ID="lbl_document_Idmaster" Text='<%# Eval("Id") %>' runat="server" Visible="false"></asp:Label>
                                                <asp:Label ID="lblUserdocumentName" Text='<%# Eval("Document_Name") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Left" Width="35%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="दस्तावेज का शीर्षक / Document Title">
                                            <ItemTemplate>
                                                <asp:FileUpload ID="fuTitleFile1" runat="server" Visible="false" />
                                                <strong>
                                                    <asp:Label ID="lblMaximumSize" runat="server" Visible="false">(अधिकतम अपलोड आकार 700 KB | केवल .पीडीएफ़ फ़ाइल की अनुमति है /Maximum upload size is 700 KB. Only .pdf files allowed.)</asp:Label>
                                                </strong>
                                                <asp:Label ID="lblUserdocument_fileName" Text='<%# Eval("Document_file_name") %>'
                                                    runat="server" Visible="false">
                                                </asp:Label>
                                                <a id="hrefFile" data-fancybox-type="iframe" runat="server" target="_blank" class="fancybox"
                                                    rel="group">Click here To see Document</a>
                                                <asp:LinkButton ID="lbtn_userDocument" runat="server" Text='<%#Eval("Document_file_name")%>'
                                                    CommandArgument='<%#Eval("Document_file_name") %>' CommandName="DisplayDocument"
                                                    Visible="false"></asp:LinkButton>
                                                <br />
                                                <asp:RegularExpressionValidator ID="revrfvfuTitleFile1" runat="server" ControlToValidate="fuTitleFile1" Display="Dynamic" ErrorMessage=" Select only jpg ,jpeg , doc, docx ,pdf,gif, png file." SetFocusOnError="true" ValidationExpression="([a-zA-Z0-9\s_\\.\-:])+(.jpg|.JPG|.jpeg|.JPEG|.gif|.GIF|.png|.PNG|.docx|.DOCX|.doc|.DOC|.pdf|.PDF)$" ValidationGroup="upload" />
                                                <asp:RequiredFieldValidator ID="rfvfuTitleFile1" ControlToValidate="fuTitleFile1" runat="server" Display="Dynamic" Enabled="false" ValidationGroup="upload" ErrorMessage="Select File">*</asp:RequiredFieldValidator>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Left" Width="45%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="दस्तावेज संपादित करें / Edit Document">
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
                                        <asp:TemplateField HeaderText="दस्तावेज़ का नाम / Document Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lblDocuments_ID" runat="server" Visible="true"></asp:Label>
                                                <asp:Label ID="lbl_document_Id" Text='<%# Eval("Id") %>' runat="server" Visible="false"></asp:Label>
                                                <asp:Label ID="lbl_document_name" Text='<%# Eval("document_Name") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Left" Width="40%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="दस्तावेज़ का शीर्षक / Document Title">

                                            <ItemTemplate>
                                                <asp:FileUpload ID="fuTitleFile" runat="server" />
                                                <strong style="color:Red;">(अधिकतम अपलोड आकार 700 KB | केवल .पीडीएफ़ फ़ाइल की अनुमति है /Maximum upload size is 700 KB. Only .pdf files allowed.)</strong>
                                                <br />
                                                <asp:RegularExpressionValidator ID="revfuTitleFile" runat="server" ControlToValidate="fuTitleFile" Display="Dynamic" ErrorMessage=" Select only jpg ,jpeg ,doc, docx ,pdf, gif, png file." SetFocusOnError="true" ValidationExpression="([a-zA-Z0-9\s_\\.\-:])+(.jpg|.JPG|.jpeg|.JPEG|.gif|.GIF|.png|.PNG|.docx|.DOCX|.doc|.DOC|.pdf|.PDF)$" ValidationGroup="upload" />
                                                <asp:RequiredFieldValidator ID="rfvfuTitleFile" ControlToValidate="fuTitleFile" runat="server" Display="Dynamic" ValidationGroup="upload" ErrorMessage="Select File">*</asp:RequiredFieldValidator>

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
                            <legend>अतिरिक्त दस्तावेज़ / Additional Documents</legend>
                            <div class="tablewrap">
                                <asp:GridView CssClass="classic-table" ID="gvBindUserAdditionalDocuments" runat="server" Width="100%"
                                    OnRowDataBound="gvBindUserAdditionalDocuments_RowDataBound" OnRowCommand="gvBindUserAdditionalDocuments_RowCommand"
                                    AutoGenerateColumns="false">
                                    <Columns>
                                        <asp:TemplateField HeaderText="अतिरिक्त दस्तावेज़ नाम / Additional Document Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lblAdditionalDoc_ID" Text='<%# Eval("AdditionalDoc_ID") %>' runat="server"
                                                    Visible="false"></asp:Label>
                                                <asp:Label ID="lblDegree_Id" Text='<%# Eval("Degree_Id") %>' runat="server" Visible="false"></asp:Label>
                                                <asp:Label ID="lblAdditionalDoc_name" Text='<%# Eval("AdditionalDoc_name") %>' runat="server"></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Left" Width="35%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="अतिरिक्त दस्तावेज़ शीर्षक / Additional Document Title">
                                            <ItemTemplate>
                                                <asp:FileUpload ID="fuTitleAdditionalFile" runat="server" Visible="false" />
                                                <asp:Label ID="lblAdditionalDoc_file_name" Text='<%# Eval("AdditionalDoc_file_name") %>'
                                                    runat="server" Visible="false">
                                                </asp:Label>
                                                <a id="hrefAddtionalFile" data-fancybox-type="iframe" runat="server" target="_blank"
                                                    class="fancybox" rel="group">Click here To see Document</a>
                                                <asp:LinkButton ID="lbtnAdditionalDoc" runat="server" Text='<%#Eval("AdditionalDoc_file_name")%>'
                                                    CommandArgument='<%#Eval("AdditionalDoc_file_name") %>' CommandName="DisplayDocument"
                                                    Visible="false"></asp:LinkButton>

                                                <br />
                                                <asp:RegularExpressionValidator ID="revfuTitleAdditionalFile" runat="server" ControlToValidate="fuTitleAdditionalFile" Display="Dynamic" ErrorMessage=" Select only jpg ,jpeg , doc, docx ,pdf,gif, png file." SetFocusOnError="true" ValidationExpression="([a-zA-Z0-9\s_\\.\-:])+(.jpg|.JPG|.jpeg|.JPEG|.gif|.GIF|.png|.PNG|.docx|.DOCX|.doc|.DOC|.pdf|.PDF)$" ValidationGroup="upload" />
                                                <asp:RequiredFieldValidator ID="rfvfuTitleAdditionalFile" Enabled="false" ControlToValidate="fuTitleAdditionalFile" runat="server" Display="Dynamic" ValidationGroup="upload" ErrorMessage="Select File">*</asp:RequiredFieldValidator>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Left" Width="45%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="दस्तावेज़ संपादित करें / Edit Document">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lbtn_EditAdditionalDocument" runat="server" Text="Edit" Visible="true"
                                                    CommandArgument='<%# Eval("AdditionalDoc_ID") %>'></asp:LinkButton>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Left" Width="20%" />
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                                <br />
                                <asp:GridView ID="gvAdditionalDocument" runat="server" AutoGenerateColumns="false" Width="100%"
                                    CssClass="classic-table">
                                    <Columns>
                                        <asp:TemplateField HeaderText="अतिरिक्त दस्तावेज़ नाम / Additional Document Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lblUserAdditionadoc_Name" Text='<%# Eval("Degree_name") %>' runat="server"
                                                    Visible="true"></asp:Label>
                                                <asp:Label ID="lblAdditionalDoc" Text="Document" runat="server" Visible="true"></asp:Label>
                                                <asp:Label ID="lbl_Degree_Idmaster" Text='<%# Eval("Id") %>' runat="server" Visible="false"></asp:Label>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Left" Width="40%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="अतिरिक्त दस्तावेज़ शीर्षक / Additional Document Title">
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemTemplate>
                                                <asp:FileUpload ID="fuAdditionalTitleFile" runat="server" Visible="true" />
                                               <strong style="color:Red;">(अधिकतम अपलोड आकार 700 KB | केवल .पीडीएफ़ फ़ाइल की अनुमति है /Maximum upload size is 700 KB. Only .pdf files allowed.)</strong>

                                                <br />
                                                <asp:RegularExpressionValidator ID="revfuAdditionalTitleFile" runat="server" ControlToValidate="fuAdditionalTitleFile" Display="Dynamic" ErrorMessage=" Select only jpg ,jpeg , doc, docx ,pdf,gif, png file." SetFocusOnError="true" ValidationExpression="([a-zA-Z0-9\s_\\.\-:])+(.jpg|.JPG|.jpeg|.JPEG|.gif|.GIF|.png|.PNG|.docx|.DOCX|.doc|.DOC|.pdf|.PDF)$" ValidationGroup="upload" />
                                                <asp:RequiredFieldValidator ID="rfvfuAdditionalTitleFile" ControlToValidate="fuAdditionalTitleFile" runat="server" Display="Dynamic" ValidationGroup="upload" ErrorMessage="Select File">*</asp:RequiredFieldValidator>

                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Left" Width="60%" />
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </fieldset>
                    </div>

                    <div>
                        <fieldset>
                            <legend>अतिरिक्त दस्तावेज / Extra Documents</legend>
                            <table width="100%" border="0" cellspacing="0" cellpadding="5">
                                <td align="left" valign="top">
                                 <label for="ContentPlaceHolder1_txtNumbsers">   <asp:Label ID="lblNumbsers" runat="server"> उन अतिरिक्त दस्तावेजों की संख्या दर्ज करें जिन्हें आप अपलोड करना चाहते हैं / Enter Numbers of Exta documents you want To Upload</asp:Label></label>
                                </td>
                                <td align="left" valign="top">
                                    <asp:TextBox ID="txtNumbsers" runat="server" MaxLength="2" />
                                    <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender20" runat="server" FilterMode="ValidChars"
                                        FilterType="Numbers" Enabled="true" TargetControlID="txtNumbsers">
                                    </cc1:FilteredTextBoxExtender>
                                    <asp:Button ID="lbtnCloseExtraDoc" Text="रद्द करें / Cancel Row" Visible="false" runat="server" CssClass="button" OnClick="lbtnCloseExtraDoc_Click" />
                                </td>
                                <tr>
                                    <td align="right" valign="top"></td>
                                    <td colspan="5" align="left" valign="top">
                                        <asp:Button ID="btnGenerateRow" runat="server" OnClick="GenerateRows" Text="Generate Rows" CssClass="button"
                                            ValidationGroup="aa" />
                                    </td>
                                </tr>
                            </table>
                            <div class="tablewrap">
                                <asp:GridView CssClass="classic-table" ID="gvBindExtraDoc" runat="server" Width="100%"
                                    OnRowDataBound="gvBindExtraDoc_RowDataBound" OnRowCommand="gvBindExtraDoc_RowCommand"
                                    AutoGenerateColumns="false">
                                    <Columns>
                                        <asp:TemplateField HeaderText="अतिरिक्त दस्तावेज़ नाम / Extra Document Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lblExtraDocId" Text='<%# Eval("ExtraDocId") %>' runat="server"
                                                    Visible="false"></asp:Label>
                                                <asp:Label ID="lblreg_id" Text='<%# Eval("reg_id") %>' runat="server" Visible="false"></asp:Label>
                                                <asp:Label ID="lblExtraDocName" Text='<%# Eval("ExtraDocName") %>' runat="server"></asp:Label>
                                                <asp:TextBox ID="txtExtraDocName" runat="server" Visible="false"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfvtxtExtraDocName" Enabled="false" ControlToValidate="txtExtraDocName" runat="server" Display="Dynamic" ValidationGroup="upload" ErrorMessage="Enter Document Name">*</asp:RequiredFieldValidator>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Left" Width="35%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="अतिरिक्त दस्तावेज़ शीर्षक / Extra Document Title">
                                            <ItemTemplate>
                                                <asp:FileUpload ID="fuExtraDocFileName" runat="server" Visible="false" />
                                                <asp:Label ID="lblExtraDocFileName" Text='<%# Eval("ExtraDocFileName") %>'
                                                    runat="server" Visible="false">
                                                </asp:Label>
                                                <a id="hrefExtraFile" data-fancybox-type="iframe" runat="server" target="_blank"
                                                    class="fancybox" rel="group">Click here To see Document</a>
                                                <asp:RegularExpressionValidator ID="revfuExtraDocFileName" runat="server" ControlToValidate="fuExtraDocFileName" Display="Dynamic" ErrorMessage=" Select only jpg ,jpeg , doc, docx ,pdf,gif, png file." SetFocusOnError="true" ValidationExpression="([a-zA-Z0-9\s_\\.\-:])+(.jpg|.JPG|.jpeg|.JPEG|.gif|.GIF|.png|.PNG|.docx|.DOCX|.doc|.DOC|.pdf|.PDF)$" ValidationGroup="upload" />
                                                <asp:RequiredFieldValidator ID="rfvfuExtraDocFileName" ControlToValidate="fuExtraDocFileName" runat="server" Enabled="false" Display="Dynamic" ValidationGroup="upload" ErrorMessage="Select File">*</asp:RequiredFieldValidator>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Left" Width="35%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="दस्तावेज़ संपादित करें / Edit Document">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lbtn_EditAdditionalDocument" runat="server" Text="Edit" Visible="true"
                                                    CommandArgument='<%# Eval("ExtraDocId") %>'></asp:LinkButton>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Center" Width="15%" />
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="हटाना / Remove">
                                            <ItemTemplate>
                                                <asp:ImageButton ID="IbtnRemove" ImageUrl="images/delete.png" runat="server" ValidationGroup="vgExp"
                                                    ToolTip="remove" CommandArgument='<%#Eval("ExtraDocId")%>'
                                                    OnClick="IbtnRemove_Click" />
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" />
                                            <ItemStyle HorizontalAlign="Center" Width="15%" />
                                        </asp:TemplateField>

                                    </Columns>
                                </asp:GridView>
                            </div>
                            <div class="tablewrap">
                                <asp:GridView ID="gvExtraDocument" runat="server" AutoGenerateColumns="false" Width="100%"
                                    class="classic-table">
                                    <Columns>
                                        <asp:TemplateField HeaderText="अतिरिक्त दस्तावेज / Extra Document">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtExtraDocTitle" onkeypress="validateKeypressCustom();" MaxLength="100" runat="server"></asp:TextBox>
                                                <br />
                                                <asp:RequiredFieldValidator ID="rfvtxtExtraDocTitle" ControlToValidate="txtExtraDocTitle" runat="server" Display="Dynamic" ValidationGroup="upload" ErrorMessage="Enter Document Name">*</asp:RequiredFieldValidator>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="40%" />
                                            <ItemStyle HorizontalAlign="Left" Width="40%" />
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="अतिरिक्त दस्तावेज फ़ाइल / Extra Documemt File">
                                            <ItemTemplate>
                                                <asp:FileUpload ID="fuAddExtraFile" runat="server" />
                                                <asp:RegularExpressionValidator ID="revfuAddExtraFile" runat="server" ControlToValidate="fuAddExtraFile" Display="Dynamic" ErrorMessage=" Select only jpg ,jpeg , doc, docx ,pdf,gif, png file." SetFocusOnError="true" ValidationExpression="([a-zA-Z0-9\s_\\.\-:])+(.jpg|.JPG|.jpeg|.JPEG|.gif|.GIF|.png|.PNG|.docx|.DOCX|.doc|.DOC|.pdf|.PDF)$" ValidationGroup="upload" />
                                                <asp:RequiredFieldValidator ID="rfvfuAddExtraFile" ControlToValidate="fuAddExtraFile" runat="server" Display="Dynamic" ValidationGroup="upload" ErrorMessage="Select File">*</asp:RequiredFieldValidator>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Center" Width="60%" />
                                            <ItemStyle HorizontalAlign="Left" Width="60%" />
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </div>
                        </fieldset>
                        <asp:HiddenField ID="hfExtraRowCount" runat="server" />
                    </div>
                    <asp:ValidationSummary ID="ValidationSummary3" ValidationGroup="NEXT" runat="server"
                        ShowMessageBox="True" ShowSummary="False" HeaderText="Below fields are mandatory to process your application" />
                    <asp:Button ID="btn_PreviousProcessingFees" runat="server" Text="पिछला / Previous" CssClass="button"
                        OnClick="btn_PreviousProcessingFees_Click" />
                    <asp:Button ID="btn_UploadDocument" runat="server" Text="अगला / Next" ValidationGroup="upload"
                        CssClass="button" OnClick="btn_UploadDocument_Click" />
                    <br />
                </div>
            </div>
        </div>
    </div>
</asp:Content>