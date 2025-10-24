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
    public partial class Labotatory : System.Web.UI.Page
    {
        SqlConnection conn = new SqlConnection("server=BHARATH;Database=NewLifeMedicalLab;Integrated Security=True");
        SqlCommand cmd;

        internal void Bind()
        {
            cmd= new SqlCommand("SELECT * FROM Laboratory", conn);
            DataTable dt= new DataTable();  
            SqlDataAdapter da= new SqlDataAdapter(cmd);
            da.Fill(dt);
            GridLab.DataSource = dt;    
            GridLab.DataBind();
        }


        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                Bind();
            }

        }

        protected void AddAgent_Click(object sender, EventArgs e)
        {
            cmd= new SqlCommand("insert into Laboratory(AgentName) values(@AgentName)", conn);
            cmd.Parameters.AddWithValue("@AgentName", TextName.Text);
            conn.Open();
            int i = cmd.ExecuteNonQuery();
            conn.Close();
            TextName.Text = "";
            Bind();
        }



    }




}