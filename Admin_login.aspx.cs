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
    
    public partial class Admin_login : System.Web.UI.Page
    {
        static string con = ConfigurationManager.ConnectionStrings["sqlcon"].ConnectionString;
        SqlConnection sc = new SqlConnection(con);
        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void login_btn(object sender, EventArgs e)
        {

            string q = $"select * from [CarRental].[dbo].[AdminDtls] where [Admin_Email]='{tb1.Text}'";
            SqlCommand cmd = new SqlCommand(q, sc);
            sc.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
              
               string pass = dr["Password"].ToString();
                if (tb2.Text == pass)
                {
                    Session["Admin_email"] = dr["Admin_Email"].ToString();
                    Response.Redirect("~/Admin_CarDetails.aspx");
                }
                else
                {
                    Response.Write("<script>alert('Invalid Password')</script>");
                }
            }
            else
            {
                Response.Write("<script>alert('Invalid UserName')</script>");
            }

        }
        
    }
}