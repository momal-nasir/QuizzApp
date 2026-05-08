using System;
using System.Configuration;
using System.Data.SqlClient;

namespace QuizApp
{
    public partial class Login : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["PVFCConnection"].ConnectionString;

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text;
            string password = txtPassword.Text;

            SqlConnection conn = new SqlConnection(connStr);
            conn.Open();

            string query = "SELECT Role, UserID FROM Users_T WHERE Username=@u AND Password=@p";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@u", username);
            cmd.Parameters.AddWithValue("@p", password);

            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                Session["UserID"] = reader["UserID"];
                Session["Role"] = reader["Role"].ToString();

                if (reader["Role"].ToString() == "Teacher")
                    Response.Redirect("TeacherDashboard.aspx");
                else
                    Response.Redirect("StudentDashboard.aspx");
            }
            else
            {
                lblMessage.Text = "Invalid username or password";
            }

            conn.Close();
        }
    }
}