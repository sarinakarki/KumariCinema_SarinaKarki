<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MovieDetails.aspx.cs" Inherits="WebApplication1.MovieDetails" MasterPageFile="~/Site.Master" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <asp:ScriptManager runat="server" ID="ScriptManager1" />
    <div style="max-width: 1200px; margin: 0 auto; padding: 20px;">
        <asp:Label runat="server" ID="lblMessage" Visible="false"></asp:Label>

        <div style="background: white; border-radius: 8px; padding: 30px; box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);">
            <h2 style="color: #1a202c; font-size: 28px; font-weight: 700; margin: 0 0 10px 0; padding-bottom: 15px; border-bottom: 3px solid #667eea;">Movies</h2>
            
            <div style="margin: 25px 0; display: flex; gap: 10px; align-items: center; flex-wrap: wrap;">
                <asp:TextBox runat="server" ID="txtSearch" Width="300" Placeholder="Search by title..." style="padding: 10px 12px; border: 1px solid #cbd5e0; border-radius: 4px; font-size: 0.95rem;" />
                <asp:Button runat="server" ID="btnSearch" Text="Search" OnClick="btnSearch_Click" style="padding: 10px 20px; background-color: #667eea; color: white; border: none; border-radius: 4px; cursor: pointer; font-weight: 500;" />
                <asp:Button runat="server" ID="btnNew" Text="Add New Movie" OnClick="btnNew_Click" style="padding: 10px 20px; background-color: #48bb78; color: white; border: none; border-radius: 4px; cursor: pointer; font-weight: 500;" />
            </div>

            <asp:GridView runat="server" ID="gvMovies" AutoGenerateColumns="false" OnRowCommand="gvMovies_RowCommand" GridLines="None" style="width: 100%; border-collapse: collapse; background-color: white;">
                <HeaderStyle BackColor="#667eea" ForeColor="White" Font-Bold="true" Height="50px" />
                <RowStyle BackColor="White" Height="45px" />
                <AlternatingRowStyle BackColor="#f7fafc" />
                <Columns>
                    <asp:BoundField DataField="MovieID" HeaderText="ID" Visible="false" />
                    <asp:BoundField DataField="MovieTitle" HeaderText="Title" />
                    <asp:BoundField DataField="MovieDuration" HeaderText="Duration (min)" />
                    <asp:BoundField DataField="MovieLanguage" HeaderText="Language" />
                    <asp:BoundField DataField="Rating" HeaderText="Rating" DataFormatString="{0:N1}" />
                    <asp:BoundField DataField="ReleaseDate" HeaderText="Release Date" DataFormatString="{0:yyyy-MM-dd}" />
                    <asp:TemplateField HeaderText="Actions">
                        <ItemTemplate>
                            <asp:Button runat="server" Text="View" CommandName="View" CommandArgument='<%# Eval("MovieID") %>' style="padding: 6px 12px; margin-right: 5px; background-color: #4299e1; color: white; border: none; border-radius: 3px; cursor: pointer; font-size: 0.85rem; font-weight: 500;" />
                            <asp:Button runat="server" Text="Edit" CommandName="EditItem" CommandArgument='<%# Eval("MovieID") %>' style="padding: 6px 12px; margin-right: 5px; background-color: #ed8936; color: white; border: none; border-radius: 3px; cursor: pointer; font-size: 0.85rem; font-weight: 500;" />
                            <asp:Button runat="server" Text="Delete" CommandName="DeleteItem" CommandArgument='<%# Eval("MovieID") %>' OnClientClick="return confirm('Delete this movie?');" style="padding: 6px 12px; background-color: #f56565; color: white; border: none; border-radius: 3px; cursor: pointer; font-size: 0.85rem; font-weight: 500;" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>

        <asp:Panel runat="server" ID="pnlDetails" Visible="false" Style="margin-top:30px; background: white; border-radius: 8px; padding: 30px; box-shadow: 0 2px 8px rgba(0, 0, 0, 0.1);">
            <h3 runat="server" id="detailHeader" style="margin: 0 0 20px 0; color: #1a202c; font-size: 22px; font-weight: 700; padding-bottom: 12px; border-bottom: 2px solid #667eea;">Movie Details</h3>
            
            <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 30px; max-width: 900px;">
                <div>
                    <label style="display: block; color: #4a5568; font-weight: 600; margin-bottom: 8px;">Title:</label>
                    <asp:TextBox runat="server" ID="txtTitle" Width="100%" style="padding: 10px; border: 1px solid #cbd5e0; border-radius: 4px; font-size: 0.95rem; box-sizing: border-box;" />
                </div>
                
                <div>
                    <label style="display: block; color: #4a5568; font-weight: 600; margin-bottom: 8px;">Duration (min):</label>
                    <asp:TextBox runat="server" ID="txtDuration" Width="100%" style="padding: 10px; border: 1px solid #cbd5e0; border-radius: 4px; font-size: 0.95rem; box-sizing: border-box;" />
                </div>
                
                <div>
                    <label style="display: block; color: #4a5568; font-weight: 600; margin-bottom: 8px;">Genre:</label>
                    <asp:TextBox runat="server" ID="txtGenre" Width="100%" style="padding: 10px; border: 1px solid #cbd5e0; border-radius: 4px; font-size: 0.95rem; box-sizing: border-box;" />
                </div>
                
                <div>
                    <label style="display: block; color: #4a5568; font-weight: 600; margin-bottom: 8px;">Language:</label>
                    <asp:TextBox runat="server" ID="txtLanguage" Width="100%" style="padding: 10px; border: 1px solid #cbd5e0; border-radius: 4px; font-size: 0.95rem; box-sizing: border-box;" />
                </div>
                
                <div>
                    <label style="display: block; color: #4a5568; font-weight: 600; margin-bottom: 8px;">Release Date:</label>
                    <asp:TextBox runat="server" ID="txtReleaseDate" Width="100%" style="padding: 10px; border: 1px solid #cbd5e0; border-radius: 4px; font-size: 0.95rem; box-sizing: border-box;" />
                </div>
                
                <div>
                    <label style="display: block; color: #4a5568; font-weight: 600; margin-bottom: 8px;">Rating:</label>
                    <asp:TextBox runat="server" ID="txtRating" Width="100%" style="padding: 10px; border: 1px solid #cbd5e0; border-radius: 4px; font-size: 0.95rem; box-sizing: border-box;" />
                </div>
            </div>

            <div style="margin-top: 30px; padding-top: 20px; border-top: 1px solid #e2e8f0; display: flex; gap: 10px;">
                <asp:Button runat="server" ID="btnSave" Text="Save" OnClick="btnSave_Click" style="padding: 10px 24px; background-color: #48bb78; color: white; border: none; border-radius: 4px; cursor: pointer; font-weight: 600;" />
                <asp:Button runat="server" ID="btnUpdate" Text="Update" OnClick="btnUpdate_Click" Visible="false" style="padding: 10px 24px; background-color: #667eea; color: white; border: none; border-radius: 4px; cursor: pointer; font-weight: 600;" />
                <asp:Button runat="server" ID="btnCancel" Text="Cancel" OnClick="btnCancel_Click" style="padding: 10px 24px; background-color: #cbd5e0; color: #2d3748; border: none; border-radius: 4px; cursor: pointer; font-weight: 600;" />
            </div>
        </asp:Panel>
    </div>

    <style>
        body { background-color: #f5f7fa; }
        #gvMovies { border-radius: 8px; overflow: hidden; box-shadow: 0 1px 4px rgba(0, 0, 0, 0.08); }
        #gvMovies td { padding: 12px 15px; border-bottom: 1px solid #e2e8f0; color: #2d3748; font-size: 0.95rem; }
        #gvMovies tr:hover { background-color: #edf2f7; }
        #gvMovies tr:last-child td { border-bottom: none; }
        #btnSearch:hover { background-color: #764ba2; }
        #btnNew:hover { background-color: #38a169; }
        #btnSave:hover { background-color: #38a169; }
        #btnUpdate:hover { background-color: #764ba2; }
        #btnCancel:hover { background-color: #a0aec0; }
        #lblMessage { display: block; margin-bottom: 15px; padding: 12px 16px; border-radius: 4px; background-color: #c6f6d5; color: #22543d; border: 1px solid #9ae6b4; font-weight: 500; }
        @media (max-width: 768px) { div[style*="grid-template-columns"] { grid-template-columns: 1fr !important; } }
    </style>
</asp:Content>