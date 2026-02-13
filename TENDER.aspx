<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TENDER.aspx.cs" Inherits="TENDER" %>

<!DOCTYPE html>



<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Login :: Balance Confirmation System :: Mazagon Dock Shipbuilders Limited</title>
    <%--Added by akash--%>
<%--    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.2.2/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-Zenh87qX5JnK2Jl0vWa8Ck2rdkQ2Bzep5IDxbcnCeuOxjzrPF/et3URy9Bv1WTRi" crossorigin="anonymous" />--%>
     <link href="~/Content/bootstrap.min.css" rel="stylesheet" runat="server" />

    <link rel="stylesheet" href="../assets/css/custom.css" />
    <%--   End--%>

    <link href="./mdlapprentice/css/mdl.css" rel="stylesheet" type="text/css" />
     <script type="text/javascript" src="Admin/js/jquery.min.js"></script>
   <script src="https://code.jquery.com/jquery-migrate-1.3.0.js" integrity="sha384-zYSmSSCaog8xXhUsZ2ZoRYmLM0UipkH+roB9I5rIYfhdS/XwNYuhcUBsHNlh0ABj" crossorigin="anonymous"></script>
     <script type="text/javascript" src="js/validation/Validation.js"></script>
    <script src="https://ajax.googleapis.com/ajax/libs/jquery/2.1.1/jquery.min.js"></script>

    <style>
    .radioListWithSpacing label {
        margin-right: 10px; /* Adjust the value as needed */
    }
</style>
    <style type="text/css">
        .btn-Yellow {
            background-color: #fdd209 !important;
            color: #000;
            font-weight: bold;
            padding: 5px 30px;
            font-weight: 500 !important;
            border: 1px solid #fdd209;
            margin-top: 10px;
            margin-bottom: 10px;
        }
        .danger {
            color: red;
        }

        .page-align {
            margin: 100px;
        }

        #header {
            border-bottom: 5px solid #35528e;
        }

        #header {
            border-bottom: 5px solid #35528e;
        }

        .inputform {
            height: 40px;
            width: 77% !important;
            box-shadow: 0px 0px 8px 3px #00000014;
        }

        .logimg {
            border-radius: 5px;
            height: 40px;
            box-shadow: 0px 0px 8px 3px #00000014;
        }

        .loginfirld {
            height: 35px;
            border-radius: 5px;
            box-shadow: 0px 0px 8px 3px #00000014;
        }


        .toplogo {
            border-bottom: 1px solid #eff3f6;
            padding: 10px 0;
        }

        #captcha input {
            background: src("../img/refress.png");
            // background: url() no-repeat scroll 0 0 transparent;
            margin: -40px 120px 10px;
            padding: 0;
            border: medium none;
            cursor: pointer;
            width: 15px;
        }

        .refbtn {
            height: 35px;
            width: 125px;
            margin-left: 35px;
            margin-top: -30px !important;
            box-shadow: 0px 0px 8px 3px #00000014;
            border: none
        }


        .container .toplogo .logo {
            margin: 0 auto;
            display: block;
        }

        .container.loginwrap {
            /*height: 86vh;*/
            /*overflow-y: scroll;*/
        }

        .loginForm input {
            width: 100%;
            display: block;
            border: 1px solid #ddd;
            padding: 15px;
            border-radius: 5px;
        }

        .container .loginForm p {
            padding: 0;
            margin: 0;
        }

        .loginForm input::placeholder {
            color: #aaa9a9;
        }

        .captcha-section p img#imgCaptcha {
            width: 100%;
        }

        .container .btn .btnn {
            font-size: 16px;
            background-color: #35528e;
            color: #ffffff;
            margin: 0 auto;
            display: block;
            border: none;
            padding: 10px 40px;
            cursor: pointer;
            width: 200px !important;
            margin-left: -8px;
            border-radius: 20px;
        }

        .container .forgotPassword {
            color: #35528e;
            text-align: center;
            margin-top: 0px;
            padding-bottom: 22px;
        }

        .forgotPassword a {
            text-decoration: none;
            font-size: 12px;
            color: #35528f;
        }

        .captcha-section {
            display: flex;
            align-items: center;
            margin-bottom: 10px;
            padding: 0 10px 20px;
        }

            .captcha-section p {
                max-width: 128px;
                width: 100%;
                border-radius: 5px;
            }

            .captcha-section input {
                max-width: 120px;
                padding: 17px;
                border-radius: 5px;
            }

        .captchabtn {
            height: 20px;
            width: 20px !important;
            margin-top: -27px !important;
        }

        .fillcaptch {
            margin-top: -20px;
            display: inline-block;
            width: 126px;
            margin-left: 16px;
            height: 39px;
            border: none;
            box-shadow: 0px 0px 8px 5px #00000014;
        }

        .btnsubmit {
            border: none;
            box-shadow: none !important;
        }


        @media (max-width: 480px) {
            .container.loginwrap {
                padding: 0;
            }
        }
    </style>
     <script type="text/javascript">  
         function ValidateInput(obj) {
             if (obj.value != "") {
                 obj.value = obj.value.toUpperCase();
             }
         }
     </script>
