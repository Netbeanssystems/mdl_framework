<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TOPUP.aspx.cs" Inherits="TOPUP" %>




<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Login :: Balance Confirmation System :: Mazagon Dock Shipbuilders Limited</title>
    <%--Added by akash--%>   
<%--    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.2.2/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-Zenh87qX5JnK2Jl0vWa8Ck2rdkQ2Bzep5IDxbcnCeuOxjzrPF/et3URy9Bv1WTRi" crossorigin="anonymous" />--%>
     <link href="~/Content/bootstrap.min.css" rel="stylesheet" runat="server" />

    <link rel="stylesheet" href="../assets/css/custom.css" />
    <%--End--%>  

    <link href="css/mdl.css" rel="stylesheet" type="text/css" />
         <script type="text/javascript" src="Admin/js/jquery.min.js"></script>
   <script src="https://code.jquery.com/jquery-migrate-1.3.0.js" integrity="sha384-zYSmSSCaog8xXhUsZ2ZoRYmLM0UipkH+roB9I5rIYfhdS/XwNYuhcUBsHNlh0ABj" crossorigin="anonymous"></script>
     <script type="text/javascript" src="js/validation/Validation.js"></script>
    <script src="https://ajax.googleapis.com/ajax/libs/jquery/2.1.1/jquery.min.js"></script>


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

