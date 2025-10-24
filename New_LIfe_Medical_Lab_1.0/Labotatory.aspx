<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Labotatory.aspx.cs" Inherits="New_LIfe_Medical_Lab_1._0.Labotatory" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .auto-style1 {
            width: 68%;
        }
        .auto-style2 {
            width: 180px;
        }
        .auto-style3 {
            width: 333px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
             <asp:LinkButton ID="lnkbtn" runat="server" PostBackUrl="~/Patients.aspx">Patients</asp:LinkButton>  ||
   <asp:LinkButton ID="LinkButton1" runat="server" PostBackUrl="~/Tests.aspx">Tests</asp:LinkButton> |||
   <asp:LinkButton ID="LinkButton2" runat="server" PostBackUrl="~/Results.aspx">Labs</asp:LinkButton>  ||

            <table class="auto-style1">
                <tr>
                           <td>&nbsp;</td>
                    <td>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<strong>Laborarty Details</strong>&nbsp;</td>
                </tr>
                <tr>
                    <td class="auto-style2">Agent Name:</td>
                    <td class="auto-style3">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:TextBox ID="TextName" runat="server"></asp:TextBox>
                    </td>
                    <td>&nbsp;</td>
                </tr>
                <tr>
                    <td class="auto-style2">&nbsp;</td>
                    <td class="auto-style3">
                        &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:Button ID="AddAgent" runat="server" Text="Save " OnClick="AddAgent_Click" />
                    </td>
                    <td>&nbsp;</td>
                </tr>
            </table>
            <asp:GridView ID="GridLab" runat="server" AutoGenerateColumns="false" >
                <Columns>

          <asp:TemplateField HeaderText="Agent ID">
          <ItemTemplate>
   <asp:Label ID="lblid" runat="server" Text='<%#Eval("Agentid")%>'></asp:Label>
           </ItemTemplate>
          </asp:TemplateField>

      <asp:TemplateField HeaderText="Agent Name">
          <ItemTemplate>
   <asp:Label ID="lblname" runat="server" Text='<%#Eval("AgentName")%>'></asp:Label>
           </ItemTemplate>
          </asp:TemplateField>

                </Columns>
            </asp:GridView>
        </div>
    </form>
</body>
</html>
