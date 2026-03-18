<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="BookingView.aspx.cs" Inherits="WebApplication1.BookingView" MasterPageFile="~/Site.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="booking-page-wrap">
        <div class="booking-card">
            <h2 class="card-title">Booking Details</h2>
            <div class="card-body">
                <asp:Literal runat="server" ID="litDetails"></asp:Literal>
            </div>
            <div style="margin-top:18px;">
                <asp:Button runat="server" Text="Back" OnClick="btnBack_Click" CssClass="btn btn-secondary" />
            </div>
        </div>
    </div>

    <style>
        .booking-page-wrap {
            background: #f3f6f8;
            padding: 40px 20px;
            min-height: 60vh;
            box-sizing: border-box;
        }

        .booking-card {
            max-width: 900px;
            margin: 0 auto;
            background: #fff;
            padding: 26px 30px;
            border-radius: 10px;
            box-shadow: 0 10px 30px rgba(16,24,40,0.06);
        }

        .card-title {
            font-size: 28px;
            font-weight: 800;
            color: #0f172a;
            margin: 0 0 14px 0;
        }

        .card-body { font-size: 16px; color: #111827; line-height: 1.9; }

        .card-body strong { color: #111827; font-weight: 700; margin-right:6px; }

        .btn { display:inline-block; padding:8px 14px; border-radius:8px; border:none; cursor:pointer; font-weight:700; }
        .btn-secondary { background:#e5e7eb; color:#111827; }

        /* small responsive tweaks */
        @media (max-width: 640px) {
            .booking-card { padding:18px; }
            .card-title { font-size:22px; }
        }
    </style>
</asp:Content>