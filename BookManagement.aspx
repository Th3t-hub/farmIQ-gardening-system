<%@ Page Title="" Language="C#" MasterPageFile="~/admindashboard.Master" AutoEventWireup="true" CodeBehind="BookManagement.aspx.cs" Inherits="FarmIQ.BookManagement" %>
<asp:Content ID="Content1" ContentPlaceHolderID="PageTitle" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<h2>စာအုပ်များ စီမံခန့်ခွဲမှု</h2>
    <hr />

    <div class="row mb-3">
        <div class="col-md-4">
            <label for="ddlBookTypes">စာအုပ်အမျိုးအစားအလိုက် စစ်ထုတ်ရန်:</label>
            <asp:DropDownList ID="ddlBookTypes" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlBookTypes_SelectedIndexChanged" EnableEventValidation="false">
                <asp:ListItem Text="အားလုံး" Value="0"></asp:ListItem>
            </asp:DropDownList>
        </div>
        <div class="col-md-4">
            <label for="txtSearch">စာအုပ်အမည် သို့ စာရေးသူနှင့် ရှာဖွေရန်:</label>
            <div class="input-group">
                <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" />
                <div class="input-group-append">
                    <asp:Button ID="btnSearch" runat="server" Text="ရှာရန်" OnClick="btnSearch_Click" CssClass="btn btn-secondary" />
                </div>
            </div>
        </div>
        <div class="col-md-4 text-right">
            <a href="AddEditBook.aspx" class="btn btn-success mt-4">စာအုပ်အသစ်ထည့်ရန်</a>
        </div>
    </div>
    
    <asp:GridView ID="gvBooks" runat="server" AutoGenerateColumns="False" DataKeyNames="BookID"
        CssClass="table table-hover table-sm table-responsive-sm mt-3" GridLines="None"
        OnRowCommand="gvBooks_RowCommand">
        <HeaderStyle CssClass="table-header-gradient" ForeColor="White" />
        <RowStyle CssClass="table-row-hover" />
        <PagerStyle CssClass="table-pager" />
        <Columns>
            <asp:TemplateField HeaderText="ပုံ">
                <ItemTemplate>
                    <asp:Image ID="imgCover" runat="server" ImageUrl='<%# Eval("CoverImagePath", "~/images/books/{0}") %>' Width="60px" Height="60px" CssClass="img-thumbnail" />
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="Title" HeaderText="စာအုပ်အမည်" />
            <asp:BoundField DataField="Author" HeaderText="စာရေးသူ" />
            <asp:BoundField DataField="TypeName_MM" HeaderText="အမျိုးအစား" />
            <asp:TemplateField HeaderText="ဖတ်ရန်">
                <ItemTemplate>
                    <a href='<%# Eval("PDFPath", "/pdf/books/{0}") %>' target="_blank" class="btn btn-sm btn-primary">ဖတ်ရန်</a>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="လုပ်ဆောင်ချက်">
                <ItemTemplate>
                    <a href='AddEditBook.aspx?id=<%# Eval("BookID") %>' class="btn btn-sm btn-outline-info">ပြင်ဆင်ရန်</a>
                    <asp:LinkButton ID="btnDelete" runat="server" CommandName="DeleteBook" CommandArgument='<%# Eval("BookID") %>' CssClass="btn btn-sm btn-outline-danger"
                        OnClientClick="return confirm('စာအုပ်ကို ဖျက်ရန်သေချာပါသလား');">ဖျက်ရန်</asp:LinkButton>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
</asp:Content>
