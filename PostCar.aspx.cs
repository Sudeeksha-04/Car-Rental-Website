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
    public partial class PostCar : System.Web.UI.Page
    {
        static string con = ConfigurationManager.ConnectionStrings["sqlcon"].ConnectionString;
        SqlConnection sc = new SqlConnection(con);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["Admin_email"] != null)
            {
                
                string vid = Request.QueryString["v_id"];
                string VID = Request.QueryString["Vid"];
                if (VID != null)
                {
                    string q = $"delete from CarDtls where VID={VID}";
                    sc.Open();
                    SqlCommand cmd = new SqlCommand(q, sc);
                    if (cmd.ExecuteNonQuery() > 0)
                    {
                        Response.Redirect("~/Admin_CarDetails.aspx");
                    }
                    else
                    {
                        Response.Write("<script>alert('Car Not Deleted')</script>");

                    }
                }
                Cancle_btn.Visible = false;
                Update_btn.Visible = false;
                if (vid != null)
                {
                    if (!IsPostBack)
                    {


                        Button1.Visible = false;
                        string q = $"select * from CarDtls where VID={vid}";
                        sc.Open();
                        SqlCommand cd = new SqlCommand(q, sc);
                        SqlDataReader dr = cd.ExecuteReader();
                        if (dr.Read())
                        {

                            tb_Maker.Text = dr["Maker"].ToString();
                            tb_model.Text = dr["Model"].ToString();
                            tb_prise.Text = dr["Price"].ToString();
                            string st = dr["Status"].ToString();
                            if (st == "Rented")
                            {
                                Response.Write("<script>alert('This Car Is On Rent So You Can Not Edit These Details')</script>");
                                Response.Redirect("/Admin_CarDetails.aspx");
                            }

                            sc.Close();
                        }
                    }
                    Cancle_btn.Visible = true;
                    Update_btn.Visible = true;

                }
            }
            else
            {
                Response.Redirect("~/Admin_Login.aspx");
            }
        }
        protected void Postcar(object sender, EventArgs e)
        {
            string q = $"insert into CarDtls values('{tb_Maker.Text}','{tb_model.Text}','{tb_prise.Text}','{car_img.FileName}','Available')";
            sc.Open();
            SqlCommand cmd=new SqlCommand(q,sc);
            int i = cmd.ExecuteNonQuery();
            if (i > 0)
            {
                string path = Server.MapPath("~/images/");
                car_img.SaveAs(path + car_img.FileName);
                Response.Redirect("/Admin_CarDetails.aspx");
            }
            else
            {
                Response.Write("<script>alert('Car Not Posted')</script>");
            }

        }

        protected void Cancle_btn_Click(object sender, EventArgs e)
        {
            Response.Redirect("/Admin_CarDetails.aspx");
        }

        protected void Update_btn_Click(object sender, EventArgs e)
        {
            string vid = Request.QueryString["v_id"];

            string q = $"update CarDtls set Maker='{tb_Maker.Text}', Model='{tb_model.Text}', Price='{tb_prise.Text}', Image='{car_img.FileName}' where VID={vid}";
            string q1 = $"update CarDtls set Maker='{tb_Maker.Text}', Model='{tb_model.Text}', Price='{tb_prise.Text}' where VID={vid}";
            sc.Open();
            if (car_img.FileName != "")
            {
                SqlCommand cmd = new SqlCommand(q, sc);
                if (cmd.ExecuteNonQuery() > 0)
                {
                    Response.Redirect("~/Admin_CarDetails.aspx");
                }
                else
                {
                    Response.Write("<script>alert('Car Details Not Updated')</script>");
                }
            }
            else
            {
                SqlCommand cmd1 = new SqlCommand(q1, sc);
                if (cmd1.ExecuteNonQuery() > 0)
                {
                    Response.Redirect("~/Admin_CarDetails.aspx");
                }
                else
                {
                    Response.Write("<script>alert('Car Details Not Updated')</script>");
                }
            }
            sc.Close();
        }
    }
}