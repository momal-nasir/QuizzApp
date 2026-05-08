

using System;
using System.Web.UI;

namespace QuizApp
{
    public partial class StudentDashboard : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Student")
                Response.Redirect("Login.aspx");
        }
    }
}