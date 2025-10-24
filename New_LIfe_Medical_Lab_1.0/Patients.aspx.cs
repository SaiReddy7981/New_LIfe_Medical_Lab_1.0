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
    public partial class Patients : System.Web.UI.Page
    {
        SqlConnection conn = new SqlConnection("server=BHARATH;Database=NewLifeMedicalLab;Integrated Security=True");
        SqlCommand cmd;

        internal void BindPatients()
        {
            cmd = new SqlCommand("SELECT * FROM PATIENTS", conn);
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            PatientGridView.DataSource = dt;
            PatientGridView.DataBind();

        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BindPatients();
            }
        }

        protected void btnadd_Click(object sender, EventArgs e)
        {
            cmd = new SqlCommand("insert into Patients(Patientname,Address,Phone,Gender,PatientDate)" +
                " values(@Name,@Address,@Phone,@Gender,@Date)", conn);
            cmd.Parameters.AddWithValue("@Name", TextPatientname.Text);
            cmd.Parameters.AddWithValue("@Address", TextAddress.Text);
            cmd.Parameters.AddWithValue("@Date", Convert.ToDateTime(TextDate.Text));
            cmd.Parameters.AddWithValue("@Phone", TextPhone.Text);  
            cmd.Parameters.AddWithValue("@Gender", RadioGender.SelectedValue);  
            conn.Open();
            int i = cmd.ExecuteNonQuery();
            conn.Close();

            TextDate.Text = "";
            TextPatientname.Text = "";
            TextAddress.Text = "";
            TextPhone.Text = "";
            RadioGender.SelectedIndex = -1;
            BindPatients();

        }
    }
}