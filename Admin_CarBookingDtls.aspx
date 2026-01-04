<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="Admin_CarBookingDtls.aspx.cs" Inherits="CAR_Rental.Admin_CarBookingDtls" %>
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
      <th scope="col">Customer Id</th>
      <th scope="col">Rent Date</th>
      <th scope="col">Rent Return</th>
      <th scope="col">Booking Date</th>
      <th scope="col">Customer Details</th>
   
    </tr>
  </thead>
  <tbody>
      <asp:Repeater ID="R1" runat="server">
          <ItemTemplate>
      
    <tr>
      
        <td><%# Eval("V_Id") %></td>
         <td><%# Eval("Customer_Id") %></td>
            <td><%# Eval("Booking_dt") %></td>
        <td><%# Eval("RentDate") %></td>
        <td><%# Eval("ReturnDate") %></td>
    <td><asp:LinkButton ID="link1" runat="server" Text="Details" PostBackUrl='<%# "~/Admin_CustomerDtls.aspx?cid="+ Eval("customer_id") %>'></asp:LinkButton></td>
     </tr>
    </ItemTemplate>
      </asp:Repeater>
     </tbody>
</table>
                  <br />
                  <br />
                  <br />
           

              </div>
           </div>
        </div>
   
         </section>
</asp:Content>
