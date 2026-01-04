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
    public partial class User_profile : System.Web.UI.Page
    {
        static string con = ConfigurationManager.ConnectionStrings["sqlcon"].ConnectionString;
        SqlConnection sc = new SqlConnection(con);

        protected void Page_Load(object sender, EventArgs e)
        {
            Viewbooking.Visible = false;

            if (Session["Email"] != null)
            {
                string email = Session["Email"].ToString();
                string q = $"select * from Registration Where cst_eml='{email}'";
                sc.Open();
                SqlCommand cmd = new SqlCommand(q, sc);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {

                    string id = dr["customer_id"].ToString();
                    Name.Text = dr["cst_name"].ToString();
                    Email.Text = dr["cst_eml"].ToString();
                    phn.Text = dr["cst_contact"].ToString();
                    dob.Text= dr["cst_Dob"].ToString();
                    address.Text = dr["cst_address"].ToString();
                    int st = Convert.ToInt32(dr["Booking_status"]);
                    sc.Close();
                    if (st == 1)
                    {
                       
                        string q2 = $"select * from CarBookingDtls where Customer_Id={id}";
                        sc.Open();
                        SqlCommand cmd1 = new SqlCommand(q2, sc);
                        SqlDataReader dr1 = cmd1.ExecuteReader();
                        if (dr1.Read())
                        {
                            Session["vid"] = dr1["V_Id"].ToString();
                            Viewbooking.Visible = true;
                            sc.Close();
                        }
                    

                    }
                    sc.Close();
                }
              
            }
            else
            {
                Response.Redirect("~/Login.aspx");
            }
        }

        protected void View_Booking(object sender, EventArgs e)
        {
            string vid = Session["vid"].ToString();
            Response.Redirect($"~/CarBooking.aspx?V_id={vid}");
        }

      
        int age;

        protected void Edit_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/EditProfile.aspx");
        }
    
    }
}