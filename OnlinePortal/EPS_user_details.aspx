<%@ Page Language="C#" MasterPageFile="~/OnlinePortal/OnlineUser.master" AutoEventWireup="true" CodeFile="EPS_user_details.aspx.cs" Inherits="OnlinePortal.EPS_user_details" %>


<%@ Register TagPrefix="FCKeditorV2" Namespace="FredCK.FCKeditorV2" Assembly="FredCK.FCKeditorV2" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>



<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
<link  href ="https://cdn.datatables.net/1.13.1/css/jquery.dataTables.min.css " rel="stylesheet"/>
<link  href="https://cdn.datatables.net/buttons/2.3.2/css/buttons.dataTables.min.css" rel="stylesheet"/> 
    <style>
        #helpline, #menu-item {
            display: none !important
        }

        content .inline-block {
            width: 440px;
        }

        #helpline {
            width: 184px;
            position: absolute;
            left: 50%;
            transform: translate(-50%, 0);
            float: none;
            margin: 0;
        }

        .cpy {
            width: 1030px;
            opacity: 1;
            z-index: 13;
            color: #1e5563;
            font-size: 1em;
            margin: 0 auto;
            font-family: HelveticaNeueW02-55Roma;
        }

        .loadingupd {
            background: none repeat scroll 0 0 #ffffff;
            font-family: Conv_Ubuntu-C,arial;
            border-radius: 5px;
            height: 50px;
            left: 43%;
            margin: 0 auto;
            position: fixed;
            top: 40%;
            width: 165px;
            text-align: center;
            z-index: 10004;
            color: #3b3b3b;
        }

        .loadingoverlayupd {
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background-color: #000;
            filter: alpha(opacity=30);
            -moz-opacity: 0.3;
            -khtml-opacity: 0.3;
            opacity: 0.3;
            z-index: 10000;
        }

        .btn {
            background-color: #519eb2;
            bottom: 0;
            color: #fff;
            font-family: "Century Gothic W01";
            font-size: 19px;
            font-weight: bold;
            margin-top: 6vh;
            padding: 1.3vw 2vw;
            position: relative;
            text-align: center;
            width: 26%;
        }

        .btnactivelgn {
            color: #519EB1;
        }

            .btnactivelgn:hover {
                color: #1E5563;
            }

        .input1 {
            width: 95%;
            height: 27px;
            margin-top: 1vw;
            font-size: 1.5vw;
        }

        .unkey {
            width: 22.6%;
            margin-top: 1vw;
            margin-right: 5px;
            box-sizing: border-box;
            font-size: 1.5vw;
            height: 34px;
        }

        .unkeylast {
            width: 22.6%;
            margin-top: 1vw;
            box-sizing: border-box;
            font-size: 1.5vw;
            height: 34px;
        }

        input:-webkit-autofill {
            background-color: white !important;
        }

        .half {
            float: left;
            box-sizing: border-box;
            width: 50%;
            color: black;
            padding: 5px;
        }

        @media all and (max-width:1223px) {
            .btn {
                line-height: 54px;
                width: 100% !important;
                padding: 0px;
            }
        }

        .captchacls {
            width: 40%;
            background: url(images/captcha2.png) no-repeat;
            padding: 7px;
            text-align: center;
            font-size: 22px;
            font-weight: bold;
            color: red;
            letter-spacing: 3px;
            font-style: italic;
            text-decoration: line-through;
        }

        .registertxt {
            font-family: HelveticaNeueW02-45Ligh;
            font-size: 1.5vw;
            line-height: 2.5vw;
            color: #1e5563;
        }

        .btnactivelgnn:hover {
            font-family: HelveticaNeueW02-45Ligh;
            font-size: 1.5vw;
            color: #1E5563 !important;
        }

        .btnactivelgnn {
            font-family: HelveticaNeueW02-45Ligh;
            font-size: 1.5vw;
            color: #519EB1 !important;
        }

        .content_c_invalid_user_what_pay {
            width: 70%;
            line-height: 24px;
            background: #ffffff;
            padding: 15px;
            border-radius: 5px;
            left: 50%;
            top: 50%;
            text-align: center;
            font-family: HelveticaNeueW02-55Roma;
            display: table;
            transform: translate(-50%, -50%);
        }

        .hlpcntnt {
            text-align: left;
            display: table-cell;
            vertical-align: middle;
        }

        .hrspace {
            margin-top: 2em;
            margin-bottom: 2em;
        }

        .spanspace {
            padding: 12px;
            margin-left: 20px
        }

        .locationtext {
            cursor: pointer;
            margin-left: 133px;
        }

        @media all and (max-width:500px) {

            .cpy {
                width: 100%;
            }

            .locationtext {
                margin-left: 0px;
            }

            .spanspace {
                padding: 12px;
            }

            .registertxt, .btnactivelgnn {
                font-size: 1em;
                line-height: normal;
            }

            .btnactivelgnn {
                display: block;
                /*                margin-bottom: 20px;*/
            }

            #signinblock a {
                font-size: 20px !important;
            }

            #signupblock {
                width: 100% !important;
                margin-top: 20px;
            }

            .half {
                width: 100%;
            }

            content h2 {
                line-height: 1.6em;
            }
        }


        th, td {
            padding: 8px;
            border: 1px solid #000000;
        }

        .Shipped {
            padding: 0px !important;
        }

        .textcol {
            color: #519eb1;
        }

        .popup {
            width: 50%;
            height: 100%;
            background: none;
            display: none;
            position: fixed;
            top: 0;
            left: 0;
            right: 0;
            bottom: 0;
            text-align: center;
            margin: auto;
        }

            .popup .popup__content {
                width: 80%;
                overflow: auto;
                padding: 50px;
                background: white;
                color: black;
                position: relative;
                top: 50%;
                left: 50%;
                transform: translate(-50%, -50%);
                box-sizing: border-box;
            }

                .popup .popup__content .close {
                    position: absolute;
                    right: 20px;
                    top: 20px;
                    width: 20px;
                    display: block;
                }

                    .popup .popup__content .close span {
                        cursor: pointer;
                        position: fixed;
                        width: 20px;
                        height: 3px;
                        background: #099ccc;
                    }

                        .popup .popup__content .close span:nth-child(1) {
                            transform: rotate(45deg);
                        }

                        .popup .popup__content .close span:nth-child(2) {
                            transform: rotate(135deg);
                        }
    </style>




    <label for="year_dropdown">Select a Year</label>
    <div>
        <asp:DropDownList ID="year_dropdown" runat="server">
            <asp:ListItem>DFDF</asp:ListItem>
        </asp:DropDownList>
        <%--< <asp:ListItem>DFDF</asp:ListItem>
             <asp:ListItem>DFDF</asp:ListItem>--%>

        <asp:Button Text="Search" ID="searchbtn" runat="server" OnClick="searchbtn_Click" />
        <asp:Button  Text="download" ID="exdownload" runat="server" OnClick="exdownload_Click"/> 
    </div>

    <asp:GridView ID="EPS_user" runat="server"  AutoGenerateColumns="false" EmptyDataText="No List Found." Width="100%" >
