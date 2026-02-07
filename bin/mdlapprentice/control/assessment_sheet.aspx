<%@ Page Language="C#" AutoEventWireup="true" CodeFile="assessment_sheet.aspx.cs" Inherits="MDLApprentice_control_assessment_sheet" %>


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
        body {
            font-size: 13px;
            font-family: Arial, sans-serif;
        }

        #printDiv {
            width: 90%;
            margin: 0 auto;
        }

            #printDiv hr {
                margin: 15px 0;
                height: 1px;
                border: 0;
                border-bottom: 1px solid #000;
            }

            #printDiv table {
                border-collapse: collapse;
                border: 1px solid #ccc;
            }

                #printDiv table th {
                    background: #efefef;
                    color: #000;
                }

            #printDiv .bornone {
                border: 0;
            }

                #printDiv .bornone table {
                    border: 0;
                }
    </style>
</head>
<body>
    <form id="form1" runat="server">


        <a onclick="return CallPrint('printDiv');" style="cursor: pointer; float: right">
            <img src="../images/1.png" alt="Print" height="40" align="absmiddle" />Print Form</a>
        <div class="container">

            <div id="printDiv">
                <table border="0" width="630" cellpadding="0" cellspacing="0" align="center" class="bornone">
                    <tbody>
                        <tr>
                            <td width="20%">

                                <img src="../images/mdl.png" height="150" width="150" style="margin-right: 20px">
                            </td>
                            <td width="80%">
                                <table border="0" width="100%" cellpadding="5" cellspacing="5">
                                    <tbody>
                                        <tr>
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
                                                <strong style="text-transform: uppercase;">Assessment Sheet for
                                                    <asp:Label ID="lblJobTitle2" runat="server"> </asp:Label>
                                                    post</strong>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </td>
                        </tr>
                    </tbody>
                </table>
                <br />
                <strong>माझगांव डॉक शिपबिल्डर्स लिमिटेड MAZAGON DOCK SHIPBUILDERS LIMITED</strong><br />
                व्यक्तिगत साक्षात्कार के लिए मूल्यांकन तख़्ता (भर्ती) / ASSESSMENT SHEET FOR PERSONAL INTERVIEW (Recruitment)<br />
                पद / Post :
                <asp:Label ID="lblJobTitle1" runat="server"></asp:Label>
                /
                <asp:Label ID="lblJobTitle" runat="server"></asp:Label>
                <br />
                 <br />
                <div>
                    <asp:GridView ID="gvShortlisted_list" runat="server" Width="100%" border="1" CellPadding="5" CssClass="table-list colored-table"
                        AutoGenerateColumns="False" AlternatingRowStyle-CssClass="odd">
                        <Columns>
                            <asp:TemplateField HeaderStyle-Width="4%" HeaderText="क्र.सं./  Sr. No" HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <%# Container.DataItemIndex + 1 %>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-Width="10%" HeaderText="पंजीयन सं. / Regn. No." HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_job_reg_no" runat="server" Text='<%#Eval("Job_reg_No") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-Width="15%" HeaderText="उम्मीदवार का नाम / Name of the Candidate" HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_full_name" runat="server" Text='<%#Eval("salutation")+ " " + Eval("first_name")+" " + Eval("middle_name")+" "+Eval("last_name") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-Width="11%" HeaderText="वर्ग / Category" HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_category" runat="server" Text='<%#Eval("Category") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                                    <asp:TemplateField HeaderStyle-Width="11%" HeaderText="साक्षात्कार का दिनांक / Date of Interview" HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                    <asp:Label ID="lbl_PI_date" runat="server" Text='<%#Eval("PI_date") %>'></asp:Label>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            
                            <asp:TemplateField HeaderStyle-Width="11%" HeaderText="पद हेतु व्यावहारिक ज्ञान एवं उपयुक्ता /Functional knowledge vis-à-vis suitability for the post" HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-Width="11%" HeaderText="टीम कार्य, नेतृत्व और दृष्टिकोण / Team work, Leadership and Attitude" HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-Width="11%" HeaderText="अभिव्यक्ति की शक्ति (प्रस्तुति और संचार कौशल) तथा व्यक्तित्व (शैली एवं भाषण) / Power of Expression (Presentation & Communication skills) and Personality (Manner & Speech)" HeaderStyle-HorizontalAlign="left">
                                <ItemTemplate>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-Width="11%" HeaderText="विकास के लिए सामर्थ्य (शिक्षा, प्रतिभा, परिपक्वता, आत्म-निर्भरता) / Potential for Development (Education, Intelligence, Maturity, Self-reliance)" HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                            <asp:TemplateField HeaderStyle-Width="11%" HeaderText="१०० में से कुल अंक (न्यूनतम योग्यता अंक ६०%) / TOTAL Marks out of 100 (Minimum Qualifying Marks 60%)" HeaderStyle-HorizontalAlign="Center">
                                <ItemTemplate>
                                </ItemTemplate>
                                <HeaderStyle HorizontalAlign="Center" />
                                <ItemStyle HorizontalAlign="Center" />
                            </asp:TemplateField>
                        </Columns>
                        <AlternatingRowStyle CssClass="odd" />
                    </asp:GridView>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
