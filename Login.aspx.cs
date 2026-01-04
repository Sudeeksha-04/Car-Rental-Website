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
    public partial class Login : System.Web.UI.Page
    {
        static string con = ConfigurationManager.ConnectionStrings["sqlcon"].ConnectionString;
        SqlConnection sc = new SqlConnection(con);

        protected void Page_Load(object sender, EventArgs e)
        {

        }


        protected void submit(object sender, EventArgs e)
        {
            string q = $"select * from Registration Where cst_eml='{eml.Text}'";
            sc.Open();
            SqlCommand cmd = new SqlCommand(q, sc);
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                if (pwd.Text == dr["cst_pwd"].ToString())
                {
                    Session["Email"] = eml.Text;
                    Session["Cst_id"] = dr["customer_id"];
                    Response.Redirect("~/Default.aspx");
                }
                else
                {
                    Response.Write("<script>alert('Incorrect Password')</script>");
                   
                }
            }
            else
            {
                Response.Write("<script>alert('Incorrect Username')</script>");
            }
        }

  

        protected void Forgetbtn(object sender, EventArgs e)
        {
            Response.Redirect("~/Forget_Pwd.aspx");
        }
    }
    }
