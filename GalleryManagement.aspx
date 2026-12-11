<%@ Page Title="" Language="C#" MasterPageFile="~/admindashboard.Master" AutoEventWireup="true" CodeBehind="GalleryManagement.aspx.cs" Inherits="FarmIQ.GalleryManagement" %>
<asp:Content ID="Content1" ContentPlaceHolderID="PageTitle" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h2>ပြခန်း စီမံခန့်ခွဲမှု</h2>
    <hr />

    <div class="row mb-3">
        <div class="col-md-6">
            </div>
           <div class="text-start">
            <a href="AddEditGallery.aspx" class="btn btn-success mt-4">ပုံအသစ်တင်ရန်</a>
        </div>
    </div>
    
    <asp:GridView ID="gvGallery" runat="server" AutoGenerateColumns="False" DataKeyNames="PhotoID"
        CssClass="table table-hover table-sm table-responsive-sm mt-3" GridLines="None"
        OnRowCommand="gvGallery_RowCommand">
        <HeaderStyle CssClass="table-header-gradient" ForeColor="White" />
        <RowStyle CssClass="table-row-hover" />
        <PagerStyle CssClass="table-pager" />
        <Columns>
            <asp:TemplateField HeaderText="ပုံ">
                <ItemTemplate>
                    <img src='<%# Eval("ImagePath", "images/gallery/{0}") %>' alt='<%# Eval("Title") %>' style="width:100px;" />
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="Title" HeaderText="ခေါင်းစဉ်" />
            <asp:BoundField DataField="Username" HeaderText="တင်သူ" />
            <asp:TemplateField HeaderText="လုပ်ဆောင်ချက်">
                <ItemTemplate>
                    <a href='AddEditGallery.aspx?id=<%# Eval("PhotoID") %>' class="btn btn-sm btn-outline-info">ပြင်ဆင်ရန်</a>
                    <asp:LinkButton ID="btnDelete" runat="server" CommandName="DeletePhoto" CommandArgument='<%# Eval("PhotoID") %>' CssClass="btn btn-sm btn-outline-danger"
                        OnClientClick="return confirm('ပုံကို ဖျက်ရန်သေချာပါသလား');">ဖျက်ရန်</asp:LinkButton>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
</asp:Content>