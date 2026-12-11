<%@ Page Title="" Language="C#" MasterPageFile="~/admindashboard.Master" AutoEventWireup="true" CodeBehind="Settings.aspx.cs" Inherits="FarmIQ.Settings" %>
<asp:Content ID="Content1" ContentPlaceHolderID="PageTitle" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h2>ဆက်တင်နှင့်ပြင်ဆင်မှု</h2>
    <hr />
    <asp:Label ID="lblMessage" runat="server" CssClass="alert" Visible="false"></asp:Label>

    <div class="row">
        <div class="col-md-8 mx-auto">
            <div class="card">
                <div class="card-body">
                    <h5 class="card-title">Website Settings</h5>
                    <div class="form-group form-check">
                        <asp:CheckBox ID="chkMaintenanceMode" runat="server" CssClass="form-check-input" />
                        <label class="form-check-label" for="chkMaintenanceMode">Maintenance Mode ဖွင့်ရန်</label>
                    </div>
                </div>
            </div>

            <div class="card mt-4">
                <div class="card-body">
                    <h5 class="card-title">User Management Settings</h5>
                    <div class="form-group form-check">
                        <asp:CheckBox ID="chkAllowPublicSignup" runat="server" CssClass="form-check-input" />
                        <label class="form-check-label" for="chkAllowPublicSignup">အကောင့်ဖွင့်ခွင့်ပေးရန်</label>
                    </div>
                    <div class="form-group">
                        <label>Password အနည်းဆုံးစာလုံးရေ</label>
                        <asp:TextBox ID="txtPasswordMinLength" runat="server" CssClass="form-control" TextMode="Number"></asp:TextBox>
                    </div>
                </div>
            </div>

            <div class="card mt-4">
                <div class="card-body">
                    <h5 class="card-title">Content Settings</h5>
                    <div class="form-group">
                        <label>အများဆုံး File Upload Size (MB)</label>
                        <asp:TextBox ID="txtMaxUploadSize" runat="server" CssClass="form-control" TextMode="Number"></asp:TextBox>
                    </div>
                    <div class="form-group">
                        <label>တစ်မျက်နှာလျှင် ပြသနိုင်သည့် အရေအတွက်</label>
                        <asp:TextBox ID="txtItemsPerPage" runat="server" CssClass="form-control" TextMode="Number"></asp:TextBox>
                    </div>
                </div>
            </div>

            <asp:Button ID="btnSave" runat="server" Text="သိမ်းဆည်းရန်" OnClick="btnSave_Click" CssClass="btn btn-primary mt-4" />
        </div>
    </div>
</asp:Content>
