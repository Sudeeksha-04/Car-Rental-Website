<%@ Page Title="" Language="C#" MasterPageFile="~/Customer.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="CAR_Rental.Default" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .D{
            height:500px;
            width:400px;
            background-color:white;
            color:black;
            margin-left:65px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    

      <div  class="car">
         <div class="container">
            <div class="row">
               <div class="col-md-12">
                  <div class="titlepage">
                     <h2>VARIETY OF CARS </h2>
                     <span>Enjoy with variety of cars. We look forward to serving you the best cars.
                     </span>
                  </div>
               </div>
            </div>
            <div class="row">
              
                <asp:Repeater ID="R1" runat="server">
                    <ItemTemplate>
                       
                <div class="col-md-4 padding_leri">
                  <div class="car_box">
                     <figure><img src='<%# "images/" + Eval("Image") %>' alt="#"/></figure>
                    <a href='<%# "CarBooking.aspx?Vid=" +Eval("VID") %>'><h3><%# Eval("Model") %></h3></a> 
                  </div>
               </div>
                        </ItemTemplate>
                    </asp:Repeater>
          
            </div>
         </div>
      </div>
</asp:Content>
