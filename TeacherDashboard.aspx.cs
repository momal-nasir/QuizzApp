using System;
using System.Web.UI;

namespace QuizApp
{
    public partial class TeacherDashboard : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Teacher")
                Response.Redirect("Login.aspx");
        }
    }
}