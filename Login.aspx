<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="QuizApp.Login" %>

<!DOCTYPE html>
<html>
<head>
    <title>Login</title>

    <style>
        body {
            font-family: Arial;
            background-color: #f2f2f2;
        }

        .container {
            width: 300px;
            margin: 100px auto;
            padding: 20px;
            background-color: white;
            border: 1px solid #ccc;
            text-align: center;
        }

        .input {
            width: 90%;
            padding: 8px;
            margin: 8px 0;
        }

        .btn {
            padding: 8px 15px;
            background-color: #4CAF50;
            color: white;
            border: none;
        }

        .btn:hover {
            background-color: #45a049;
        }

        .error {
            color: red;
        }
    </style>

</head>
<body>

<form runat="server">

<div class="container">

<h2>Login</h2>

<asp:Label ID="lblMessage" runat="server" CssClass="error"></asp:Label>

<br />

<asp:TextBox ID="txtUsername" runat="server" CssClass="input" Placeholder="Username"></asp:TextBox>

<br />

<asp:TextBox ID="txtPassword" runat="server" CssClass="input" TextMode="Password" Placeholder="Password"></asp:TextBox>

<br /><br />

<asp:Button ID="btnLogin" runat="server" Text="Login" CssClass="btn" OnClick="btnLogin_Click" />

</div>

</form>

</body>
</html>