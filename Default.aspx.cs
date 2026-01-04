using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CAR_Rental
{
    public partial class Default : System.Web.UI.Page
    {
        static string con = ConfigurationManager.ConnectionStrings["sqlcon"].ConnectionString;
        SqlConnection sc = new SqlConnection(con);

        protected void Page_Load(object sender, EventArgs e)
        {
            string q = "select * from CarDtls where Status='Available'";
            SqlDataAdapter da = new SqlDataAdapter(q, sc);
            DataTable dt = new DataTable();
            da.Fill(dt);
            R1.DataSource=dt;
            R1.DataBind();


        }

         }
}