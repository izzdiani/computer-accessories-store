<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm208.aspx.cs" Inherits="ITD21203Test208.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <asp:Image ID="Image1" runat="server" ImageUrl="Images208/UniKL Tech Hub.png" Width="300px" />
        <br />
        <asp:Label ID="Label1" runat="server" Text="RM 0.00"></asp:Label>
        <div>
            <asp:DropDownList ID="DropDownList1" runat="server" AutoPostBack="True" OnSelectedIndexChanged="DropDownList1_SelectedIndexChanged">
                <asp:ListItem>mouse</asp:ListItem>
                <asp:ListItem>keyboard</asp:ListItem>
                <asp:ListItem>headphone</asp:ListItem>
                <asp:ListItem>web camera</asp:ListItem>
                <asp:ListItem>thumb drive</asp:ListItem>
                <asp:ListItem>speaker</asp:ListItem>
                <asp:ListItem>monitor</asp:ListItem>
                <asp:ListItem>desktop pc</asp:ListItem>
                <asp:ListItem>router</asp:ListItem>
            </asp:DropDownList>
            <br /><br />
            <asp:Label ID="Label2" runat="server" Text="Quantity : "></asp:Label>
            <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
            <br /><br />
            <asp:Button ID="Button1" runat="server" Text="Calculate" OnClick="Button1_Click" />
            <br /><br />
            <asp:Label ID="Label3" runat="server" Text="Total : RM 0.00"></asp:Label>
        </div>
    </form>
</body>
</html>
