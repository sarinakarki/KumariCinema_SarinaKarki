<%@ Page Title="Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="WebApplication1.Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <style>
        .dashboard-header {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            padding: 40px 20px;
            border-radius: 8px;
            margin-bottom: 30px;
            box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
        }

        .dashboard-header h1 {
            margin: 0;
            font-size: 2.5rem;
            font-weight: 700;
        }

        .dashboard-header p {
            margin: 5px 0 0 0;
            font-size: 1rem;
            opacity: 0.9;
        }

        .stat-card {
            background: white;
            border-radius: 8px;
            padding: 25px;
            margin-bottom: 20px;
            box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
            transition: transform 0.3s ease, box-shadow 0.3s ease;
            border-left: 5px solid;
        }

        .stat-card:hover {
            transform: translateY(-5px);
            box-shadow: 0 8px 16px rgba(0, 0, 0, 0.15);
        }

        .stat-card.primary {
            border-left-color: #667eea;
        }

        .stat-card.success {
            border-left-color: #48bb78;
        }

        .stat-card.info {
            border-left-color: #4299e1;
        }

        .stat-card.warning {
            border-left-color: #ed8936;
        }

        .stat-card.danger {
            border-left-color: #f56565;
        }

        .stat-card-label {
            font-size: 0.85rem;
            font-weight: 600;
            color: #718096;
            text-transform: uppercase;
            letter-spacing: 0.5px;
            margin-bottom: 10px;
        }

        .stat-card-value {
            font-size: 2.5rem;
            font-weight: 700;
            color: #2d3748;
            margin: 10px 0;
        }

        .stat-card-subtext {
            font-size: 0.9rem;
            color: #718096;
            margin-top: 8px;
        }

        .stat-card-icon {
            font-size: 2rem;
            float: right;
            opacity: 0.3;
            margin-top: -10px;
        }

        .section-title {
            font-size: 1.5rem;
            font-weight: 700;
            color: #2d3748;
            margin-top: 40px;
            margin-bottom: 20px;
            padding-bottom: 10px;
            border-bottom: 2px solid #e2e8f0;
        }

        .table-container {
            background: white;
            border-radius: 8px;
            box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);
            overflow: hidden;
            margin-bottom: 20px;
        }

        .table {
            margin-bottom: 0;
        }

        .table thead {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            font-weight: 600;
        }

        .table tbody tr {
            border-bottom: 1px solid #e2e8f0;
            transition: background-color 0.2s ease;
        }

        .table tbody tr:hover {
            background-color: #f7fafc;
        }

        .table tbody td {
            padding: 15px;
            vertical-align: middle;
        }

        .message-container {
            margin-top: 20px;
            padding: 15px;
            border-radius: 6px;
            display: none;
        }

        .message-container.show {
            display: block;
        }

        .message-error {
            background-color: #fed7d7;
            color: #c53030;
            border: 1px solid #fc8181;
        }

        .message-success {
            background-color: #c6f6d5;
            color: #22543d;
            border: 1px solid #9ae6b4;
        }

        .stats-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
            gap: 20px;
            margin-bottom: 20px;
        }

        @media (max-width: 768px) {
            .dashboard-header h1 {
                font-size: 1.75rem;
            }

            .stat-card-value {
                font-size: 1.75rem;
            }

            .stats-grid {
                grid-template-columns: repeat(auto-fit, minmax(150px, 1fr));
                gap: 15px;
            }
        }

        .card-container {
            display: flex;
            gap: 20px;
            flex-wrap: wrap;
            margin-bottom: 20px;
        }

        @media (max-width: 1200px) {
            .card-container {
                flex-direction: column;
            }

            .card-half {
                flex: 1 1 100% !important;
            }
        }

        .card-half {
            flex: 1 1 calc(50% - 10px);
            min-width: 300px;
        }

        .empty-state {
            text-align: center;
            padding: 40px 20px;
            color: #718096;
        }

        .empty-state-icon {
            font-size: 3rem;
            margin-bottom: 10px;
            opacity: 0.5;
        }
    </style>

    <!-- Dashboard Header -->
    <div class="dashboard-header">
        <h1><i class="fas fa-chart-line"></i> Dashboard</h1>
        <p>Real-time statistics for Movies, Tickets, and Shows</p>
    </div>

    <!-- Main Statistics Cards -->
    <div class="stats-grid">


        <!-- Total Movies Card -->
        <div class="stat-card info">
            <div class="stat-card-icon"><i class="fas fa-clapperboard"></i></div>
            <div class="stat-card-label">Total Movies</div>
            <div class="stat-card-value">
                <asp:Label ID="lblTotalMovies" runat="server">0</asp:Label>
            </div>
        </div>

        <!-- Total Tickets Card -->
        <div class="stat-card warning">
            <div class="stat-card-icon"><i class="fas fa-ticket"></i></div>
            <div class="stat-card-label">Total Tickets</div>
            <div class="stat-card-value">
                <asp:Label ID="lblTotalTickets" runat="server">0</asp:Label>
            </div>
        </div>

        <!-- Sold Tickets Card -->
        <div class="stat-card success">
            <div class="stat-card-icon"><i class="fas fa-chart-line"></i></div>
            <div class="stat-card-label">Sold Tickets</div>
            <div class="stat-card-value">
                <asp:Label ID="lblSoldTickets" runat="server">0</asp:Label>
            </div>
        </div>

        <!-- Cancelled Tickets Card -->
        <div class="stat-card danger">
            <div class="stat-card-icon"><i class="fas fa-ban"></i></div>
            <div class="stat-card-label">Cancelled Tickets</div>
            <div class="stat-card-value">
                <asp:Label ID="lblCancelledTickets" runat="server">0</asp:Label>
            </div>
        </div>


        <!-- Active Shows Card -->
        <div class="stat-card info">
            <div class="stat-card-icon"><i class="fas fa-calendar-check"></i></div>
            <div class="stat-card-label">Active Shows</div>
            <div class="stat-card-value">
                <asp:Label ID="lblActiveShows" runat="server">0</asp:Label>
            </div>
        </div>
    </div>

    <!-- Detailed Statistics Section -->
    <div class="section-title"><i class="fas fa-magnifying-glass-chart"></i> Detailed Statistics</div>
    
    <!-- Statistics Charts -->
    <div class="card-container">
        <div class="card-half table-container" style="padding: 20px; text-align: center;">
            <h4 style="margin: 0 0 15px 0; color: #2d3748; font-weight: 600;">Payment Methods</h4>
            <div style="position: relative; height: 300px; width: 100%;">
                <canvas id="paymentMethodsChart"></canvas>
            </div>
        </div>
        <div class="card-half table-container" style="padding: 20px; text-align: center;">
            <h4 style="margin: 0 0 15px 0; color: #2d3748; font-weight: 600;">Top Movies by Tickets Sold</h4>
            <div style="position: relative; height: 300px; width: 100%;">
                <canvas id="topMoviesChart"></canvas>
            </div>
        </div>
    </div>

    <!-- Statistics Tables -->
    <div class="card-container">
        <div class="card-half table-container">
            <h4 style="background: #f7fafc; padding: 15px; margin: 0; border-bottom: 1px solid #e2e8f0; color: #2d3748; font-weight: 600;">
                Payment Method Breakdown
            </h4>
            <asp:GridView ID="gvPaymentMethods" runat="server" CssClass="table" AutoGenerateColumns="false" EmptyDataText="No payment methods found">
                <Columns>
                    <asp:BoundField DataField="PaymentMethod" HeaderText="Payment Method" />
                    <asp:BoundField DataField="TotalCount" HeaderText="Transactions" />
                    <asp:BoundField DataField="TotalAmount" HeaderText="Total Amount" DataFormatString="{0:C2}" />
                </Columns>
                <HeaderStyle BackColor="#667eea" ForeColor="White" Font-Bold="true" />
                <AlternatingRowStyle BackColor="#f7fafc" />
            </asp:GridView>
        </div>

        <div class="card-half table-container">
            <h4 style="background: #f7fafc; padding: 15px; margin: 0; border-bottom: 1px solid #e2e8f0; color: #2d3748; font-weight: 600;">
                Top Movies by Ticket Sales
            </h4>
            <asp:GridView ID="gvTopMovies" runat="server" CssClass="table" AutoGenerateColumns="false" EmptyDataText="No movie data found">
                <Columns>
                    <asp:BoundField DataField="MovieTitle" HeaderText="Movie Title" />
                    <asp:BoundField DataField="TicketsSold" HeaderText="Tickets Sold" />
                    <asp:BoundField DataField="Revenue" HeaderText="Revenue" DataFormatString="{0:C2}" />
                </Columns>
                <HeaderStyle BackColor="#667eea" ForeColor="White" Font-Bold="true" />
                <AlternatingRowStyle BackColor="#f7fafc" />
            </asp:GridView>
        </div>
    </div>

    <!-- Error/Info Message -->
    <asp:Label ID="lblMessage" runat="server" Visible="false" style="display: block; margin-top: 20px;"></asp:Label>

    <script type="text/javascript">
        function updateMessageClass() {
            var label = document.getElementById('<%: lblMessage.ClientID %>');
            if (label && label.offsetParent !== null) { // Check if visible
                var container = label.parentElement;
                if (label.style.color === 'rgb(128, 0, 0)') { // Maroon = error
                    label.className = 'message-container show message-error';
                } else {
                    label.className = 'message-container show message-success';
                }
            }
        }
        window.addEventListener('load', updateMessageClass);
    </script>
    
    <!-- Chart.js and Data Extraction Logic -->
    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
    <script>
        document.addEventListener('DOMContentLoaded', function () {
            // Function to extract data from a gridview table
            function extractTableData(tableId, labelColIndex, dataColIndex) {
                var labels = [];
                var data = [];
                var table = document.getElementById(tableId);
                
                if (table) {
                    // Start from 1 to skip header row
                    var rows = table.getElementsByTagName('tr');
                    for (var i = 1; i < rows.length; i++) {
                        var cells = rows[i].getElementsByTagName('td');
                        if (cells.length > Math.max(labelColIndex, dataColIndex)) {
                            // Trim text content
                            var labelText = cells[labelColIndex].innerText ? cells[labelColIndex].innerText.trim() : '';
                            labels.push(labelText);
                            
                            // Parse data as float (remove non-numeric chars except dots and minus)
                            var rawData = cells[dataColIndex].innerText || '0';
                            var numData = parseFloat(rawData.replace(/[^\d.-]/g, ''));
                            data.push(isNaN(numData) ? 0 : numData);
                        }
                    }
                }
                return { labels: labels, data: data };
            }


            // Extract Payment Methods Data
            // Assuming cols: 0=Method, 1=Transactions, 2=TotalAmount
            var pmData = extractTableData('<%= gvPaymentMethods.ClientID %>', 0, 1);
            
            if (pmData.labels.length > 0 && document.getElementById('paymentMethodsChart')) {
                var ctxPie = document.getElementById('paymentMethodsChart').getContext('2d');
                new Chart(ctxPie, {
                    type: 'pie',
                    data: {
                        labels: pmData.labels,
                        datasets: [{
                            data: pmData.data,
                            backgroundColor: [
                                '#667eea', '#48bb78', '#ed8936', '#f56565', '#4299e1', '#9f7aea'
                            ],
                            borderWidth: 1
                        }]
                    },
                    options: {
                        responsive: true,
                        maintainAspectRatio: false,
                        plugins: {
                            legend: {
                                position: 'right',
                            }
                        }
                    }
                });
            }

            // Extract Top Movies Data
            // Assuming cols: 0=Title, 1=TicketsSold, 2=Revenue
            var tmData = extractTableData('<%= gvTopMovies.ClientID %>', 0, 1);
            
            if (tmData.labels.length > 0 && document.getElementById('topMoviesChart')) {
                var ctxBar = document.getElementById('topMoviesChart').getContext('2d');
                new Chart(ctxBar, {
                    type: 'bar',
                    data: {
                        labels: tmData.labels,
                        datasets: [{
                            label: 'Tickets Sold',
                            data: tmData.data,
                            backgroundColor: '#667eea',
                            borderRadius: 4
                        }]
                    },
                    options: {
                        responsive: true,
                        maintainAspectRatio: false,
                        scales: {
                            y: {
                                beginAtZero: true
                            }
                        }
                    }
                });
            }
        });
    </script>
</asp:Content>
