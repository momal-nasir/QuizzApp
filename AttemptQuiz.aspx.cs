using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;

namespace QuizApp
{
    public partial class AttemptQuiz : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["PVFCConnection"].ConnectionString;

        int maxQuestions = 5;

        int currentQ
        {
            //currentQ becomes 0 automatically.
            get { return ViewState["q"] == null ? 0 : (int)ViewState["q"]; }
            set { ViewState["q"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Role"] == null || Session["Role"].ToString() != "Student")
                Response.Redirect("Login.aspx");

            if (!IsPostBack)
            {
                SqlConnection conn = new SqlConnection(connStr);
                conn.Open();

                string del = "DELETE FROM Answers_T WHERE StudentID=@sid AND QuizID=1";

                SqlCommand cmd = new SqlCommand(del, conn);
                cmd.Parameters.AddWithValue("@sid", Session["UserID"]);
                cmd.ExecuteNonQuery();

                conn.Close();

                currentQ = 0;
                Session["Asked"] = new List<int>();
                Session["StartTime"] = DateTime.Now;
                hiddenTime.Value = "60";

                LoadQuestion();
            }

            CheckTime();
        }

        void CheckTime()
        {
            DateTime start = (DateTime)Session["StartTime"];

            if ((DateTime.Now - start).TotalSeconds >= 60)
                Response.Redirect("Result.aspx");
        }

        void LoadQuestion()
        {
            if (currentQ >= maxQuestions)
            {
                Response.Redirect("Result.aspx");
                return;
            }

            List<int> asked = (List<int>)Session["Asked"];

            SqlConnection conn = new SqlConnection(connStr);
            conn.Open();

            string query;

            if (asked.Count == 0)
            {
                query = "SELECT TOP 1 * FROM Questions_T ORDER BY NEWID()";
            }
            else
            {
                string ids = string.Join(",", asked); //it takes the list asked and joins them into a single string with commas between them.
                query = "SELECT TOP 1 * FROM Questions_T WHERE QuestionID NOT IN (" + ids + ") ORDER BY NEWID()";
            }

            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                int qid = Convert.ToInt32(dr["QuestionID"]);

                asked.Add(qid);
                Session["Asked"] = asked;

                lblQuestion.Text = dr["QuestionText"].ToString();

                rblOptions.Items.Clear();
                rblOptions.Items.Add("A. " + dr["OptionA"]);
                rblOptions.Items.Add("B. " + dr["OptionB"]);
                rblOptions.Items.Add("C. " + dr["OptionC"]);
                rblOptions.Items.Add("D. " + dr["OptionD"]);

                ViewState["Correct"] = dr["CorrectOption"].ToString();
                ViewState["QID"] = qid;
            }
            else
            {
                Response.Redirect("Result.aspx");
            }

            conn.Close();
        }


        protected void btnNext_Click(object sender, EventArgs e)
        {
            if (rblOptions.SelectedIndex == -1)
            {
                lblMsg.Text = "Select option";
                return;
            }

            string selected = rblOptions.SelectedItem.Text.Substring(0, 1);
            string correct = ViewState["Correct"].ToString();

            int marks = selected == correct ? 1 : 0;

            SqlConnection conn = new SqlConnection(connStr);
            conn.Open();

            string query = "INSERT INTO Answers_T (StudentID,QuizID,QuestionID,StudentAnswer,CorrectAnswer,Marks) VALUES (@sid,1,@qid,@ans,@corr,@marks)";

            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@sid", Session["UserID"]);
            cmd.Parameters.AddWithValue("@qid", ViewState["QID"]);
            cmd.Parameters.AddWithValue("@ans", selected);
            cmd.Parameters.AddWithValue("@corr", correct);
            cmd.Parameters.AddWithValue("@marks", marks);

            cmd.ExecuteNonQuery();

            conn.Close();

            currentQ++;
            LoadQuestion();
        }
    }
}