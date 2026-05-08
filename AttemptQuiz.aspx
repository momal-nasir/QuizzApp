<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AttemptQuiz.aspx.cs" Inherits="QuizApp.AttemptQuiz" %>

<!DOCTYPE html>
<html>
<head>
    <title>Attempt Quiz</title>

    <style>
        body {
            font-family: Arial;
            background-color: #f2f2f2;
        }

        .container {
            width: 500px;
            margin: 60px auto;
            padding: 20px;
            background-color: white;
            border: 1px solid #ccc;
        }

        .timer {
            font-weight: bold;
            color: red;
            text-align: right;
        }

        .btn {
            padding: 8px 15px;
            background-color: #2196F3;
            color: white;
            border: none;
        }

        .btn:hover {
            background-color: #1976D2;
        }
    </style>

<script>
    var totalSeconds;

    function startTimer() {

        totalSeconds = parseInt(document.getElementById("<%= hiddenTime.ClientID %>").value);

        var timer = setInterval(function () {

            var minutes = Math.floor(totalSeconds / 60);
            var seconds = totalSeconds % 60;

            document.getElementById("timer").innerHTML =
                minutes + ":" + (seconds < 10 ? "0" : "") + seconds;

            if (totalSeconds <= 0) {
                clearInterval(timer);
                alert("Time is up!");
                window.location.href = "Result.aspx";
            }

            totalSeconds--;

            document.getElementById("<%= hiddenTime.ClientID %>").value = totalSeconds;

        }, 1000);
    }

    window.onload = startTimer;
</script>

</head>

<body>
<form runat="server">

<div class="container">

<h2>Quiz</h2>

<div class="timer">
    Time Left: <span id="timer"></span>
</div>

<br />

<asp:HiddenField ID="hiddenTime" runat="server" />

<asp:Label ID="lblQuestion" runat="server"></asp:Label>

<br /><br />

<asp:RadioButtonList ID="rblOptions" runat="server"></asp:RadioButtonList>

<br />

<asp:Button ID="btnNext" runat="server" Text="Next" CssClass="btn" OnClick="btnNext_Click" />

<br /><br />

<asp:Label ID="lblMsg" runat="server" ForeColor="Red"></asp:Label>

</div>

</form>
</body>
</html>