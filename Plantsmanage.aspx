<%@ Page Title="" Language="C#" MasterPageFile="~/admindashboard.Master" AutoEventWireup="true" CodeBehind="Plantsmanage.aspx.cs" Inherits="FarmIQ.Plantsmanage" %>
<asp:Content ID="Content1" ContentPlaceHolderID="PageTitle" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h2>အပင်စီမံခန့်ခွဲမှု</h2>
    <hr />

    <div class="row mb-3">
        <div class="col-md-3">
            <label for="ddlPlantTypes">အပင်အမျိုးအစား</label>
            <asp:DropDownList ID="ddlPlantTypes" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlPlantTypes_SelectedIndexChanged" EnableEventValidation="false">
                <asp:ListItem Text="အားလုံး" Value="0"></asp:ListItem>
            </asp:DropDownList>
        </div>
        <div class="col-md-3">
            <label for="ddlIndoorOutdoor">စိုက်ပျိုးနိုင်သည့်နေရာ</label>
            <asp:DropDownList ID="ddlIndoorOutdoor" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlIndoorOutdoor_SelectedIndexChanged">
                <asp:ListItem Text="အားလုံး" Value="0"></asp:ListItem>
                <asp:ListItem Text="အိမ်တွင်း" Value="true"></asp:ListItem>
                <asp:ListItem Text="အိမ်ပြင်" Value="false"></asp:ListItem>
            </asp:DropDownList>
        </div>
        <div class="col-md-3">
            <label for="txtSearch">အပင်အမည်ဖြင့်ရှာဖွေရန်</label>
            <div class="input-group">
                <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" />
                <div class="input-group-append">
                    <asp:Button ID="btnSearch" runat="server" Text="ရှာရန်" OnClick="btnSearch_Click" CssClass="btn btn-secondary" />
                </div>
            </div>
        </div>
        <div class="col-md-3 text-right">
            <a href="AddEditPlant.aspx" class="btn btn-success mt-4">အပင်အသစ်ထည့်ရန်</a>
        </div>
    </div>
    
    <asp:GridView ID="gvPlants" runat="server" AutoGenerateColumns="False" DataKeyNames="PlantID"
        CssClass="table table-hover table-sm table-responsive-sm mt-3" GridLines="None"
        OnRowCommand="gvPlants_RowCommand"
        AllowPaging="True" PageSize="15" OnPageIndexChanging="gvPlants_PageIndexChanging"
        PagerStyle-CssClass="pagination" PagerSettings-Mode="NumericFirstLast" PagerSettings-FirstPageText="&lt;&lt;" PagerSettings-LastPageText="&gt;&gt;">
        <HeaderStyle CssClass="table-header-gradient" ForeColor="White" />
        <RowStyle CssClass="table-row-hover" />
        <PagerStyle CssClass="table-pager" />
        <Columns>
            <asp:TemplateField HeaderText="Image">
                <ItemTemplate>
                    <asp:Image ID="imgPlant" runat="server" ImageUrl='<%# Eval("ImagePath", "~/images/plants/{0}") %>' Width="60px" Height="60px" CssClass="img-thumbnail" />
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="Name" HeaderText="အမည်" />
            <asp:BoundField DataField="ScientificName" HeaderText="သိပ္ပံအမည်" />
            <asp:BoundField DataField="TypeName_MM" HeaderText="အမျိုးအစား" />
            <asp:TemplateField HeaderText="နေရာ">
                <ItemTemplate>
                    <%# Convert.ToBoolean(Eval("IsIndoor") != DBNull.Value ? Eval("IsIndoor") : false) ? "အိမ်တွင်း" : "" %>
                    <%# Convert.ToBoolean(Eval("IsOutdoor") != DBNull.Value ? Eval("IsOutdoor") : false) ? "အိမ်ပြင်" : "" %>
                    <%# (!(bool)Eval("IsIndoor") && !(bool)Eval("IsOutdoor")) ? "မသတ်မှတ်ရသေးပါ" : "" %>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Featured">
                <ItemTemplate>
                    <asp:LinkButton ID="btnToggleFeatured" runat="server" CommandName="ToggleFeatured" CommandArgument='<%# Eval("PlantID") %>' CssClass="btn btn-sm btn-outline-warning">
                        <%# (bool)Eval("IsFeatured") ? "Featured ဖျက်ရန်" : "Featured ပြုလုပ်ရန်" %>
                    </asp:LinkButton>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="လုပ်ဆောင်ချက်">
                <ItemTemplate>
                    <a href='AddEditPlant.aspx?id=<%# Eval("PlantID") %>' class="btn btn-sm btn-outline-info">ပြင်ဆင်ရန်</a>
                    <asp:LinkButton ID="btnDelete" runat="server" CommandName="DeletePlant" CommandArgument='<%# Eval("PlantID") %>' CssClass="btn btn-sm btn-outline-danger"
                        OnClientClick="return confirm('အပင်ကို ဖျက်ရန်သေချာပါသလား');">ဖျက်ရန်</asp:LinkButton>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
</asp:Content>