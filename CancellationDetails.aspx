<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="CancellationDetails.aspx.cs" Inherits="WebApplication1.CancellationDetails" MasterPageFile="~/Site.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager runat="server" ID="ScriptManager1" />
    <div style="max-width: 1200px; margin: 0 auto; padding: 20px;">
        <asp:Label runat="server" ID="lblMessage" Visible="false" style="display: block; margin-bottom: 15px; padding: 12px 16px; border-radius: 4px; background-color: #c6f6d5; color: #22543d; border: 1px solid #9ae6b4; font-weight: 500;"></asp:Label>

        <div style="background: white; border-radius: 8px; padding: 30px; box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);">
            <h2 style="color: #1a202c; font-size: 28px; font-weight: 700; margin: 0 0 10px 0; padding-bottom: 15px; border-bottom: 3px solid #667eea;">Cancellations</h2>
            
            <div style="margin: 15px 0 25px 0; display: flex; gap: 10px; align-items: center; flex-wrap: wrap;">
                <asp:TextBox runat="server" ID="txtReasonFilter" Width="320px" Placeholder="Search reason..." CssClass="input-box" />
                <asp:TextBox runat="server" ID="txtFromDate" Width="160px" Placeholder="From (yyyy-MM-dd)" CssClass="input-box" />
                <asp:TextBox runat="server" ID="txtToDate" Width="160px" Placeholder="To (yyyy-MM-dd)" CssClass="input-box" />
                <asp:DropDownList runat="server" ID="ddlStatusFilter" Width="160px" CssClass="input-box">
                    <asp:ListItem Value="">All Statuses</asp:ListItem>
                    <asp:ListItem Value="Processed">Processed</asp:ListItem>
                    <asp:ListItem Value="Pending">Pending</asp:ListItem>
                </asp:DropDownList>

                <asp:Button runat="server" ID="btnFilter" Text="Filter" OnClick="btnFilter_Click" style="padding: 10px 16px; background-color:#667eea; color:white; border:none; border-radius:6px; cursor:pointer; font-weight:600;" />
                <asp:Button runat="server" ID="btnClearFilters" Text="Clear" OnClick="btnClearFilters_Click" style="padding: 10px 16px; background-color:#e5e7eb; color:#111827; border:none; border-radius:6px; cursor:pointer; font-weight:600;" />

                <div style="flex:1"></div>
                <asp:Button runat="server" ID="btnRefresh" Text="Refresh" OnClick="btnRefresh_Click" style="padding: 10px 20px; background-color: #667eea; color: white; border: none; border-radius: 4px; cursor: pointer; font-weight: 500;" />
            </div>

            <asp:GridView runat="server" ID="gvCancellations" AutoGenerateColumns="false" OnRowCommand="gvCancellations_RowCommand" GridLines="None" style="width: 100%; border-collapse: collapse; background-color: white;" AllowPaging="true" PageSize="20" OnPageIndexChanging="gvCancellations_PageIndexChanging">
                <HeaderStyle BackColor="#667eea" ForeColor="White" Font-Bold="true" Height="50px" />
                <RowStyle BackColor="White" Height="45px" />
                <AlternatingRowStyle BackColor="#f7fafc" />
                <Columns>
                    <asp:BoundField DataField="CancellationID" HeaderText="ID" Visible="false" />
                    <asp:BoundField DataField="CancellationTime" HeaderText="Time" DataFormatString="{0:yyyy-MM-dd HH:mm}" />
                    <asp:BoundField DataField="CancellationReason" HeaderText="Reason" />
                    <asp:BoundField DataField="CancellationStatus" HeaderText="Status" />
                </Columns>
            </asp:GridView>
        </div>
    </div>
    <style>
        body { background-color: #f5f7fa; }
        #gvCancellations td { padding: 12px 15px; border-bottom: 1px solid #e2e8f0; color: #2d3748; font-size: 0.95rem; }
        #gvCancellations tr:hover { background-color: #edf2f7; }
        #gvCancellations tr:last-child td { border-bottom: none; }
        #btnRefresh:hover { background-color: #764ba2; }
    </style>
</asp:Content>