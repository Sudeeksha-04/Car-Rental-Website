using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services.Description;
using System.Xml.Linq;

namespace CAR_Rental
{
    public partial class Admin_CustomerDtls : System.Web.UI.Page
    {
        static string con = ConfigurationManager.ConnectionStrings["sqlcon"].ConnectionString;
        SqlConnection sc = new SqlConnection(con);

        protected void Page_Load(object sender, EventArgs e)
        {
            string Cid = Request.QueryString["cid"];

            if (Session["Admin_email"] != null)
            {
                if (!IsPostBack)
                {
                    sub.Visible = false;
                    tb_sub.Visible = false;
                    msz.Visible = false;
                    tb_msz.Visible = false;
                    Send_msz.Visible = false;
                    string q = $"select * from Registration where customer_id={Cid}";
                    sc.Open();
                    SqlCommand cmd = new SqlCommand(q, sc);
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        cst_nm.Text = dr["cst_name"].ToString();
                        cst_eml.Text = dr["cst_eml"].ToString();
                        cst_phn.Text = dr["cst_contact"].ToString();
                        cst_age.Text = dr["cst_age"].ToString();
                        cst_gender.Text = dr["gender"].ToString();
                        cst_address.Text = dr["cst_address"].ToString();
                    }
                    else
                    {
                        Response.Write("<script>alert('Not Found')</script>");
                    }
                }
            }
            else
            {
                Response.Redirect("~/Admin_Login.aspx");
            }

        }

        protected void back_btn(object sender, EventArgs e)
        {
            Response.Redirect("~/Admin_CarBookingDtls");
        }

        protected void mailbtn_Click(object sender, EventArgs e)
        {
            sub.Visible = true;
            tb_sub.Visible = true;
            msz.Visible = true;
            tb_msz.Visible = true;
            Send_msz.Visible = true;
        }

        protected void send_Click(object sender, EventArgs e)
        {
            try
            {
                Mail_forcustomer(cst_eml.Text, tb_msz.Text, cst_nm.Text);
                Response.Redirect("~/Admin_CarBookingDtls.aspx");
            }
            catch(Exception)
            {
                Response.Write("<script>alert('Check Your Internet Connection')</script>");
                Response.Redirect("~/Admin_CarBookingDtls.aspx");

            }
        }
        public void Mail_forcustomer(string email, string Message, string name)
        {
            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/Mail/FromAdmin_Mail.html")))
            {
                body = reader.ReadToEnd();
            }

            body = body.Replace("{email}", email);
            body = body.Replace("{name}", name);
            body = body.Replace("{Message}", Message);

            using (MailMessage mail = new MailMessage())
            {
                mail.From = new MailAddress(maildts.Admin_email);
                mail.To.Add(email);
                mail.Subject = $"{tb_sub.Text}";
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










        }
    }