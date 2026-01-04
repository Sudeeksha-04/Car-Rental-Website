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
using System.Xml.Linq;

namespace CAR_Rental
{
    public partial class Forget_Pwd : System.Web.UI.Page
    {
        static string con = ConfigurationManager.ConnectionStrings["sqlcon"].ConnectionString;
        SqlConnection sc = new SqlConnection(con);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (ViewState["ch"] == null)
            {
                l_Email.Visible = true;
                tb_eml.Visible = true;
                email_btn.Visible = true;
           
            }
          
        }

        protected void submit(object sender, EventArgs e)
        {
            string q = $"select * from Registration where cst_eml='{tb_eml.Text}'";
            sc.Open();
            SqlCommand cmd = new SqlCommand(q, sc);
            SqlDataReader dr = cmd.ExecuteReader();
            if (dr.Read())
            {
                string name = dr["cst_name"].ToString();
                Session["eml"] = tb_eml.Text;
                try
                {
                    Mail_forcustomer(name, tb_eml.Text);
                    
                    l_Email.Visible = false;
                    tb_eml.Visible = false;
                    email_btn.Visible = false;
               
                    ViewState["ch"] = "yes";
                }
                catch(Exception)
                {
                    Response.Write("<script>alert('Please try again')</script>");
                }
               
                sc.Close();

            }
            else
            {
                Response.Write("<script>alert('Incorrect username')</script>");
            }


        }
        public void Mail_forcustomer(string name, string email)
        {
            string body = string.Empty;
            using (StreamReader reader = new StreamReader(Server.MapPath("~/Mail/ConfirmationEmail.html")))
            {
                body = reader.ReadToEnd();
            }

            body = body.Replace("{name}", name);
         
            body = body.Replace("{email}", email);

            

            using (MailMessage mail = new MailMessage())
            {
                mail.From = new MailAddress(maildts.Admin_email);
                mail.To.Add(email);
                mail.Subject = $"Change Your Password In rento";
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