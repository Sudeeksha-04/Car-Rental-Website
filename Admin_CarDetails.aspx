<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="Admin_CarDetails.aspx.cs" Inherits="CAR_Rental.Admin_CarDetails" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
           <section class="banner_main">
        <div class="container" style="padding-bottom:20px;">
           <div class="row d_flex">
              <div class="col-md-12">
                 <div class="text-bg">
                    <h1>FIND BEST CAR FOR RENT</h1>
                  </div>
                      <table class="table" style="background-color:white; color:black;">
  <thead>
    <tr>
      <th scope="col">Sr. No.</th>
      <th scope="col">Image</th>
      <th scope="col">Maker</th>
      <th scope="col">Model</th>
    
      <th scope="col">Rental Price</th>
      <th scope="col">Status</th>
      <th scope="col">Edit</th>
      <th scope="col">Delete</th>
    </tr>
  </thead>
  <tbody>
      <asp:Repeater ID="R1" runat="server">
          <ItemTemplate>
    <tr>
      
        <td><%# Eval("VID") %></td>
      <td><img src='<%# "images/" + Eval("Image") %>' height="150" width="200" alt="#"/></td>
      
      <td><%# Eval("Maker") %></td>
      <td><%# Eval("Model") %></td>
      <td><%# Eval("Price") %></td>
      <td><%# Eval("Status") %></td>
      <td><asp:LinkButton ID="linkBtn_update" runat="server" PostBackUrl='<%# "~/PostCar.aspx?v_id=" + Eval("VID") %>' Text="Edit" BackColor="Black" style="color:white; text-align:center;" Width="93px" Height="32px"></asp:LinkButton></td>
      <td><asp:LinkButton ID="linkBtn_delete" runat="server" PostBackUrl='<%# "~/PostCar.aspx?Vid=" + Eval("VID") %>' Text="Delete" BackColor="Black" style="color:white; text-align:center;" Width="93px" Height="32px"></asp:LinkButton></td>
     </tr>
     </ItemTemplate></asp:Repeater>
      </tbody>
</table>
                  <br />
 <center>                 <asp:Button ID="add_btn" runat="server" Text="ADD NEW CAR" style="color:black; font-size:x-large"/></center>
                  <br />
                  <br />
           </div>
           </div>
        </div>
   
         </section>
</asp:Content>
