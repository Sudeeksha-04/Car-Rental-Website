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

namespace CAR_Rental
{
    public partial class Registration : System.Web.UI.Page
    {
        static string con = ConfigurationManager.ConnectionStrings["sqlcon"].ConnectionString;
        SqlConnection sc = new SqlConnection(con);
        protected void Page_Load(object sender, EventArgs e)
        {
            Label_otp.Visible = false;
            Tb_otp.Visible = false;
            submit.Visible = false;
            Resendbtn.Visible = false;
        }
        
    
        protected void dob_TextChanged(object sender, EventArgs e)
        {
            DateTime db = DateTime.Parse(dob.Text);
            DateTime cd = DateTime.Now;
            int Tage = cd.Subtract(db).Days;
            int Ages = Tage / 356;

            age.Text = Ages.ToString();
        }

     
        protected void Button1_Click(object sender, EventArgs e)
        {
            if (Name.Text != null && email.Text != null && pwd.Text != null && phone.Text != null && dob.Text != null && age.Text != null && Address.Text != null && gender.SelectedItem != null)
            {


                Label_otp.Visible = true;
                Tb_otp.Visible = true;
                submit.Visible = true;
                Resendbtn.Visible = Resendbtn.Visible = false;
                string otp = OTP();
                Session["Otp"] = otp;
                OTPMail(email.Text, otp);
                Response.Write("<script>alert('Check Your Email And Verify Otp')</script/>");
            }
            else
            {
                Response.Write("<script>alert('Please Fill All Fields')</script/>");

            }
        }
        public void OTPMail(string email, string otp)
        {
            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/Mail/SendOtp.html")))
            {
                body = reader.ReadToEnd();
            }

            body = body.Replace("{otp}", otp);
          
            using (MailMessage mail = new MailMessage())
            {
                mail.From = new MailAddress(maildts.Admin_email);
                mail.To.Add(email);
                mail.Subject = "OTP Verification";
                mail.Body = body;
                mail.IsBodyHtml = true;
                 using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                {
                    smtp.Credentials = new NetworkCredential(maildts.Admin_email, maildts.App_pwd);
                    smtp.EnableSsl = true;
                    smtp.Send(mail);
                }
            }
        }
        public string OTP()
        {
            const string chars = "0123456789";
            Random rm = new Random();

            string otp=new string(Enumerable.Repeat(chars, 4).Select(s => s[rm.Next(s.Length)]).ToArray() );
            return otp;
        }
     

        protected void Register(object sender, EventArgs e)
        {
            if (Tb_otp.Text == Session["Otp"].ToString())
            {
                 
                sc.Open();
                string q = $"insert into Registration values('{Name.Text}','{email.Text}','{phone.Text}','{pwd.Text}','{dob.Text}','{age.Text}','{Address.Text}','{gender.Text}',0)";
                SqlCommand cmd = new SqlCommand(q, sc);
                if (cmd.ExecuteNonQuery() > 0)
                {
                    Response.Redirect("~/Default.aspx");
                }
                else
                {
                    Response.Write("<script>alert('Registration Unsuccessfull')</script>");

                }
            }
            else
            {
                Response.Write("<script>alert('Incorrect Otp')</script>");
            }
        }

        protected void Resendbtn_Click(object sender, EventArgs e)
        {
            Button1_Click(sender, e);
        }
    }
}