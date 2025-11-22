<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="ListView.aspx.cs" Inherits="PortFolio.ListView" %>
<asp:Content ID="Content1" ContentPlaceHolderID="forTitle" runat="server">
    ListView
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="secondHeading" runat="server">
    ListView
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="mainContent" runat="server">
    <asp:DropDownList ID="DropDownList1" runat="server" AutoPostBack="True" OnSelectedIndexChanged="DropDownList1_SelectedIndexChanged"></asp:DropDownList>
    <asp:GridView ID="GridView1" runat="server"></asp:GridView>

</asp:Content>
