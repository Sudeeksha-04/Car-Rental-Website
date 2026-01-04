using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Services.Description;

namespace CAR_Rental
{
    public partial class Contact : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }
         
        protected void send_Click(object sender, EventArgs e)
        {
            try
            {
                Mail_forcustomer(tb_fnm.Text, tb_lnm.Text, tb_eml.Text, tb_msz.Text, tb_msz.Text);
                Response.Redirect("~/Default.aspx");
            }
            catch(Exception)
            {
                Response.Write("<script>alert('try Again')</script>");

            }
        }
      
        public void Mail_forcustomer(string First_name,string Last_name, string email, string Message, string Sub)
        {
            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/Mail/ContactPage.html")))
            {
                body = reader.ReadToEnd();
            }

            body = body.Replace("{First_name}", First_name);
            body = body.Replace("{Last_name}",Last_name);
            body = body.Replace("{email}", email);
            
            body = body.Replace("{Message}", Message);

            using (MailMessage mail = new MailMessage())
            {
                mail.From = new MailAddress(maildts.Admin_email);
                mail.To.Add(maildts.Admin_email);
                mail.Subject = $"{Sub}";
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