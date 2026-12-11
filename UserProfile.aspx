<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="UserProfile.aspx.cs" Inherits="FarmIQ.UserProfile" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <title>ကိုယ်ရေးအချက်အလက်</title>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <link rel="stylesheet" href="assets/css/bootstrap.min.css">
    <link rel="stylesheet" href="assets/css/templatemo.css">
    <link rel="stylesheet" href="assets/css/custom.css">
    <link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Roboto:wght@300;400;500;700&display=swap">
    <link rel="stylesheet" href="assets/css/fontawesome.min.css">
    <style>
        .profile-card {
            border-radius: 1rem;
            box-shadow: 0 6px 20px rgba(0,0,0,0.1);
            background: #fff;
        }
        .profile-img {
            border: 4px solid #28a745;
            transition: transform 0.3s ease-in-out;
        }
        .profile-img:hover {
            transform: scale(1.05);
        }
        .list-group-item {
            border: none;
            padding: 10px 0;
            font-size: 1rem;
        }
        .list-group-item strong {
            color: #28a745;
        }
    </style>
</head>
<body class="d-flex flex-column min-vh-100">
    <form id="form1" runat="server" class="flex-grow-1">
        <nav class="navbar navbar-expand-lg navbar-light shadow">
            <div class="container d-flex justify-content-between align-items-center">
                <a class="navbar-brand text-success logo h1 align-self-center" href="index.aspx">FarmIQ</a>
            </div>
        </nav>

        <main class="container mt-5">
            <div class="row justify-content-center">
                <div class="col-md-8">
                    <div class="profile-card p-5">
                        <div class="text-center">
                            <asp:Image ID="imgProfile" runat="server" CssClass="img-fluid rounded-circle profile-img shadow" Width="150" Height="150" ImageUrl='<%# Eval("ProfilePicturePath") %>' AlternateText="Profile Picture" />
                            <h3 class="mt-3 text-dark">
                                <asp:Label ID="lblUsername" runat="server"></asp:Label>
                            </h3>
                            <span class="text-muted">အသုံးပြုသူ</span>
                        </div>
                        <hr />
                        <h4 class="mb-3 text-success">ကိုယ်ရေးအချက်အလက်များ</h4>
                        <ul class="list-group">
                            <li class="list-group-item"><strong>အမည်အပြည့်အစုံ:</strong> <asp:Label ID="lblFullName" runat="server"></asp:Label></li>
                            <li class="list-group-item"><strong>အီးမေးလ်:</strong> <asp:Label ID="lblEmail" runat="server"></asp:Label></li>
                            <li class="list-group-item"><strong>ဖုန်းနံပါတ်:</strong> <asp:Label ID="lblPhoneNumber" runat="server"></asp:Label></li>
                            <li class="list-group-item"><strong>တည်နေရာ:</strong> <asp:Label ID="lblLocation" runat="server"></asp:Label></li>
                            <li class="list-group-item"><strong>အကောင့်ဖွင့်ရက်:</strong> <asp:Label ID="lblCreatedAt" runat="server"></asp:Label></li>
                        </ul>
                        <div class="text-center mt-4">
                            <a href="EditProfile.aspx" class="btn btn-success px-4">ကိုယ်ရေးအချက်အလက်ပြင်ရန်</a>
                        </div>
                    </div>
                </div>
            </div>
        </main>
    </form>

    <footer class="bg-success mt-auto" id="tempaltemo_footer">
        <div class="w-100  py-3">
            <div class="container">
                <div class="row pt-2">
                    <div class="col-12 text-center">
                        <p class="text-center text-light mb-0">FarmIQ</p>
                    </div>
                </div>
            </div>
        </div>
    </footer>
</body>
</html>
