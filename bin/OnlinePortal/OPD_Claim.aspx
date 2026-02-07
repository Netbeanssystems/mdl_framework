<%@ Page Title="" Language="C#" MasterPageFile="~/OnlinePortal/OnlineUser.master" AutoEventWireup="true" CodeFile="OPD_Claim.aspx.cs" Inherits="OnlinePortal_OPD_Claim" %>

<%@ Register TagPrefix="FCKeditorV2" Namespace="FredCK.FCKeditorV2" Assembly="FredCK.FCKeditorV2" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <script type="text/javascript" language="javascript">
        //Disable right click script III- By Renigade (renigade@mediaone.net)
        //For full source code, visit http://www.dynamicdrive.com
        var message = "";
        function clickIE() { if (document.all) { (message); return false; } }
        function clickNS(e) {
            if 
            (document.layers || (document.getElementById && !document.all)) {
                if (e.which == 2 || e.which == 3) { (message); return false; }
            }
        }
        if (document.layers) { document.captureEvents(Event.MOUSEDOWN); document.onmousedown = clickNS; }
        else { document.onmouseup = clickNS; document.oncontextmenu = clickIE; }
        document.oncontextmenu = new Function("return false")
    </script>

    <script type="text/javascript">  function ValidateInput(obj) {

      if (obj.value != "") {
          obj.value = obj.value.toUpperCase();
      }

  }
    </script>

    <script type="text/JavaScript">
        function validCal(f) {
            var value = f.value;
            f.value = f.value.replace(value, "");
            return false;
        }
    </script>
    <cc1:ToolkitScriptManager ID="scriptmanager1" runat="server"></cc1:ToolkitScriptManager>

    <div id="main-content">
        <div id="main-content-inner">
            <div class="title-grid">OPD Claims</div>
            <div class="content-grid accordian-wrapper master-pages">
                <div id="ShowMsg" runat="server" style="color: green"></div>
                <table style="font-family: Arial,sans-serif; text-align: center; border: 1px solid #eeeeee" align="center" width="80%" cellspacing="0" cellpadding="0" border="0">
                    <tbody>
                        <tr>
                            <td colspan="4" style="font-family: Tahoma,Helvetica,sans-serif; color: #000; text-align: center; line-height: 14px; background: #fff">
                                <h2>माझगांव डॉक शिपबिल्डर्स लिमिटेड / Mazgaon Dock Shipbuilders Limited</h2>
                                <br />
                                <br />
                                <u style="font-size: 16px;">माझगांव डॉक अधिकारीओ कि सेवानिवृत्त पश्चात चिकित्सा योजना</u><br />
                                <br />
                                <u style="font-size: 16px;">Mazagaon Dock Executives Post Retirement Medical Scheme</u><br />
                                <br />
                                <b><u style="font-size: 16px;">ओपीडी दावा प्रपत्र (इमडीइपीआरएमएस )-2014 /(MDEPRMS)-2014 OPD-Claim Form</u></b>
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;</td>
                        </tr>

                        <tr>
                            <td width="20%" align="Left">अधिकारी का नाम
                                <br />
                                NAME OF EXECUTIVE
                            </td>
                            <td width="30%" align="left">
                                <asp:Label ID="txt_name" runat="server" CssClass="width300"></asp:Label><br />
                                <%-- <asp:RequiredFieldValidator ID="req_name" runat="server" ControlToValidate="txt_name" ErrorMessage="Please Enter Name" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="reg_name" runat="server" ControlToValidate="txt_name" ValidationExpression="[a-zA-Z ]*$" ErrorMessage="Enter Only Characters in Name Field" ValidationGroup="submit" Display="Dynamic"></asp:RegularExpressionValidator>--%>
                            </td>
                            <td width="20%" align="Left">कर्म.आईडी सं
                                <br />
                                EMI ID NO
                            </td>
                            <td width="30%" align="left">
                                <asp:Label ID="txt_emp_id" runat="server" CssClass="width300"></asp:Label><br />
                                <%--<asp:RequiredFieldValidator ID="req_emp_id" runat="server" ControlToValidate="txt_emp_id" ErrorMessage="Please Enter Employee Id" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>--%>
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                        </tr>


                        <tr>
                            <td width="20%" align="Left">सेवानिवृत्त : दिनांक
                                <br />
                                DATE OF RETIREMENT
                            </td>
                            <td width="30%" align="left">
                                <asp:Label ID="txt_dof_retirement" CssClass="width300" runat="server"></asp:Label><br />
                                <%--<asp:RequiredFieldValidator ID="req_dor" runat="server" ControlToValidate="txt_dof_retirement" ErrorMessage="Please Enter Date of Retirement" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>--%>

                            </td>

                            <td width="20%" align="Center">
                                <b>,</b>
                                <br />
                                RETIRED AS<span class="star">*</span>
                            </td>

                            <td width="30%" align="left">
                                <asp:TextBox ID="txt_Designation" CssClass="width300" runat="server" placeholder="Designation"></asp:TextBox><br />
                                <asp:RequiredFieldValidator ID="req_Des" runat="server" ControlToValidate="txt_Designation" ErrorMessage="Please Enter Designation" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>
                            </td>

                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                        </tr>


                        <tr>
                            <td width="20%" align="Left">पती पत्नी का नाम
                                <br />
                                NAME OF SPOUSE
                            </td>
                            <td width="80%" align="left" colspan="3">
                                <asp:TextBox ID="txt_spouse_name" runat="server" CssClass="widthfull"></asp:TextBox><br />
                                <%--<asp:RequiredFieldValidator ID="req_spouse_name" runat="server" ControlToValidate="txt_spouse_name" ErrorMessage="Please Enter the Name of Spouse" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>--%>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server" ControlToValidate="txt_spouse_name" ValidationExpression="[a-zA-Z ]*$" ErrorMessage="Enter Only Characters in Name Field" ValidationGroup="submit" Display="Dynamic"></asp:RegularExpressionValidator>
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td width="20%" align="Left">शारीरिक रूप से विकलांग आश्रित बच्चे  का नाम
                                <br />
                                NAME OF PHYSICALLY CHALLENGED DEPENDENT CHILD
                            </td>
                            <td width="80%" align="left" colspan="3">
                                <asp:TextBox ID="txt_name_of_child" runat="server" CssClass="widthfull"></asp:TextBox>
                                <br />
                                <%--<asp:RequiredFieldValidator ID="req_name_of_child" runat="server" ControlToValidate="txt_name_of_child" ErrorMessage="Please Enter the Name of Dependant child" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>--%>
                                <asp:RegularExpressionValidator ID="reg_name_of_child" runat="server" ControlToValidate="txt_name_of_child" ValidationExpression="[a-zA-Z ]*$" ErrorMessage="Enter Only Characters in Name of Depedant child Field" ValidationGroup="submit" Display="Dynamic"></asp:RegularExpressionValidator>
                            </td>

                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                        </tr>


                        <tr>
                            <td width="20%" align="Left">अवधी के लिये दावा<span class="star">*</span>
                                <br />
                                CLAIM OF THE PERIOD
                            </td>
                            <td width="80%" align="left">
                                <asp:TextBox ID="txt_claim_period" runat="server" CssClass="widthfull"></asp:TextBox>
                                <br />
                                <asp:RequiredFieldValidator ID="req_claim_period" runat="server" ControlToValidate="txt_claim_period" ErrorMessage="Please Enter The Claim of Period" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                        </tr>


                        <tr>
                            <td width="20%" align="Left">मोबाईल नं :<span class="star">*</span>
                                <br />
                                MOBILE NO.
                            </td>
                            <td width="30%" align="left">
                                <asp:TextBox ID="txt_mobile_no" runat="server" CssClass="width300" MaxLength="10"></asp:TextBox><br />
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender1" runat="server" FilterType="Numbers"
                                    TargetControlID="txt_mobile_no" />
                                <asp:RequiredFieldValidator ID="req_mobile_no" runat="server" ControlToValidate="txt_mobile_no" ErrorMessage="Please Enter Mobile Number" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="reg_mobileno" runat="server" ControlToValidate="txt_mobile_no" ValidationExpression="[0-9]{10}" ErrorMessage="Enter Only 10 digits for mobile number" ValidationGroup="submit" Display="Dynamic"></asp:RegularExpressionValidator>
                            </td>

                            <td width="20%" align="left">वैकल्पिक मोबाईल नं :
                                <br />
                                ALTERNATE MOBILE NO.
                            </td>

                            <td width="30%" align="left">
                                <asp:TextBox ID="txt_alt_mobile_no" runat="server" CssClass="width300" MaxLength="10"></asp:TextBox>
                                <cc1:FilteredTextBoxExtender ID="FilteredTextBoxExtender2" runat="server" FilterType="Numbers"
                                    TargetControlID="txt_alt_mobile_no" />
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator2" runat="server" ControlToValidate="txt_alt_mobile_no" ValidationExpression="[0-9]{10}" ErrorMessage="Enter Only 10 digits for mobile number" ValidationGroup="submit" Display="Dynamic"></asp:RegularExpressionValidator>
                            </td>
                        </tr>


                        <tr>
                            <td width="20%" align="Left">ई-मेल आय डी :
                                <br />
                                EMAIL ID.
                            </td>
                            <td width="30%" align="left">
                                <asp:Label ID="txt_email_id" runat="server" CssClass="width300"></asp:Label><br />
                                <%--<asp:RequiredFieldValidator ID="req_email_id" runat="server" ControlToValidate="txt_email_id" ErrorMessage="Please Enter Email ID" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="reg_emailid" runat="server" ControlToValidate="txt_email_id" ValidationExpression="\w+([-+.]\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" ErrorMessage="Enter Email ID in correct format" ValidationGroup="submit" Display="Dynamic"></asp:RegularExpressionValidator>--%>
                            </td>

                            <td width="20%" align="left">वैकल्पिक ई-मेल आय डी : 
                                <br />
                                ALTERNATE EMAIL ID :
                            </td>
                            <td width="30%" align="left">
                                <asp:TextBox ID="txt_alternate_email_id" runat="server" CssClass="width300"></asp:TextBox>
                                <asp:RegularExpressionValidator ID="RegularExpressionValidator6" runat="server" ControlToValidate="txt_alternate_email_id" ErrorMessage="Please Enter Valid Email Id" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*" Display="Dynamic"></asp:RegularExpressionValidator>
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                        </tr>


                        <tr>
                            <td colspan="4" align="Left">बॅंक का ब्योरा(कोई परिवर्तन होने पर भरा जाए):
                                <br />
                                BANK DETAILS(TO BE FILLED IF ANY CHANGE):
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                        </tr>


                        <tr>
                            <td align="Left">बॅंक का नाम एवं पता :
                            </td>
                            <td colspan="4" align="left">
                                <asp:TextBox ID="txt_bankname_n_address" runat="server" CssClass="widthfull"></asp:TextBox>
                                <%--  <asp:RequiredFieldValidator ID="req_bankname_n_addres" runat="server" ControlToValidate="txt_bankname_n_address" ErrorMessage="Please Enter Bank Name & Address" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>--%>
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                        </tr>

                        <tr>
                            <td align="Left">खाता सं. : 
                            </td>
                            <td colspan="4" align="left">
                                <asp:TextBox ID="txt_account_no" runat="server" CssClass="width300"></asp:TextBox><br />
                                <%-- <asp:RequiredFieldValidator ID="req_khata_no" runat="server" ControlToValidate="txt_account_no" ErrorMessage="Please Enter Account Number" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>--%>
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                        </tr>

                        <tr>
                            <td width="20%" align="Left">आईइफएससी  कोड : 
                            </td>
                            <td width="30%" align="left">
                                <asp:TextBox ID="txt_ifsc_code" runat="server" CssClass="width300"></asp:TextBox><br />
                                <asp:RegularExpressionValidator ID="reg_ifcs_code" runat="server" ControlToValidate="txt_ifsc_code" ValidationExpression="[A-Z|a-z]{4}[0][\d]{6}$" ErrorMessage="Enter Correct IFSC Code" ValidationGroup="submit" Display="Dynamic"></asp:RegularExpressionValidator>
                                <%--   <asp:RequiredFieldValidator ID="req_ifsc_code" runat="server" ControlToValidate="txt_ifsc_code" ErrorMessage="Please Enter IFSC Code" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>--%>
                            </td>

                            <td width="20%" align="left">एमआईसीआर कोड: 
                            </td>
                            <td width="30%" align="left">
                                <asp:TextBox ID="txt_micr_code" runat="server" Width="174px" MaxLength="9"></asp:TextBox><br />
                                <%-- <asp:RequiredFieldValidator ID="req_micr_code" runat="server" ControlToValidate="txt_micr_code" ErrorMessage="Please Enter MICR Code" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>--%>
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td align="Left">NAME & ADDRESS OF THE BANK :
                            </td>
                            <td colspan="4" align="left">
                                <asp:TextBox ID="txt_bankname_n_address1" runat="server" CssClass="widthfull"></asp:TextBox><br />
                                <%--<asp:RequiredFieldValidator ID="req_name_address" runat="server" ControlToValidate="txt_bankname_n_address1" ErrorMessage="Please Enter the Name & Address of Bank" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>--%>
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td align="Left">ACCOUNT NO. 
                            </td>
                            <td colspan="4" align="left">
                                <asp:TextBox ID="txt_account_no1" runat="server" CssClass="widthfull"></asp:TextBox><br />
                                <%--  <asp:RequiredFieldValidator ID="req_acc_no" runat="server" ControlToValidate="txt_account_no1" ErrorMessage="Please Enter Account Number" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>--%>
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td width="20%" align="Left">IFSC CODE:
                            </td>
                            <td width="30%" align="left">
                                <asp:TextBox ID="txt_ifsc_code1" runat="server" CssClass="width300"></asp:TextBox><br />
                                <%-- <asp:RequiredFieldValidator ID="req_ifcs_code" runat="server" ControlToValidate="txt_ifsc_code1" ErrorMessage="Please Enter IFSC Code" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>--%>
                                <asp:RegularExpressionValidator ID="Reg_ifsc_code" runat="server" ControlToValidate="txt_ifsc_code1" ValidationExpression="[A-Z|a-z]{4}[0][\d]{6}$" ErrorMessage="Enter Correct IFSC Code" ValidationGroup="submit" Display="Dynamic"></asp:RegularExpressionValidator>
                            </td>

                            <td width="20%" align="left">MICR CODE: 
                            </td>
                            <td width="30%" align="left">
                                <asp:TextBox ID="txt_micr_code1" runat="server" Width="174px" MaxLength="9"></asp:TextBox><br />
                                <%-- <asp:RequiredFieldValidator ID="req_micr" runat="server" ControlToValidate="txt_micr_code1" ErrorMessage="Please Enter MICR Code" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>--%>
                                <%--<asp:RegularExpressionValidator ID="RegularExpressionValidator5" runat="server" ControlToValidate="txt_micr_code1" ValidationExpression="[0-8]{9}" ErrorMessage="Enter Only 9 digits,MICR code has only 9 numbers" ValidationGroup="submit" Display="Dynamic"></asp:RegularExpressionValidator>--%>
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4" align="left">मै अधोहस्ताक्षरीत
                                <asp:Label ID="txt_name1" runat="server" placeholder="Name" CssClass="width300"></asp:Label>

                                <%--<asp:RegularExpressionValidator ID="reg_nameofemp" runat="server" ControlToValidate="txt_name1" ValidationExpression="[a-zA-Z ]*$" ErrorMessage="Enter Only Characters in Name Field" ValidationGroup="submit" Display="Dynamic"></asp:RegularExpressionValidator>
                                <asp:RequiredFieldValidator ID="req_name_of_emp" runat="server" ControlToValidate="txt_name1" ErrorMessage="Please Enter Name of Employee" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>--%>

                                कर्मचारी आईडी सं
                                <asp:Label ID="txt_emp_id1" runat="server" CssClass="width300"></asp:Label>
                                <%--<asp:RequiredFieldValidator ID="req_empid" runat="server" ControlToValidate="txt_emp_id1" ErrorMessage="Please Enter Employee ID" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>--%>

                                एमडीएल सेवा से दिनांक 
                                <!--datefo -->
                                <asp:Label ID="txt_dof_retirement1" runat="server" CssClass="width300"></asp:Label>
                                <%--<asp:RequiredFieldValidator ID="req_RetirementDate" runat="server" ControlToValidate="txt_dof_retirement1" ErrorMessage="Please Enter Your Retirement Date" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>--%>

                                से<span class="star">*</span>
                                <asp:TextBox ID="txt_Designation1" runat="server" CssClass="width300" placeholder="Designation"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="req_designationHindi" runat="server" ControlToValidate="txt_Designation1" ErrorMessage="Please Enter Your Designation" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>

                                पद से सेवानिवृत्त हुआ हूँ|
                                <br />
                                <br />
                                मैं एततद्वारा, यह घोषणा करता हूँ कि मैं रु <span class="star">*</span>
                                <asp:TextBox ID="txt_Rs_English" runat="server" CssClass="width300"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="req_Rs_English" runat="server" ControlToValidate="txt_Rs_English" ErrorMessage="Please Enter the Amount in Rupees" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>

                                शब्दो मैं <span class="star">*</span>
                                <asp:TextBox ID="txt_Rs_Words" runat="server" CssClass="width300"></asp:TextBox>) 
                                <asp:RequiredFieldValidator ID="req_Rs_Hindi" runat="server" ControlToValidate="txt_Rs_Words" ErrorMessage="Please Enter the Amount in Rupees" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>

                                <br />
                                <br />
                                <asp:TextBox ID="txt_FromPeriod" runat="server" CssClass="datefo width300" onkeyup="validCal(this)" autocomplete="off"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="req_period" runat="server" ControlToValidate="txt_FromPeriod" ErrorMessage="Please Enter the Period From" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>

                                से<span class="star">*</span>
                                <asp:TextBox ID="txt_ToPeriod" runat="server" CssClass="datefo width300" onkeyup="validCal(this)" autocomplete="off"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="req_period_to" runat="server" ControlToValidate="txt_ToPeriod" ErrorMessage="Please Enter Period To" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>

                                अवधी के लिये स्वयं /पती-पत्नी / आश्रित बच्चो के लिये  चिकित्सा
                                <br />
                                <br />
                                उपचार हेतू खर्च किया हूँ| मैं यह भी घोषणा करता हूँ 
                                कि सभी चिकित्सा बिलों  को मैं आयकर विभाग से आने वाले किसी भी प्रश्न के लिये सहेजकर रखूंगा| मैं इसके लिये पूर्णरूप से जिम्मेदार हूँ|<br />


                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4" align="left">I Undersigned 
                                <asp:Label ID="txt_name2" runat="server" placeholder="Name" CssClass="width300"></asp:Label>
                                <%--<asp:RequiredFieldValidator ID="req_I_undersigned" runat="server" ControlToValidate="txt_name2" ErrorMessage="Please Enter Your Name" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>--%>

                                EMP ID NO
                                <asp:Label ID="txt_emp_id2" runat="server" CssClass="width300"></asp:Label>
                                <%--<asp:RequiredFieldValidator ID="req_emp_id_" runat="server" ControlToValidate="txt_emp_id2" ErrorMessage="Please Enter Employee ID" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>--%>

                                retired from MDL services w.e.f 
                                
                                <asp:Label ID="txt_dof_retirement2" runat="server" CssClass="width300"></asp:Label>
                                <%--<asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txt_dof_retirement2" ErrorMessage="Please Enter Your Retirement Date" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>--%>
                                as<span class="star">*</span>
                                <asp:TextBox ID="txt_Designation2" runat="server" CssClass="width300" placeholder="Designation"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="txt_Designation2" ErrorMessage="Please Enter Your Designation" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>
                                <br />
                                <br />
                                I hereby, declare that I have incurred sum of Rs <span class="star">*</span>

                                <asp:TextBox ID="txt_Rs_English1" runat="server" CssClass="width300"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txt_Rs_English1" ErrorMessage="Please Enter the Amount in Rupees" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>
                                (In words <span class="star">*</span>
                                <asp:TextBox ID="txt_Rs_Words1" runat="server" CssClass="width300"></asp:TextBox>) 
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="txt_Rs_Words1" ErrorMessage="Please Enter the Amount in Rupees" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>
                                towards medical treatment of
                                <br />
                                <br />
                                Self/Spouse/Dependant child for the period<span class="star">*</span>
                                <asp:TextBox ID="txt_FromPeriod1" runat="server" CssClass="datefo width300" onkeyup="validCal(this)" autocomplete="off"></asp:TextBox>
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txt_FromPeriod1" ErrorMessage="Please Enter the Period From" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>

                                to<span class="star">*</span>
                                <asp:TextBox ID="txt_ToPeriod1" runat="server" CssClass="datefo width300" onkeyup="validCal(this)" autocomplete="off"></asp:TextBox>.
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txt_ToPeriod1" ErrorMessage="Please Enter Period To" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>
                                <br />
                                <br />
                                I also declare that all the medical bills are preserved by me and in the event of any query from the Income Tax Dept.
                                I will be solely responsible.
                                <br />
                                <br />
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                        </tr>
                        <tr style="height: 120px">
                            <td>&nbsp;</td>
                            <td>&nbsp;</td>
                            <td>&nbsp;</td>
                            <td align="left">
                                <asp:FileUpload ID="fu_emp_sign" runat="server" CssClass="width300" onChange="return validatefile(this)"></asp:FileUpload><span class="star">*</span>
                                <br />
                                कर्मचारी का हस्ताक्षर<br />
                                SINGNATURE OF THE EMPLOYEE
                                <p class="notes">
                                    (Upload Digital Signature)
                                </p>
                                <br />
                                <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ControlToValidate="fu_emp_sign" ErrorMessage="Please Upload Digital Signature" ForeColor="Red" ValidationGroup="submit" Display="Dynamic"></asp:RequiredFieldValidator>
                                <asp:RegularExpressionValidator ID="rev_fu_signature" runat="server" ValidationExpression="([a-zA-Z0-9\s_\\.\-:])+(.jpg|.jpeg|.JPG|.JPEG|.PNG|.png)$" ControlToValidate="fu_emp_sign" ForeColor="Red" ValidationGroup="submit" ErrorMessage="Please select only jpg, jpeg and png file and blank space in file name not allowed." Display="Dynamic" SetFocusOnError="true" />
                            </td>
                        </tr>

                        <tr>
                            <td align="center">
                                <asp:Button ID="Button1" runat="server" Text="Submit" OnClick="btn_Submit_Click" ValidationGroup="submit" Height="40px" Width="100px" />
                            </td>
                        </tr>
                        <tr>
                            <td colspan="4" style="height: 50px"></td>
                        </tr>

                    </tbody>
                </table>
            </div>
        </div>
    </div>
    <script type="text/javascript">

        function pageLoad() {
            // var cal = $('#<%= txt_dof_retirement.ClientID %>');
            $(".datefo").datepicker({
                changeMonth: true,
                changeYear: true,
                maxDate: '0',
                yearRange: '1940:2050'
            });
        }

    </script>

    <script type="text/javascript">
        function validatefile() {
            var sFile = document.getElementById("<%=fu_emp_sign.ClientID%>").value;

            if (sFile.indexOf('.', sFile.indexOf('.') + 1) != -1) {
                alert("Multiple dot not allowed in filename");
                document.getElementById("<%=fu_emp_sign.ClientID%>").value = "";
            return false;
        }

        var aFile = sFile.split(".");
        if (aFile.length > 1) {
            sName = aFile[0];
            sExt = aFile[aFile.length - 1].toLowerCase();
            var filext = sExt.substring(sExt.lastIndexOf(".") + 1);
            if (filext == "JPG" || filext == "jpg" || filext == "JPEG" || filext == "jpeg" || filext == "png" || filext == "PNG") {
                var file_size = $('#<%=fu_emp_sign.ClientID%>')[0].files[0].size;
                if (file_size > 2000000) {
                    alert("Maximum file size limit is 2 MB.");
                    document.getElementById("<%=fu_emp_sign.ClientID%>").value = "";
                    return false;
                }
            }
            else {
                alert("Only '.JPG,JPEG,PNG' formats are allowed.");
                document.getElementById("<%=fu_emp_sign.ClientID%>").value = "";
                return false;
            }
        }
    }
    </script>


</asp:Content>

