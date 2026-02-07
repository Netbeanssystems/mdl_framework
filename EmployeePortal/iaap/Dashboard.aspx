<%@ Page Title="" Language="C#" MasterPageFile="~/EmployeePortal/Employee.master" AutoEventWireup="true"
    CodeFile="Dashboard.aspx.cs" Inherits="EmployeePortal_Dashboard" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
        <script type="text/javascript" src="https://www.google.com/jsapi"></script>
        <script type="text/javascript">
            // Global variable to hold data
            // Load the Visualization API and the piechart package.
            google.load('visualization', '1', { packages: ['corechart'] });
        </script>

        <!-- iaap edit start-->
        <style>
            .sr-only {
                position: absolute;
                left: -9999px;
                width: 1px;
                height: 1px;
                overflow: hidden;
            }

            .viewall_button:hover {
                color: #943E00;

            }
        </style>
        <!-- end -->
        <div class="main-section">
            <!-- pavan extra main div -->
            <div class="main-section_inner">
                <h1 class="sr-only">MDL – Employee Dashboard</h1>

                <div class="section-1">
                    <!-- pavan extra sub-div 1 -->
                    <div class="leftcontent">
                        <div class="doller">
                            <img class="dolimg" src="images/balance.png" alt="coin img">
                        </div>
                        <!-- <div class="np">
                        <h5 class="dolrs">RS
                            <asp:Label ID="lblclosingbalance" runat="server"></asp:Label></h5>
                        <a href="PensionDetails.aspx">
                            <p class="text">Pension Closing Balance</p>
                        </a>
                    </div> -->

                        <div class="np">
                            <div class="dolrs">
                                RS <asp:Label ID="lblclosingbalance" runat="server"></asp:Label>
                            </div>
                            <a href="PensionDetails.aspx">
                                <p class="text">Pension Closing Balance</p>
                            </a>
                        </div>

                    </div>



                    <div class="sectioninner">
                        <div class="col-leaves">
                            //ed
                            <h2>Leave Balance</h2>
                            <div class="img-wrap" id="LeaveChart" style="width: 240px; height: 400px"></div>
                            <a class="viewall_button" href="LeaveBalance.aspx">View Details</a>
                        </div>
                    </div>
                </div>
                <div class="section-2">
                    <!-- pavan extra sub-div 2 -->
                    <div class="middlecontent">
                        <div class="heading_sectionm">
                            //ed
                            <h3 class="hr" id="s">Procedures</h3>
                            <!-- <a class="viewall_button" href="Procedures.aspx">View All</a> -->
                            <a class="viewall_button" href="Procedures.aspx" id="flav" aria-labelledby="flav s">View
                                All</a>

                        </div>
                        <div id="div_procedures" runat="server">
                        </div>
                    </div>



                    <div class="middlecontent circular_wrap">
                        <div class="heading_sectionm">
                          
                            <!-- <h2 class="hr">Circular</h2>
                        <a class="viewall_button" href="Circulars.aspx">View All</a> -->
                            <h3 class="hr" id="sa">Circular</h3>
                            <a class="viewall_button" href="Circulars.aspx" id="flav1" aria-labelledby="flav1 sa">View
                                All</a>
                        </div>
                        <div id="div_Circular" runat="server">
                        </div>
                    </div>



                </div>
                <div class="section-3">
                    <div class="rightcontent">
                        <div class="profileInfo">
                            <img class="layer" src="images/Layer 3.png" alt="MDL logo">
                            <!-- <p class="profile-title">
                            <asp:Label ID="lblname" runat="server"></asp:Label></p> -->

                            <h2 class="profile-title">
                                <asp:Label ID="lblname" runat="server"></asp:Label>
                            </h2>

                            <%--<p class="designation">General Maneger</p>--%>

                        </div>
                        <div class="dotdiv">
                            <span class="dot"></span>
                            <span class="dot"></span>
                            <span class="dot"></span>
                            <span class="dot"></span>
                            <span class="dot"></span>
                            <span class="dot"></span>
                            <span class="dot"></span>
                            <span class="dot"></span>
                        </div>
                        <div class="profile-detail">
                            <p><span>Employee ID : </span>
                                <asp:Label ID="lblEmployeeID" runat="server"></asp:Label>
                            </p>
                            <p><span>Date Of Retirement : </span>
                                <asp:Label ID="lblRetirementDt" runat="server"></asp:Label>
                            </p>
                            <p><span>Mobile No : </span>
                                <asp:Label ID="lblmobile" runat="server"></asp:Label>
                            </p>
                            <p><span>Mail ID : </span>
                                <asp:Label ID="lblemail" runat="server"></asp:Label>
                            </p>
                            <p><span>Date Of Birth : </span>
                                <asp:Label ID="lblbitrthdt" runat="server"></asp:Label>
                            </p>
                            <a class="viewall_button" href="Profile.aspx">View Profile</a>
                        </div>
                    </div>
                    <!-- <div class="profile-bottom">
                        <div>
                            <div class="round_img">
                                <a href="NoticeBoard.aspx">
                                    <img src="../images/notice-board.png" alt="notice-board"></a>
                            </div>
                            <span><a href="NoticeBoard.aspx">Notice Board</a></span>
                        </div>
                        <div>
                            <div class="round_img">
                                <a href="MyDocuments.aspx">
                                    <img src="../images/documents.png" alt="documents"></a>
                            </div>
                            <span><a href="MyDocuments.aspx">My Documents</a></span>
                        </div>
                    </div> -->

                    <div class="profile-bottom">
                        <ul class="profile-links">
                            <li>
                                <div class="round_img">
                                    <a href="NoticeBoard.aspx">
                                        <img src="../images/notice-board.png" alt="Notice Board Icon">
                                    </a>
                                </div>
                                <span><a href="NoticeBoard.aspx">Notice Board</a></span>
                            </li>
                            <li>
                                <div class="round_img">
                                    <a href="MyDocuments.aspx">
                                        <img src="../images/documents.png" alt="Documents Icon">
                                    </a>
                                </div>
                                <span><a href="MyDocuments.aspx">My Documents</a></span>
                            </li>
                        </ul>
                    </div>
    
                </div>



            </div>
        </div>
        <!-- <div class="main-section-2">
        <div class="footer-section">
            <div id="footer">
                <div class="lfoot">
                    <a class="viewall_button" href="Payslip.aspx">View All</a>
                    <div class="round_img">
                        <a href="Payslip.aspx">
                            <img src="images/earn-money.png"></a>
                    </div>
                    <h5 class="ss">Pay Slip</h5>
                </div>
                <div class="mfoot">
                    <a class="viewall_button" href="PF.aspx">View All</a>
                    <div class="round_img">
                        <img src="images/salary.png">
                    </div>
                    <h5 class="ss">PF Slip</h5>
                </div>
                <div class="rfoot">
                    <a class="viewall_button" href="Form16.aspx">View All</a>
                    <div class="round_img">
                        <img src="images/text-document.png">
                    </div>
                    <h5 class="ss">FORM 16</h5>
                </div>
            </div>
        </div>
    </div> -->



        <div class="main-section-2">
            <div class="footer-section">
                <div id="footer">


                    <ul class="footer-links">
                        <li class="lfoot">
                            <p class="ss" id="payslip-label">Pay Slip</p>
                            <a class="viewall_button" href="Payslip.aspx" id="payslip-link"
                                aria-labelledby="payslip-link payslip-label">View All</a>
                            <div class="round_img">
                                <a href="Payslip.aspx">
                                    <img src="images/earn-money.png" alt="Earn Money Icon">
                                </a>
                            </div>
                        </li>
                        <li class="mfoot">
                            <p class="ss" id="pf-label">PF Slip</p>
                            <a class="viewall_button" href="PF.aspx" id="pf-link"
                                aria-labelledby="pf-link pf-label">View All</a>
                            <div class="round_img">
                                <img src="images/salary.png" alt="Salary Icon">
                            </div>
                        </li>
                        <li class="rfoot">
                            <p class="ss" id="form16-label">FORM 16</p>
                            <a class="viewall_button" href="Form16.aspx" id="form16-link"
                                aria-labelledby="form16-link form16-label">View All</a>
                            <div class="round_img">
                                <img src="images/text-document.png" alt="Document Icon">
                            </div>
                        </li>
                    </ul>
                </div>
            </div>
        </div>



        <script type="text/javascript">
            window.onload = function () {
                drawbrakuppiechart();
            }
        </script>
        <script type="text/javascript">
            function drawbrakuppiechart() {
                var EmployeeID = $('#<%= lblEmployeeID.ClientID %>').text();
                $.ajax({
                    type: 'POST',
                    dataType: 'json',
                    contentType: 'application/json',
                    url: 'Dashboard.aspx/GetLeaveBalanceChartData',
                    data: "{EmployeeID: '" + EmployeeID + "'}",
                    success: function (response) {
                        var data = new google.visualization.DataTable();

                        data.addColumn('string', 'Leaves');
                        data.addColumn('number', 'LeaveCount');

                        for (var i = 0; i < response.d.length; i++) {
                            data.addRow([response.d[i].Leaves, response.d[i].LeaveCount]);
                        }
                        // Instantiate and draw our chart, passing in some options
                        //var chart = new google.visualization.LineChart(document.getElementById('PieChartsDIV'));
                        var chart = new google.visualization.PieChart(document.getElementById('LeaveChart'));

                        chart.draw(data,
                            {
                                //title: "Leave Balance",
                                position: "top",
                                //legend: { position: 'bottom', alignment: 'end' },
                                legend: { position: 'top', alignment: 'center', maxLines: 2 },
                                slices: { 0: { color: '#c38bee' }, 1: { color: '#5699e0' }, 2: { color: '#ffbe5f' }, 3: { color: '#31d6b5' }, 4: { color: '#ef6b6b' } },
                                fontsize: "14px",
                                chartArea: { width: '100%' },
                                pieHole: 0.5,
                                pieSliceText: 'value',
                                pieSliceTextStyle: {
                                    color: 'white',
                                },
                                pieStartAngle: 100
                            });
                    },
                    error: function () {
                        alert("Error loading data...");
                    }
                });
            }
        </script>
        <script type="text/javascript">
            $(document).ready(function () {
                $(document).on("click", ".document", function () {
                    $filename = $(this).attr("data-file");
                    $document_name = $(this).attr("data-document");
                    window.open(window.location.origin + "/app/EmployeePortal/DocumentHandler.ashx?filename=" + $filename + "&DocumentName=" + $document_name);
                })
            })
        </script>
    </asp:Content>