<%@ Page Title="" Language="C#" MasterPageFile="~/admindashboard.Master" AutoEventWireup="true" CodeBehind="VideoManagement.aspx.cs" Inherits="FarmIQ.VideoManagement" %>
<asp:Content ID="Content1" ContentPlaceHolderID="PageTitle" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h2>ဗီဒီယို စီမံခန့်ခွဲမှု</h2>
    <hr />

    <div class="row mb-3">
        <div class="col-md-6">
            <label for="ddlPlantTypes">Filter by Plant Type:</label>
            <asp:DropDownList ID="ddlPlantTypes" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlPlantTypes_SelectedIndexChanged" EnableEventValidation="false">
                <asp:ListItem Text="အားလုံး" Value="0"></asp:ListItem>
            </asp:DropDownList>
        </div>
        <div class="col-md-6 text-right">
            <a href="AddEditVideo.aspx" class="btn btn-success mt-4">ဗီဒီယိုအသစ်ထည့်ရန်</a>
        </div>
    </div>
    
    <asp:GridView ID="gvVideos" runat="server" AutoGenerateColumns="False" DataKeyNames="VideoID"
        CssClass="table table-hover table-sm table-responsive-sm mt-3" GridLines="None"
        OnRowCommand="gvVideos_RowCommand">
        <HeaderStyle CssClass="table-header-gradient" ForeColor="White" />
        <RowStyle CssClass="table-row-hover" />
        <PagerStyle CssClass="table-pager" />
        <Columns>
            <asp:TemplateField HeaderText="Thumbnail">
                <ItemTemplate>
                    <img src='<%# Eval("ThumbnailURL") %>' alt='<%# Eval("Title") %>' style="width:120px;" />
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="Title" HeaderText="ခေါင်းစဉ်" />
            <asp:BoundField DataField="TypeName_MM" HeaderText="အမျိုးအစား" />
            <asp:TemplateField HeaderText="လုပ်ဆောင်ချက်">
                <ItemTemplate>
                    <a href='AddEditVideo.aspx?id=<%# Eval("VideoID") %>' class="btn btn-sm btn-outline-info">ပြင်ဆင်ရန်</a>
                    <asp:LinkButton ID="btnDelete" runat="server" CommandName="DeleteVideo" CommandArgument='<%# Eval("VideoID") %>' CssClass="btn btn-sm btn-outline-danger"
                        OnClientClick="return confirm('ဗီဒီယိုကို ဖျက်ရန်သေချာပါသလား');">ဖျက်ရန်</asp:LinkButton>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
</asp:Content>