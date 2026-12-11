<%@ Page Title="" Language="C#" MasterPageFile="~/admindashboard.Master" AutoEventWireup="true" CodeBehind="AddEditBook.aspx.cs" Inherits="FarmIQ.AddEditBook" %>
<asp:Content ID="Content1" ContentPlaceHolderID="PageTitle" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <h2>စာအုပ် ထည့်သွင်းခြင်း/ပြင်ဆင်ခြင်း</h2>
    <div class="row">
        <div class="col-md-8 mx-auto">
            <h2 runat="server" id="formTitle"></h2>
            <hr />
            <asp:HiddenField ID="hdnBookId" runat="server" />
            
            <div class="form-group">
                <label>စာအုပ်အမည်</label>
                <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control"></asp:TextBox>
            </div>
            <div class="form-group">
                <label>စာရေးသူ</label>
                <asp:TextBox ID="txtAuthor" runat="server" CssClass="form-control"></asp:TextBox>
            </div>
            <div class="form-group">
                <label>အကျဉ်းဖော်ပြချက်</label>
                <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3"></asp:TextBox>
            </div>
            <div class="form-group">
                <label>စာအုပ်အမျိုးအစား</label>
                <asp:DropDownList ID="ddlBookType" runat="server" CssClass="form-control"></asp:DropDownList>
            </div>
            <div class="form-group">
                <label>စာအုပ် Cover ပုံ</label>
                <asp:FileUpload ID="fuCoverImage" runat="server" CssClass="form-control-file" />
            </div>
            <div class="form-group">
                <label>စာအုပ် PDF</label>
                <asp:FileUpload ID="fuPDF" runat="server" CssClass="form-control-file" />
            </div>

            <asp:Button ID="btnSave" runat="server" Text="သိမ်းဆည်းရန်" OnClick="btnSave_Click" CssClass="btn btn-primary" />
            <a href="BookManagement.aspx" class="btn btn-secondary">ပယ်ဖျက်မည်</a>
        </div>
    </div>
</asp:Content>
