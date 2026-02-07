<%@ Page Title="" Language="C#" MasterPageFile="~/MDLJobPortal/User.master" AutoEventWireup="true" CodeFile="Photograph_SignatureNE.aspx.cs" Inherits="MDLJobPortal_Photograph_SignatureNE" %>


<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit.HTMLEditor"
    TagPrefix="HTMLEditor" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <link href="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.4/css/bootstrap.min.css"
        rel="stylesheet">
    <link href="css/bootstrap.min.css" rel="stylesheet">
    <!--<link href="css/fileinput.min.css" rel="stylesheet" />-->
    <link rel="stylesheet" href="css/jquery.fancybox.css">
    <!-- <script src="js/fileinput.min.js" type="text/javascript"></script>-->
    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
    <script src="http://ajax.googleapis.com/ajax/libs/jquery/2.1.1/jquery.min.js"></script>
    <script src="js/fileinput.min.js" type="text/javascript"></script>
    <script src="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.4/js/bootstrap.min.js"
        type="text/javascript"></script>
   <%-- <link href="css/jqueryslidemenu.css" rel="stylesheet" type="text/css" />
    <script src="js/jqueryslidemainmenu.js" type="text/javascript"></script>--%>
    <script type="text/javascript" src="js/jquery.tools.min.js"> 
    </script>
    <script type="text/javascript">
        function preventBack() { window.history.forward(); }
        setTimeout("preventBack()", 0);
        window.onunload = function () { null };

        document.addEventListener("DOMContentLoaded", function () {
  var fileInput = document.getElementById("ContentPlaceHolder1_fu_photo");
  if (fileInput) {
    fileInput.setAttribute("aria-describedby", "ContentPlaceHolder1_rev_fu_photo ContentPlaceHolder1_rfv_fu_photo");
  }
});
    </script>
        <style>
        .fileinput-upload.fileinput-upload-button {
        display:none;
        }
    </style>
	    <title>Edit Profile::Job Application Status:: Job Portal :: Mazagon Dock Limited</title>
    <div id="main-content">
        <div id="main-content-inner">
            <div class="title-grid">
                Job Application - <asp:Label ID="lblJobName" runat="server"></asp:Label>
            </div>
            <asp:Label ID="lbl_ErrorMsg" runat="server" Visible="false" ForeColor="Red"></asp:Label>
            <div class="tab-content">
                <ul class="tab-list">
                    <li class="completed"><a id="ancPI" runat="server">Personal Information</a></li>
                    <li class="completed" id="liEQ" runat="server"><a id="ancEQ" runat="server">Educational
                        Qualification</a></li>
                    <li class="completed" id="liWE" runat="server"><a id="ancWE" runat="server">Work Experience</a></li>
                    <li class="active"  id="liancDUP" runat="server"><a id="ancDUP" runat="server">Document Upload</a></li>

                    <li id="liParentI" runat="server"><a id="ancParentI" runat="server">Parent Information</a></li>
                </ul>
                <div class="content-grid accordian-wrapper master-pages">
                    <div class="accordian-content" style="border: 0; padding: 0; margin-bottom: 20px;">
                        <%--///Section added--%>
                        <fieldset>
                            <legend>फोटो / Photo<span class="star">*</span></legend>
                            <div class="passphotoholder uploaderrjs">
                                <a class="fancybox" rel="group" id="a_Photo" runat="server">
                                    <asp:Image ID="img_Photo" runat="server" Visible="false" /></a>
                                <asp:FileUpload ID="fu_photo" runat="server" class="file" />
                                <asp:RequiredFieldValidator ID="rfv_fu_photo" runat="server" ControlToValidate="fu_photo"
                                    ErrorMessage='Please Upload Photo.' Display="Dynamic" SetFocusOnError="true"
                                    ValidationGroup="upload" Font-Bold="true" ><i class="fa fa-exclamation-circle"></i> Error : Please upload Photo</asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="rev_fu_photo" runat="server" ValidationExpression="([a-zA-Z0-9\s_\\.\-:])+(.jpg|.jpeg|.JPG|.JPEG|.PNG|.png|.GIF|.gif)$"
                                    ControlToValidate="fu_photo" ForeColor="Red" ErrorMessage="Please select only jpg, jpeg, png and gif file and blank space in file name not allowed."
                                    ValidationGroup="upload" Display="Dynamic" SetFocusOnError="true" Font-Bold="true" > <i class="fa fa-exclamation-circle"></i> Error : Please select only jpg, jpeg, png and gif file and blank space in file name not allowed.   </asp:RegularExpressionValidator>
                                <span class="extrainfo">(अधिकतम अपलोड आकार 700KB. केवल जेपीजी. जेपीईजी. बीएमपी. पीएनजी. जीआईएफ फाइलों की अनुमति है /Maximum upload size is 700KB. .jpg, .jpeg, .bmp, .png, .gif
                                            files allowed.)</span>
                                <asp:HiddenField ID="hfPhoto" runat="server" />
                            </div>
                        </fieldset>
                        <fieldset>
                            <legend>हस्ताक्षर / Signature <span class="star">*</span></legend>
                            <div class="passphotoholder">
                                <a class="fancybox" rel="group" id="a_Photo2" runat="server">
                                    <asp:Image ID="img_Signature" runat="server" Visible="false" /></a>
                                <asp:FileUpload ID="fu_signature" runat="server" class="file" />
                                <asp:RequiredFieldValidator ID="rfv_fu_signature" runat="server" ControlToValidate="fu_signature"
                                    ErrorMessage='Please Upload Signature.' ValidationGroup="upload" Display="Dynamic"
                                    SetFocusOnError="true" Font-Bold="true" ><i class="fa fa-exclamation-circle"></i> Error : Please upload Signature</asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="rev_fu_signature" runat="server" ValidationExpression="([a-zA-Z0-9\s_\\.\-:])+(.jpg|.jpeg|.JPG|.JPEG|.PNG|.png|.GIF|.gif)$"
                                    ControlToValidate="fu_signature" ForeColor="Red" ValidationGroup="upload" ErrorMessage="Please select only jpg, jpeg, png and gif file and blank space in file name not allowed."
                                    Display="Dynamic" SetFocusOnError="true" Font-Bold="true" > <i class="fa fa-exclamation-circle"></i> Error : Please select only jpg, jpeg, png and gif file and blank space in file name not allowed.   </asp:RegularExpressionValidator>
                                <span class="extrainfo">(अधिकतम अपलोड आकार 700KB. केवल जेपीजी. जेपीईजी. बीएमपी. पीएनजी. जीआईएफ फाइलों की अनुमति है /Maximum upload size is 700KB. .jpg, .jpeg, .bmp, .png, .gif
                                            files allowed.)
                                </span>
                                <asp:HiddenField ID="hfSignature" runat="server" />
                            </div>
                        </fieldset>
                        <%--///--section Ended--%>
                    </div>
                                 <div>
  <span style="font-size:medium;">   <b> NOTE :</b> All special characters like (>, <, =, $, ;, %, ^, :, &, *, ',', [, ], {, }, +, -, _ ) etc. are not allowed. By any way you try to save it will be removed and then saved.</span> <br/> <br/></div>
                    <asp:ValidationSummary ID="ValidationSummary3" ValidationGroup="NEXT" runat="server"
                        ShowMessageBox="True" ShowSummary="False" HeaderText="Below fields are mandatory to process your application" />
                    <asp:Button ID="btn_PreviousEducation" runat="server" Text="पिछला / Previous" CssClass="button"
                        OnClick="btn_PreviousEducation_Click" />
                    <asp:Button ID="btn_photo_signature" runat="server" Text="अगला / Next" ValidationGroup="upload"
                        CssClass="button" OnClick="btn_photo_signature_Click" />
                    <br />
                    <br />
                </div>
            </div>

        </div>
    </div>

</asp:Content>







