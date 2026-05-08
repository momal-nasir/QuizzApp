<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CreateQuiz.aspx.cs" Inherits="QuizApp.CreateQuiz" %>


<!DOCTYPE html>
<html>
<head>
    <title>Create New Quiz</title>
    <style>
        body { font-family: Arial; margin: 20px; }
        .container { max-width: 700px; margin: auto; }
        .field { margin-bottom: 15px; }
        label { font-weight: bold; display: inline-block; width: 150px; }
        .error { color: red; }
        .success { color: green; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <h2>Create & Publish New Quiz</h2>
            <asp:Label ID="lblMessage" runat="server" CssClass="error" /><br />

            <div class="field">
                <label>Quiz Title:</label>
                <asp:TextBox ID="txtTitle" runat="server" Width="300px" />
            </div>

            <div class="field">
                <label>Subject:</label>
                <asp:DropDownList ID="ddlSubject" runat="server" AutoPostBack="True" OnSelectedIndexChanged="ddlSubject_SelectedIndexChanged" />
            </div>

            <div class="field">
                <label>Number of Questions:</label>
                <asp:TextBox ID="txtNumQuestions" runat="server" TextMode="Number" Width="80px" />
                <asp:Label ID="lblAvailable" runat="server" ForeColor="Blue" />
            </div>

            <div class="field">
                <label>Duration (minutes):</label>
                <asp:TextBox ID="txtDuration" runat="server" TextMode="Number" Width="80px" />
            </div>

            <div class="field">
                <label>Randomize Questions:</label>
                <asp:CheckBox ID="chkRandomize" runat="server" />
            </div>

            <div class="field">
                <label>Shuffle Options:</label>
                <asp:CheckBox ID="chkShuffleOptions" runat="server" />
            </div>

            <div class="field">
                <asp:Button ID="btnCreate" runat="server" Text="Publish Quiz" OnClick="btnCreate_Click" />
            </div>

            <br />
            <a href="TeacherHome.aspx">Back to Dashboard</a>
        </div>
    </form>
</body>
</html>