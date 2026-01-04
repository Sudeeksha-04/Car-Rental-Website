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
    public partial class Change_Pwd : System.Web.UI.Page
    {
        static string con = ConfigurationManager.ConnectionStrings["sqlcon"].ConnectionString;
        SqlConnection sc = new SqlConnection(con);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["eml"] == null)
            {
                Response.Redirect("~/Forget_Pwd.aspx");
            }
           

        }

        protected void Change_pwd(object sender, EventArgs e)
        {
            if (Tb_pwd.Text == tb_Cpwd.Text)
            {

                string Eml = Session["eml"].ToString();
                string q = $"update Registration set cst_pwd='{Tb_pwd.Text}' where cst_eml='{Eml}'";
                sc.Open();
                SqlCommand cmd = new SqlCommand(q, sc);
                if (cmd.ExecuteNonQuery() > 0)
                {
                    sc.Close();
                    Response.Write("<script>alert('Password Changed Successfully')</script>");
                    Response.Redirect("~/Login.aspx");
                }
            }
        }

    }
}