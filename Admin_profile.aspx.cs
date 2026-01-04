using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CAR_Rental
{
    public partial class Admin_profile : System.Web.UI.Page
    {
        static string con = ConfigurationManager.ConnectionStrings["sqlcon"].ConnectionString;
        SqlConnection sc = new SqlConnection(con);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Admin_email"] == null)
            {
                Response.Redirect("~/Admin_Login.aspx");
            }
            string eml = Session["Admin_email"].ToString();
            string q = $"select * from [CarRental].[dbo].[AdminDtls] where [Admin_Email]='{eml}'";
            SqlCommand cmd = new SqlCommand(q, sc);
            sc.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                nm.Text = dr["Admin_Name"].ToString();
                email.Text = dr["Admin_Email"].ToString();
                phn.Text = dr["Contact"].ToString();
               
            }
          
         

        }

        protected void logout_Click(object sender, EventArgs e)
        {
            Session["Admin_email"] = null;
            Response.Redirect("~/Admin_Login.aspx");

        }
    }
}