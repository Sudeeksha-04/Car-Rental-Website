using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Security.Cryptography;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.WebSockets;
using System.Reflection;
using System.Xml.Linq;

namespace CAR_Rental
{
    public partial class CarBooking : System.Web.UI.Page
    {
        static string con = ConfigurationManager.ConnectionStrings["sqlcon"].ConnectionString;
        SqlConnection sc = new SqlConnection(con);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Cst_id"] != null)
            {


              

                string VID = Request.QueryString["V_id"];
                string vid = Request.QueryString["Vid"];
                if (vid != null)
                {
                    pay.Visible = false;
                    ShowRentDate.Visible = false;
                    ShowRentdtval.Visible = false;
                    ShowRetrndt.Visible = false;
                    ShowRentdtval.Visible = false;
                    tb_pay.Visible = false;
                    cancel.Visible = false;
                    update.Visible = false;
                    Edit_dt.Visible = false;
                    Return.Visible = false;
                    Bill.Visible = false;
                    Billval.Visible = false;
                    booknow.Visible = true;

                    string q = $"select * from CarDtls where VID={vid}";
                    sc.Open();
                    SqlCommand cmd = new SqlCommand(q, sc);
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        Image1.ImageUrl = "images/" + dr["Image"].ToString();
                        makerval.Text = dr["Maker"].ToString();
                        modelval.Text = dr["Model"].ToString();
                        priceval.Text = dr["Price"].ToString();
                        sc.Close();
                    }








                }
                else
                {
                    booknow.Visible = false;

                    string q = $"select * from CarDtls where VID={VID}";
                    sc.Open();
                    SqlCommand cmd = new SqlCommand(q, sc);
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        Image1.ImageUrl = "images/" + dr["Image"].ToString();
                        makerval.Text = dr["Maker"].ToString();
                        modelval.Text = dr["Model"].ToString();
                        priceval.Text = dr["Price"].ToString();
                        int P = Convert.ToInt32(dr["Price"]);
                        sc.Close();

                        string q3 = $"select * from CarBookingDtls where V_Id={VID}";
                        sc.Open();
                        SqlCommand cmd1 = new SqlCommand(q3, sc);
                        SqlDataReader dr1 = cmd1.ExecuteReader();
                        if (dr1.Read())
                        {

                            if (ViewState["edit"] != null)
                            {
                                rentval.Visible = true;
                                retuntval.Visible = true;
                                RentDate.Visible = true;
                                ReturnDate.Visible = true;
                                cancel.Visible = false;
                                Edit_dt.Visible = false;
                                Return.Visible = false;
                                update.Visible = true;
                            }
                            else
                            {

            
                            ShowRentDate.Visible = true;
                            ShowRentdtval.Visible = true;
                            ShowRetrndt.Visible = true;
                            ShowRetrndtval.Visible = true;

                            ShowRentdtval.Text = dr1["RentDate"].ToString();
                            ShowRetrndtval.Text = dr1["ReturnDate"].ToString();
                            int days = Convert.ToDateTime(ShowRetrndtval.Text).Subtract(Convert.ToDateTime(ShowRentdtval.Text)).Days;
                            Bill.Visible = true;
                            Billval.Visible = true;
                            Billval.Text = (P * days).ToString();
                            cancel.Visible = true;
                            update.Visible = false;
                            Edit_dt.Visible = true;
                            Return.Visible = true;
                            rentval.Visible = false;
                            retuntval.Visible = false;
                            RentDate.Visible = false;
                            ReturnDate.Visible = false;
                            total_lbl.Visible = false;
                            tb_pay.Visible = false;
                            pay.Visible = false;
                         
                        }
                            sc.Close();
                        }
                    }



