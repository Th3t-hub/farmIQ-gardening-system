<%@ Page Title="" Language="C#" MasterPageFile="~/admindashboard.Master" AutoEventWireup="true" CodeBehind="AddEditGallery.aspx.cs" Inherits="FarmIQ.AddEditGallery" %>
<asp:Content ID="Content1" ContentPlaceHolderID="PageTitle" runat="server">
    ပုံအသစ်တင်ရန် / ပြင်ဆင်ရန်
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div class="row">
        <div class="col-md-8 mx-auto">
            <h2 runat="server" id="formTitle" class="text-center"></h2>
            <hr />
            
            <asp:Label ID="lblMessage" runat="server" CssClass="alert" Visible="false"></asp:Label>

            <div class="card p-4">
                <div class="card-body">
                    <asp:HiddenField ID="hdnPhotoId" runat="server" />
                    
                    <div class="form-group mb-3">
                        <label>ပုံခေါင်းစဉ်</label>
                        <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="form-group mb-3">
                        <label>ဖော်ပြချက်</label>
                        <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3"></asp:TextBox>
                    </div>
                    <div class="form-group mb-3">
                        <label>ပုံတင်ရန်</label>
                        <asp:FileUpload ID="fuPhoto" runat="server" CssClass="form-control-file" />
                    </div>
                </div>
            </div>
            
            <div class="d-flex justify-content-end mt-4">
                <a href="GalleryManagement.aspx" class="btn btn-secondary me-2">ပယ်ဖျက်မည်</a>
                <asp:Button ID="btnSave" runat="server" Text="သိမ်းဆည်းရန်" OnClick="btnSave_Click" CssClass="btn btn-primary" />
            </div>
        </div>
    </div>
</asp:Content>