<%@ Page Title="" Language="C#" MasterPageFile="~/Site1.Master" AutoEventWireup="true" CodeBehind="FeedBack.aspx.cs" Inherits="PortFolio.FeedBack" %>
<asp:Content ID="Content1" ContentPlaceHolderID="forTitle" runat="server">
    FeedBack
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="secondHeading" runat="server">
    FeedBack
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="mainContent" runat="server">
    <table>
        <tr>
            <td>
                <asp:Label ID="Label1" runat="server" Text="Name"></asp:Label>
            </td>
            <td>
                <asp:TextBox ID="TextBox1" runat="server" timeout=""></asp:TextBox>
            </td>
            <td>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="TextBox1" ErrorMessage="Provide the name"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td>
                <asp:Label ID="Label2" runat="server" Text="Email"></asp:Label>
            </td>
            <td>
                <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>
            </td>
            <td>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="TextBox2" ErrorMessage="Provide the email"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td>
                <asp:Label ID="Label3" runat="server" Text="Feedback"></asp:Label>
            </td>
            <td>
                
                <textarea id="TextArea1" cols="20" rows="2" runat="server"></textarea>
            </td>
            <td>
                <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="TextArea1" ErrorMessage="Provide the feedback"></asp:RequiredFieldValidator>
            </td>
        </tr>
        <tr>
            <td>
                <asp:Button ID="Button1" runat="server" Text="Submit" OnClick="Button1_Click" />

            </td>
           
            
        </tr>
        <tr>
            <td colspan="2">
                <asp:Label ID="Label4" runat="server" Text=""></asp:Label>
            </td>
        </tr>
        <script>
    setTimeout(function () {
        document.getElementById('<%= Label4.ClientID %>').innerText = "";
    }, 10000); // 10000 ms = 10 seconds
        </script>

    </table>
</asp:Content>