                    else
                    {
                        Response.Redirect("~/Defaut.aspx");
                    }



                }
              
            }
            else
            {
                Response.Redirect("~/Login.aspx");
            }
        }
        protected void Submit(object sender, EventArgs e)
        {
            string vid = Request.QueryString["Vid"];
            string q = $"update CarDtls set Status = 'Rented' where VID={vid}";
            sc.Open();
            SqlCommand cmd = new SqlCommand(q, sc);
            if (cmd.ExecuteNonQuery() > 0)
            {
                sc.Close();
                int cid = Convert.ToInt32(Session["Cst_id"]);
                string Booking_dt = DateTime.Now.ToString();
                string T_cost = ViewState["cost"].ToString();




                string q1 = $"insert into CarBookingDtls values({vid},{cid},'{RentDate.Text}','{ReturnDate.Text}','{T_cost}','Rented','{Booking_dt}')";
                sc.Open();
                SqlCommand cmd1 = new SqlCommand(q1, sc);
                if (cmd1.ExecuteNonQuery() > 0)
                {
                    sc.Close();
                    string q2 = $"update Registration set Booking_status=1 where customer_id={cid}";
                    sc.Open();
                    SqlCommand cmd2 = new SqlCommand(q2, sc);
                    if (cmd2.ExecuteNonQuery() > 0)
                    {
                        sc.Close();
                        string mailq = $"select R.cst_name, C.RentDate,C.ReturnDate,C.Booking_dt,C.Total_cost,Cr.Model from CarBookingDtls as  C   left join  Registration As R ON R.customer_id=C.Customer_Id left join  CarDtls As Cr ON C.V_Id=Cr.VID  where R.customer_id={cid}";

                        sc.Open();
                        SqlCommand mailcmd = new SqlCommand(mailq, sc);
                        SqlDataReader drmail = mailcmd.ExecuteReader();
                        if (drmail.Read())
                        {
                            //string nm = drmail["cst_name"].ToString();
                            //string R1 = drmail["RentDate"].ToString();
                            //string R2 = drmail["ReturnDate"].ToString();
                            //string bd = drmail["Booking_dt"].ToString();
                            //string cost = drmail["Total_cost"].ToString();
                            //string  model= drmail["Model"].ToString();

                            string nm = drmail[0].ToString();
                            string R1 = drmail[1].ToString();
                            string R2 = drmail[2].ToString();
                            string bd = drmail[3].ToString();
                            string cost = drmail[4].ToString();
                            string model = drmail[5].ToString();
                            try
                            {
                                Mail_forcustomer(nm, model, bd, R1, R2, cost);
                                Response.Write("<script>alert('Car Booking Successfull Please Check Your Mail')</script>");
                                Response.Redirect("~/Default.aspx");
                                sc.Close();
                            }
                            catch (Exception)
                            {
                                Response.Write("<script>alert('Car booking transaction failed')</script>");
                                sc.Close();
                            }
                        
                            
                        }
                      
                    }
                    else
                    {
                        Response.Write("<script>alert('Car Booking UnSuccessfull')</script>");

                    }


                }
            }
        }
        public void Mail_forcustomer(string name,string Model, string BookingDate, string RentDate, string ReturnDate, string cost)
        {
            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/Mail/CarBookingMail.html")))
            {
                body = reader.ReadToEnd();
            }

            body = body.Replace("{name}", name);
            body = body.Replace("{Model}", Model);
            body = body.Replace("{BookingDate}", BookingDate);
            body = body.Replace("{RentDate}", RentDate);
            body = body.Replace("{ReturnDate}", ReturnDate);

            body = body.Replace("{cost}", cost);

            using (MailMessage mail = new MailMessage())
            {
                mail.From = new MailAddress(maildts.Admin_email);
                mail.To.Add(maildts.Admin_email);
                mail.Subject = $"Car Booking Details";
                mail.Body = body;
                mail.IsBodyHtml = true;
                //mail.Attachments.Add(new Attachment("D:\\TestFile.txt"));//--Uncomment this to send any attachment  
                using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                {
                    smtp.Credentials = new NetworkCredential(maildts.Admin_email, maildts.App_pwd);
                    smtp.EnableSsl = true;
                    smtp.Send(mail);
                }
            }





        }

        protected void rent_Date(object sender, EventArgs e)
        {
          
            DateTime rent = DateTime.Parse(RentDate.Text);
            if (rent < DateTime.Now)
            {
                Response.Write("<script>alert('Please Select valid Date')</script>");
                RentDate.Text = (DateTime.Now).ToString();
            }
            else
            {
                Session["Rent"] = RentDate.Text;
             
            }
        }
        protected void return_Date(object sender, EventArgs e)
        {
            if (Session["Rent"] != null)
            {
                DateTime rent = Convert.ToDateTime(Session["Rent"]);
                DateTime retuntdt = DateTime.Parse(ReturnDate.Text);
                if (retuntdt > DateTime.Now)
                {

                    if (retuntdt > rent)
                    {
                        int dt = retuntdt.Subtract(rent).Days;
                        int p = int.Parse(priceval.Text);
                        ViewState["cost"] = p * dt;
                        total_lbl.Text = $"Your Total Bill is {p * dt} Rs";
                        if (ViewState["edit"] != null)
                        {

                        }
                        else
                        {
                            booknow.Visible = true;

                        }

                    }
                    else
                    {
                        Response.Write("<script>alert('Please Select valid Date')</script>");
                        ReturnDate.Text = rent.ToString();
                    }
                }
                else
                {
                    Response.Write("<script>alert('Please Select valid Date')</script>");
                    ReturnDate.Text = rent.ToString();
                }
            }
            else
            {
                Response.Write("<script>alert('Please Select Rent Date First')</script>"); 
                

            }
        }

        protected void cancel_Click(object sender, EventArgs e)
        {
            string VID = Request.QueryString["V_id"];
            string cid= Session["Cst_id"].ToString();
            string q = $"update Registration  set Booking_status=0 where customer_id={cid}";
            sc.Open();
            SqlCommand cmd = new SqlCommand(q, sc);
            if (cmd.ExecuteNonQuery() > 0)
            {
                sc.Close();
                string q1 = $"update carBookingDtls set Booking_Status='Cancel' where V_Id={VID}";
                sc.Open();
                SqlCommand cmd1 = new SqlCommand(q1, sc);
                if (cmd1.ExecuteNonQuery() > 0)
                {
                    sc.Close();

                    string q2 = $"update CarDtls set Status='Available' where VID={VID}";
                    sc.Open();
                    SqlCommand cmd2 = new SqlCommand(q2, sc);
                    if (cmd2.ExecuteNonQuery() > 0)
                    {
                        sc.Close();
                        Response.Write("<script>alert('Booking Cancel Successfully')</script>");
                        Response.Redirect("~/Default.aspx");

                    }
                    else
                    {
                        Response.Write("<script>alert('Booking Cancel UnSuccessfull')</script>");

                    }
                }
              
            }
        }

        protected void update_Click(object sender, EventArgs e)
        {
            string VID = Request.QueryString["V_id"];
            rentval.Visible = true;
            retuntval.Visible = true;
            RentDate.Visible = true;
            ReturnDate.Visible = true;
            int p = Convert.ToInt32(priceval.Text);
            DateTime r1 = Convert.ToDateTime(RentDate.Text);
            DateTime r2 = Convert.ToDateTime(ReturnDate.Text);
            int days = r2.Subtract(r1).Days;
            string t_bill = (p * days).ToString();
            string q = $"update CarBookingDtls set RentDate='{RentDate.Text}', ReturnDate='{ReturnDate.Text}', Total_cost='{t_bill}' where V_Id={VID}";
            sc.Open();
            SqlCommand cmd = new SqlCommand(q, sc);
            if (cmd.ExecuteNonQuery() > 0)
            {
                sc.Close();
                string q3 = $"select * from CarBookingDtls where V_Id={VID}";
                sc.Open();
                SqlCommand cmd1 = new SqlCommand(q3, sc);
                SqlDataReader dr1 = cmd1.ExecuteReader();
                if (dr1.Read())
                {
                    ShowRentdtval.Text = dr1["RentDate"].ToString();
                    ShowRetrndtval.Text = dr1["ReturnDate"].ToString();
                  Billval.Text=  dr1["Total_cost"].ToString();
                    rentval.Visible = false;
                    retuntval.Visible = false;
                    RentDate.Visible = false;
                    ReturnDate.Visible = false;
                    cancel.Visible = true;
                    Edit_dt.Visible = true;
                    Return.Visible = true;
                    update.Visible = false;
                    sc.Close();
                }


                Response.Write("<script>alert('Bokking Details Update SUccessfull')</script>");
            }

        }

        protected void Editdt_Click(object sender, EventArgs e)
        {
            rentval.Visible = true;
            retuntval.Visible = true;
            RentDate.Visible = true;
            ReturnDate.Visible = true;
            cancel.Visible = false;
            Edit_dt.Visible = false;
            Return.Visible = false;
            update.Visible = true;
            ViewState["edit"] = "yes";
        }

        protected void Return_Click(object sender, EventArgs e)
        {
            tb_pay.Visible = true;
            pay.Visible = true;
            cancel.Visible = false;
            update.Visible = false;
            Edit_dt.Visible = false;
            Return.Visible = false;
            string VID = Request.QueryString["V_id"];

            string q3 = $"select * from CarBookingDtls where V_Id={VID}";
            sc.Open();
            SqlCommand cmd1 = new SqlCommand(q3, sc);
            SqlDataReader dr1 = cmd1.ExecuteReader();
            if (dr1.Read())
            {
                DateTime R1 = Convert.ToDateTime(dr1["RentDate"]);
                DateTime R2 = Convert.ToDateTime(dr1["ReturnDate"]);
                DateTime cd = DateTime.Now;

                int tcost;
                if (R1 < cd) 
                {
                   
                    if (R2 <= cd)
                    {
                        int p = Convert.ToInt32(priceval.Text);
                        int d = cd.Subtract(R2).Days;
                         tcost = p * d;
                        total_lbl.Visible = true;
                        total_lbl.Text = $"Now Your Total Bill is {tcost}";

                    }
                    else
                    {
                        int p = Convert.ToInt32(priceval.Text);
                        int d = R2.Subtract(cd).Days;
                         tcost = p * d;
                        total_lbl.Visible = true;
                        total_lbl.Text = $"Now Your Total Bill is {tcost}";

                    }
                    ViewState["Rentdt"] = R1;
                    ViewState["Retndt"] = cd;
            
                    ViewState["t_bill"] = tcost;
                    sc.Close();
                  

                }

            }




        }

        protected void pay_Click(object sender, EventArgs e)
        {
            string VID = Request.QueryString["V_id"];

            int bill =  Convert.ToInt32(ViewState["t_bill"]);
          int tcost=  Convert.ToInt32(tb_pay.Text);
            if (bill == tcost)
            {
               string R1= ViewState["Rentdt"].ToString();
               string R2= ViewState["Retndt"].ToString();
                string Cid = Session["Cst_id"].ToString();
                using (SqlCommand command = new SqlCommand("Returncar", sc))
                {
                    // Set the command type to stored procedure
                    command.CommandType = CommandType.StoredProcedure;

                    // Add parameters to the command
                    
                    command.Parameters.AddWithValue("@vid", VID);
                    command.Parameters.AddWithValue("@cid", Cid);
                    command.Parameters.AddWithValue("@rentdt", R1);
                    command.Parameters.AddWithValue("@returndt", R2);
                    command.Parameters.AddWithValue("@totalp", tb_pay.Text);

                    // Open the connection
                    sc.Open();

                    // Execute the command (e.g., ExecuteNonQuery for non-query, ExecuteReader for queries)
                    // Example:
                    int i = command.ExecuteNonQuery();
                    if (i > 0)
                    {
                        Response.Write("<script>alert('Car Return Successfull')</script>");
                        Response.Redirect("~/Default.aspx");
                    }
                    else
                    {
                        Response.Write("<script>alert('Payment Transaction is Failed')</script>");
                    }
                    // Close the connection
                    sc.Close();
                }

            }
            else
            {
                Response.Write("<script>alert('Wrong Payment')</script>");

            }
        }
    }
}