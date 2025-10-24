using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace New_LIfe_Medical_Lab_1._0
{
    public partial class Results : System.Web.UI.Page
    {
        SqlConnection conn = new SqlConnection("server=BHARATH;Database=NewLifeMedicalLab;Integrated Security=True");
        SqlCommand cmd;

        private void BindResultsGrid()
        {
            try
            {
                cmd = new SqlCommand("SELECT * FROM Results", conn);
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                GridResults.DataSource = dt;
                GridResults.DataBind();
            }
            catch (Exception ex)
            {
                lblmsg.Text = "Error loading results: " + ex.Message;
                lblmsg.ForeColor = System.Drawing.Color.Red;
            }
            finally
            {
                if (conn.State == ConnectionState.Open)
                    conn.Close();
            }
        }

        internal void  BindPatients()
        {
            cmd = new SqlCommand("SELECT * FROM PATIENTS", conn);
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            DropDownPatient.DataSource = dt;
            DropDownPatient.DataTextField = "PatientId";
            DropDownPatient.DataValueField = "PatientName";
            DropDownPatient.DataBind();
            DropDownPatient.Items.Insert(0,"-SELECT-");
        }

        internal void BindTest()
        {
            cmd = new SqlCommand("SELECT * FROM TESTS", conn);
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            ViewState["Tests"]= dt; 
            ddlTests.DataSource = dt;
            ddlTests.DataTextField = "Testid";
            ddlTests.DataValueField = "TestName";
            ddlTests.DataBind();
            ddlTests.Items.Insert(0, "-SELECT-");
        }
        internal void BindAgent()
        {
            cmd = new SqlCommand("SELECT * FROM Laboratory", conn);
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            ddlAgent.DataSource = dt;
            ddlAgent.DataTextField="AgentId";
            ddlAgent.DataValueField="AgentName";
            ddlAgent.DataBind();
            ddlAgent.Items.Insert(0,"-SELECT-");
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindPatients();
                BindTest();
                BindAgent();
                BindResultsGrid();
            }
        }

        protected void DropDownPatient_SelectedIndexChanged(object sender, EventArgs e)
        {
            TextpatientName.Text = DropDownPatient.SelectedValue;   
         
        }

        protected void BtnSaveResult_Click(object sender, EventArgs e)
        {
            cmd = new SqlCommand(@"INSERT INTO Results 
                    (PatientId, PatientName, AgentId, AgentName, Result, TestCode, TestName, Bill)
                    VALUES (@PatientId, @PatientName, @AgentId, @AgentName, @Result, @TestCode, @TestName, @Bill)", conn);

            cmd.Parameters.AddWithValue("@PatientId", DropDownPatient.SelectedItem.Text);
            cmd.Parameters.AddWithValue("@PatientName", TextpatientName.Text);
            cmd.Parameters.AddWithValue("@AgentId", ddlAgent.SelectedItem.Text);
            cmd.Parameters.AddWithValue("@AgentName", TextAgentName.Text);
            cmd.Parameters.AddWithValue("@Result", ddlresult.SelectedItem.Text);
            cmd.Parameters.AddWithValue("@TestCode", ddlTests.SelectedItem.Text);
            cmd.Parameters.AddWithValue("@TestName", FinalTestName.Text);
            cmd.Parameters.AddWithValue("@Bill", Convert.ToDecimal(TextTestCost.Text));

            conn.Open();
            int rows = cmd.ExecuteNonQuery();
            conn.Close();

            if (rows > 0)
            {
                lblmsg.Text = "✅ Result saved successfully!";
                lblmsg.ForeColor = System.Drawing.Color.Green;
            }
            else
            {
                lblmsg.Text = "⚠️ Failed to save result.";
                lblmsg.ForeColor = System.Drawing.Color.Red;
            }
            BindResultsGrid();
            ClearFields();
        }


        protected void ddlAgent_SelectedIndexChanged(object sender, EventArgs e)
        {
              TextAgentName.Text = ddlAgent.SelectedValue;  


        }

        protected void ddlTests_SelectedIndexChanged(object sender, EventArgs e)
        {
            TextTestName.Text= ddlTests.SelectedValue;

            cmd = new SqlCommand("SELECT * FROM TESTS WHERE TestId=@TestId", conn);
            cmd.Parameters.AddWithValue("@TestID",ddlTests.SelectedItem.Text);
            conn.Open();    
            SqlDataReader dr=cmd.ExecuteReader();

            if (dr.Read())
            {
                FinalTestName.Text = dr["TestName"].ToString();
                TextTestCost.Text = dr["TestCost"].ToString();
            }
            dr.Close();
            conn.Close();
        }
        private void ClearFields()
        {
            // Clear textboxes
            TextpatientName.Text = "";
            TextAgentName.Text = "";
            TextTestName.Text = "";
            FinalTestName.Text = "";
            TextTestCost.Text = "";

            // Reset dropdown lists to default (first item)
            DropDownPatient.SelectedIndex = 0;
            ddlAgent.SelectedIndex = 0;
            ddlTests.SelectedIndex = 0;
            ddlresult.SelectedIndex = 0;
        }


    }
}