</head>
<body style="background-color: #ececec;">
    <form id="form1" runat="server">
        <header class="site-header header-rti">
            <div class="header-top">
                <div class="logo">
                    <%--<a href="/">
                        <img src="/Assets/images/logo.svg" alt="" />
                    </a>--%>
                </div>

                <h2 class="text-white">HR-PRMS-TOP UP</h2>
            </div>
        </header>
        <div class="container my-5 bg-white py-5" style="margin: auto; max-width: 1200px">
            <div class="row justify-content-center">
                <div class="col-lg-9">
                    <h3 class="mb-3">Enter Payment Details</h3>

                    <div class="row g-3">
                        <div class="col-md-6">
                            <label for="paymentCategory" class="form-label">Payment Category <span class="danger">*</span></label>
                            <asp:TextBox ID="txtcategory" runat="server" class="form-control" disabled Text="HR-PRMS-TOP UP"></asp:TextBox>
                            <%--<select id="paymentCategory" class="form-control" aria-label="Select a payment category">
                                <option selected disabled>--Select any Category--</option>
                                <option value="1">TENDER</option>
                                <option value="2">SECURITY PASS FEE</option>
                                <option value="3">HR-PRMS-REGISTRATION</option>
                                <option value="4">HR-PRMS-TOP UP</option>
                            </select>--%>
                        </div>


                        <div class="col-md-6">
                            <label for="paymentCategory" class="form-label">EMPLOYEE CATEGORY <span class="danger">*</span></label>
                        
                                       <asp:DropDownList ID="ddlempcategory" class="form-control" runat="server">
                                      <asp:ListItem Enabled="true" Text= "Select Employee Category" Value="-1" ></asp:ListItem>
                                      <asp:ListItem Text="EXECUTIVE" Value="1"></asp:ListItem>
                                      <asp:ListItem Text="NON-EXECUTIVE" Value="2"></asp:ListItem>
                                       </asp:DropDownList>
                           <%-- <select id="EmployeeCategory" class="form-control" aria-label="Select a payment category">
                                <option selected disabled>--Select Employee Category--</option>
                                <option value="1">EXECUTIVE</option>
                                <option value="2">NON-EXECUTIVE</option>
                            </select>--%>
                        </div>

                        <div class="col-md-6">
                            <label for="your-PONO" class="form-label">EMPLOYEE NAME <span class="danger">*</span></label>
                              <asp:TextBox ID="txtEmpName" runat="server" onkeypress="validateKeypressAlpha();" class="form-control" ></asp:TextBox>
                          
                        </div>

                        <div class="col-md-6">
                            <label for="your-name" class="form-label">EMPLOYEE NUMBER <span class="danger">*</span></label>
                              <asp:TextBox ID="txtEmpNu" runat="server" class="form-control" ></asp:TextBox>
                           
                        </div>

                        <div class="col-md-6">
                            <label for="your-name" class="form-label">DATE OF RETIREMENT <span class="danger">*</span></label>
                            <asp:TextBox ID="txtDOP" runat="server" class="form-control" TextMode="Date" ></asp:TextBox>
                     
                        </div>


                        <div class="col-md-6">
                            <label for="paymentCategory" class="form-label">COVERAGE REQUIRED <span class="danger">*</span></label>

                            <asp:DropDownList ID="ddlCoverage" class="form-control" runat="server">
                                      <asp:ListItem Enabled="true" Text= "--Select Coverage Required--" Value="-1" ></asp:ListItem>
                                      <asp:ListItem Text="1 LAKH" Value="1"></asp:ListItem>
                                      <asp:ListItem Text="2 LAKH" Value="2"></asp:ListItem>
                                      <asp:ListItem Text="3 LAKH" Value="3"></asp:ListItem>
                                      <asp:ListItem Text="4 LAKH" Value="4"></asp:ListItem>
                                      <asp:ListItem Text="5 LAKH" Value="5"></asp:ListItem>
                                       </asp:DropDownList>
                           <%-- <select id="ddlCoverage" class="form-control" aria-label="Select a payment category">
                                <option selected disabled>--Select Coverage Required--</option>
                                <option value="1">1 LAKH</option>
                                <option value="2">2 LAKH</option>
                                <option value="3">3 LAKH</option>
                                <option value="4">4 LAKH</option>
                                <option value="5">5 LAKH</option>
                            </select>--%>
                        </div>


                        <div class="col-md-6">
                            <label for="paymentCategory" class="form-label">PREMIUM AMOUNT <span class="danger">*</span></label>
                               <asp:DropDownList ID="ddlAmount" class="form-control" runat="server">
                                      <asp:ListItem Enabled="true" Text= "--Select Premium Amount--" Value="-1" ></asp:ListItem>
                                      <asp:ListItem Text="3500" Value="1"></asp:ListItem>
                                      <asp:ListItem Text="7000" Value="2"></asp:ListItem>
                                      <asp:ListItem Text="10500" Value="3"></asp:ListItem>
                                      <asp:ListItem Text="14000" Value="4"></asp:ListItem>
                                      <asp:ListItem Text="17500" Value="5"></asp:ListItem>
                                       </asp:DropDownList>
                            <%--<select id="ddlAmount" class="form-control" aria-label="Select a payment category">
                                <option selected disabled>--Select Premium Amount--</option>
                                <option value="1">3500</option>
                                <option value="2">7000</option>
                                <option value="3">10500</option>
                                <option value="4">14000</option>
                                <option value="5">17500</option>
                            </select>--%>
                        </div>

                        <div class="col-md-6">
                            <label for="your-name" class="form-label">PREMIUM AMOUNT</label>
                            <asp:TextBox ID="txtAmount" runat="server" class="form-control" ></asp:TextBox>
                           <%-- <input type="text" class="form-control" id="txtAmount" name="your-name" autocomplete="off" />--%>
                        </div>


                        <div class="col-md-6">
                            <label for="your-name" class="form-label">Remarks</label>
                             <asp:TextBox ID="txtRemark" runat="server" class="form-control" ></asp:TextBox>
           <%--                 <textarea type="text" class="form-control" id="txtRemark" name="your-name" autocomplete="off"></textarea>--%>
                        </div>

                    </div>
                    <ul class="apply_type_style">
                        <li>
                            <p class="trust left_margin" style="color: #747276;">PREMIUM AMOUNT ONCE PAID WILL NOT BE REFUNDED.</p>
                        </li>
                    </ul>


                    <h3 class="mb-3" style="margin-top: 30px;">Enter Your Details</h3>


                    <div class="mb-3">
                        <div class="custom-control">
                         <%--   <input type="radio" class="custom-control-input" id="formInd" name="selectAccountFrom" value="formInd" checked="" />
                            <label class="label-txt custom-control-label" for="formInd">Individua</label>
                            <input type="radio" class="custom-control-input" id="fileOrg" name="selectAccountFrom" value="fileOrg" style="margin-left: 10%;" />
                            <label class="custom-control-label" for="fileOrg">Organisation / Corporate</label>--%>
                           <asp:RadioButtonList ID="rblpayment" OnSelectedIndexChanged="rblpayment_SelectedIndexChanged" AutoPostBack="true"  RepeatDirection="Horizontal" runat="server">
    <asp:ListItem Text="Individual" Selected="True" Value="Individual" />
    <asp:ListItem Text="Organisation/Corporate"  Value="Organisation/Corporate" />
