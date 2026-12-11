<%@ Page Title="" Language="C#" MasterPageFile="~/admindashboard.Master" AutoEventWireup="true" CodeBehind="DiseaseManagement.aspx.cs" Inherits="FarmIQ.DiseaseManagement" %>
<asp:Content ID="Content1" ContentPlaceHolderID="PageTitle" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h2>ရောဂါစီမံခန့်ခွဲမှု</h2>
    <hr />

    <div class="row mb-3">
        <div class="col-md-6">
            <label for="ddlPlantTypes">အပင်အမျိုးအစား:</label>
            <asp:DropDownList ID="ddlPlantTypes" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlPlantTypes_SelectedIndexChanged" EnableEventValidation="false">
                <asp:ListItem Text="အားလုံး" Value="0"></asp:ListItem>
            </asp:DropDownList>
        </div>
        <div class="col-md-6 text-right">
            <a href="AddEditDisease.aspx" class="btn btn-success mt-4">ရောဂါအသစ်ထည့်ရန်</a>
        </div>
    </div>
    
    <asp:GridView ID="gvDiseases" runat="server" AutoGenerateColumns="False" DataKeyNames="DiseaseID"
        CssClass="table table-hover table-sm table-responsive-sm mt-3" GridLines="None"
        OnRowCommand="gvDiseases_RowCommand">
        <HeaderStyle CssClass="table-header-gradient" ForeColor="White" />
        <RowStyle CssClass="table-row-hover" />
        <PagerStyle CssClass="table-pager" />
        <Columns>
            <asp:BoundField DataField="DiseaseName" HeaderText="ရောဂါအမည်" />
            <asp:BoundField DataField="TypeName_MM" HeaderText="အပင်အမျိုးအစား" />
            <asp:BoundField DataField="Symptoms" HeaderText="လက္ခဏာများ" />
            <asp:TemplateField HeaderText="လုပ်ဆောင်ချက်">
                <ItemTemplate>
                    <a href='AddEditDisease.aspx?id=<%# Eval("DiseaseID") %>' class="btn btn-sm btn-outline-info">ပြင်ဆင်ရန်</a>
                    <asp:LinkButton ID="btnDelete" runat="server" CommandName="DeleteDisease" CommandArgument='<%# Eval("DiseaseID") %>' CssClass="btn btn-sm btn-outline-danger"
                        OnClientClick="return confirm('ရောဂါကို ဖျက်ရန်သေချာပါသလား');">ဖျက်ရန်</asp:LinkButton>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
</asp:Content>