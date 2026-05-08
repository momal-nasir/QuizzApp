using System;
using System.Configuration;
using System.Data.SqlClient;

namespace QuizApp
{
    public partial class Result : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["PVFCConnection"].ConnectionString;


        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserID"] == null)
            {
                Response.Redirect("Login.aspx");
            }

            int studentId = Convert.ToInt32(Session["UserID"]);

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"SELECT 
                            COUNT(*) AS Total,
                            SUM(Marks) AS Obtained
                            FROM Answers_T
                            WHERE StudentID=@sid AND QuizID=1";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@sid", studentId);

                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    int total = Convert.ToInt32(dr["Total"]);
                    int obtained = dr["Obtained"] == DBNull.Value ? 0 : Convert.ToInt32(dr["Obtained"]);

                    double percent = total == 0 ? 0 : (obtained * 100.0 / total);

                    lblResult.Text = "Total Questions: " + total +
                                     "<br/>Correct Answers: " + obtained +
                                     "<br/>Percentage: " + percent.ToString("0.00") + "%";
                }
            }
        }
    }

}
