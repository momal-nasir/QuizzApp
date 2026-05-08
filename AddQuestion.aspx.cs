using System;
using System.Configuration;
using System.Data.SqlClient;

namespace QuizApp
{
    public partial class AddQuestion : System.Web.UI.Page
    {
        string connStr = ConfigurationManager.ConnectionStrings["PVFCConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            // applying the rool based access 
           if(Session [" Role "]==null || Session [" Role "].ToString()!="Teacher" )
               Response.Redirect("Login.aspx");
        }
        //when cutton click 
        protected void btnAdd_Click(object sender, EventArgs e)
        {
           // prevent from adding empty question
            if (txtQ.Text == "")
            {
                lblMsg.Text = "Enter Question";
                return;
            }

            if (txtQ.Text == "" || txtB.Text == "" || txtD.Text == "")
            {
                lblMsg.Text = "Enter all question";
                return;
            }

            
            string correct = txtCorrect.Text;
            //to get the upper case letters of the options 
            correct = correct.ToUpper();

            if (!(correct=="A" || correct=="B" || correct=="C" || correct=="D"))
            {
                lblMsg.Text ="Correct option must be A, B, C or D";
                return;
            }
            // connection created and open 
            SqlConnection myCon = new SqlConnection(connStr);


            myCon.Open();
            //insert the question in DB 
            string query ="INSERT INTO Questions_T (QuestionText, OptionA, OptionB, OptionC, OptionD, CorrectOption, DifficultyLevel, Subject) VALUES (@ques,@opa,@opb,@opc,@opd,@opcorrect,@difflevel,@sub)";

            SqlCommand myCmd = new SqlCommand(query, myCon);

            
            myCmd.Parameters.AddWithValue("@ques", txtQ.Text);
            myCmd.Parameters.AddWithValue("@opa", txtA.Text);
            myCmd.Parameters.AddWithValue("@opb", txtB.Text);
            myCmd.Parameters.AddWithValue("@opc", txtC.Text);
            myCmd.Parameters.AddWithValue("@opd", txtD.Text);
            myCmd.Parameters.AddWithValue("@opcorrect", correct);
            myCmd.Parameters.AddWithValue("@difflevel", txtLevel.Text);
            myCmd.Parameters.AddWithValue("@sub", txtSubject.Text);



            myCmd.ExecuteNonQuery();

            lblMsg.Text="question ar saved";


            myCon.Close();
        }
    }
}