<%@ Page Title="" Language="C#" MasterPageFile="~/admindashboard.Master" AutoEventWireup="true" CodeBehind="AddEditPlant.aspx.cs" Inherits="FarmIQ.AddEditPlant" %>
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
                    <asp:HiddenField ID="hdnPlantId" runat="server" />
                    
                    <div class="row">
                        <div class="col-md-6 form-group mb-3">
                            <label>အပင်အမည်</label>
                            <asp:TextBox ID="txtName" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                        <div class="col-md-6 form-group mb-3">
                            <label>သိပ္ပံအမည်</label>
                            <asp:TextBox ID="txtScientificName" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                    
                    <div class="form-group mb-3">
                        <label>ဖော်ပြချက်</label>
                        <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3"></asp:TextBox>
                    </div>
                    
                    <div class="row">
                        <div class="col-md-6 form-group mb-3">
                            <label>အပင်အမျိုးအစား</label>
                            <asp:DropDownList ID="ddlPlantType" runat="server" CssClass="form-control"></asp:DropDownList>
                        </div>
                        <div class="col-md-6 form-group mb-3">
                            <label>အပင်ပုံ</label>
                            <asp:FileUpload ID="fuPlantImage" runat="server" CssClass="form-control-file" />
                        </div>
                    </div>

             <div class="row mt-3">
                    <div class="col-md-6 form-check">
                        <asp:CheckBox ID="chkIsFeatured" runat="server" CssClass="form-check-input" />
                        <label class="form-check-label" for="chkIsFeatured">အထူးအပင်အဖြစ် သတ်မှတ်ရန်</label>
                    </div>
                    <div class="col-md-6 form-check">
                        <asp:CheckBox ID="chkIsIndoor" runat="server" CssClass="form-check-input" />
                        <label class="form-check-label" for="chkIsIndoor">အိမ်တွင်းအပင်</label>
                        <br />
                        <asp:CheckBox ID="chkIsOutdoor" runat="server" CssClass="form-check-input" />
                        <label class="form-check-label" for="chkIsOutdoor">အိမ်ပြင်အပင်</label>
                    </div>
                </div>
                </div>
            </div>
            
            <div class="d-flex justify-content-end mt-4">
                <a href="Plantsmanage.aspx" class="btn btn-secondary me-2">ပယ်ဖျက်မည်</a>
                <asp:Button ID="btnSave" runat="server" Text="သိမ်းဆည်းရန်" OnClick="btnSave_Click" CssClass="btn btn-primary" />
            </div>
        </div>
    </div>
</asp:Content>