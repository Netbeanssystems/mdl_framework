<%@ Page Language="C#" AutoEventWireup="true" CodeFile="HRPRMS_REGISTRATION.aspx.cs" Inherits="HRPRMS_REGISTRATION" %>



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

                <h2 class="text-white">HR-PRMS-REGISTRATION</h2>
            </div>
        </header>
        <div class="container my-5 bg-white py-5" style="margin: auto; max-width: 1200px">
            <div class="row justify-content-center">
                <div class="col-lg-9">
                    <h3 class="mb-3">Enter Payment Details</h3>

                    <div class="row g-3">
                        <div class="col-md-6">
                            <label for="paymentCategory" class="form-label">Payment Category <span class="danger">*</span></label>
                            <asp:TextBox ID="txtcategory" runat="server" class="form-control" disabled Text="HR-PRMS-REGISTRATION"></asp:TextBox>
                        </div>


                        <div class="col-md-6">
                            <label for="paymentCategory" class="form-label">EMPLOYEE CATEGORY <span class="danger">*</span></label>
                             <asp:DropDownList ID="ddlempcat" class="form-control" runat="server">
                                      <asp:ListItem Enabled="true" Text= "--Select Employee Category--" Value="-1" ></asp:ListItem>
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
                             <asp:TextBox ID="txtEmpName" runat="server" autocomplete="off" MaxLength="50" onkeypress="validateKeypressAlpha();" class="form-control" ></asp:TextBox>
                          <%--  <input type="text" class="form-control" id="txtEmpName" name="your-name" autocomplete="off" required="required" />--%>
                        </div>

                        <div class="col-md-6">
                            <label for="your-name" class="form-label">EMPLOYEE NUMBER <span class="danger">*</span></label>
                                            <asp:TextBox ID="txtEmpNu" autocomplete="off" onkeypress="return regex(event, '^[0-9]+$');" MaxLength="6" runat="server" class="form-control" ></asp:TextBox>
                           <%-- <input type="text" class="form-control" id="txtEmpNu" name="your-name" autocomplete="off" required="required" />--%>
                        </div>

                        <div class="col-md-6">
                            <label for="paymentCategory" class="form-label">Post Retired Medical Scheme<span class="danger">*</span></label>
                             <asp:DropDownList ID="DropDownList1" class="form-control" runat="server">
                                 <asp:ListItem Enabled="true" Text= "--Select Employee Category--" Value="-1" ></asp:ListItem>
                                 <asp:ListItem Text="Non-Executive Before 2006" Value="1"></asp:ListItem>
                                 <asp:ListItem Text="Executive before 2007" Value="2"></asp:ListItem>
                                 <asp:ListItem Text="Non-Executive Between 2006 to 2016" Value="3"></asp:ListItem>
                             </asp:DropDownList>
                        </div>

                        <div class="col-md-6">
                            <label for="your-name" class="form-label">DATE OF RETIREMENT <span class="danger">*</span></label>
                               <asp:TextBox ID="txtDOP" runat="server" class="form-control" textmode="Date"></asp:TextBox>
                           <%-- <input type="date" class="form-control" id="txtDOP" name="your-name" autocomplete="off" required="required" />--%>
                        </div>

                        <div class="col-md-6">
                            <label for="your-name" class="form-label">SCHEME FOR <span class="danger">*</span></label>
                                   <asp:DropDownList ID="ddlscheme" class="form-control" OnSelectedIndexChanged="ddlscheme_SelectedIndexChanged" AutoPostBack="true" runat="server">
                                      <asp:ListItem Enabled="true" Text= "--Select Scheme For--" Value="-1" ></asp:ListItem>
                                      <asp:ListItem Text="SELF" Value="1"></asp:ListItem>
                                      <asp:ListItem Text="SPOUSE" Value="2"></asp:ListItem>
                                      <asp:ListItem Text="BOTH" Value="3"></asp:ListItem>
                                       </asp:DropDownList>
                            <%--<select class="form-control" id="PassType">
                                <option selected disabled>--Select Scheme For--</option>
                                <option value="1">SELF</option>
                                <option value="2">SPOUSE</option>
                                <option value="3">BOTH</option>
                            </select>--%>
                        </div>

                        <div class="col-md-6" id="divSpouseName" runat="server" Visible="false">
                            <label for="your-name" class="form-label">SPOUSE NAME(FOR SPOUSE/BOTH)</label>
                            <asp:TextBox ID="txtSpouseName" runat="server" autocomplete="off" onkeypress="validateKeypressAlpha();" class="form-control" ></asp:TextBox>
                         <%--   <input type="text" class="form-control" id="txtSpouseName" name="your-name" autocomplete="off" />--%>
                        </div>
                        
                        <div class="col-md-6">
                            <label for="your-name" class="form-label">MOBILE NUMBER <span class="danger">*</span></label>
                               <asp:TextBox ID="txtMobile" runat="server" autocomplete="off" class="form-control" onkeypress="return regex(event, '^[0-9]+$', 'Mobile number should be 10 digit.')" maxlength="10"></asp:TextBox>
                         <%--   <input id="txtMobile" autocomplete="off" name="mobileNo12" type="text" pattern="[0-9]{10}" title="You can enter only 10 digits..." maxlength="10" class="form-control" style="font-family: sans-serif;" />--%>
                        </div>
                        
                        <div class="col-md-6">
                            <label for="your-name" class="form-label">ALTERNATE MOBILE NUMBER</label>
                              <asp:TextBox ID="txtMobile2" runat="server" autocomplete="off" class="form-control" onkeypress="return regex(event, '^[0-9]+$', 'Alternate mobile number should be 10 digit.')" maxlength="10"></asp:TextBox>
                          <%--  <input id="txtMobile2" autocomplete="off" name="mobileNo12" type="text" pattern="[0-9]{10}" title="You can enter only 10 digits..." maxlength="10" class="form-control" style="font-family: sans-serif;" />--%>
                        </div>
                        
                        <div class="col-md-6">
                            <label for="your-name" class="form-label">E-mail Id <span class="danger">*</span></label>
                            <asp:TextBox ID="txtEmail" runat="server" autocomplete="off" onkeypress="regex(event, '^[a-zA-Z0-9-_@.]+$', 'Please enter a valid email address in the format example@example.com.');" MaxLength="50" class="form-control" ></asp:TextBox>
                        <%--    <input type="email" class="form-control" id="txtEmail" name="your-name" autocomplete="off" />--%>
                        </div>

                        <div class="col-md-6">
                            <label for="your-name" class="form-label">RESIDENTIAL ADDRESS<span class="danger">*</span></label>
                           <asp:TextBox ID="txtAdd1" runat="server" autocomplete="off" class="form-control" onkeypress="return regex(event, '^[a-zA-Z0-9-/ ]+$');" MaxLength="30" ></asp:TextBox>
                            <%--<input type="text" class="form-control" id="txtAdd1" name="your-name" autocomplete="off" required="required" />--%>
                        </div>

                        <div class="col-md-6">
                            <label for="your-name" class="form-label">ADDRESS LINE 2 </label>
                              <asp:TextBox ID="txtAdd2" runat="server" autocomplete="off" onkeypress="return regex(event, '^[a-zA-Z0-9-/ ]+$');" MaxLength="20" class="form-control" ></asp:TextBox>
                        <%--    <input type="text" class="form-control" id="txtAdd2" name="your-name" autocomplete="off" required="required" />--%>
                        </div>

                        <div class="col-md-6">
                            <label for="your-name" class="form-label">ADDRESS LINE 3 </label>
                               <asp:TextBox ID="txtAdd3" runat="server" autocomplete="off" onkeypress="return regex(event, '^[a-zA-Z0-9-/ ]+$');" MaxLength="20" class="form-control" ></asp:TextBox>
                            <%--<input type="text" class="form-control" id="txtAdd3" name="your-name" autocomplete="off" required="required" />--%>
                        </div>

                        <div class="col-md-6">
                            <label for="your-name" class="form-label">ADDRESS LINE 4 </label>
                               <asp:TextBox ID="txtAdd4" runat="server" autocomplete="off" onkeypress="return regex(event, '^[a-zA-Z0-9-/ ]+$');" MaxLength="20" class="form-control" ></asp:TextBox>
