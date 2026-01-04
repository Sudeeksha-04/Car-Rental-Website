using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace CAR_Rental
{
    public partial class EditProfile : System.Web.UI.Page
    {
        static string con = ConfigurationManager.ConnectionStrings["sqlcon"].ConnectionString;
        SqlConnection sc = new SqlConnection(con);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Email"] != null)
            {
                string email = Session["Email"].ToString();
                string q = $"select * from Registration Where cst_eml='{email}'";
                sc.Open();
                SqlCommand cmd = new SqlCommand(q, sc);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    nm.Text = dr["cst_name"].ToString();
                    eml.Text = dr["cst_eml"].ToString();
                    phn.Text = dr["cst_contact"].ToString();
                    dob.Text = dr["Cst_Dob"].ToString();
                    address.Text = dr["cst_address"].ToString();
                    int st = Convert.ToInt32(dr["Booking_status"]);
             
                    sc.Close();
                }

            }
            else
            {
                Response.Redirect("~/Login.aspx");
            }

        }

        protected void Cancel (object sender, EventArgs e)
        {
            Response.Redirect("~/User_profile.aspx");
        }
        
        protected void dob_TextChanged(object sender, EventArgs e)
        {
          
        }
        protected void Update(object sender, EventArgs e)
        {
            DateTime DOB = DateTime.Parse(dob.Text);
            DateTime cd = DateTime.Now;
            int year = cd.Subtract(DOB).Days;

           int age = year / 365;
          
            int cid = Convert.ToInt32(Session["Cst_id"]);
            string q = $"update Registration set cst_name='{nm.Text}' ,cst_eml='{eml.Text}' ,cst_contact='{phn.Text}' ,cst_age='{age}' ,Cst_Dob='{dob.Text}' ,cst_address='{address.Text}' where customer_id={cid}";
            string q1 = $"update Registration set cst_name='{nm.Text}' ,cst_eml='{eml.Text}' ,cst_contact='{phn.Text}'  ,cst_address='{address.Text}' where customer_id={cid}";

            sc.Open();
            if (dob.Text != null)
            {
                SqlCommand cmd1 = new SqlCommand(q, sc);
                if (cmd1.ExecuteNonQuery() > 0)
                {
                    Response.Redirect("~/User_profile.aspx");

                    sc.Close();
                }
             
            }
            else
            {
                SqlCommand cmd = new SqlCommand(q1, sc);
                if (cmd.ExecuteNonQuery() > 0)
                {
                    Response.Redirect("~/User_profile.aspx");

                    sc.Close();
                }
            }
         
        }

     
    }
}