<%@ Page Title="" Language="C#" MasterPageFile="~/admindashboard.Master" AutoEventWireup="true" CodeBehind="UserManagement.aspx.cs" Inherits="FarmIQ.UserManagement" %>
<asp:Content ID="Content1" ContentPlaceHolderID="PageTitle" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h2>အသုံးပြုသူစီမံခန့်ခွဲမှု</h2>
    <div class="row mb-3">
        <div class="col-md-4">
            <label for="ddlRoles">Role အလိုက် စစ်ထုတ်ရန်:</label>
            <asp:DropDownList ID="ddlRoles" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlRoles_SelectedIndexChanged" EnableEventValidation="false">
                <asp:ListItem Text="အားလုံး" Value="0"></asp:ListItem>
            </asp:DropDownList>
        </div>
        <div class="col-md-4">
            <label for="txtSearch">အမည် သို့မဟုတ် Email နှင့် ရှာဖွေရန်:</label>
            <div class="input-group">
                <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" />
                <div class="input-group-append">
                    <asp:Button ID="btnSearch" runat="server" Text="ရှာရန်" OnClick="btnSearch_Click" CssClass="btn btn-secondary" />
                </div>
            </div>
        </div>
        <div class="col-md-4 text-right">
            <a href="AddEditUser.aspx" class="btn btn-success mt-4">Adminအသစ်ထည့်ရန်</a>
        </div>
    </div>
    
    <asp:GridView ID="gvUsers" runat="server" AutoGenerateColumns="False" DataKeyNames="UserID"
        CssClass="table table-hover table-sm table-responsive-sm mt-3" GridLines="None"
        OnRowCommand="gvUsers_RowCommand">
        <HeaderStyle CssClass="table-header-gradient" ForeColor="White" />
        <RowStyle CssClass="table-row-hover" />
        <PagerStyle CssClass="table-pager" />
        <Columns>
            <asp:BoundField DataField="FullName" HeaderText="အမည်" />
            <asp:BoundField DataField="Email" HeaderText="အီးမေးလ်" />
            <asp:BoundField DataField="RoleName" HeaderText="အခန်းကဏ္ဍ" />
            <asp:BoundField DataField="CreatedAt" HeaderText="အကောင့်ဖွင့်ရက်" DataFormatString="{0:d}" />
            <asp:BoundField DataField="LastLogin" HeaderText="နောက်ဆုံးဝင်ရောက်ရက်" DataFormatString="{0:g}" Visible="false" />
            <asp:TemplateField HeaderText="အခြေအနေ">
                <ItemTemplate>
                    <asp:Label ID="lblStatus" runat="server"
                Text='<%# (bool)Eval("IsActive") ? "Active" : "Suspended" %>'
                CssClass='<%# (bool)Eval("IsActive") 
                    ? "badge border border-success text-success bg-white" 
                    : "badge border border-danger text-danger bg-white" %>'>
            </asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="လုပ်ဆောင်ချက်">
                <ItemTemplate>
                    <a href='AddEditUser.aspx?id=<%# Eval("UserID") %>' class="btn btn-sm btn-outline-info mb-1">ပြင်ဆင်ရန်</a>
                    <asp:LinkButton ID="btnToggleStatus" runat="server" CommandName="ToggleStatus" CommandArgument='<%# Eval("UserID") %>' CssClass='<%# (bool)Eval("IsActive") ? "btn btn-sm btn-outline-warning mb-1" : "btn btn-sm btn-outline-success mb-1" %>'>
                        <%# (bool)Eval("IsActive") ? "ရပ်ဆိုင်းရန်" : "ပြန်ဖွင့်ရန်" %>
                    </asp:LinkButton>
                    <asp:LinkButton ID="btnDelete" runat="server" CommandName="DeleteUser" CommandArgument='<%# Eval("UserID") %>' CssClass="btn btn-sm btn-outline-danger"
                        OnClientClick="return confirm('User ကို ဖျက်ရန်သေချာပါသလား');">ဖျက်ရန်</asp:LinkButton>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
</asp:Content>
