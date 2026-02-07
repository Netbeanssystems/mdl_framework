<%@ Page Title="" Language="C#" MasterPageFile="~/OnlinePortal/Control/Admin.master" AutoEventWireup="true" CodeFile="OPD_Claim.aspx.cs" Inherits="OnlinePortal_Control_OPD_Claim" %>

<%@ Register TagPrefix="FCKeditorV2" Namespace="FredCK.FCKeditorV2" Assembly="FredCK.FCKeditorV2" %>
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
                            </td>
                            <td width="20%" align="Left">कर्म.आईडी सं
                                <br />
                                EMI ID NO
                            </td>
                            <td width="30%" align="left">
                                <asp:Label ID="txt_emp_id" runat="server" CssClass="width300"></asp:Label><br />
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
                            </td>

                            <td width="20%" align="Center">
                                <b>,</b>
                                <br />
                                RETIRED AS
                            </td>

                            <td width="30%" align="left">
                                <asp:Label ID="txt_Designation" CssClass="width300" runat="server" placeholder="Designation"></asp:Label><br />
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
                                <asp:Label ID="txt_spouse_name" runat="server" CssClass="widthfull"></asp:Label><br />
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
                                <asp:Label ID="txt_name_of_child" runat="server" CssClass="widthfull"></asp:Label>
                            </td>

                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                        </tr>


                        <tr>
                            <td width="20%" align="Left">अवधी के लिये दावा
                                <br />
                                CLAIM OF THE PERIOD
                            </td>
                            <td width="80%" align="left">
                                <asp:Label ID="txt_claim_period" runat="server" CssClass="widthfull"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td>&nbsp;
                            </td>
                        </tr>


                        <tr>
                            <td width="20%" align="Left">मोबाईल नं : 
                                <br />
                                MOBILE NO.
                            </td>
                            <td width="30%" align="left">
                               <asp:Label ID="txt_mobile_no" runat="server" CssClass="width300"></asp:Label>
                            </td>

                            <td width="20%" align="left">वैकल्पिक मोबाईल नं :
                                <br />
                                ALTERNATE MOBILE NO.
                            </td>

                            <td width="30%" align="left">
                                &nbsp; <asp:Label ID="txt_alt_mobile_no" runat="server" CssClass="width300"></asp:Label>
                            </td>
                        </tr>


                        <tr>
                            <td width="20%" align="Left">ई-मेल आय डी : 
                                <br />
                                EMAIL ID.
                            </td>
                            <td width="30%" align="left">
                               <asp:Label ID="txt_email_id" runat="server" CssClass="width300"></asp:Label>
                            </td>

                            <td width="20%" align="left">वैकल्पिक ई-मेल आय डी : 
                                <br />
                                ALTERNATE EMAIL ID :
                            </td>
                            <td width="30%" align="left">
                                 &nbsp; <asp:Label ID="txt_alternate_email_id" runat="server" CssClass="width300"></asp:Label>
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
                                <asp:Label ID="txt_bankname_n_address" runat="server" CssClass="widthfull"></asp:Label>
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
                                <asp:Label ID="txt_account_no" runat="server" CssClass="width300"></asp:Label>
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
                                <asp:Label ID="txt_ifsc_code" runat="server" CssClass="width300"></asp:Label>
                            </td>

                            <td width="20%" align="left">एमआईसीआर कोड:
                            </td>
                            <td width="30%" align="left">
                                &nbsp;  <asp:Label ID="txt_micr_code" runat="server" Width="174px"></asp:Label>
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
                                <asp:Label ID="txt_bankname_n_address1" runat="server" CssClass="widthfull"></asp:Label>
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
                                <asp:Label ID="txt_account_no1" runat="server" CssClass="widthfull"></asp:Label>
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
                                <asp:Label ID="txt_ifsc_code1" runat="server" CssClass="width300"></asp:Label>
                            </td>

                            <td width="20%" align="left">MICR CODE:
                            </td>
                            <td width="30%" align="left">
                                &nbsp;  <asp:Label ID="txt_micr_code1" runat="server" Width="174px"></asp:Label>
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

                                कर्मचारी आईडी सं
                                <asp:Label ID="txt_emp_id1" runat="server" CssClass="width300"></asp:Label>

                                एमडीएल सेवा से दिनांक 
                                <asp:Label ID="txt_dof_retirement1" runat="server" CssClass="width300"></asp:Label>

                                से
                                <asp:Label ID="txt_Designation1" runat="server" CssClass="width300" placeholder="Designation"></asp:Label>

                                पद से सेवानिवृत्त हुआ हूँ|
                                <br />
                                <br />
                                मैं एततद्वारा, यह घोषणा करता हूँ कि मैं रु  
                                <asp:Label ID="txt_Rs_English" runat="server" CssClass="width300"></asp:Label>

                                शब्दो मैं 
                                <asp:Label ID="txt_Rs_Words" runat="server" CssClass="width300"></asp:Label>) 
                                <br />
                                <br />
                                <asp:Label ID="txt_FromPeriod" runat="server" CssClass="datefo width300"></asp:Label>

                                से
                                <asp:Label ID="txt_ToPeriod" runat="server" CssClass="datefo width300"></asp:Label>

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

                                EMP ID NO
                                <asp:Label ID="txt_emp_id2" runat="server" CssClass="width300"></asp:Label>

                                retired from MDL services w.e.f 
                                
                                <asp:Label ID="txt_dof_retirement2" runat="server" CssClass="width300"></asp:Label>
                                as
                                <asp:Label ID="txt_Designation2" runat="server" CssClass="width300" placeholder="Designation"></asp:Label>
                                <br /><br />
                                I hereby, declare that I have incurred sum of Rs 
                                
                                <asp:Label ID="txt_Rs_English1" runat="server" CssClass="width300"></asp:Label>
                                (In words 
                                <asp:Label ID="txt_Rs_Words1" runat="server" CssClass="width300"></asp:Label>) 
                                towards medical treatment of
                                <br />
                                <br />
                                Self/Spouse/Dependant child for the period
                                <asp:Label ID="txt_FromPeriod1" runat="server" CssClass="datefo width300"></asp:Label>

                                to
                                <asp:Label ID="txt_ToPeriod1" runat="server" CssClass="datefo width300"></asp:Label>.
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
                                <asp:Image ID="img_emp_sign" runat="server" Height="100px" Width="100px" />
                                <br />
                                कर्मचारी का हस्ताक्षर<br />
                                SINGNATURE OF THE EMPLOYEE
                                <p class="notes">
                                    (Upload Digital Signature)
                                </p>
                                <br />
                            </td>
                        </tr>

                         
                        
                    </tbody>
                </table>
            </div>
        </div>
    </div>
   




</asp:Content>



