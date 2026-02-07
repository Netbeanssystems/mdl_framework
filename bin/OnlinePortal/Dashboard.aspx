<%@ Page Title="" Language="C#" MasterPageFile="~/OnlinePortal/OnlineUser.master" AutoEventWireup="true" CodeFile="Dashboard.aspx.cs" Inherits="OnlinePortal_Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">

    <!-- <div class="row">
    <div class="container_16">
        <div class="col-md-12 col-sm-12 col-xs-12">
        </div>
    </div>
</div> -->
    <script src="http://code.jquery.com/jquery-1.8.2.js"></script>
    <script src="js/jsapi.js"></script>
    <script>
        $(document).ready(function () {

            drawChart();
        });
    </script>

    <script type="text/javascript">
        google.load("visualization", "1", { packages: ["corechart"] });

        function drawChart() {

            $.ajax({
                type: 'POST',
                dataType: 'json',
                contentType: 'application/json',
                url: 'Dashboard.aspx/GetChartData',
                data: '{}',
                success: function (r) {
                    // console.log(r);

                    var data = new google.visualization.DataTable(r.d);
                    data.addColumn('number', 'Rating');
                    data.addColumn('number', 'Percentage Rating');
                    data.addColumn({ type: 'string', role: 'tooltip' });
                    //alert(r.d.length);
                    for (var i = 0; i < r.d.length; i++) {

                        data.addRow([r.d[i].rating, r.d[i].number_of_feedbacks, r.d[i].feedback_value]);

                    }
                    options = {
                        'title': '',
                        'width': 700,
                        'height': 500
                    };
                    var chart = new google.visualization.ColumnChart(document.getElementById('chart_div'));
                    chart.draw(data, options);

                },
                failure: function (r) {
                    // alert(r.d);
                },
                error: function (r) {
                    // alert(r.d);
                }
            });
        }

    </script>

    <div class="row">
        <div class="container_16">
            <div class="col-md-8 col-sm-8 col-xs-12">
                <div class="title-grid">Basic Information</div>
                <div class="boxxx">
                    <ul>
                        <li>
                            <strong>Name:</strong>
                            <asp:Label ID="lbl_name" runat="server"></asp:Label>
                        </li>

                        <li>
                            <strong>Employee Id:</strong>
                            <asp:Label ID="lbl_Employee_Id" runat="server"></asp:Label>
                        </li>


                        <li>
                            <strong>Date of Retirement:</strong>
                            <asp:Label ID="lbl_DateOfRetirement" runat="server"></asp:Label>
                        </li>


                        <li>
                            <strong>Mobile No:</strong>
                            <asp:Label ID="lbl_mobile_no" runat="server"></asp:Label>
                        </li>

                        <li>
                            <strong>Primary Email ID:</strong>
                            <asp:Label ID="lbl_primary_email" runat="server"></asp:Label>
                        </li>
                    </ul>
                </div>
            </div>

            <div class="col-md-4 col-sm-4 col-xs-12">
                <div class="news-wrapper">
                    <h3>Notices</h3>
                    <marquee direction="up" scrollamount="1" onmouseover="this.stop();" onmouseout="this.start();">
                    <asp:DataList ID="dlNewsAdmin" runat="server" Width="100%" Height="150%" RepeatLayout="Flow" OnItemDataBound="dlNewsAdmin_ItemDataBound">
                        <ItemTemplate>
                            <asp:Label ID="lbl_Notice_Id" runat="server" Text='<%# Eval("Notice_Id") %>' Visible="false"></asp:Label>
                            <asp:HiddenField ID="hfNewimg" runat="server" Value='<%# Eval("IsNew") %>'/>
                            <asp:Image ID="imgbtnNew" runat="server" ImageUrl="~/OnlinePortal/images/WhatsNew.gif" Visible="false"/>
                            <a id="hrefNoticeFile" runat="server" target="_blank">
                                <asp:Label ID="lbl_Title" CssClass="news-title" Text='<%# Eval("NoticeContent") %>' runat="server"></asp:Label></a>
                            <asp:Label ID="lbl_NoticeFileName" Text='<%# Eval("FileName") %>' runat="server"
                                Visible="false"></asp:Label>
                        </ItemTemplate>
                    </asp:DataList>
                 </marquee>
                    <div align="center" id="div_nonews" runat="server" visible="false">
                        <label style="margin-bottom: 20px;">No Notice Available </label>
                    </div>
                    <a id="hrefViewAllNews" runat="server" href="view_notices.aspx" visible="true" class="views-all">View All Notices</a>
                </div>

            </div>
        </div>
    </div>
    <div class="row">
        <div class="container_16">
            <div class="col-md-8 col-sm-8 col-xs-12">
                <div class="title-grid">Feedback Summary</div>
                <div class="boxxx">
                    <div id="chart_div"></div>
                    <strong style="margin-left: 25%;">Average User Rating : </strong>
                    <asp:Label ID="lblaverage" runat="server"></asp:Label>

                    <strong style="margin-left: 10%;">Total Responses : </strong>
                    <asp:Label ID="lblTotal" runat="server"></asp:Label>
                </div>
            </div>
        </div>
    </div>





    <!--     <style>
        .formholder {
            float: left;
            border:none;
        }
        #main-content {
    background: none;   
    background-size: cover;
}
           .news-title {
            font-size: 16px;
        }
    </style> -->
</asp:Content>

