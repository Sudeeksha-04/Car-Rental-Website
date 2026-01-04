using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;

namespace CAR_Rental
{
    public partial class Admin_CarDetails : System.Web.UI.Page
    {
        static string con = ConfigurationManager.ConnectionStrings["sqlcon"].ConnectionString;
        SqlConnection sc = new SqlConnection(con);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Admin_email"] != null)
            {
                string q = "select * from CarDtls";
                SqlDataAdapter da = new SqlDataAdapter(q, sc);
                DataTable dt = new DataTable();
                da.Fill(dt);
                R1.DataSource = dt;
                R1.DataBind();
            }
            else
            {
                Response.Redirect("~/Admin_Login.aspx");
            }
        }
      
    }
}