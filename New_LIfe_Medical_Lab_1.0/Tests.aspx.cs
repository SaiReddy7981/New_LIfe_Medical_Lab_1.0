using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace New_LIfe_Medical_Lab_1._0
{
    public partial class Tests : System.Web.UI.Page
    {
        SqlConnection conn = new SqlConnection("server=BHARATH;Database=NewLifeMedicalLab;Integrated Security=True");
        SqlCommand cmd; 
        protected void Page_Load(object sender, EventArgs e)
        {
              BindTests();

        }

        internal void BindTests()
        {
            cmd = new SqlCommand("SELECT * FROM TESTS",conn);
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);    
            TestsGridView.DataSource = dt;   
            TestsGridView.DataBind();

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
          
            cmd=new SqlCommand("insert into Tests(TestName,TestCost) values(@TestName,@TestCost)", conn);
            cmd.Parameters.AddWithValue("@TestName", TestName.Text);  
            cmd.Parameters.AddWithValue("@TestCost", TestCost.Text);
            conn.Open();
            int i= cmd.ExecuteNonQuery();
            conn.Close();

            TestCost.Text = ""; 
            TestName.Text = "";
            BindTests();

        }

        protected void TestsGridView_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        protected void TestsGridView_RowEditing(object sender, GridViewEditEventArgs e)
        {
 
            GridViewRow row = (GridViewRow)TestsGridView.Rows[e.NewEditIndex];

            Label lblTestID=(Label)row.FindControl("lblTestid"); 
            Session["TestId"]=lblTestID.Text;
            Label lblTestName=(Label)row.FindControl("lblTestName");
            Label lblTestCost = (Label)row.FindControl("lblTestCost");

            TestName.Text=lblTestName.Text;
            TestCost.Text = lblTestCost.Text;

            BindTests();    
        }

        protected void TestsGridView_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            GridViewRow row =(GridViewRow) TestsGridView.Rows[e.RowIndex]; 
            Label lblTestid=(Label)row.FindControl("lblTestid");

            int id= Convert.ToInt32(lblTestid.Text);    
            cmd=new SqlCommand("DELETE FROM TESTS WHERE Testid=@Testid", conn);
            cmd.Parameters.AddWithValue("@Testid", id);
            conn.Open();
            int i= cmd.ExecuteNonQuery();
            conn.Close();
            TestsGridView.EditIndex = -1;
            BindTests();
        }

        protected void BtnAdd_Click(object sender, EventArgs e)
        {

            cmd = new SqlCommand("UPDATE Tests SET TestName=@TestName,TestCost=@TestCost WHERE TestId=@TestId", conn);
            cmd.Parameters.AddWithValue("@TestName", TestName.Text);
            cmd.Parameters.AddWithValue("@TestCost", TestCost.Text);
            cmd.Parameters.AddWithValue("@TestId", Session["TestId"]);
            conn.Open();
            int i = cmd.ExecuteNonQuery();
            conn.Close();

            TestCost.Text = "";
            TestName.Text = "";
            BindTests();

            TestsGridView.EditIndex = -1;
           
        }

        protected void TestsGridView_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            TestsGridView.EditIndex = -1;
            BindTests();
        }
    }
}