</asp:RadioButtonList>
                        </div>
                    </div>
                    <br />

                    <div class="row g-3">
                        <div id="divIndividual" runat="server" Visible="true">
                       <div class="col-md-6">
                            <label for="your-name" class="form-label">Name <span class="danger">* </span>:</label>
                             <asp:TextBox ID="txtname" runat="server" class="form-control" autocomplete="off" ></asp:TextBox>
                          
                        </div>
                        <div class="col-md-6">
                            <label for="your-name" class="form-label">Mobile No <span class="danger">* </span>:</label>
                             <asp:TextBox ID="txtmob" runat="server" class="form-control" MaxLength="10" autocomplete="off" ></asp:TextBox>
                            
                        </div>
                        
                        <div class="col-md-6">
                            <label for="your-surname" class="form-label">Date of Birth <span class="danger">*</span> :</label>
                            <asp:TextBox ID="txtdob" runat="server" class="form-control"  autocomplete="off" ></asp:TextBox>
                          
                        </div>
                        <div class="col-md-6">
                            <label for="your-email" class="form-label">Email ID:</label>
                            <asp:TextBox ID="txtemail" runat="server" class="form-control"  autocomplete="off" ></asp:TextBox>
                           
                        </div>
                        </div>
                         <div id="divorganisation" runat="server" Visible="false">
                                <div class="col-md-6">
                            <label for="your-name" class="form-label">Your Name <span class="danger">* </span>:</label>
                             <asp:TextBox ID="txtyourname" runat="server" class="form-control" autocomplete="off" ></asp:TextBox>
                          
                        </div>
                        <div class="col-md-6">
                            <label for="your-name" class="form-label">Mobile No <span class="danger">* </span>:</label>
                             <asp:TextBox ID="txtorgnum" runat="server" class="form-control" MaxLength="10" autocomplete="off" ></asp:TextBox>
                            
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
                            <label for="your-email" class="form-label">Email :</label>
                            <asp:TextBox ID="txtorgemail" runat="server" class="form-control"  autocomplete="off" ></asp:TextBox>
                           
                        </div>


                            
                         </div>
                          <div class="col-12">
                            <div class="form-group row" style="background: #dbd3d3;">
                                <div class="col-sm-12 col-md-12 col-lg-12 " align="center">
                                    <div class="custom-control custom-checkbox custom-control-inline">
                                        <input type="checkbox" class="custom-control-input" id="corporate_1" name="CorporateInternetBanking" value="option1" />
                                        <label class="custom-control-label label-txt" for="corporate_1">
                                            I have read and agreed to the 
                                            <a data-toggle="modal" data-target="#exampleModalLong" class="linkColor" href="#">Terms &amp; Conditions</a>

                                        </label>
                                    </div>
                                </div>
                            </div>
                        </div>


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
                                   
                               <%--     <div class="col-md-12 col-sm-12 col-xs-12">
                                        <label class="col-md-6 " style="font-size: 11px;">
                                            <input name="optionOfCaptcha" type="radio" checked="checked" id="capOption" value="IMG" onclick="javascript:getUserSelImgCaptcha();" aria-label="Image Captcha" /><span style="padding-left: 3px;">
                                           Image Captcha</span>
                                        </label>
                                        <label class="col-md-6 " style="font-size: 11px;">
                                            <input name="optionOfCaptcha" type="radio" id="capOption" value="AUD" onclick="javascript:getUserSelAudCaptcha();" aria-label="Audio Captcha" /><span style="padding-left: 3px;">
                                                Audio Captcha</span>
                                        </label>
                                    </div>--%>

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
                            <asp:Button ID="btnNext" runat="server"  Text="Next" OnClientClick="return SaveData();" OnClick="btnNext_Click" class="btn btn-Yellow" />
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

    function SaveData() {

       <%-- if (document.getElementById("<%=ddlempcategory.ClientID%>").value == "") {
            alert('EMPLOYEE CATEGORY should be valid.');
            document.getElementById('ddlempcategory').focus();
            return false;
        }--%>
        if (document.getElementById('<%=ddlempcategory.ClientID%>').selectedIndex == 0) {
            alert("Please Select EMPLOYEE CATEGORY");
            return false;

        }
        if (document.getElementById("<%=txtEmpName.ClientID%>").value == "") {
            alert('EMPLOYEE NAME Should be valid.');
            document.getElementById('txtEmpName').focus();
            return false;
        }
        if (document.getElementById("<%=txtEmpNu.ClientID%>").value == "") {
            alert('EMPLOYEE NUMBER Should be valid.');
            document.getElementById('txtEmpNu').focus();
            return false;
        }
        if (document.getElementById('<%=ddlCoverage.ClientID%>').selectedIndex == 0) {
            alert("Please Select COVERAGE REQUIRED");
            return false;

        }
        if (document.getElementById("<%=txtDOP.ClientID%>").value == "") {
            alert('DATE OF RETIREMENT Should be valid');
            document.getElementById('txtDOP').focus();
            return false;
        }
     
        if (document.getElementById('<%=ddlAmount.ClientID%>').selectedIndex == 0) {
            alert("Please Select PREMIUM AMOUNT");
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
            alert('MobileNo should not be empty.');
            document.getElementById('<%=txtmob.ClientID%>').focus();
            return false;
        }
        var emailValue = document.getElementById("<%=txtemail.ClientID%>").value;
        var emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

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

        var emailValue = document.getElementById("<%=txtorgemail.ClientID%>").value;
        var emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

        if (emailValue === "" || !emailRegex.test(emailValue)) {
            alert('Please enter a valid email address in the format "example@example.com".');
            document.getElementById('<%=txtorgemail.ClientID%>').focus();
            return false;
        }
        var chkTerm = document.getElementById("chkterm");
        if (!chkTerm.checked) {
            alert("Please accept the terms and conditions.");
            return false;
        }
        // If all validations pass, return true to allow the server-side click event   
        return true;
    }
</script>

