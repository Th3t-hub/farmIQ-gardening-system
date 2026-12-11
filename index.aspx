<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="index.aspx.cs" Inherits="FarmIQ.index" ResponseEncoding="utf-8"%>


<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <title>FarmIQ - Your Digital Farm Assistant</title>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <link rel="apple-touch-icon" href="assets/img/apple-icon.png">
    <link rel="shortcut icon" type="image/x-icon" href="assets/img/favicon.ico">
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
    <link rel="stylesheet" href="assets/css/bootstrap.min.css">
    <link rel="stylesheet" href="assets/css/templatemo.css">
    <link rel="stylesheet" href="assets/css/custom.css">
    <link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Roboto:wght@100;200;300;400;500;700;900&display=swap">
    <link rel="stylesheet" href="assets/css/fontawesome.min.css">
    <style>
        .dropdown-menu {
            min-width: 200px;
        }
        .custom-navbar {
         background-color: lightcyan !important;
        }
       .navbar .nav-link {
        font-size: 13px !important; /* Default font size is 16px */
        padding-left: 6px; /* Default padding is 16px */
        padding-right: 6px; /* Default padding is 16px */
    }
       .carousel-inner{
           background: #fff !important;
       }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <nav class="navbar navbar-expand-lg bg-success navbar-light d-none d-lg-block" id="templatemo_nav_top">
            <div class="container text-light">
                <div class="w-100 d-flex justify-content-between">
                    <div>
                        <i class="fa fa-envelope mx-2"></i>
                        <a class="navbar-sm-brand text-light text-decoration-none" href="mailto:info@company.com">farmiq@website.com</a>
                        <i class="fa fa-phone mx-2"></i>
                        <a class="navbar-sm-brand text-light text-decoration-none" href="tel:959-6958-78441">959-673-701-487</a>
                    </div>
                </div>
            </div>
        </nav>
        <nav class="navbar navbar-expand-lg custom-navbar shadow">
        <div class="container-fluid d-flex justify-content-between align-items-center px-lg-5">
                <a class="navbar-brand text-success logo h1 align-self-center" href="index.aspx">
                    FarmIQ
                </a>
                <button class="navbar-toggler border-0" type="button" data-bs-toggle="collapse" data-bs-target="#templatemo_main_nav" aria-controls="navbarSupportedContent" aria-expanded="false" aria-label="Toggle navigation">
                    <span class="navbar-toggler-icon"></span>
                </button>
                <div class="align-self-center collapse navbar-collapse flex-fill d-lg-flex justify-content-lg-between" id="templatemo_main_nav">
                    <div class="flex-fill">
                        <ul class="nav navbar-nav d-flex justify-content-center mx-lg-auto">
                            <li class="nav-item">
                                <a class="nav-link" href="index.aspx">မူလစာမျက်နှာ</a>
                            </li>
                            <li class="nav-item dropdown">
                                <a class="nav-link dropdown-toggle" href="#" id="plantsDropdown" role="button" data-bs-toggle="dropdown" aria-expanded="false">
                                    အပင်များ
                                </a>
                                <ul class="dropdown-menu" aria-labelledby="plantsDropdown">
                                    <asp:Repeater ID="rpPlantCategories" runat="server">
                                        <ItemTemplate>
                                            <li><a class="dropdown-item" href='PlantList.aspx?type=<%# Eval("PlantTypeID") %>'><i class="fas fa-leaf"></i> <%# Eval("TypeName_MM") %></a></li>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                    <li> <a class="dropdown-item" href="VideoLibrary.aspx"><i class="fas fa-video"></i> အပင်ဗဟုသုတရုပ်သံများ</a></li>
                                </ul>
                            </li>
                            <li class="nav-item">
                                <a class="nav-link" href="BookList.aspx">စာကြည့်တိုက်</a>
                            </li>
                            <li class="nav-item dropdown">
                                <a class="nav-link dropdown-toggle" href="#" id="servicesDropdown" role="button" data-bs-toggle="dropdown" aria-expanded="false">
                                 အိမ်တွင်း/ပြင်အပင်များ
                                </a>
                                <ul class="dropdown-menu" aria-labelledby="servicesDropdown">
                                   <li><a class="dropdown-item" href="PlantList.aspx?isindoor=true"><i class="fas fa-leaf"></i> အိမ်တွင်းအပင်များ</a></li>
                                    <li><a class="dropdown-item" href="PlantList.aspx?isindoor=false"><i class="fas fa-leaf"></i> အိမ်ပြင်အပင်များ</a></li>
                                    <li><a class="dropdown-item" href="Gallery.aspx"><i class="fas fa-images"></i> အပင်ပြခန်း</a></li>
                                    <li><a class="dropdown-item" href="DiseaseIdentifier.aspx"><i class="fas fa-leaf"></i> အပင်ရောဂါဖော်ထုတ်ခြင်း</a></li>                                
                                </ul>
                            </li>
                           <li class="nav-item dropdown">
                        <a class="nav-link dropdown-toggle" href="#" id="cultivationDropdown" role="button" data-bs-toggle="dropdown" aria-expanded="false">
                            စိုက်ပျိုးနည်းလမ်း
                        </a>
                        <ul class="dropdown-menu" aria-labelledby="cultivationDropdown">
                            <li><a class="dropdown-item" href="CultivationAdvisor.aspx"><i class="fas fa-robot me-1"></i> AIမှအကြံပေးစနစ်</a></li>
                            <li><a class="dropdown-item" href="ManualCultivationAdvisor.aspx"><i class="fas fa-seedling"></i> Websiteမှအကြံပေးစနစ်</a></li>
                        </ul>
                    </li>
                       </ul>
                    </div>
                    <div class="navbar align-self-center d-flex">
                        <% if (Session["UserID"] != null) { %>
                            <div class="dropdown">
                                <a class="nav-icon position-relative text-decoration-none dropdown-toggle" href="#" role="button" id="userDropdown" data-bs-toggle="dropdown" aria-expanded="false">
                                    <i class="fa fa-fw fa-user text-dark mr-3"></i>
                                    <% if (Session["Username"] != null) { %>
                                        <%= Session["Username"] %>
                                    <% } %>
                                </a>
                                <ul class="dropdown-menu dropdown-menu-end" aria-labelledby="userDropdown">
                                    <li><a class="dropdown-item" href="UserProfile.aspx">ကိုယ်ရေးအချက်အလက်</a></li>
                                    <li><a class="dropdown-item" href="UserChat.aspx">Live Chatbox</a></li>
                                    <li><a class="dropdown-item" href="logout.aspx">ထွက်ရန်</a></li>
                                </ul>
                            </div>
                        <% } else { %>
                            <a class="nav-icon position-relative text-decoration-none" href="#" data-bs-toggle="modal" data-bs-target="#loginModal">
                                <i class="fa fa-fw fa-user text-dark mr-3"></i>
                            </a>
                        <% } %>
                    </div>
                    <div class="modal fade" id="loginModal" tabindex="-1" aria-labelledby="loginModalLabel" aria-hidden="true">
                        <div class="modal-dialog modal-dialog-centered">
                            <div class="modal-content">
                                <div class="modal-header">
                                    <h5 class="modal-title" id="loginModalLabel">အကောင့်ဝင်ရန်</h5>
                                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                                </div>
                                <div class="modal-body">
                                    <div class="mb-3">
                                        <label for="txtLoginUsername" class="form-label">အသုံးပြုသူအမည် / အီးမေးလ်</label>
                                        <asp:TextBox ID="txtLoginUsername" runat="server" CssClass="form-control" />
                                    </div>
                                    <div class="mb-3">
                                        <label for="txtLoginPassword" class="form-label">လျှို့ဝှက်နံပါတ်</label>
                                        <asp:TextBox ID="txtLoginPassword" runat="server" CssClass="form-control" TextMode="Password" />
                                    </div>
                                    <asp:Button ID="btnLogin" runat="server" Text="ဝင်ရောက်မည်" OnClick="btnLogin_Click" CssClass="btn btn-primary w-100" />
                                    <div class="d-flex justify-content-between mt-3">
                                        <a href="Signup.aspx" class="text-decoration-none">အကောင့်အသစ်ဖွင့်ရန်</a>
                                         <a href="ForgotPassword.aspx" class="text-decoration-none">လျှို့ဝှက်နံပါတ်မေ့နေလား?</a>
                                    </div>
                                    <asp:Label ID="lblLoginMessage" runat="server" CssClass="alert alert-danger mt-3" Visible="false"></asp:Label>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </nav>
        <div id="template-mo-zay-hero-carousel" class="carousel slide" data-bs-ride="carousel">
            <ol class="carousel-indicators">
                <li data-bs-target="#template-mo-zay-hero-carousel" data-bs-slide-to="0" class="active"></li>
                <li data-bs-target="#template-mo-zay-hero-carousel" data-bs-slide-to="1"></li>
                <li data-bs-target="#template-mo-zay-hero-carousel" data-bs-slide-to="2"></li>
            </ol>
            <div class="carousel-inner">
               <asp:Repeater ID="rpCarousel" runat="server" EnableViewState="false">
                <ItemTemplate>
                    <div class="carousel-item <%# Container.ItemIndex == 0 ? "active" : "" %>">
                        <div class="container">
                            <div class="row p-5">
                                <div class="mx-auto col-md-8 col-lg-6 order-lg-last">
                                    <img class="img-fluid" src='<%# Eval("ImagePath", "images/plants/{0}") %>' alt='<%# Eval("Name") %>' style="max-height: 600px; object-fit: contain;">
                                </div>
                                <div class="col-lg-6 mb-0 d-flex align-items-center">
                                    <div class="text-align-left align-self-center">
                                        <h1 class="h1 text-success"><b><%# Eval("TypeName_MM") %></b></h1><br />
                                        <h3 class="h2"><%# Eval("Name") %></h3>
                                        <p><%# TruncateDescription(Eval("Description").ToString(), 40) %></p>
                                        <a href='PlantDetails.aspx?id=<%# Eval("PlantID") %>' class="btn btn-success mt-3">အသေးစိတ်ကြည့်ရန်</a>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
            </div>
            <a class="carousel-control-prev text-decoration-none w-auto ps-3" href="#template-mo-zay-hero-carousel" role="button" data-bs-slide="prev">
                <i class="fas fa-chevron-left"></i>
            </a>
            <a class="carousel-control-next text-decoration-none w-auto pe-3" href="#template-mo-zay-hero-carousel" role="button" data-bs-slide="next">
                <i class="fas fa-chevron-right"></i>
            </a>
        </div>
            <section class="bg-light">
                <div class="container py-5">
                    <div class="row text-center py-3">
                        <div class="col-lg-6 m-auto">
                            <h1 class="h1">ယခုရာသီအတွက်စိုက်ပျိုးရန်သင့်တော်သောအပင်များ</h1>
                        </div>
                    </div>
                    <div class="row">
                        <asp:Repeater ID="rpFeaturedPlants" runat="server">
                            <ItemTemplate>
                                <div class="col-12 col-md-4 mb-4">
                                    <div class="card h-100">
                                        <a href='PlantDetails.aspx?id=<%# Eval("PlantID") %>'>
                                            <img src='<%# Eval("ImagePath", "images/plants/{0}") %>' class="card-img-top" alt='<%# Eval("Name") %>' />
                                        </a>
                                        <div class="card-body text-center">
                                            <a href='PlantDetails.aspx?id=<%# Eval("PlantID") %>' class="h4 text-decoration-none text-dark"><%# Eval("Name") %></a>
                                            <p class="card-text text-muted"><%# TruncateDescription(Eval("Description").ToString(), 40) %></p>
                                            <p class="text-muted"><%# Eval("ScientificName") %></p>
                                        </div>
                                    </div>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </div>
            </section>
              <footer class="bg-dark" id="tempaltemo_footer">
            <div class="container">
                <div class="row">

                    <div class="col-md-4 pt-5">
                        <h2 class="h2 text-success border-bottom pb-3 border-light logo">FarmIQ</h2>
                        <ul class="list-unstyled text-light footer-link-list">
                            <li>
                                <i class="fas fa-map-marker-alt fa-fw"></i>
                                Pathein Ayeyarwady Region.
                            </li>
                            <li>
                                <i class="fa fa-phone fa-fw"></i>
                                <a class="text-decoration-none" href="tel:010-020-0340">959-6737-701487</a>
                            </li>
                            <li>
                                <i class="fa fa-envelope fa-fw"></i>
                                <a class="text-decoration-none" href="mailto:farmiq@company.com">farmiq@website.com</a>
                            </li>
                        </ul>
                    </div>

                  <div class="col-md-4 pt-5">
                        <h2 class="h2 text-light border-bottom pb-3 border-light">အပင်များ</h2>
                        <ul class="list-unstyled text-light footer-link-list">
                            <asp:Repeater ID="rpFooterPlantLinks" runat="server">
                                <ItemTemplate>
                                    <li><a class="text-decoration-none" href='PlantList.aspx?type=<%# Eval("PlantTypeID") %>'><i class="fas fa-leaf"></i> <%# Eval("TypeName_MM") %>များ</a></li>
                                </ItemTemplate>
                            </asp:Repeater>
                        </ul>
                    </div>

                    <div class="col-md-4 pt-5">
                        <h2 class="h2 text-light border-bottom pb-3 border-light">Websiteလမ်းညွှန်</h2>
                        <ul class="list-unstyled text-light footer-link-list">
                            <li>
                                <a class="text-decoration-none" href="#">
                                    <i class="fas fa-home fa-fw"></i> မူလစာမျက်နှာ
                                </a>
                            </li>
                            <li>
                                <a class="text-decoration-none" href="About.aspx">
                                    <i class="fas fa-info-circle fa-fw"></i> ကျွန်ုပ်တို့၏အကြောင်း
                                </a>
                            </li>
                            <li>
                                <a class="text-decoration-none" href="FAQs.aspx">
                                    <i class="fas fa-question-circle fa-fw"></i> FAQs
                                </a>
                            </li>
                            <li>
                                <a class="text-decoration-none" href="Contact.aspx">
                                    <i class="fas fa-envelope fa-fw"></i> ဆက်သွယ်ရန်
                                </a>
                            </li>
                        </ul>
                    </div>

                </div>

                <div class="row text-light mb-4">
                    <div class="col-12 mb-3">
                        <div class="w-100 my-3 border-top border-light"></div>
                    </div>
                    
                <div class="col-auto">
                    <label class="sr-only" for="txtSubscribeEmail">Email address</label>
                    <div class="input-group mb-2">
                        <asp:TextBox ID="txtSubscribeEmail" runat="server" CssClass="form-control bg-dark border-light text-light" placeholder="Email address"></asp:TextBox>
                        <asp:Button ID="btnSubscribe" runat="server" Text="Subscribe" OnClick="btnSubscribe_Click" CssClass="input-group-text btn-success text-light" />
                    </div>
                    <asp:Label ID="lblSubscribeMessage" runat="server" CssClass="text-light mt-2" Visible="false"></asp:Label>
                </div>
                </div>
            </div>

            <div class="w-100 bg-green py-3">
                <div class="container">
                    <div class="row pt-2">
                        <div class="col-12">
                            <p class="text-center text-light">
                                Welcome to FarmIQ Web
                            </p>
                        </div>
                    </div>
                </div>
            </div>
        </footer>
      <script src="assets/js/jquery-3.7.1.min.js"></script>
        <script src="assets/js/bootstrap.bundle.min.js"></script>
        <script src="assets/js/templatemo.js"></script>
        <script src="assets/js/custom.js"></script>
        <script>
            $(document).ready(function () {
                if (window.location.search.indexOf('showlogin=true') > -1) {
                    $('#loginModal').modal('show');
                }
            });
        </script>
    </form>
</body>
</html>