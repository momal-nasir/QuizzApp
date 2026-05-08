<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Result.aspx.cs" Inherits="QuizApp.Result" %>

<!DOCTYPE html>
<html>
<head>
    <title>Result</title>

    <style>
        body {
            font-family: Arial;
            background-color: #f2f2f2;
        }

        .container {
            width: 350px;
            margin: 100px auto;
            padding: 20px;
            background-color: white;
            border: 1px solid #ccc;
            text-align: center;
        }

        .result {
            font-size: 18px;
        }
    </style>

</head>
<body>
<form runat="server">

<div class="container">

<h2>Your Result</h2>

<asp:Label ID="lblResult" runat="server" CssClass="result"></asp:Label>

</div>

</form>
</body>
</html>