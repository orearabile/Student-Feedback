<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="Logout.aspx.cs" Inherits="PortFolio.Logout" %>
<asp:Content ID="Content1" ContentPlaceHolderID="forTitle" runat="server">
    Logout
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="secondHeading" runat="server">
    Logout
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="mainContent" runat="server">
    <table>
        <tr>
            <td>
                <asp:Label ID="Label1" runat="server" Text="Are you sure you want to leave?"></asp:Label>
            </td>
        </tr>
        <tr>
            <td>
                 <asp:Button ID="Button1" runat="server" Text="Yes" OnClick="Button1_Click" />
                 <asp:Button ID="Button2" runat="server" Text="No" OnClick="Button2_Click" />
            </td>
        </tr>
    </table>
</asp:Content>