<%--  <asp:GridView ID="EPS_user" runat="server" ShowFooter="true" AutoGenerateColumns="false" EmptyDataText="No List Found." Width="100%" OnRowDataBound="EPS_user_RowDataBound">--%>

        <Columns>
            <asp:TemplateField HeaderText="Fin Year">
                <ItemTemplate>
                    <asp:Label ID="Fin_year" runat="server" Text='<%#Eval("Fin_year")%>' />

                    <%--                        <%#Eval("Fin_year") %>--%>
                </ItemTemplate>
                <FooterTemplate>
                    <asp:Label ID="ffin_year" runat="server" Text="TOTAL" />
                </FooterTemplate>

            </asp:TemplateField>

            <asp:TemplateField HeaderText=" Year-Month">
                <ItemTemplate>
                    <asp:Label ID="year_month" runat="server" Text='<%#Eval("year_month")%>' />

                    <%--    <%#Eval("year_month") %>--%>
                </ItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="PF Wages">
                <ItemTemplate>
                    <asp:Label ID="EPS_Deducted" runat="server" Text='<%#Eval("EPS_Deducted")%>' />

                    <%--   <div class="Shipped">
                             <%#Eval("EPS_Deducted")%>
                        </div>--%>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="EPS Contribution Remitted">
                <ItemTemplate>
                    <asp:Label ID="EPS_Cont_Remitted" runat="server" Text='<%#Eval("EPS_Cont_Remitted")%>' />
                    <%--          <%#Eval("EPS_Cont_Remitted") %>--%>
                </ItemTemplate>
            </asp:TemplateField>

            <asp:TemplateField HeaderText="EPS Contribution New">
                <ItemTemplate>
                    <asp:Label ID="EPS_Cont_New" runat="server" Text='<%#Eval("EPS_Cont_New")%>' />

                    <%--                        <%#Eval("EPS_Cont_New") %>--%>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="EPS Contribution Additional">
                <ItemTemplate>
                    <asp:Label ID="EPS_Cont_Add" runat="server" Text='<%#Eval("EPS_Cont_Add")%>' />

                    <%--      <%#Eval("EPS_Cont_Add")%>--%>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Interest">
                <ItemTemplate>
                    <asp:Label ID="Interest" runat="server" Text='<%#Eval("Interest")%>' />

                    <%--     <%#Eval("Interest")%>--%>
                </ItemTemplate>
                <FooterTemplate>
                    <asp:Label ID="fInterest" runat="server" />
                </FooterTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Interest Bearing Balance">
                <ItemTemplate>
                    <asp:Label ID="Interest_Bearing" runat="server" Text='<%#Eval("Interest_Bearing")%>' />

                    <%--     <%#Eval("Interest_Bearing")%>--%>
                </ItemTemplate>
                <FooterTemplate>
                    <asp:Label ID="fInterest_Bearing" runat="server" />
                </FooterTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Interest Rate">
                <ItemTemplate>
                    <asp:Label ID="Interest_Rate" runat="server" Text='<%#Eval("Interest_Rate")%>' />

                    <%--        <%#Eval("Interest_Rate")%>--%>
                </ItemTemplate>
                <FooterTemplate>
                    <asp:Label ID="fInterest_Rate" runat="server" />
                </FooterTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Total Amt. to be paid (EPS Add. + Interest) ">
                <ItemTemplate>
                    <asp:Label ID="Total_Amt" runat="server" Text='<%#Eval("Total_Amt")%>' />

                </ItemTemplate>
                <FooterTemplate>
                    <asp:Label ID="ftotal_Amt" runat="server" />
                </FooterTemplate>
            </asp:TemplateField>

        </Columns>
        <%--             <PagerSettings Mode="NextPreviousFirstLast" FirstPageText="First" PreviousPageText="Previous" NextPageText="Prev" LastPageText="Next" />--%>
        <EditRowStyle BackColor="#000000" />
        <FooterStyle Font-Bold="True" ForeColor="Black" />
        <HeaderStyle CssClass="thrd selected" />
        <PagerStyle CssClass="thrd pgn" HorizontalAlign="right" />
        <RowStyle HorizontalAlign="left" VerticalAlign="Middle" CssClass="selected" />
        <SelectedRowStyle BackColor="#D1DDF1" Font-Bold="True" ForeColor="#333333" Font-Size="15px" />

    </asp:GridView>
    <div style="margin-top: 50px">
        <p>* Employer contribution towards PF/EPS is being paid on Basic + DA w.e.f 01.04.2010</p>
        <p>* The Formula for calculation of pension is (Pensionable Salary X Pensionable Service Years)/70.  The Pensionable Salary is average of salary of 60 months.  For pensionable service, service of less than 6 months is ignored while service of 6 months or more is taken as full year eg. 21 year and 6 months will be 22 years.  If the pensionable service is 20 years or more, 2 bonus years are added to it eg. 21 years will be 21+2=23 years.</p>

        <p>* Note: The payable amount shown is approximate and is subject to change.</p>
    </div>



    <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <script type="text/javascript" src="https://cdn.datatables.net/1.10.20/js/jquery.dataTables.min.js"></script>
    <script type="text/javascript" src="https://code.jquery.com/jquery-3.5.1.js"></script>
    <script type="text/javascript" src="https://cdn.datatables.net/1.13.1/js/jquery.dataTables.min.js"></script>
    <script type="text/javascript" src="https://cdn.datatables.net/buttons/2.3.2/js/dataTables.buttons.min.js"></script>
    <script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/jszip/3.1.3/jszip.min.js"></script>
    <script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/pdfmake/0.1.53/pdfmake.min.js"></script>
    <script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/pdfmake/0.1.53/vfs_fonts.js"></script>
    <script type="text/javascript" src="https://cdn.datatables.net/buttons/2.3.2/js/buttons.html5.min.js"></script>
    <script type="text/javascript" src="https://cdn.datatables.net/buttons/2.3.2/js/buttons.print.min.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            debugger;
          $('#ContentPlaceHolder1_EPS_user').DataTable( {
           dom: 'Bfrtip',
            buttons: [
            'copy', 'csv', 'excel', 'pdf', 'print'
            ]
        } );
      });
    </script>

   <%-- https://code.jquery.com/jquery-3.5.1.js
https://cdn.datatables.net/1.13.1/js/jquery.dataTables.min.js
https://cdn.datatables.net/buttons/2.3.2/js/dataTables.buttons.min.js
https://cdnjs.cloudflare.com/ajax/libs/jszip/3.1.3/jszip.min.js
https://cdnjs.cloudflare.com/ajax/libs/pdfmake/0.1.53/pdfmake.min.js
https://cdnjs.cloudflare.com/ajax/libs/pdfmake/0.1.53/vfs_fonts.js
https://cdn.datatables.net/buttons/2.3.2/js/buttons.html5.min.js
https://cdn.datatables.net/buttons/2.3.2/js/buttons.print.min.js--%>
</asp:Content>
