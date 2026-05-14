 <%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="FocusFlow.Login" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Authentication</title>
    <style>
       body {
    font-family: 'Segoe UI', sans-serif;
    background: linear-gradient(to right, #4facfe, #00f2fe);
    height: 100vh;
    display: flex;
    justify-content: center;
    align-items: center;
    margin: 0;
    animation: fadeIn 1s ease-in;
}

.auth-box {
    background: rgba(255, 255, 255, 0.95);
    backdrop-filter: blur(10px);
    padding: 35px 45px;
    border-radius: 15px;
    box-shadow: 0 8px 30px rgba(0, 0, 0, 0.2);
    width: 340px;
    text-align: center;
    transition: all 0.3s ease-in-out;
}

.auth-box:hover {
    transform: translateY(-5px);
    box-shadow: 0 10px 40px rgba(0, 0, 0, 0.25);
}

.auth-box h2 {
    margin-bottom: 20px;
    font-size: 1.8em;
    color: #333;
}

.auth-box input[type="text"],
.auth-box input[type="password"],
.auth-box input[type="email"] {
    width: 100%;
    padding: 12px;
    margin: 10px 0;
    border: 1px solid #ccc;
    border-radius: 6px;
    font-size: 1em;
    transition: 0.3s;
}

.auth-box input[type="text"]:focus,
.auth-box input[type="password"]:focus,
.auth-box input[type="email"]:focus {
    border-color: #007bff;
    outline: none;
    box-shadow: 0 0 6px rgba(0, 123, 255, 0.4);
}

.auth-box input[type="submit"],
.auth-box input[type="button"],
.auth-box button {
    background: linear-gradient(to right, #007bff, #00c6ff);
    color: white;
    padding: 12px;
    border: none;
    width: 100%;
    border-radius: 6px;
    font-weight: bold;
    font-size: 1em;
    cursor: pointer;
    margin-top: 10px;
    transition: background 0.3s ease-in-out;
}

.auth-box input[type="submit"]:hover,
.auth-box input[type="button"]:hover {
    background: linear-gradient(to right, #0056b3, #0099cc);
}

.toggle-link {
    margin-top: 18px;
    display: block;
    color: #007bff;
    cursor: pointer;
    font-weight: 500;
    text-decoration: none;
    transition: color 0.2s ease-in;
}

.toggle-link:hover {
    color: #0056b3;
    text-decoration: underline;
}

.message {
    color: #dc3545;
    margin-top: 10px;
    font-size: 0.9em;
}

    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="auth-box">
            <h2 id="formTitle" runat="server">Login</h2>

            <asp:TextBox ID="txtUsername" runat="server" Placeholder="Username" /><br />
            <asp:TextBox ID="txtEmail" runat="server" Placeholder="Email" /><br />
            <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" Placeholder="Password" /><br />

            <asp:Button ID="btnSubmit" runat="server" Text="Login" OnClick="btnSubmit_Click" /><br />
            <asp:Label ID="lblMessage" runat="server" CssClass="message" /><br />

            <asp:HiddenField ID="hfMode" runat="server" Value="login" />
            <a class="toggle-link" onclick="toggleForm()">Create an account</a>
        </div>
    </form>

    <script>
        function toggleForm() {
            var hf = document.getElementById('<%= hfMode.ClientID %>');
            var title = document.getElementById('<%= formTitle.ClientID %>');
            var button = document.getElementById('<%= btnSubmit.ClientID %>');
            var link = document.querySelector('.toggle-link');

            if (hf.value === "login") {
                hf.value = "signup";
                title.innerText = "Sign Up";
                button.value = "Register"; // works if it renders as <input>
                link.innerText = "Already have an account? Log in";
            } else {
                hf.value = "login";
                title.innerText = "Login";
                button.value = "Login";
                link.innerText = "Create an account";
            }
        }
    </script>
</body>
</html>
