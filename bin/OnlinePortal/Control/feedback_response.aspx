<%@ Page Title="" Language="C#" MasterPageFile="~/OnlinePortal/Control/Admin.master" AutoEventWireup="true" CodeFile="feedback_response.aspx.cs" Inherits="OnlinePortal_Control_feedback_response" %>

<asp:Content ID="Content1" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <div class="title-grid">
        <asp:Label ID="lbl_pagename" runat="server">Feedback Response</asp:Label>        
    </div>
    <script src="http://code.jquery.com/jquery-1.8.2.js"></script>
    <script src="../js/jsapi.js"></script>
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
                url: 'feedback_response.aspx/GetChartData',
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
    <div class="content-grid accordian-wrapper master-pages" style="padding-bottom: 20px">
        <div id="chart_div"></div>    
    <strong style="margin-left: 10%;">Average User Rating : </strong>
    <asp:Label ID="lblaverage" runat="server"></asp:Label>

    <strong style="margin-left: 15%;">Total Responses : </strong>
    <asp:Label ID="lblTotal" runat="server"></asp:Label>
        </div>
</asp:Content>

