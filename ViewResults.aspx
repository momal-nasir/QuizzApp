<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ViewResults.aspx.cs" Inherits="QuizApp.ViewResults" %>

<!DOCTYPE html>
<html>
<head>
    <title>All Results</title>

    <style>
        body {
            font-family: Arial;
            background-color: #f2f2f2;
        }

        .container {
            width: 600px;
            margin: 60px auto;
            padding: 20px;
            background-color: white;
            border: 1px solid #ccc;
        }

        h2 {
            text-align: center;
        }

        table {
            width: 100%;
            border-collapse: collapse;
        }

        th, td {
            border: 1px solid #ccc;
            padding: 8px;
            text-align: center;
        }

        th {
            background-color: #4CAF50;
            color: white;
        }
    </style>

</head>
<body>
<form runat="server">

<div class="container">

<h2>All Student Results</h2>

<asp:GridView ID="gvResults" runat="server" AutoGenerateColumns="true"></asp:GridView>

</div>

</form>
</body>
</html>