</head>
<body style="background-color: #ececec;">
    <form id="form1" runat="server">
        <header class="site-header header-rti">
            <div class="header-top">
                <div class="logo">
                    <a href="/index">
                        <img src="/Assets/images/logo.svg" alt="logo" />
                    </a>
                </div>

                <h2 class="text-white">TENDER</h2>
            </div>
        </header>
        <div class="container my-5 bg-white py-5" style="margin: auto; max-width: 1200px">
            <div class="row justify-content-center">
                <div class="col-lg-9">
                    <h3 class="mb-3">Enter Payment Details</h3>

                    <div class="row g-3">
                        <div class="col-md-6">
                            <label for="paymentCategory" class="form-label">Payment Category <span class="danger">*</span></label>
                          
                            <asp:TextBox ID="txtpaycategory" runat="server"  class="form-control" Text="TENDER" disabled ></asp:TextBox>
                        </div>

                        <div class="col-md-6">
                            <label for="your-PONO" class="form-label">TENDER NO/PURCHASE ORDER NO. <span class="danger">*</span></label>
                            
                             <asp:TextBox ID="txtorderno" onkeypress="return regex(event, '^[0-9]+$');" autocomplete="off" MaxLength="20" runat="server" class="form-control" ></asp:TextBox>
                        </div>

                        <div class="col-md-6">
                            <label for="your-name" class="form-label">VENDOR NAME/VENDOR CODE <span class="danger">*</span></label>
                            <asp:TextBox ID="txtvendorcode" autocomplete="off" onkeypress="return regex(event, '^[0-9a-zA-Z ]+$');" MaxLength="50" runat="server" class="form-control" ></asp:TextBox>
                           
                        </div>

                        <div class="col-md-6">
                            <label for="your-name" class="form-label">VENDOR PAN <span class="danger">*</span></label>
                            <asp:TextBox ID="txtVendorPan" autocomplete="off" onkeypress="return regex(event, '^[A-Z0-9]+$', 'Please enter a valid pan number format ABCDE1234A.');" MaxLength="10"  runat="server" class="form-control" ></asp:TextBox>
                           
                        </div>

                        <div class="col-md-6">
                            <label for="your-name" class="form-label">VENDOR REPRSENTATIVE NAME <span class="danger">*</span></label>
                              <asp:TextBox ID="txtvenderRepName" runat="server" class="form-control" MaxLength="50" onkeypress="validateKeypressAlpha();" autocomplete="off" ></asp:TextBox>
                       
                        </div>

                        <div class="col-md-6">
                            <label for="your-name" class="form-label">VENDOR ADDRESS <span class="danger">*</span></label>
                            <asp:TextBox ID="txtVendorAdd" runat="server" onkeypress="return regex(event, '^[a-zA-Z0-9-/ ]+$');" MaxLength="150"  class="form-control" autocomplete="off" ></asp:TextBox>
                            
                        </div>

                        <div class="col-md-6">
                            <label for="your-name" class="form-label">PAYMENT PURPOSE <span class="danger">*</span></label>
                            <asp:TextBox ID="txtPayment" runat="server" onkeypress="return regex(event, '^[a-zA-Z0-9 ]+$');" MaxLength="50" class="form-control" autocomplete="off" ></asp:TextBox>
                          
                        </div>

                        <div class="col-md-6">
                            <label for="your-name" class="form-label">REMARKS</label>
                                          <asp:TextBox ID="txtVRemarks" onkeypress="return regex(event, '^[a-zA-Z0-9 ]+$');" MaxLength="50" runat="server" class="form-control" autocomplete="off" ></asp:TextBox>
                        
                        </div>


                        <div class="col-md-6">

                            <label for="your-name" class="form-label">MDL EXECUTIVE NAME</label>
                             <asp:TextBox ID="txtMDLExec" runat="server" MaxLength="50" onkeypress="validateKeypressAlpha();" class="form-control" autocomplete="off" ></asp:TextBox>
                          
                        </div>

                        <div class="col-md-6">
                            <label for="your-name" class="form-label">VENDOR MOBILE NUMBER. <span class="danger">*</span></label>
                               <asp:TextBox ID="txtvenmobile" runat="server" class="form-control" onkeypress="return regex(event, '^[0-9]+$', 'vendor mobile number should be 10 digit.')" maxlength="10" autocomplete="off" ></asp:TextBox>
                         
                        </div>

                        <div class="col-md-6">
                            <label for="your-name" class="form-label">EMAIL Id <span class="danger">*</span></label>
                              <asp:TextBox ID="txtVemail" runat="server" onkeypress="return regex(event, '^[a-zA-Z0-9-_@.]+$', 'Please enter a valid email address in the format example@example.com.');" MaxLength="50" class="form-control" autocomplete="off" ></asp:TextBox>
                          
                        </div>

                        <div class="col-md-6">
                            <label for="your-name" class="form-label">AMOUNT <span class="danger">*</span></label>
                            <asp:TextBox ID="txtamount" runat="server" MaxLength="10" class="form-control" onkeypress="validateKeypressAllNumber();" autocomplete="off" ></asp:TextBox>
                        </div>

                        <div class="col-md-6">
                            <label for="your-name" class="form-label">Remarks</label>
                      <asp:TextBox ID="txtremarks" runat="server" class="form-control" onkeypress="return regex(event, '^[a-zA-Z0-9 ]+$');" MaxLength="50" autocomplete="off" ></asp:TextBox>
                  
                        </div>

                    </div>


                    <h3 class="mb-3" style="margin-top: 30px;">Enter Your Details</h3>


                    <div class="mb-3">
                        <div class="custom-control">
                         <%--   <input type="radio" class="custom-control-input" id="formInd" name="selectAccountFrom" value="formInd" checked="" />
                            <label class="label-txt custom-control-label" for="formInd">Individua</label>
                            <input type="radio" class="custom-control-input" id="fileOrg" name="selectAccountFrom" value="fileOrg" style="margin-left: 10%;" />
                            <label class="custom-control-label" for="fileOrg">Organisation / Corporate</label>--%>
                           <asp:RadioButtonList ID="rblpayment" CssClass="chkpotion" OnSelectedIndexChanged="rblpayment_SelectedIndexChanged" AutoPostBack="true"  RepeatDirection="Horizontal" runat="server">
    <asp:ListItem Text="Individual" Value="Individual" />
    <asp:ListItem Text="Organisation/Corporate"  Value="Organisation/Corporate" />