<%--                            <input type="text" class="form-control" id="txtAdd4" name="your-name" autocomplete="off" required="required" />--%>
                        </div>

                        <div class="col-md-6">
                            <label for="your-name" class="form-label">PIN CODE <span class="danger">*</span></label>
                               <asp:TextBox ID="txtPinCode" runat="server" autocomplete="off" onkeypress="validateKeypressAllNumber();" MaxLength="6"  class="form-control" ></asp:TextBox>
                          <%--  <input type="text" class="form-control" id="txtPinCode" name="your-name" autocomplete="off" required="required" />--%>
                        </div>


                        <div class="col-md-6">
                            <label for="your-name" class="form-label">REGISTRATION AMOUNT  <span class="danger">*</span></label>
                               <asp:TextBox ID="txtRegAmount" runat="server" autocomplete="off" class="form-control" onkeypress="validateKeypressAllNumber();" MaxLength="5" ></asp:TextBox>
                            <%--<input type="text" class="form-control" id="txtRegAmount" name="your-name" autocomplete="off" value="500" readonly="true" />
                            <b>Fixed:Rs.500</b>--%>
                        </div>

                      <%--  <div class="col-md-6">
                            <label for="your-name" class="form-label">REGISTRATION AMOUNT <span class="danger">*</span></label>
                               <asp:TextBox ID="txtAmount" runat="server" class="form-control" ></asp:TextBox>
                       <input type="text" class="form-control" id="txtAmount" name="your-name" autocomplete="off" required="required" />
                        </div>--%>

                        <div class="col-md-6">
                            <label for="your-name" class="form-label">Remarks</label>
                            <asp:TextBox ID="txtRemark" runat="server" autocomplete="off" onkeypress="return regex(event, '^[a-zA-Z0-9 ]+$');" MaxLength="50" class="form-control" ></asp:TextBox>
                          <%--  <textarea type="text" class="form-control" id="txtRemark" name="your-name" autocomplete="off"></textarea>--%>
                        </div>

                    </div>


                    <h3 class="mb-3" style="margin-top: 30px;">Enter Your Details</h3>


                     <div class="mb-3">
                        <div class="custom-control">
                         <%--   <input type="radio" class="custom-control-input" id="formInd" name="selectAccountFrom" value="formInd" checked="" />
                            <label class="label-txt custom-control-label" for="formInd">Individua</label>
                            <input type="radio" class="custom-control-input" id="fileOrg" name="selectAccountFrom" value="fileOrg" style="margin-left: 10%;" />
                            <label class="custom-control-label" for="fileOrg">Organisation / Corporate</label>--%>
                           <asp:RadioButtonList ID="rblpayment" OnSelectedIndexChanged="rblpayment_SelectedIndexChanged" AutoPostBack="true" CssClass="chkpotion"  RepeatDirection="Horizontal" runat="server">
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
                             <asp:TextBox ID="txtname" runat="server" onkeypress="validateKeypressAlpha();" MaxLength="50" class="form-control" autocomplete="off" ></asp:TextBox>
                          
                        </div>
                        <div class="col-md-6">
                            <label for="your-name" class="form-label">Mobile No <span class="danger">* </span>:</label>
                             <asp:TextBox ID="txtmob" runat="server" class="form-control" MaxLength="10" onkeypress="return regex(event, '^[0-9]+$', 'Mobile number should be 10 digit.')"  autocomplete="off" ></asp:TextBox>
                            
                        </div>
                        
                        <div class="col-md-6">
                            <label for="your-surname" class="form-label">Date of Birth <span class="danger">*</span> :</label>
                            <asp:TextBox ID="txtdob" runat="server" class="form-control" Textmode="Date" autocomplete="off" ></asp:TextBox>
                          
                        </div>
                        <div class="col-md-6">
                            <label for="your-email" class="form-label">Email ID: <span class="danger">*</span></label>
                            <asp:TextBox ID="txtemailid" runat="server" class="form-control" onkeypress="return regex(event, '^[a-zA-Z0-9-_@.]+$', 'Please enter a valid email address in the format example@example.com.');" MaxLength="50" autocomplete="off" ></asp:TextBox>
                           
                        </div>
                        </div>
                         <div id="divorganisation" runat="server" Visible="false">
                                <div class="col-md-6">
                            <label for="your-name" class="form-label">Your Name <span class="danger">* </span>:</label>
                             <asp:TextBox ID="txtyourname" runat="server" class="form-control" autocomplete="off" ></asp:TextBox>
                          
                        </div>
                        <div class="col-md-6">
                            <label for="your-name" class="form-label">Mobile No <span class="danger">* </span>:</label>
                             <asp:TextBox ID="txtorgnum" onkeypress="return regex(event, '^[0-9]+$', 'Mobile number should be 10 digit.')" runat="server" class="form-control" MaxLength="10" autocomplete="off" ></asp:TextBox>
                            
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
                                        <input type="checkbox" class="custom-control-input" id="corporate_1" name="CorporateInternetBanking" value="option1" />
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
        var rblpayment_selectedvalue = $('#<%= rblpayment.ClientID %> input:checked').val();

       <%-- if (document.getElementById("<%=ddlempcat.ClientID%>").value == "") {
            alert('PO NO should be valid.');
            document.getElementById('ddlempcat').focus();
            return false;
        } --%>
        if (document.getElementById('<%=ddlempcat.ClientID%>').selectedIndex == 0) {
            alert("Please Select EMPLOYEE CATEGORY");
            return false;

        }
        if (document.getElementById("<%=txtEmpName.ClientID%>").value == "") {
            alert('Employee Name can not be blank.');
            document.getElementById('txtEmpName').focus();
            return false;
        } 
        
        
        if (document.getElementById("<%=txtEmpNu.ClientID%>").value == "") {
            alert('EMPLOYEE NUMBER Should be valid.');
            document.getElementById('txtEmpNu').focus();
            return false;
        }
        if (document.getElementById('<%=DropDownList1.ClientID%>').selectedIndex == 0) {
            alert("Please select Post Retired Medical Scheme");
            document.getElementById('<%=DropDownList1.ClientID%>').focus();
            return false;
        }
        if (document.getElementById("<%=txtDOP.ClientID%>").value == "") {
            alert('DATE OF RETIREMENT Should be valid');
            document.getElementById('txtDOP').focus();
            return false;
        }
        if (document.getElementById('<%=ddlscheme.ClientID%>').selectedIndex == 0) {
            alert("Please Select SCHEME FOR ");
            return false;
        }
        if (document.getElementById("<%=txtMobile.ClientID%>").value == "") {
            alert('MOBILE NUMBER Should be valid.');
            document.getElementById('txtMobile').focus();
            return false;
        }
        if (document.getElementById("<%=txtMobile.ClientID%>").value.length !== 10) {
            alert('Mobile No should be 10 digits.');
            document.getElementById('<%=txtMobile.ClientID%>').focus();
            return false;
        }
        var emailValue = document.getElementById("<%=txtEmail.ClientID%>").value;
        if (emailValue === "") {
            alert('EMAIL ID Should be valid.');
            document.getElementById('<%=txtEmail.ClientID%>').focus();
            return false;
        }
        var emailRegex = /^\w+([\.-]?\w+)*@\w+[A-Za-z\.-]*(\.\w{2,3})*(\.\w{2,3})+$/;

        if (!emailRegex.test(emailValue)) {
            alert('Please enter a valid email address in the format "example@example.com".');
            document.getElementById('<%=txtEmail.ClientID%>').focus();
            return false;
        }
        if (document.getElementById("<%=txtAdd1.ClientID%>").value == "") {
            alert('RESIDENSIAL ADDRESS1 Should be valid.');
            document.getElementById('txtAdd1').focus();
            return false;
        }
        if (document.getElementById("<%=txtPinCode.ClientID%>").value == "") {
            alert('PIN CODE Should be valid.');
            document.getElementById('txtPinCode').focus();
            return false;
        }
          if (document.getElementById("<%=txtRegAmount.ClientID%>").value == "") {
            alert('REGISTRATION AMOUNT should not be empty.');
            document.getElementById('txtRegAmount').focus();
            return false;
        }
        
         <%-- if (document.getElementById("<%=txtAmount.ClientID%>").value == "") {
            alert('REGISTRATION AMOUNT should not be empty.');
            document.getElementById('txtAmount').focus();
            return false;
        }--%>
        //if (document.getElementById(txtRemark).value == "") {
        //    alert('Remarks should not be empty.');
        //    document.getElementById('txtRemark').focus();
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
            var emailValue = document.getElementById("<%=txtemailid.ClientID%>").value;
            if (emailValue === "") {
                alert('EMAIL ID Should be valid.');
                document.getElementById('<%=txtemailid.ClientID%>').focus();
                return false;
            }
            var emailRegex = /^\w+([\.-]?\w+)*@\w+[A-Za-z\.-]*(\.\w{2,3})*(\.\w{2,3})+$/;
            if (!emailRegex.test(emailValue)) {
                    alert('Please enter a valid email address in the format "example@example.com".');
                    document.getElementById('<%=txtemailid.ClientID%>').focus();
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
