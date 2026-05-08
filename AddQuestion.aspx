<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AddQuestion.aspx.cs" Inherits="QuizApp.AddQuestion" %>

<!DOCTYPE html>
<html>
<head>
    <title>For teacher to add question</title>
    <style>
        body {
            font-family: Arial;
            background-color: #f2f2f2;
        }
        .container {
            width: 400px;
            margin: 60px auto;
            padding: 20px;
            background-color: white;
            border: 1px solid #ccc;
        }
        input, textarea {
            width: 95%;
            padding: 8px;
            margin: 6px 0;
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
        .msg {
            color: green;
        }
    </style>

</head>
<body>

<form runat="server">

<div class="container">

<h2>Add Question</h2>

<asp:Label ID="lblMsg" runat="server" CssClass="msg"></asp:Label>

<br />

<label>Question:</label>
<asp:TextBox ID="txtQ" runat="server"></asp:TextBox>

<label>OPTION A:</label>
<asp:TextBox ID="txtA" runat="server"></asp:TextBox>

<label>OPTION B:</label>
<asp:TextBox ID="txtB" runat="server"></asp:TextBox>

<label>OPTION C:</label>
<asp:TextBox ID="txtC" runat="server"></asp:TextBox>

<label>OPTION D:</label>
<asp:TextBox ID="txtD" runat="server"></asp:TextBox>

<label>CORRECT OPTION:</label>
<asp:TextBox ID="txtCorrect" runat="server"></asp:TextBox>

<label>DIFFICULTY:</label>
<asp:TextBox ID="txtLevel" runat="server"></asp:TextBox>

<label>SUBJECT</label>
<asp:TextBox ID="txtSubject" runat="server"></asp:TextBox>

<br />

<asp:Button ID="btnAdd" runat="server" Text="Add Question" CssClass="btn" OnClick="btnAdd_Click" />

</div>

</form>
</body>
</html>