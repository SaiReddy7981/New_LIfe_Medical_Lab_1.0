<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Results.aspx.cs" Inherits="New_LIfe_Medical_Lab_1._0.Results" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        .auto-style1 {
            width: 100%;
            height: 214px;
        }
        .auto-style2 {
            width: 329px;
        }
        .auto-style3 {
            width: 284px;
        }
        .auto-style4 {
            width: 262px;
        }
        .auto-style5 {
            width: 284px;
            height: 64px;
        }
        .auto-style6 {
            width: 329px;
            height: 64px;
        }
        .auto-style7 {
            width: 262px;
            height: 64px;
        }
        .auto-style8 {
            height: 64px;
        }
        .auto-style9 {
            width: 284px;
            height: 53px;
        }
        .auto-style10 {
            width: 329px;
            height: 53px;
        }
        .auto-style11 {
            width: 262px;
            height: 53px;
        }
        .auto-style12 {
            height: 53px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:LinkButton ID="lnkbtn" runat="server" PostBackUrl="~/Patients.aspx">Patients</asp:LinkButton>  ||
              <asp:LinkButton ID="LinkButton1" runat="server" PostBackUrl="~/Tests.aspx">Tests</asp:LinkButton> |||
              <asp:LinkButton ID="LinkButton2" runat="server" PostBackUrl="~/Labotatory.aspx">Labs</asp:LinkButton>  ||
            <br />
            <table class="auto-style1">
                <tr>
   <td class="auto-style3"> &nbsp;&nbsp;&nbsp;&nbsp; Patient ID :
       <asp:DropDownList ID="DropDownPatient" runat="server"
 AutoPostBack="True" OnSelectedIndexChanged="DropDownPatient_SelectedIndexChanged"></asp:DropDownList>
         </td>
<td class="auto-style2">&nbsp;&nbsp;&nbsp;&nbsp;Patient Name: <asp:TextBox ID="TextpatientName" runat="server" ReadOnly="True"></asp:TextBox></td>
<td class="auto-style4"> &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
Result:<asp:DropDownList ID="ddlresult" runat="server">
     <asp:ListItem>-select-</asp:ListItem>
     <asp:ListItem>positive</asp:ListItem>
     <asp:ListItem>negative</asp:ListItem>
 </asp:DropDownList></td>
<td>&nbsp;&nbsp;&nbsp;&nbsp; Test code :<asp:DropDownList ID="ddlTests" runat="server" Height="19px" Width="87px" AutoPostBack="True" OnSelectedIndexChanged="ddlTests_SelectedIndexChanged"></asp:DropDownList>
         </td>
                    <td>&nbsp;</td>
                </tr>
                <tr>
                    <td class="auto-style5">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; Agent ID:
       <asp:DropDownList ID="ddlAgent" runat="server"
 AutoPostBack="True" OnSelectedIndexChanged="ddlAgent_SelectedIndexChanged"></asp:DropDownList>
                    </td>
                    <td class="auto-style6">&nbsp;Agent Name:&nbsp;&nbsp;&nbsp; &nbsp;<asp:TextBox ID="TextAgentName" runat="server" ReadOnly="True" BorderColor="#CC6699" BorderStyle="Inset" BorderWidth="2px"></asp:TextBox></td>
                    <td class="auto-style7"></td>
                    <td class="auto-style8">&nbsp;&nbsp;&nbsp;&nbsp; Test : <asp:TextBox ID="TextTestName" runat="server" ></asp:TextBox></td>
                    <td class="auto-style8"></td>
                </tr>
                <tr>
                    <td class="auto-style3">&nbsp;</td>
                    <td class="auto-style2">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; TestsName:&nbsp; <asp:TextBox ID="FinalTestName" runat="server" ></asp:TextBox></td>
                    <td class="auto-style4">&nbsp;&nbsp;&nbsp;&nbsp; Cost:&nbsp; <asp:TextBox ID="TextTestCost" runat="server"></asp:TextBox></td>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                </tr>
                <tr>
                    <td class="auto-style9"></td>
                    <td class="auto-style10">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                        <asp:Button ID="BtnSaveResult" runat="server" Text="Save" Width="134px" style="background-color:Lightgreen;" OnClick="BtnSaveResult_Click"/>
                    </td>
                    <td class="auto-style11"></td>
                    <td class="auto-style12"></td>
                    <td class="auto-style12"></td>
                </tr>
            </table>
            <br />
            <br />

            <asp:Label ID="lblmsg" runat="server" />
            &nbsp;&nbsp;              
            <br />
            <br />

            <br />
<asp:GridView ID="GridResults" runat="server" AutoGenerateColumns="false" 
    CssClass="gridview" GridLines="Both" CellPadding="4">
    <Columns>
        <asp:BoundField DataField="ResultId" HeaderText="Result ID" />
        <asp:BoundField DataField="PatientId" HeaderText="Patient ID" />
        <asp:BoundField DataField="PatientName" HeaderText="Patient Name" />
        <asp:BoundField DataField="AgentId" HeaderText="Agent ID" />
        <asp:BoundField DataField="AgentName" HeaderText="Agent Name" />
        <asp:BoundField DataField="Result" HeaderText="Result" />
        <asp:BoundField DataField="TestCode" HeaderText="Test Code" />
        <asp:BoundField DataField="TestName" HeaderText="Test Name" />
        <asp:BoundField DataField="Bill" HeaderText="Bill" DataFormatString="{0:C}" />
    </Columns>
</asp:GridView>

        </div>
    </form>
</body>
</html>
