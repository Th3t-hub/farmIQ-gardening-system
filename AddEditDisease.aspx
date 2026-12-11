<%@ Page Title="" Language="C#" MasterPageFile="~/admindashboard.Master" AutoEventWireup="true" CodeBehind="AddEditDisease.aspx.cs" Inherits="FarmIQ.AddEditDisease" %>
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
                    <asp:HiddenField ID="hdnDiseaseId" runat="server" />
                    
                    <div class="form-group mb-3">
                        <label>ရောဂါအမည်</label>
                        <asp:TextBox ID="txtDiseaseName" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>
                    <div class="form-group mb-3">
                        <label>အပင်အမျိုးအစား</label>
                        <asp:DropDownList ID="ddlPlantType" runat="server" CssClass="form-control"></asp:DropDownList>
                    </div>
                    <div class="form-group mb-3">
                        <label>ရောဂါလက္ခဏာများ</label>
                        <asp:TextBox ID="txtSymptoms" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="5"></asp:TextBox>
                    </div>
                    <div class="form-group mb-3">
                        <label>ကုသနည်း</label>
                        <asp:TextBox ID="txtTreatment" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="5"></asp:TextBox>
                    </div>
                    <div class="form-group mb-3">
                        <label>ကြိုတင်ကာကွယ်မှု</label>
                        <asp:TextBox ID="txtPrevention" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="5"></asp:TextBox>
                    </div>
                </div>
            </div>
            
            <div class="d-flex justify-content-end mt-4">
                <a href="DiseaseManagement.aspx" class="btn btn-secondary me-2">ပယ်ဖျက်မည်</a>
                <asp:Button ID="btnSave" runat="server" Text="သိမ်းဆည်းရန်" OnClick="btnSave_Click" CssClass="btn btn-primary" />
            </div>
        </div>
    </div>
</asp:Content>