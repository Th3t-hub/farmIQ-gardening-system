<%@ Page Title="" Language="C#" MasterPageFile="~/admindashboard.Master" AutoEventWireup="true" CodeBehind="AddEditUser.aspx.cs" Inherits="FarmIQ.AddEditUser" %>
<asp:Content ID="Content1" ContentPlaceHolderID="PageTitle" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="row">
        <div class="col-md-8 mx-auto">
            <h2 runat="server" id="formTitle" class="text-center"></h2>
            <hr />
            
            <asp:Label ID="lblMessage" runat="server" CssClass="alert" Visible="false"></asp:Label>
            
            <div class="card p-4">
                <div class="card-body">
                    <asp:HiddenField ID="hdnUserId" runat="server" />
                    
                    <div class="form-group mb-3">
                        <label>အမည်အပြည့်အစုံ</label>
                        <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="form-group mb-3">
                        <label>အီးမေးလ်</label>
                        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" TextMode="Email"></asp:TextBox>
                    </div>
                    <div class="form-group mb-3">
                        <label>ဖုန်းနံပါတ်</label>
                        <asp:TextBox ID="txtPhoneNumber" runat="server" CssClass="form-control" TextMode="SingleLine"></asp:TextBox>
                    </div>
                    <div class="form-group mb-3">
                        <label>အသုံးပြုသူအမည်</label>
                        <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control"></asp:TextBox>
                        <small class="form-text text-muted">အကောင့်အသစ်အတွက် username ကို သေချာရွေးချယ်ပါ။ ပြင်ဆင်ခြင်းတွင် ပြောင်းလဲရန်ခက်ခဲပါသည်။</small>
                    </div>
                    <div class="form-group mb-3">
                        <label>လျှို့ဝှက်နံပါတ်</label>
                        <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
                        <small class="form-text text-muted">အကယ်၍ ပြင်ဆင်ခြင်းဖြစ်ပါက password အသစ်မထည့်ဘဲထားနိုင်ပါသည်။</small>
                    </div>
                    <div class="form-group mb-3">
                        <label>အခန်းကဏ္ဍ (Role)</label>
                        <asp:DropDownList ID="ddlRole" runat="server" CssClass="form-control"></asp:DropDownList>
                    </div>
                    <div class="form-group mb-3">
                        <label>တည်နေရာ</label>
                        <asp:TextBox ID="txtLocation" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                </div>
            </div>
            
            <div class="d-flex justify-content-end mt-4">
                <a href="UserManagement.aspx" class="btn btn-secondary me-2">ပယ်ဖျက်မည်</a>
                <asp:Button ID="btnSave" runat="server" Text="သိမ်းဆည်းရန်" OnClick="btnSave_Click" CssClass="btn btn-primary" />
            </div>
        </div>
    </div>
</asp:Content>