<%@ Page Title="" Language="C#" MasterPageFile="~/admindashboard.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="FarmIQ.Dashboard" %>
<asp:Content ID="Content1" ContentPlaceHolderID="PageTitle" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<h2>Admin Dashboard</h2>
     <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
    <div class="row">
        <div class="col-md-4 mb-4">
            <div class="card bg-info text-white">
                <div class="card-body">
                    <h5 class="card-title">စုစုပေါင်းအပင်</h5>
                    <h1 class="card-text"><asp:Label ID="lblTotalPlants" runat="server"></asp:Label></h1>
                </div>
            </div>
        </div>
        <div class="col-md-4 mb-4">
            <div class="card bg-success text-white">
                <div class="card-body">
                    <h5 class="card-title">စုစုပေါင်းစာအုပ်</h5>
                    <h1 class="card-text"><asp:Label ID="lblTotalBooks" runat="server"></asp:Label></h1>
                </div>
            </div>
        </div>
        <div class="col-md-4 mb-4">
            <div class="card bg-warning text-white">
                <div class="card-body">
                    <h5 class="card-title">စုစုပေါင်း User</h5>
                    <h1 class="card-text"><asp:Label ID="lblTotalUsers" runat="server"></asp:Label></h1>
                </div>
            </div>
        </div>
        <div class="col-md-3 mb-4">
        <div class="card bg-primary text-white">
            <div class="card-body">
                <h5 class="card-title">စုစုပေါင်း Subscriber</h5>
                <h1 class="card-text"><asp:Label ID="lblTotalSubscribers" runat="server"></asp:Label></h1>
            </div>
        </div>
    </div>
    </div>

    <div class="row mt-4">
        <div class="col-md-6 mb-4">
            <div class="card">
                <div class="card-header">
                    အပင်အမျိုးအစားအလိုက် အရေအတွက်
                </div>
                <div class="card-body">
                    <canvas id="plantPieChart"></canvas>
                </div>
            </div>
        </div>
        <div class="col-md-6 mb-4">
            <div class="card">
                <div class="card-header">
                    လအလိုက် အကောင့်ဖွင့်မှု
                </div>
                <div class="card-body">
                    <canvas id="userBarChart"></canvas>
                </div>
            </div>
        </div>
    </div>
    
    <div class="row mt-4">
        <div class="col-md-12">
            <div class="card">
                <div class="card-header">
                    လတ်တလော လှုပ်ရှားမှုများ
                </div>
                <div class="card-body">
                    <asp:Repeater ID="rpRecentActivity" runat="server">
                        <HeaderTemplate>
                            <ul class="list-group list-group-flush">
                        </HeaderTemplate>
                        <ItemTemplate>
                            <li class="list-group-item">
                                <%# Eval("ActivityText") %>
                            </li>
                        </ItemTemplate>
                        <FooterTemplate>
                            </ul>
                        </FooterTemplate>
                    </asp:Repeater>
                </div>
            </div>
        </div>
    </div>

    <script src="assets/js/jquery-1.11.0.min.js"></script>
    <script src="assets/js/bootstrap.bundle.min.js"></script>
    <script src="assets/js/templatemo.js"></script>
    <script>
        function drawCharts(data) {
            // Pie Chart
            var pieLabels = data.pie.map(item => item.label);
            var pieData = data.pie.map(item => item.count);
            var pieColors = ['#4CAF50', '#8BC34A', '#CDDC39', '#FFEB3B'];

            var pieConfig = {
                type: 'pie',
                data: {
                    labels: pieLabels,
                    datasets: [{
                        data: pieData,
                        backgroundColor: pieColors,
                    }]
                },
                options: {
                    responsive: false, // Responsive ကိုပိတ်သည်
                    maintainAspectRatio: false // Aspect Ratio ကို fixed ထားသည်
                }
            };

            var pieChart = new Chart(
                document.getElementById('plantPieChart'),
                pieConfig
            );

            // Bar Chart
            var barLabels = data.bar.map(item => item.label);
            var barData = data.bar.map(item => item.count);

            var barConfig = {
                type: 'bar',
                data: {
                    labels: barLabels,
                    datasets: [{
                        label: 'အသုံးပြုသူအသစ်များ',
                        data: barData,
                        backgroundColor: '#007bff'
                    }]
                },
                options: {
                    responsive: false, // Responsive ကိုပိတ်သည်
                    maintainAspectRatio: false, // Aspect Ratio ကို fixed ထားသည်
                    scales: {
                        y: {
                            beginAtZero: true
                        }
                    }
                }
            };

            var barChart = new Chart(
                document.getElementById('userBarChart'),
                barConfig
            );
        }
    </script>
</asp:Content>
