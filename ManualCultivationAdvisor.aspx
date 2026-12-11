<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ManualCultivationAdvisor.aspx.cs" Inherits="FarmIQ.ManualCultivationAdvisor" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <title>FarmIQ - စိုက်ပျိုးမှု အကြံပေးစနစ် (Manual)</title>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <link rel="stylesheet" href="assets/css/bootstrap.min.css">
    <link rel="stylesheet" href="assets/css/templatemo.css">
    <link rel="stylesheet" href="assets/css/custom.css">
    <link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Roboto:wght@100;200;300;400;500;700;900&display=swap">
    <link rel="stylesheet" href="assets/css/fontawesome.min.css">
    <script src="assets/js/jquery-1.11.0.min.js"></script>
    <script src="assets/js/bootstrap.bundle.min.js"></script>
    <style>
        .video-thumbnail-container {
            position: relative;
            cursor: pointer;
            overflow: hidden;
        }
        .video-thumbnail {
            transition: transform 0.3s ease;
        }
        .video-thumbnail-container:hover .video-thumbnail {
            transform: scale(1.05);
        }
        .play-button {
            position: absolute;
            top: 50%;
            left: 50%;
            transform: translate(-50%, -50%);
            color: white;
            font-size: 3rem;
            opacity: 0.8;
            transition: opacity 0.3s ease;
        }
        .video-thumbnail-container:hover .play-button {
            opacity: 1;
        }
        .modal .embed-responsive {
            position: relative;
            display: block;
            width: 100%;
            padding: 0;
            overflow: hidden;
            padding-top: 56.25%; /* 16:9 Aspect Ratio */
        }
        .modal .embed-responsive-item {
            position: absolute;
            top: 0;
            bottom: 0;
            left: 0;
            width: 100%;
            height: 100%;
            border: 0;
        }
    </style>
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
                <div class="col-md-10 mx-auto">
                    <h2 class="text-center">Website စိုက်ပျိုးမှု အကြံပေးစနစ်</h2>
                    <hr />

                    <div class="card p-4">
                        <div class="row">
                            <div class="col-md-6 form-group">
                                <label>နေထိုင်ရာ</label>
                                <asp:DropDownList ID="ddlLocation" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="--- ရွေးချယ်ပါ ---" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="ကွန်ဒို" Value="Condo"></asp:ListItem>
                                    <asp:ListItem Text="ခြံဝန်း" Value="Farm"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-md-6 form-group">
                                <label>အပင်အမျိုးအစား</label>
                                <asp:DropDownList ID="ddlPlantType" runat="server" CssClass="form-control" EnableEventValidation="false">
                                    <asp:ListItem Text="--- ရွေးချယ်ပါ ---" Value="0"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="row">
                            <div class="col-md-6 form-group">
                                <label>မြေအမျိုးအစား</label>
                                <asp:DropDownList ID="ddlSoilType" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="--- ရွေးချယ်ပါ ---" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="သဲဆန်သောမြေ" Value="Sandy"></asp:ListItem>
                                    <asp:ListItem Text="ရွှံ့စေးမြေ" Value="Clay"></asp:ListItem>
                                    <asp:ListItem Text="မြေနီမြေ" Value="Red Soil"></asp:ListItem>
                                    <asp:ListItem Text="အားလုံး" Value="All"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col-md-6 form-group">
                                <label>ရာသီဉတု</label>
                                <asp:DropDownList ID="ddlSeason" runat="server" CssClass="form-control">
                                    <asp:ListItem Text="--- ရွေးချယ်ပါ ---" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="နွေရာသီ" Value="Summer"></asp:ListItem>
                                    <asp:ListItem Text="မိုးရာသီ" Value="Rainy"></asp:ListItem>
                                    <asp:ListItem Text="ဆောင်းရာသီ" Value="Winter"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>
                        
                        <div class="row mt-3">
                            <div class="col-md-12 text-center">
                                <asp:Button ID="btnGetAdvice" runat="server" Text="အကြံပြုချက်ရယူရန်" OnClick="btnGetAdvice_Click" CssClass="btn btn-success" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>

            <div class="row mt-5" id="adviceResultPanel" runat="server" visible="false">
                <div class="col-md-10 mx-auto">
                    <h3 class="text-center">အကြံပြုချက်များ</h3>
                    <hr />
                    
                    <asp:Label ID="lblNoAdvice" runat="server" Text="သင်ရွေးချယ်ထားသော အချက်အလက်များအတွက် အကြံဉာဏ်မရှိပါ" CssClass="alert alert-warning" Visible="false"></asp:Label>
                    
                    <div class="row">
                        <div class="col-md-12">
                             <asp:Repeater ID="rpTips" runat="server">
                                <ItemTemplate>
                                    <div class="card mb-4">
                                        <div class="card-body">
                                            <h5 class="card-title">အကြံပြုချက်</h5>
                                            <p class="card-text"><%# Eval("TipText") %></p>
                                        </div>
                                    </div>
                                </ItemTemplate>
                            </asp:Repeater>
                        </div>
                    </div>

                    <div class="row mt-5">
                        <div class="col-md-12">
                            <h4 class="text-center">ဆက်စပ်ဗီဒီယိုများ</h4>
                            <hr />
                            <div class="row">
                                <asp:Repeater ID="rpVideos" runat="server">
                                    <ItemTemplate>
                                        <div class="col-md-4 mb-4">
                                            <div class="card h-100">
                                                <div class="video-thumbnail-container" onclick='showVideoModal("<%# Eval("VideoURL") %>")'>
                                                    <img src='<%# Eval("ThumbnailURL") %>' class="card-img-top video-thumbnail" alt='<%# Eval("Title") %>' style="height: 200px; object-fit: cover;" />
                                                    <span class="play-button"><i class="fas fa-play-circle"></i></span>
                                                </div>
                                                <div class="card-body">
                                                    <h5 class="card-title"><%# Eval("Title") %></h5>
                                                </div>
                                            </div>
                                        </div>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </div>
                        </div>
                    </div>

                </div>
            </div>
        </main>

        <div class="modal fade" id="videoModal" tabindex="-1" aria-labelledby="videoModalLabel" aria-hidden="true">
            <div class="modal-dialog modal-lg">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title" id="videoModalLabel">ဗီဒီယိုကြည့်ရှုရန်</h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                    </div>
                    <div class="modal-body">
                        <div class="embed-responsive">
                            <iframe class="embed-responsive-item" id="videoFrame" src="" allow="accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture" allowfullscreen></iframe>
                        </div>
                    </div>
                </div>
            </div>
        </div>

       
         
        <script src="assets/js/jquery-1.11.0.min.js"></script>
        <script src="assets/js/bootstrap.bundle.min.js"></script>
        <script>
            function showVideoModal(videoUrl) {
                var embedUrl = videoUrl.replace('watch?v=', 'embed/');
                $('#videoFrame').attr('src', embedUrl + "?autoplay=1&rel=0&controls=1&modestbranding=1");
                $('#videoModal').modal('show');
            }
            $('#videoModal').on('hidden.bs.modal', function () {
                $('#videoFrame').attr('src', '');
            });
        </script>
    </form>
</body>
</html>