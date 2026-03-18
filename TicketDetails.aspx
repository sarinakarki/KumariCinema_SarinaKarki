<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="TicketDetails.aspx.cs" Inherits="WebApplication1.TicketDetails" MasterPageFile="~/Site.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager runat="server" ID="ScriptManager1" />
    <div style="max-width: 1200px; margin: 0 auto; padding: 20px;">
        <asp:Label runat="server" ID="lblMessage" Visible="false" style="display: block; margin-bottom: 15px; padding: 12px 16px; border-radius: 4px; background-color: #c6f6d5; color: #22543d; border: 1px solid #9ae6b4; font-weight: 500;"></asp:Label>

        <div style="background: white; border-radius: 8px; padding: 30px; box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);">
            <h2 style="color: #1a202c; font-size: 28px; font-weight: 700; margin: 0 0 10px 0; padding-bottom: 15px; border-bottom: 3px solid #667eea;">Tickets</h2>
            
            <div style="margin: 25px 0; display: flex; gap: 10px; align-items: center; flex-wrap: wrap;">
                <asp:TextBox runat="server" ID="txtSearch" Width="300" Placeholder="Search tickets..." style="padding: 10px 12px; border: 1px solid #cbd5e0; border-radius: 4px; font-size: 0.95rem;" />
                <asp:Button runat="server" ID="btnSearch" Text="Search" OnClick="btnSearch_Click" style="padding: 10px 20px; background-color: #667eea; color: white; border: none; border-radius: 4px; cursor: pointer; font-weight: 500;" />
            </div>

            <asp:GridView runat="server" ID="gvTickets" AutoGenerateColumns="false" GridLines="None" style="width: 100%; border-collapse: collapse; background-color: white;">
                <HeaderStyle BackColor="#667eea" ForeColor="White" Font-Bold="true" Height="50px" />
                <RowStyle BackColor="White" Height="45px" />
                <AlternatingRowStyle BackColor="#f7fafc" />
                <Columns>
                    <asp:BoundField DataField="TicketID" HeaderText="ID" Visible="false" />
                    <asp:BoundField DataField="TicketNumber" HeaderText="Ticket#" />
                    <asp:BoundField DataField="TicketStatus" HeaderText="Status" />
                    <asp:BoundField DataField="TicketType" HeaderText="Type" />
                    <asp:BoundField DataField="MovieTitle" HeaderText="Movie" />
                    <asp:BoundField DataField="ShowTimeDisplay" HeaderText="Show Time" />
                    <asp:BoundField DataField="TheatreName" HeaderText="Theatre" />
                    <asp:BoundField DataField="HallName" HeaderText="Hall" />
                    <asp:BoundField DataField="SeatDisplay" HeaderText="Seat" />
                    <asp:BoundField DataField="PriceAmount" HeaderText="Price" DataFormatString="{0:C2}" />
                </Columns>
            </asp:GridView>
        </div>
    </div>
    <style>
        body { background-color: #f5f7fa; }
        #gvTickets td { padding: 12px 15px; border-bottom: 1px solid #e2e8f0; color: #2d3748; font-size: 0.95rem; }
        #gvTickets tr:hover { background-color: #edf2f7; }
        #gvTickets tr:last-child td { border-bottom: none; }
        #btnSearch:hover { background-color: #764ba2; }
        @media (max-width: 768px) { div[style*="grid-template-columns"] { grid-template-columns: 1fr !important; } }
    </style>
</asp:Content>