<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="BookingDetails.aspx.cs" Inherits="WebApplication1.BookingDetails" MasterPageFile="~/Site.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager runat="server" ID="ScriptManager1" />
    <asp:HiddenField runat="server" ID="hdnCancelReason" />
    <script type="text/javascript">
        function promptCancel(button) {
            var reason = prompt('Please enter a reason for cancellation:');
            if (reason === null) return false; // user pressed Cancel
            reason = reason.trim();
            if (reason.length === 0) {
                alert('Cancellation reason is required.');
                return false;
            }
            var fld = document.getElementById('<%= hdnCancelReason.ClientID %>');
            if (fld) fld.value = reason;

            // Return true so the server-side button click / RowCommand fires
            return true;
        }
    </script>
    <div style="max-width: 1200px; margin: 20px auto; padding: 24px;">
        <asp:Label runat="server" ID="lblMessage" Visible="false"></asp:Label>

        <div style="background: white; border-radius: 8px; padding: 28px; box-shadow: 0 6px 24px rgba(16,24,40,0.06);">
            <h2 style="color: #111827; font-size: 32px; font-weight: 800; margin: 0 0 14px 0;">Bookings</h2>
            <div style="height:4px; width:100%; background: linear-gradient(90deg,#667eea,#764ba2); margin-bottom: 22px; border-radius:2px;"></div>

            <div style="display:flex; align-items:center; gap:12px; flex-wrap:wrap; margin-bottom:20px;">
                <asp:TextBox runat="server" ID="txtSearch" Width="100%" Placeholder="Search by confirmation number or movie..." CssClass="input-box" />
                <asp:Button runat="server" ID="btnSearch" Text="Search" OnClick="btnSearch_Click" style="padding:9px 16px; background-color:#667eea; color:white; border:none; border-radius:6px; cursor:pointer; font-weight:600;" />
                <asp:Button runat="server" ID="btnNew" Text="Add New Booking" OnClick="btnNew_Click" style="padding:9px 16px; background-color:#34d399; color:white; border:none; border-radius:6px; cursor:pointer; font-weight:600;" />
                <div style="flex:1"></div>
            </div>

            <asp:GridView runat="server" ID="gvBookings" AutoGenerateColumns="false" OnRowCommand="gvBookings_RowCommand" GridLines="None" DataKeyNames="BookingID" style="width:100%; border-collapse:collapse;">
                <HeaderStyle BackColor="#5563d6" ForeColor="White" Font-Bold="true" Height="54px" />
                <RowStyle BackColor="White" Height="52px" />
                <AlternatingRowStyle BackColor="#f8fafc" />
                <Columns>
                    <asp:BoundField DataField="BookingID" HeaderText="ID" Visible="false" />
                    <asp:BoundField DataField="ConfirmationNumber" HeaderText="Confirmation" />
                    <asp:BoundField DataField="ReservationDate" HeaderText="Reservation Date" DataFormatString="{0:yyyy-MM-dd}" />
                    <asp:BoundField DataField="MovieTitle" HeaderText="Movie" />
                    <asp:BoundField DataField="ShowDate" HeaderText="Show Date" DataFormatString="{0:yyyy-MM-dd}" />

                    <asp:TemplateField HeaderText="Status">
                        <ItemTemplate>
                            <span style='<%# GetStatusStyle(Eval("BookingStatus")) %>'>
                                <%# GetStatusText(Eval("BookingStatus")) %>
                            </span>
                        </ItemTemplate>
                    </asp:TemplateField>

                    <asp:TemplateField HeaderText="Actions">
                        <ItemTemplate>
                            <asp:HyperLink runat="server" Text="View" NavigateUrl='<%# Eval("BookingID", "BookingView.aspx?id={0}") %>' style="padding:6px 10px; margin-right:6px; background:#3490dc; color:white; border-radius:6px; text-decoration:none; display:inline-block;" />
                            <asp:Button runat="server" Text="Cancel" CommandName="CancelBooking" CommandArgument='<%# Eval("BookingID") %>' OnClientClick="return promptCancel(this);" Enabled='<%# IsBookingActive(Eval("BookingStatus")) %>' style="padding:6px 10px; margin-right:6px; background:#f97316; color:white; border-radius:6px; border:none; font-weight:600;" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>

        <asp:Panel runat="server" ID="pnlDetails" Style="margin-top:24px; background: #ffffff; border-radius: 12px; padding: 30px; box-shadow: 0 10px 30px rgba(16,24,40,0.1); border: 1px solid #e5e7eb;">
            <div style="display:flex; justify-content:space-between; align-items:center; margin-bottom:18px;">
                <h3 runat="server" id="detailHeader" style="margin:0; color:#111827; font-size:22px; font-weight:800;">Add / Edit Booking</h3>
                <div>
                    <asp:Button runat="server" ID="btnCancelTop" Text="Close" OnClick="btnCancel_Click" style="padding:8px 14px; background:#e5e7eb; color:#111827; border-radius:8px; border:none; font-weight:700;" />
                </div>
            </div>

            <div style="display:grid; grid-template-columns: 1fr 1fr; gap:18px; max-width:1000px;">
                <div>
                    <label style="display:block; font-weight:600; margin-bottom:8px; color:#374151;">Movie</label>
                    <asp:DropDownList runat="server" ID="ddlMovies" AutoPostBack="true" OnSelectedIndexChanged="ddlMovies_SelectedIndexChanged" CssClass="input-box" />
                </div>

                <div>
                    <label style="display:block; font-weight:600; margin-bottom:8px; color:#374151;">Theatre</label>
                    <asp:DropDownList runat="server" ID="ddlTheatres" AutoPostBack="true" OnSelectedIndexChanged="ddlTheatres_SelectedIndexChanged" Enabled="false" CssClass="input-box" />
                </div>

                <div>
                    <label style="display:block; font-weight:600; margin-bottom:8px; color:#374151;">Hall</label>
                    <asp:DropDownList runat="server" ID="ddlHalls" AutoPostBack="true" OnSelectedIndexChanged="ddlHalls_SelectedIndexChanged" Enabled="false" CssClass="input-box" />
                </div>

                <div>
                    <label style="display:block; font-weight:600; margin-bottom:8px; color:#374151;">Show</label>
                    <asp:DropDownList runat="server" ID="ddlShows" AutoPostBack="true" OnSelectedIndexChanged="ddlShows_SelectedIndexChanged" Enabled="false" CssClass="input-box" />
                </div>

                <div>
                    <label style="display:block; font-weight:600; margin-bottom:8px; color:#374151;">User</label>
                    <asp:DropDownList runat="server" ID="ddlUsers" CssClass="input-box" />
                </div>

                <div>
                    <label style="display:block; font-weight:600; margin-bottom:8px; color:#374151;">Payment Method</label>
                    <asp:DropDownList runat="server" ID="ddlPaymentMethod" CssClass="input-box">
                        <asp:ListItem Value="Card">Card</asp:ListItem>
                        <asp:ListItem Value="Cash">Cash</asp:ListItem>
                        <asp:ListItem Value="Mobile">Mobile</asp:ListItem>
                    </asp:DropDownList>
                </div>

                <div style="grid-column: 1 / -1;">
                    <label style="display:block; font-weight:600; margin-bottom:8px; color:#374151;">Seats</label>
                    <asp:Literal runat="server" ID="lblSeatInstruction" Text="Please select a show first."></asp:Literal>
                    <div style="margin-top:8px;">
                        <asp:CheckBoxList runat="server" ID="cblSeats" RepeatColumns="6" OnSelectedIndexChanged="cblSeats_SelectedIndexChanged" AutoPostBack="true" />
                    </div>
                    <asp:Label runat="server" ID="lblSeatError" CssClass="text-error" Visible="false" ForeColor="#9b2c2c"></asp:Label>
                </div>

                <div>
                    <label style="display:block; font-weight:600; margin-bottom:8px; color:#374151;">Ticket Count</label>
                    <asp:TextBox runat="server" ID="txtTicketCount" Width="100%" Text="1" AutoPostBack="true" OnTextChanged="txtTicketCount_TextChanged" CssClass="input-box" />
                </div>

                <div>
                    <label style="display:block; font-weight:600; margin-bottom:8px; color:#374151;">Festive Pricing</label>
                    <asp:CheckBox runat="server" ID="chkFestive" AutoPostBack="true" OnCheckedChanged="chkFestive_CheckedChanged" />
                </div>

                <div style="grid-column: 1 / -1; display:flex; justify-content:space-between; align-items:center; gap:20px;">
                    <div>
                        <div style="font-weight:700; margin-bottom:6px; color:#374151;">Price Preview</div>
                        <div runat="server" id="lblPriceBreakdown" style="color:#111827; font-weight:600;">Select a show to calculate price.</div>
                    </div>

                    <div style="text-align:right;">
                        <div style="font-weight:700; margin-bottom:6px; color:#374151;">Total Amount</div>
                        <asp:Label runat="server" ID="lblTotalAmount" Text="$0.00" style="font-size:18px; font-weight:800; color:#111827;"></asp:Label>
                        <asp:HiddenField runat="server" ID="hdnCalculatedAmount" />
                    </div>
                </div>

                <div>
                    <label style="display:block; font-weight:600; margin-bottom:8px; color:#374151;">Reservation Date</label>
                    <asp:TextBox runat="server" ID="txtReservationDate" Width="100%" CssClass="input-box" />
                </div>

            </div>

            <div style="margin-top:20px; display:flex; gap:12px; justify-content:flex-end;">
                <asp:Button runat="server" ID="btnSave" Text="Save Booking" OnClick="btnSave_Click" Enabled="false" style="padding:10px 18px; background:#667eea; color:white; border-radius:8px; border:none; font-weight:700;" />
                <asp:Button runat="server" ID="btnCancelBottom" Text="Cancel" OnClick="btnCancel_Click" style="padding:10px 18px; background:#e5e7eb; color:#111827; border-radius:8px; border:none; font-weight:700;" />
            </div>
        </asp:Panel>
    </div>

    <style>
        /* Booking Page Styles */
        .input-box { padding:10px 12px; border:1px solid #e5e7eb; border-radius:6px; width:100%; box-sizing:border-box; }

        #gvBookings { border-radius:8px; overflow:hidden; box-shadow:0 1px 4px rgba(0,0,0,0.06); }
        #gvBookings th { background: linear-gradient(90deg,#667eea,#764ba2); color:white; padding:16px 18px; text-align:left; font-weight:700; font-size:15px; }
        #gvBookings td { padding:14px 18px; border-bottom:1px solid #f1f5f9; color:#111827; }
        #gvBookings tr:nth-child(even) td { background:#fbfdff; }
        #gvBookings tr:hover td { background:#f8fafc; }

        /* Action buttons in grid */
        #gvBookings input[type="submit"], #gvBookings input[type="button"], #gvBookings button { border:none; padding:8px 12px; border-radius:6px; color:white; font-weight:600; cursor:pointer; }
        #gvBookings .view-btn { background:#3490dc; }
        #gvBookings .cancel-btn { background:#f97316; }

        /* Message label */
        #lblMessage { display:block; margin-bottom:15px; padding:12px 16px; border-radius:6px; background:#d1fae5; color:#065f46; border:1px solid #a7f3d0; font-weight:600; }

        @media (max-width:768px) { .input-box { font-size:14px; } #gvBookings td { padding:10px; } }
    </style>
</asp:Content>