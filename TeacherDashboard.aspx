<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TeacherDashboard.aspx.cs" Inherits="QuizApp.TeacherDashboard" %>

<!DOCTYPE html>
<html>
<head>
    <title>Teacher Dashboard</title>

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

        a {
            display: block;
            padding: 10px;
            margin: 10px 0;
            background-color: #4CAF50;
            color: white;
            text-decoration: none;
        }

        a:hover {
            background-color: #45a049;
        }
    </style>

</head>
<body>

<form runat="server">

<div class="container">

<h2>Welcome Teacher</h2>

<a href="AddQuestion.aspx">Add Question</a>

<a href="ViewResults.aspx">View Results</a>

</div>

</form>
</body>
</html>