<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EditProfile.aspx.cs" Inherits="FarmIQ.EditProfile" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <title>ကိုယ်ရေးအချက်အလက် ပြင်ဆင်ရန်</title>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <link rel="stylesheet" href="assets/css/bootstrap.min.css">
    <link rel="stylesheet" href="assets/css/templatemo.css">
    <link rel="stylesheet" href="assets/css/custom.css">
    <link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Roboto:wght@100;200;300;400;500;700;900&display=swap">
    <link rel="stylesheet" href="assets/css/fontawesome.min.css">
</head>
<body>
    <form id="form1" runat="server">
        <nav class="navbar navbar-expand-lg navbar-light shadow">
            <div class="container d-flex justify-content-between align-items-center">
                <a class="navbar-brand text-success logo h1 align-self-center" href="index.aspx">FarmIQ</a>
            </div>
        </nav>

        <main class="container mt-5">
            <div class="row">
                <div class="col-md-8 mx-auto">
                    <h2 class="text-center">ကိုယ်ရေးအချက်အလက် ပြင်ဆင်ရန်</h2>
                    <hr />

                    <asp:Label ID="lblMessage" runat="server" CssClass="alert" Visible="false"></asp:Label>
                    
                    <div class="card p-4">
                        <div class="card-body">
                            <asp:HiddenField ID="hdnUserId" runat="server" />
                            <asp:HiddenField ID="hdnLastUsernameChangeDate" runat="server" />
                            
                            <div class="form-group mb-3 text-center">
                                <asp:Image ID="imgProfilePreview" runat="server" CssClass="img-fluid rounded-circle" Width="150" Height="150" ImageUrl="~/images/profiles/default.png" />
                                <div class="mt-2">
                                    <label for="fuProfilePicture" class="btn btn-outline-secondary">ပုံရွေးချယ်ရန်</label>
                                    <asp:FileUpload ID="fuProfilePicture" runat="server" CssClass="d-none" />
                                </div>
                            </div>

                            <div class="form-group mb-3">
                                <label>အမည်အပြည့်အစုံ</label>
                                <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                            <div class="form-group mb-3">
                                <label>အသုံးပြုသူအမည်</label>
                                <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" Enabled="false"></asp:TextBox>
                                <small class="form-text text-muted" id="usernameChangeHint" runat="server">Username ကို ရက် ၃၀ မှာတစ်ကြိမ်ပြောင်းခွင့်ရှိပါသည်။</small>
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
                                <label>တည်နေရာ</label>
                                <asp:TextBox ID="txtLocation" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                            
                            <div class="form-group mt-4">
                                <label>လျှို့ဝှက်နံပါတ် အသစ်</label>
                                <asp:TextBox ID="txtNewPassword" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
                                <small class="form-text text-muted">လျှို့ဝှက်နံပါတ် ပြောင်းလိုမှသာ ဖြည့်ပါ။</small>
                            </div>
                        </div>
                    </div>
                    
                    <div class="d-flex justify-content-end mt-4">
                        <a href="UserProfile.aspx" class="btn btn-secondary me-2">ပယ်ဖျက်မည်</a>
                        <asp:Button ID="btnSave" runat="server" Text="သိမ်းဆည်းရန်" OnClick="btnSave_Click" CssClass="btn btn-primary" />
                    </div>
                </div>
            </div>
        </main>

        <footer class="bg-dark mt-5" id="tempaltemo_footer">
            <div class="w-100 bg-black py-3">
                <div class="container">
                    <div class="row pt-2">
                        <div class="col-12 text-center">
                            <p class="text-center text-light">Copyright &copy; 2025 FarmIQ</p>
                        </div>
                    </div>
                </div>
            </div>
        </footer>
        <script src="assets/js/jquery-3.7.1.min.js"></script>
        <script src="assets/js/bootstrap.bundle.min.js"></script>
    </form>
    <script>
        $(document).ready(function () {
            // Live preview of profile picture
            $('#fuProfilePicture').on('change', function () {
                const [file] = this.files;
                if (file) {
                    $('#imgProfilePreview').attr('src', URL.createObjectURL(file));
                }
            });
        });
    </script>
</body>
</html>