</asp:RadioButtonList>
                        </div>
                    </div>
                    <br />

                    <div class="row g-3">
                        <div id="divIndividual" runat="server" Visible="false">
                       <div class="col-md-6">
                            <label for="your-name" class="form-label">Name <span class="danger">* </span>:</label>
                             <asp:TextBox ID="txtname" runat="server" onkeypress="validateKeypressAlpha();" class="form-control" autocomplete="off" ></asp:TextBox>
                          
                        </div>
                        <div class="col-md-6">
                            <label for="your-name" class="form-label">Mobile No <span class="danger">* </span>:</label>
                             <asp:TextBox ID="txtmob" runat="server" class="form-control" onkeypress="return regex(event, '^[0-9]+$', 'Alternate mobile number should be 10 digit.')" MaxLength="10" autocomplete="off" ></asp:TextBox>
                            
                        </div>
                        
                        <div class="col-md-6">
                            <label for="your-surname" class="form-label">Date of Birth <span class="danger">*</span> :</label>
                            <asp:TextBox ID="txtdob" runat="server" class="form-control" Textmode="Date" autocomplete="off" ></asp:TextBox>
                          
                        </div>
                        <div class="col-md-6">
                            <label for="your-email" class="form-label">Email ID: <span class="danger">*</span></label>
                            <asp:TextBox ID="txtemail" runat="server" onkeypress="return regex(event, '^[a-zA-Z0-9-_@.]+$', 'Please enter a valid email address in the format example@example.com.');" MaxLength="50" class="form-control"  autocomplete="off" ></asp:TextBox>
                           
                        </div>
                        </div>
                         <div id="divorganisation" runat="server" Visible="false">
                                <div class="col-md-6">
                            <label for="your-name" class="form-label">Your Name <span class="danger">* </span>:</label>
                             <asp:TextBox ID="txtyourname" runat="server" onkeypress="validateKeypressAlpha();"  class="form-control" autocomplete="off" ></asp:TextBox>
                          
                        </div>
                        <div class="col-md-6">
                            <label for="your-name" class="form-label">Mobile No <span class="danger">* </span>:</label>
                             <asp:TextBox ID="txtorgnum" runat="server" class="form-control" onkeypress="return regex(event, '^[0-9]+$', 'Mobile number should be 10 digit.')" MaxLength="10" autocomplete="off" ></asp:TextBox>
                            
                        </div>
                        <div class="col-md-6">
                            <label for="your-name" class="form-label">Organisation Name <span class="danger">*</span> :</label>
                             <asp:TextBox ID="txtOrganisation" runat="server" class="form-control"  autocomplete="off" ></asp:TextBox>
                            
                        </div>
                        <div class="col-md-6">
                            <label for="your-surname" class="form-label">Date of Incorporation <span class="danger">*</span> :</label>
                            <asp:TextBox ID="txtDOincorp" TextMode="Date" runat="server" class="form-control"  autocomplete="off" ></asp:TextBox>
                          
                        </div>
                        <div class="col-md-6">
                            <label for="your-email" class="form-label">Email : <span class="danger">*</span></label>
                            <asp:TextBox ID="txtorgemail" runat="server" class="form-control" onkeypress="return regex(event, '^[a-zA-Z0-9-_@.]+$', 'Please enter a valid email address in the format example@example.com.');"  autocomplete="off" ></asp:TextBox>
                           
                        </div>


                            
                         </div>
                          <%--<div class="col-12">
                            <div class="form-group row" style="background: #dbd3d3;">
                                <div class="col-sm-12 col-md-12 col-lg-12 " align="center">
                                    <div class="custom-control custom-checkbox custom-control-inline">
                                        <input type="checkbox" class="custom-control-input" id="chkterm" name="CorporateInternetBanking" value="option1" />
                                        <label class="custom-control-label label-txt" for="corporate_1">
                                            I have read and agreed to the 
                                            <a data-toggle="modal" data-target="#exampleModalLong" class="linkColor" href="#">Terms &amp; Conditions</a>

                                        </label>
                                    </div>
                                </div>
                            </div>
                        </div>--%>


                        <div class="col-12">
                            <div class="form-group row">
                                <div class="col-sm-5 col-md-4 col-lg-4" id="imgselection" style="display: block;">
                                    <label class="label-txt col-form-label">
                                        Enter the text as shown in the image
										<span class="danger">*</span>:
                                    </label>

                                </div>
                                <div class="col-sm-5 col-md-4 col-lg-4" id="audioselection" style="display: none;">
                                    <label for="captcha">Enter the text as from audio <span class="danger">*</span></label>

                                </div>

                                <div class="col-sm-7 col-md-7 col-lg-4" id="captchaOptionDisplay">
                          
                                     <asp:TextBox autocomplete="off" ID="txt_login_verify" runat="server" placeholder="Verification Code" ValidationGroup="Submit" class="form-control" onpaste="return false" ondrag="return false" ondrop="return false" TabIndex="3"
                                                      MaxLength="6" Style="margin-top: 10px; display: inline-block;"></asp:TextBox>
                                                    <asp:HiddenField ID="HDcaptcha" runat="server" />
                        

                                </div>
                                <div class="col-sm-4 col-md-4 col-lg-4" id="imgselcaptcha" style="display: block; padding-top: 5px;">

                                      <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
                                      <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                          <ContentTemplate>
                                              <div class="row captcha-section" id="captcha">
                                                  <p>
                                                      <asp:Image ID="Image1" runat="server" />

                                                      <%-- <img id="ImgbtnRefresh" class="captchabtn" style="margin-left: 88%; cursor: pointer;" src="../refresh_new.png" />--%>

                                                      <asp:ImageButton runat="server" ID="imgrefress" OnClick="imgrefress_Click" Style="margin-left: 88%; cursor: pointer;" CssClass="captchabtn" ImageUrl="~/refresh_new.png" />
                                                  </p>
                                              </div>
                                              <div class=" row">
                                                 
                                              </div>
                                              <asp:RequiredFieldValidator ID="RequiredFieldValidator136" runat="server" ErrorMessage="Enter Verification Code" Display="Dynamic" ValidationGroup="login"
                                                  CssClass="ErrorMsg" ControlToValidate="txt_login_verify">Please enter Verification Code</asp:RequiredFieldValidator>
                                          </ContentTemplate>
                                      </asp:UpdatePanel>
                                </div>
                                <div class="col-sm-4 col-md-4 col-lg-2" id="audelcaptcha" style="display: none">
                                    <div class="form-group" id="othrIEAud" style="display: none">
                                        <audio controls="controls" id="loginAudioCaptcha">
                                        </audio>
                                    </div>

                                    <div class="form-group" id="IEAud" style="display: none">
                                    </div>
                                </div>

                            </div>
                        </div>
                         

                        <div class="form-group text-center"> 
                            <asp:Button ID="btnback" runat="server" Text="Back" OnClick="btnback_Click" class="btn btn-Yellow" />
                            <asp:Button ID="btnReset" runat="server" Text="Reset" OnClick="btnReset_Click" class="btn btn-Yellow" />
                            <asp:Button ID="btnNext" runat="server"  Text="Next" OnClientClick="return val();" OnClick="btnNext_Click" class="btn btn-Yellow" />
                            <%--<button type="button" class="btn btn-Yellow" value="Submit" onclick="Back();">Back</button> 
                            <button type="button" class="btn btn-Yellow" value="Submit" onclick="Reset();">Reset</button> 
                            <button type="button" class="btn btn-Yellow" value="Submit" onclick="SaveData();">Next</button> --%>
                        </div>

                       
                    </div>
                </div>
            </div>
        </div>



        <footer class="site-footer">

            <div class="footer-bottom">
                <div class="container">
                    <div class="footer-bottom-main">
                        <div class="row">
                            <div class="col-lg-12">
                                <p class="text-center">Copyright © 2022MDL. All Rights Reserved.</p>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </footer>

    </form>

