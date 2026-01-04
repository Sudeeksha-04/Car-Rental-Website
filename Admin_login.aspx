<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="Admin_login.aspx.cs" Inherits="CAR_Rental.Admin_login" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
       .D{
           height:400px;
           width:400px;
           background-color:
               white;
           color:black;
  
       }
               .er{
                   color:black;
               }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
         <section class="banner_main">
        <div class="container">
           <div class="row d_flex">
              <div class="col-md-12">
                 <div class="text-bg">
                    <h1>FIND BEST CAR FOR RENT</h1>
                                 <div style="background-color:white; width:400px; height:400px; margin-left:350px;">
                                     <br />
                                     <h3 align="center">ADMIN LOGIN</h3>
                                     <hr />
                                     <asp:Label ID="usernm" runat="server" Text="Email" style="color:black;font-size:x-large"></asp:Label>
                                     
                                     <asp:TextBox ID="tb1" runat="server"></asp:TextBox><br /><br />
                                      <asp:Label ID="pws" runat="server" Text="Password" style="color:black;font-size:x-large" Height="16px" Width="381px"></asp:Label>
                                      <asp:TextBox ID="tb2" runat="server" ></asp:TextBox><br /> <br />
                                      <asp:Button ID="btn" runat="server" Text="Login" Height="27px" Width="86px" OnClick="login_btn"/>
                                 </div>
                      </div>
              </div>
           </div>
        </div>
   
         </section>
</asp:Content>
