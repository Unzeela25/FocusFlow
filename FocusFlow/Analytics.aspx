<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Analytics.aspx.cs" Inherits="FocusFlow.Analytics" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>FocusFlow Analytics</title>
    <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
    <style>
       body {
    background: linear-gradient(to right, #4facfe, #00f2fe);
    min-height: 100vh;
    margin: 0;
    font-family: Arial, sans-serif;
    color: #333;
}

.navbar {
    background-color: rgba(240, 240, 240, 0.85); /* Slightly transparent white */
    padding: 10px 20px;
    display: flex;
    justify-content: space-between;
    align-items: center;
    border-radius: 10px;
    color: #333;
}

.navbar a {
    margin-right: 20px;
    font-weight: bold;
    text-decoration: none;
    color: #333;
}

.analytics-container {
    width: 90%;
    max-width: 700px;
    margin: 40px auto;
    text-align: center;
}

canvas {
    margin-top: 20px;
    height: 300px !important;
}

.analytics-label {
    display: block;
    margin-top: 15px;
    font-size: 1.2em;
    font-weight: bold;
    color: #000; /* Make labels white to contrast background */
}

.nav-link-button {
    padding: 10px 18px;
    margin: 5px 5px 15px 0;
    border: none;
    cursor: pointer;
    background-color: #007bff;
    color: white;
    border-radius: 6px;
    font-size: 14px;
    transition: background-color 0.3s;
}

.nav-link-button:hover {
    background-color: #0056b3;
}
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <!-- NAVBAR -->
       <div class="navbar">
    <div>
        <a href="Main.aspx">Home</a>
        <a href="Analytics.aspx">Analytics</a>
    </div>
           <asp:Button ID="Button1" runat="server" Text="Logout" CssClass="nav-link-button" OnClick="btnLogout_click" />
</div>
        <hr />

        <!-- CHART + ANALYTICS -->
        <div class="analytics-container">
            <h2>Weekly Task Analytics</h2>
            <canvas id="timeChart"></canvas>

            <asp:Label ID="lblTotalTime" runat="server" CssClass="analytics-label"></asp:Label>
            <asp:Label ID="lblTotalTasks" runat="server" CssClass="analytics-label"></asp:Label>
        </div>
    </form>

    <script type="text/javascript">
        // Data injection from backend
        var dailyLabels = <%= DailyLabelsJson %>;
        var dailyTimes = <%= DailyTimesJson %>;

        document.addEventListener('DOMContentLoaded', function () {
            const ctx = document.getElementById('timeChart').getContext('2d');

            // Destroy previous chart instance if any
            if (window.timeChartInstance) {
                window.timeChartInstance.destroy();
            }

            // Create new chart
            window.timeChartInstance = new Chart(ctx, {
                type: 'bar',
                data: {
                    labels: dailyLabels,
                    datasets: [{
                        label: 'Time Spent (minutes)',
                        data: dailyTimes,
                        backgroundColor: 'rgba(128, 0, 128, 1)',
                        borderRadius: 6
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    scales: {
                        y: {
                            beginAtZero: true,
                            ticks: {
                                stepSize: 10
                            },
                            title: {
                                display: true,
                                text: 'Minutes'
                            }
                        },
                        x: {
                            title: {
                                display: true,
                                text: 'Day'
                            }
                        }
                    },
                    plugins: {
                        legend: {
                            display: false
                        }
                    }
                }
            });
        });
    </script>
</body>
</html>