</body>
</html>
<script>
    <%--function val() {
        if (document.getElementById("<%=txtorderno.ClientID%>").value === "") {
            alert('TENDER NO/PURCHASE ORDER NO. should be valid.');
            document.getElementById('<%=txtorderno.ClientID%>').focus();
            return false;
        }

        if (document.getElementById("<%=txtvendorcode.ClientID%>").value === "") {

            alert('VENDOR NAME/VENDOR CODE Should be valid.');
            document.getElementById('<%=txtvendorcode.ClientID%>').focus();
            return false;
        }

        var panValue = document.getElementById("<%=txtVendorPan.ClientID%>").value;
        var panRegex = /[A-Z]{5}[0-9]{4}[A-Z]{1}/;

        if (panValue === "" || !panRegex.test(panValue)) {
            alert('VENDOR PAN should be valid.');
            document.getElementById('<%=txtVendorPan.ClientID%>').focus();
            return false;
        }

        if (document.getElementById("<%=txtvenderRepName.ClientID%>").value === "") {
            alert('VENDOR REPRESENTATIVE NAME Should be valid.');
            document.getElementById('<%=txtvenderRepName.ClientID%>').focus();
            return false;
        }

        if (document.getElementById("<%=txtVendorAdd.ClientID%>").value === "") {
            alert('VENDOR ADDRESS Should be valid.');
            document.getElementById('<%=txtVendorAdd.ClientID%>').focus();
            return false;
        }
        if (document.getElementById("<%=txtamount.ClientID%>").value === "") {
            alert('AMOUNT Should not be blank.');
            document.getElementById('<%=txtamount.ClientID%>').focus();
            return false;
        }

        var emailValue = document.getElementById("<%=txtorgemail.ClientID%>").value;
        var emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

        if (emailValue === "" || !emailRegex.test(emailValue)) {
            alert('Please enter a valid email address in the format "example@example.com".');
            document.getElementById('<%=txtorgemail.ClientID%>').focus();
            return false;
        }


        if (document.getElementById("<%=txtPayment.ClientID%>").value === "") {
            alert('PAYMENT PURPOSE Should be valid.');
            document.getElementById('<%=txtPayment.ClientID%>').focus();
            return false;
        }

        if (document.getElementById("<%=txtvenmobile.ClientID%>").value === "") {
            alert('VENDOR MOBILE NUMBER Should be valid.');
            document.getElementById('<%=txtvenmobile.ClientID%>').focus();
            return false;
        }




        if (document.getElementById("<%=txtname.ClientID%>").value === "") {
            alert('Name should not be empty.');
            document.getElementById('<%=txtname.ClientID%>').focus();
            return false;
        }
        if (document.getElementById("<%=txtdob.ClientID%>").value === "") {
            alert('Date Of Birth should not be empty.');
            document.getElementById('<%=txtdob.ClientID%>').focus();
            return false;
        }

        if (document.getElementById("<%=txtmob.ClientID%>").value === "") {
            alert('Mobile No should not be empty.');
            document.getElementById('<%=txtmob.ClientID%>').focus();
            return false;
        }

        if (document.getElementById("<%=txtmob.ClientID%>").value.length !== 10) {
            alert('Mobile No should be 10 digits.');
            document.getElementById('<%=txtmob.ClientID%>').focus();
            return false;
        }

        var emailValue = document.getElementById("<%=txtemail.ClientID%>").value;
        //var emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
        var emailRegex = /^\w+([\.-]?\w+)*@\w+[A-Za-z\.-]*(\.\w{2,3})*(\.\w{2,3})+$/;;

        if (emailValue === "" || !emailRegex.test(emailValue)) {
            alert('Please enter a valid email address in the format "example@example.com".');
            document.getElementById('<%=txtemail.ClientID%>').focus();
            return false;
        }



        if (document.getElementById("<%=txtyourname.ClientID%>").value === "") {
            alert('Your Name should not be empty.');
            document.getElementById('<%=txtyourname.ClientID%>').focus();
            return false;
        }

        if (document.getElementById("<%=txtorgnum.ClientID%>").value === "") {

            alert('Mobile No should not be empty.');
            document.getElementById('<%=txtorgnum.ClientID%>').focus();
            return false;
        }
        if (document.getElementById("<%=txtOrganisation.ClientID%>").value === "") {
            alert('Organisation Name should not be empty.');
            document.getElementById('<%=txtOrganisation.ClientID%>').focus();
            return false;
        }

        if (document.getElementById("<%=txtDOincorp.ClientID%>").value === "") {
            alert('Date of Incorporation should not be empty.');
            document.getElementById('<%=txtDOincorp.ClientID%>').focus();
            return false;
        }

        var emailValue = document.getElementById("<%=txtVemail.ClientID%>").value;
        var emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

        if (emailValue === "" || !emailRegex.test(emailValue)) {
            alert('Please enter a valid email address in the format "example@example.com".');
            document.getElementById('<%=txtVemail.ClientID%>').focus();
            return false;
        }
        var chkTerm = document.getElementById("chkterm");
        if (!chkTerm.checked) {
            alert("Please accept the terms and conditions.");
            return false;
        }
        // If all validations pass, return true to allow the server-side click event   
        return true;
    }--%>

    function val() {
        var rblpayment_selectedvalue = $('#<%= rblpayment.ClientID %> input:checked').val();
        if (document.getElementById("<%=txtorderno.ClientID%>").value === "") {
            alert('TENDER NO/PURCHASE ORDER NO. should be valid.');
            document.getElementById('<%=txtorderno.ClientID%>').focus();
            return false;
        }
        if (document.getElementById("<%=txtvendorcode.ClientID%>").value === "") {

            alert('VENDOR NAME/VENDOR CODE Should be valid.');
            document.getElementById('<%=txtvendorcode.ClientID%>').focus();
            return false;
        }
        var panValue = document.getElementById("<%=txtVendorPan.ClientID%>").value;
        var panRegex = /[A-Z]{5}[0-9]{4}[A-Z]{1}/;
        if (panValue === "" || !panRegex.test(panValue)) {
            alert('VENDOR PAN should be valid.');
            document.getElementById('<%=txtVendorPan.ClientID%>').focus();
            return false;
        }
        if (document.getElementById("<%=txtvenderRepName.ClientID%>").value === "") {
            alert('VENDOR REPRESENTATIVE NAME Should be valid.');
            document.getElementById('<%=txtvenderRepName.ClientID%>').focus();
            return false;
        }
        if (document.getElementById("<%=txtVendorAdd.ClientID%>").value === "") {
            alert('VENDOR ADDRESS Should be valid.');
            document.getElementById('<%=txtVendorAdd.ClientID%>').focus();
            return false;
        }
        if (document.getElementById("<%=txtPayment.ClientID%>").value === "") {
            alert('PAYMENT PURPOSE Should be valid.');
            document.getElementById('<%=txtPayment.ClientID%>').focus();
            return false;
        }
        if (document.getElementById("<%=txtvenmobile.ClientID%>").value === "") {
            alert('VENDOR MOBILE NUMBER Should be valid.');
            document.getElementById('<%=txtvenmobile.ClientID%>').focus();
            return false;
        }
        var emailValue = document.getElementById("<%=txtVemail.ClientID%>").value;
        if (emailValue === "") {
            alert('EMAIL ID Should be valid.');
            document.getElementById('<%=txtVemail.ClientID%>').focus();
            return false;
        }
        var emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
        if (!emailRegex.test(emailValue)) {
            alert('Please enter a valid email address in the format "example@example.com".');
            document.getElementById('<%=txtVemail.ClientID%>').focus();
            return false;
        }
        if (document.getElementById("<%=txtamount.ClientID%>").value === "") {
            alert('AMOUNT Should not be blank.');
            document.getElementById('<%=txtamount.ClientID%>').focus();
            return false;
        }
        //var chkTerm = document.getElementById("chkterm");
        //if (!chkTerm.checked) {
        //    alert("Please accept the terms and conditions.");
        //    return false;
        //}
        if (rblpayment_selectedvalue == 'Individual') {
            if (document.getElementById("<%=txtname.ClientID%>").value === "") {
                alert('Name should not be empty.');
                document.getElementById('<%=txtname.ClientID%>').focus();
                return false;
            }
            if (document.getElementById("<%=txtmob.ClientID%>").value === "") {
                alert('Mobile No should not be empty.');
                document.getElementById('<%=txtmob.ClientID%>').focus();
                return false;
            }
            if (document.getElementById("<%=txtmob.ClientID%>").value.length !== 10) {
                alert('Mobile No should be 10 digits.');
                document.getElementById('<%=txtmob.ClientID%>').focus();
                return false;
            }
            if (document.getElementById("<%=txtdob.ClientID%>").value === "") {
                alert('Date Of Birth should not be empty.');
                document.getElementById('<%=txtdob.ClientID%>').focus();
                return false;
            }
            var emailValue = document.getElementById("<%=txtemail.ClientID%>").value;
            if (emailValue === "") {
                alert('EMAIL ID Should be valid.');
                document.getElementById('<%=txtemail.ClientID%>').focus();
                return false;
            }
            var emailRegex = /^\w+([\.-]?\w+)*@\w+[A-Za-z\.-]*(\.\w{2,3})*(\.\w{2,3})+$/;
            if (!emailRegex.test(emailValue)) {
                alert('Please enter a valid email address in the format "example@example.com".');
                document.getElementById('<%=txtemail.ClientID%>').focus();
                return false;
            }
        }
        else if (rblpayment_selectedvalue == 'Organisation/Corporate') {
            if (document.getElementById("<%=txtyourname.ClientID%>").value === "") {
                alert('Your Name should not be empty.');
                document.getElementById('<%=txtyourname.ClientID%>').focus();
                return false;
            }
            if (document.getElementById("<%=txtorgnum.ClientID%>").value === "") {
                alert('Mobile No should not be empty.');
                document.getElementById('<%=txtorgnum.ClientID%>').focus();
                return false;
            }
            if (document.getElementById("<%=txtOrganisation.ClientID%>").value === "") {
                alert('Organisation Name should not be empty.');
                document.getElementById('<%=txtOrganisation.ClientID%>').focus();
                return false;
            }
            if (document.getElementById("<%=txtDOincorp.ClientID%>").value === "") {
                alert('Date of Incorporation should not be empty.');
                document.getElementById('<%=txtDOincorp.ClientID%>').focus();
                return false;
            }
            var emailValue = document.getElementById("<%=txtorgemail.ClientID%>").value;
            if (emailValue === "") {
                alert('EMAIL ID Should be valid.');
                document.getElementById('<%=txtorgemail.ClientID%>').focus();
                return false;
            }
            var emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
            if (!emailRegex.test(emailValue)) {
                alert('Please enter a valid email address in the format "example@example.com".');
                document.getElementById('<%=txtorgemail.ClientID%>').focus();
                return false;
            }
        }
        else { alert("Please select Individual or Organisation/Corporate"); return false; }
        if (document.getElementById("<%=txt_login_verify.ClientID%>").value === "") {
            alert('Verification code is required.');
            document.getElementById('<%=txt_login_verify.ClientID%>').focus();
            return false;
        }
        return true;
    }
</script>
