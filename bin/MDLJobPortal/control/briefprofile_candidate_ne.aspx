<%@ Page Language="C#" AutoEventWireup="true" CodeFile="briefprofile_candidate_ne.aspx.cs" Inherits="MDLJobPortal2016_control_briefprofile_candidate_ne" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
        <script type="text/javascript" language="javascript">
        function CallPrint(strid) {
            var prtContent = document.getElementById(strid);
            var WinPrint = window.open('', '', 'left=0,top=0,width=1000,height=1000,toolbar=1,scrollbars=1,status=0');
            WinPrint.document.write(prtContent.innerHTML);
            WinPrint.document.close();
            WinPrint.focus();
            WinPrint.print();
            WinPrint.close();
        }
    </script>
    <style type="text/css">
        body{
            font-size: 13px;
            font-family: Arial, sans-serif;
        }
        #printDiv{ width: 830px; margin: 0 auto; }
        #printDiv hr{ margin: 15px 0; height: 1px; border:0; border-bottom: 1px solid #000;  }
        #printDiv table{ border-collapse: collapse; border:1px solid #ccc;  }
        #printDiv table th{ background: #efefef; color: #000; }
        #printDiv .bornone{ border:0;}
        #printDiv .bornone table{ border:0;}
    </style>
</head>
<body>
    <form id="form1" runat="server">

          <a onclick="return CallPrint('printDiv');" style="cursor: pointer;float:right">
            <img src="../images/1.png" alt="Print" height="40" align="absmiddle" />Print Form</a>


        <div class="container">
            <div id="printDiv">
            <table border="0" width="80%" cellpadding="0" cellspacing="0" align="center" class="bornone">
                        <tbody><tr>
                            <td width="20%">
                                
                                <img src="../images/mdl.png" height="150" width="150" style="margin-right: 20px">
                            </td>
                            <td width="80%">
                                <table border="0" width="100%" cellpadding="5" cellspacing="5">
                                    <tbody><tr>
                                        <td align="center">
                                            <strong>मांझगाव डॉक शिपबिल्डर्स लिमिटेड / MAZAGON DOCK SHIPBUILDERS LIMITED </strong>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center">
                                            <strong>(भारत सरकार का उपक्रम)/ ( A Government of India Undertaking ) </strong>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="center">
                                            <strong>डॉकयार्ड रोड, मुंबई - 400 010/ Dockyard Road, Mumbai - 400 010 </strong>
                                        </td>
                                    </tr>

                                    <tr>
                                        <td align="center">
                                            <strong style="text-transform: uppercase;">Brief Profile of Candidate for <asp:Label ID="lblJobTitle1" runat="server"> </asp:Label> post</strong>
                                        </td>
                                    </tr>
                                </tbody></table>
                            </td>
                        </tr>
                    </tbody>
                </table>
            <h2>Brief Profile of Candidate for <asp:Label ID="lblJobTitle" runat="server"> </asp:Label> post</h2>

            <asp:Literal ID="ltAplicantInfo" runat="server"></asp:Literal>
                </div>
        </div>

        

    </form>
</body>
</html>
