<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Main.aspx.cs" Inherits="FocusFlow.Main" EnableEventValidation="false" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>FocusFlow+ Task Tracker</title>
    <style>
      body, html {
    height: 100%;
    margin: 0;
    padding: 0;
    font-family: 'Segoe UI', sans-serif;
}

.light-theme {
    background: linear-gradient(to right, #4facfe, #00f2fe);
    background-attachment: fixed;
    background-repeat: no-repeat;
    background-size: cover;
    color: #222;
    min-height: 100vh;
    display: flex;
    align-items: center;
    justify-content: center;
    flex-direction: column;
}

.dark-theme {
    background: linear-gradient(to right, #0f2027, #203a43, #2c5364); /* Deep blue gradient */
    background-attachment: fixed;
    background-repeat: no-repeat;
    background-size: cover;
    color: #f1f1f1;
    min-height: 100vh;
    display: flex;
    align-items: center;
    justify-content: center;
    flex-direction: column;
}


        .form-container {
            margin: 40px auto;
            width: 700px;
            padding: 30px;
            background-color: rgba(255, 255, 255, 0.95); /* Slight transparency for card effect */
            border-radius: 15px;
            box-shadow: 0 0 15px rgba(0,0,0,0.2);
        }

        .dark-theme .form-container {
            background-color: #2c2c2c;
            box-shadow: 0 0 10px rgba(255,255,255,0.05);
        }

        .section {
            margin-bottom: 30px;
        }

        .section h2, .section h3 {
            border-bottom: 1px solid #ccc;
            padding-bottom: 5px;
        }

        .input-field {
            width: 100%;
            padding: 10px;
            margin: 8px 0;
            border: 1px solid #ccc;
            border-radius: 6px;
            font-size: 14px;
        }

        .dark-theme .input-field {
            background-color: #3a3a3a;
            color: white;
            border: 1px solid #555;
        }

        .action-button {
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

        .action-button:hover {
            background-color: #0056b3;
        }

        .navbar {
            background-color: #e8e8e8;
            padding: 12px 20px;
            display: flex;
            justify-content: space-between;
            border-radius: 10px;
        }

        .dark-theme .navbar {
            background-color: #333;
        }

        .navbar a {
            text-decoration: none;
            margin-right: 20px;
            font-weight: bold;
            color: #007bff;
        }

        .dark-theme .navbar a {
            color: #66b2ff;
        }

        .message {
            color: red;
            font-weight: bold;
        }

        #lblTimerCountdown {
            font-size: 18px;
            font-weight: bold;
            color: #d9534f;
        }

        .grid-section {
            display: grid;
            grid-template-columns: 1fr 1fr;
            gap: 20px;
        }

        @media (max-width: 768px) {
            .grid-section {
                grid-template-columns: 1fr;
            }
        }
    </style>

    <script type="text/javascript">
        var countdown;
        function startClientTimer(seconds) {
            clearInterval(countdown);
            countdown = setInterval(function () {
                seconds--;
                if (seconds <= 0) {
                    clearInterval(countdown);
                    document.getElementById('<%= lblTimerCountdown.ClientID %>').innerText = "Timer completed!";
                    document.getElementById('timerSound').play();
                } else {
                    var mins = Math.floor(seconds / 60);
                    var secs = seconds % 60;
                    document.getElementById('<%= lblTimerCountdown.ClientID %>').innerText =
                        "Time remaining: " + (mins < 10 ? "0" : "") + mins + ":" + (secs < 10 ? "0" : "") + secs;
                }
            }, 1000);
        }

        function stopClientTimer() {
            clearInterval(countdown);
        }
    </script>
</head>

<body id="bodyTag" runat="server" class="light-theme">
    <audio id="timerSound" src="https://actions.google.com/sounds/v1/alarms/alarm_clock.ogg" preload="auto"></audio>

    <form id="form1" runat="server" class="form-container">
        <!-- Navbar -->
        <div style="background-color: #f0f0f0; padding: 10px; display: flex; justify-content: space-between; align-items: center; border-radius: 10px;">
            <div>
                <a href="Main.aspx" style="margin-right: 20px; font-weight: bold;">Home</a>
                <a href="Analytics.aspx" style="font-weight: bold;">Analytics</a>
            </div>
            <div>
                <asp:Button ID="btnLogout" runat="server" Text="Logout" CssClass="action-button" OnClick="btnLogout_Click" />
            </div>
        </div>
        <hr />

        <!-- Main Grid Layout for Tracker & Timer -->
        <div style="display: flex; flex-wrap: wrap; justify-content: space-between; gap: 40px;">

            <!-- TASK TRACKER -->
            <div style="flex: 1; min-width: 300px;">
                <h2 style="margin-bottom: 10px;">Task Tracker</h2>
                <hr />
                <asp:TextBox ID="txtTask" runat="server" CssClass="input-field" placeholder="Enter a task..."></asp:TextBox><br /><br />

                <asp:DropDownList ID="ddlCategory" runat="server" CssClass="input-field">
                    <asp:ListItem Text="Select Category" Value="" />
                    <asp:ListItem Text="Work" Value="Work" />
                    <asp:ListItem Text="Study" Value="Study" />
                    <asp:ListItem Text="Personal" Value="Personal" />
                </asp:DropDownList><br /><br />

                <asp:DropDownList ID="ddlStatus" runat="server" AutoPostBack="true"
                    OnSelectedIndexChanged="ddlStatus_SelectedIndexChanged"
                    CssClass="input-field">
                    <asp:ListItem Text="Pending" Value="Pending" />
                    <asp:ListItem Text="Ongoing" Value="Ongoing" />
                    <asp:ListItem Text="Completed" Value="Completed" />
                </asp:DropDownList><br /><br />

                <asp:Button ID="btnAdd" runat="server" Text="Add" CssClass="action-button" OnClick="btnAdd_Click" />
                <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="action-button" OnClick="btnUpdate_Click" />
                <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="action-button" OnClick="btnDelete_Click" />
            </div>

            <!-- FOCUS TIMER -->
            <div style="flex: 1; min-width: 300px;">
                <h2 style="margin-bottom: 10px;">Focus Timer</h2>
                <hr />
                <asp:TextBox ID="txtTimerMinutes" runat="server" CssClass="input-field" placeholder="Enter minutes (1–45)"></asp:TextBox><br /><br />

                <asp:Button ID="btnStartTimer" runat="server" Text="Start Timer" CssClass="action-button" OnClick="btnStartTimer_Click" />
                <asp:Button ID="btnCancelTimer" runat="server" Text="Cancel Timer" CssClass="action-button" OnClick="btnCancelTimer_Click" /><br /><br />

                <asp:Label ID="lblTimerCountdown" runat="server" Text="" /><br />
                <asp:Label ID="lblTimerMessage" runat="server" CssClass="message" />
            </div>
        </div>

        <hr style="margin: 40px 0;" />

        <!-- TASK LIST GRID -->
        <h3>Task List</h3>
        <asp:GridView ID="gvTasks" runat="server" AutoGenerateColumns="False"
            OnSelectedIndexChanged="gvTasks_SelectedIndexChanged"
            OnRowDataBound="gvTasks_RowDataBound" DataKeyNames="TaskId">
            <Columns>
                <asp:BoundField DataField="Task" HeaderText="Task" ItemStyle-Width="200px" />
                <asp:BoundField DataField="Category" HeaderText="Category" />
                <asp:BoundField DataField="Status" HeaderText="Status" />
            </Columns>
        </asp:GridView>

        <!-- THEME TOGGLE -->
        <br />
        <asp:Button ID="btnToggleTheme" runat="server" Text="Toggle Theme" OnClick="btnToggleTheme_Click" CssClass="action-button" />
        <asp:HiddenField ID="hfRemainingSeconds" runat="server" />
    </form>
</body>
</html>