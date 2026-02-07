<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ScoreCard.aspx.cs" Inherits="MDLJobPortal_control_ScoreCard" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Job Application :: Job Portal :: Mazagon Dock Shipbuilders Limited</title>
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
        .style1 {
            height: 25px;
        }

        .style2 {
            height: 30px;
        }

        .break {
            page-break-after: always;
        }

        .colored-table th {
            background: #efefef;
        }

        .button {
            display: inline-block;
            padding: 7px 20px;
            color: #fff;
            text-decoration: none;
            cursor: pointer;
            border: 1px solid #35528e;
            border-radius: 4px;
            background: #6c97f3;
            background: -moz-linear-gradient(top, #6c97f3 0%, #4d70b9 46%, #35528e 100%);
            background: -webkit-linear-gradient(top, #6c97f3 0%,#4d70b9 46%,#35528e 100%);
            background: linear-gradient(to bottom, #6c97f3 0%,#4d70b9 46%,#35528e 100%);
            filter: progid:DXImageTransform.Microsoft.gradient( startColorstr='#6c97f3', endColorstr='#35528e',GradientType=0 );
        }
    </style>

    <style type="text/css">
        #divApplicantData {
            position: relative;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <div style="padding-left: 90%; padding-top: 20px">
                <asp:Button ID="btnDownloadpdf" runat="server" Text="Print ScoreCard" OnClientClick="return CallPrint('divApplicantData');" CssClass="button" />
            </div>
            <div id="divAllForm" runat="server">
                <div id="divclose" runat="server">
                    <br />
                    &nbsp;&nbsp; <a href="javascript:window.close();">Close</a>
                </div>
                <br />
                <br />
                <div id="divApplicantData">
                    <table width="600" border="0" align="center" cellpadding="0" cellspacing="0">
                        <tr style="padding-left: 50%">
                            <td colspan="4">&nbsp;
                              <img alt="MDL Logo" src="../../images/logo-english.jpg" id="imagelogo" runat="server" width="491" height="144" align="middle" />
                            </td>
                        </tr>
                        <tr style="height: 60px;">
                            <td colspan="4" align="center">
                                <h3>Written Test Marks </h3>
                            </td>
                        </tr>
                        <tr style="height: 60px">
                            <td colspan="2"><strong>एप्लाइड जॉब पोस्ट / Applied Job Post : </strong>
                            </td>
                            <td colspan="2">
                                <asp:Label ID="lbl_Job_title" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <tr style="height: 60px">
                            <td colspan="2"><strong>जॉब पंजीकरण संख्या / Job Registration Number : </strong>
                            </td>
                            <td colspan="2">
                                <asp:Label ID="lblJobId" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <tr style="height: 60px">
                            <td colspan="2"><strong>पूरा नाम / Name in full : </strong>
                            </td>
                            <td colspan="2">
                                <asp:Label ID="lblName" runat="server" Text=""></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 25%; height: 50px; border: 1px solid black;" align="center">
                                <strong>Marks Part I</strong>
                            </td>
                            <td style="width: 25%; height: 50px; border: 1px solid black;" align="center"><strong>Marks Part II</strong>
                            </td>
                            <td style="width: 25%; height: 50px; border: 1px solid black;" align="center"><strong>Total Marks</strong>
                            </td>
                            <td style="width: 25%; height: 50px; border: 1px solid black;" align="center"><strong>Remarks:*</strong>
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 25%; height: 50px; border: 1px solid black;" align="center">
                                <asp:Label ID="lblMarksI" runat="server" Text=""></asp:Label>
                            </td>
                            <td style="width: 25%; height: 50px; border: 1px solid black;" align="center">
                                <asp:Label ID="lblMarksII" runat="server" Text=""></asp:Label>
                            </td>
                            <td style="width: 25%; height: 50px; border: 1px solid black;" align="center">
                                <asp:Label ID="lblMarksTotal" runat="server" Text=""></asp:Label>
                            </td>
                            <td style="width: 25%; height: 50px; border: 1px solid black;" align="center">
                                <asp:Label ID="lblRemarks" runat="server" Text=""></asp:Label>
                            </td>
                            <td></td>
                        </tr>
                    </table>
                    <br />
                    <br />
                    <br />
                </div>
            </div>
        </div>
    </form>
</body>
</html>
