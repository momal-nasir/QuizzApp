<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="StudentDashboard.aspx.cs" Inherits="QuizApp.StudentDashboard" %>

<!DOCTYPE html>
<html>
<head>
    <title>Student Dashboard</title>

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
            background-color: #2196F3;
            color: white;
            text-decoration: none;
        }

        a:hover {
            background-color: #1976D2;
        }
    </style>

</head>
<body>

<form runat="server">

<div class="container">

<h2>Welcome Student</h2>

<a href="AttemptQuiz.aspx">Start Quiz</a>

</div>

</form>
</body>
</html>