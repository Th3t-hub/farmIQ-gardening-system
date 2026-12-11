<%@ Page Title="" Language="C#" MasterPageFile="~/admindashboard.Master" AutoEventWireup="true" CodeBehind="AddEditVideo.aspx.cs" Inherits="FarmIQ.AddEditVideo" %>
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
                    <asp:HiddenField ID="hdnVideoId" runat="server" />
                    
                    <div class="form-group mb-3">
                        <label>ဗီဒီယိုခေါင်းစဉ်</label>
                        <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="form-group mb-3">
                        <label>ဗီဒီယိုဖော်ပြချက်</label>
                        <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3"></asp:TextBox>
                    </div>
                    <div class="form-group mb-3">
                        <label>ဗီဒီယို URL (YouTube Link)</label>
                        <asp:TextBox ID="txtVideoURL" runat="server" CssClass="form-control"></asp:TextBox>
                        <small class="form-text text-muted">ဥပမာ: https://www.youtube.com/watch?v=xxxxxxxxxxx</small>
                    </div>
                    <div class="form-group mb-3">
                        <label>အပင်အမျိုးအစား</label>
                        <asp:DropDownList ID="ddlPlantType" runat="server" CssClass="form-control"></asp:DropDownList>
                    </div>
                </div>
            </div>
            
            <div class="d-flex justify-content-end mt-4">
                <a href="VideoManagement.aspx" class="btn btn-secondary me-2">ပယ်ဖျက်မည်</a>
                <asp:Button ID="btnSave" runat="server" Text="သိမ်းဆည်းရန်" OnClick="btnSave_Click" CssClass="btn btn-primary" />
            </div>
        </div>
    </div>
</asp:Content>