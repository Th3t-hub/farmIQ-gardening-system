<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="VideoLibrary.aspx.cs" Inherits="FarmIQ.VideoLibrary" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <title>ဗီဒီယိုပညာပေးစာကြည့်တိုက်</title>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <link rel="stylesheet" href="assets/css/bootstrap.min.css">
    <link rel="stylesheet" href="assets/css/templatemo.css">
    <link rel="stylesheet" href="assets/css/custom.css">
    <link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Roboto:wght@100;200;300;400;500;700;900&display=swap">
    <link rel="stylesheet" href="assets/css/fontawesome.min.css">
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
    <style>
        .video-card-title { font-weight: 500; font-size: 1.2rem; color: #1a1a1a; }
        .video-card-description { color: #666; font-size: 0.9rem; height: 40px; overflow: hidden; text-overflow: ellipsis; }
        .video-thumbnail-container { position: relative; cursor: pointer; overflow: hidden; }
        .video-thumbnail { transition: transform 0.3s ease; }
        .video-thumbnail:hover { transform: scale(1.05); }
        .play-button { position: absolute; top: 50%; left: 50%; transform: translate(-50%, -50%); color: white; font-size: 3rem; opacity: 0.8; transition: opacity 0.3s ease; }
        .video-thumbnail-container:hover .play-button { opacity: 1; }
        #videoModal .modal-body { padding: 0; }
        #videoModal .embed-responsive { position: relative; display: block; width: 100%; padding: 0; overflow: hidden; }
        #videoModal .embed-responsive::before { content: ""; display: block; padding-top: 56.25%; }
        #videoModal .embed-responsive-item { position: absolute; top: 0; bottom: 0; left: 0; width: 100%; height: 100%; border: 0; }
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
            <h2 class="text-center">ဗီဒီယိုပညာပေးစာကြည့်တိုက်</h2>
            <hr />

            <div class="row mb-3">
                <div class="col-md-4 mx-auto">
                    <label for="ddlPlantTypes">အမျိုးအစားအလိုက် စစ်ထုတ်ရန်:</label>
                    <asp:DropDownList ID="ddlPlantTypes" runat="server" CssClass="form-control" AutoPostBack="true" OnSelectedIndexChanged="ddlPlantTypes_SelectedIndexChanged">
                        <asp:ListItem Text="အားလုံး" Value="0"></asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>

            <div class="row">
                <asp:Repeater ID="rpVideos" runat="server">
                    <ItemTemplate>
                        <div class="col-md-4 mb-4">
                            <div class="card h-100">
                                <div class="video-thumbnail-container" onclick='showVideoModal("<%# Eval("VideoURL") %>"); return false;'>
                                    <img src='<%# Eval("ThumbnailURL") %>' class="card-img-top video-thumbnail" alt='<%# Eval("Title") %>' style="height: 200px; object-fit: cover;" />
                                    <span class="play-button"><i class="fas fa-play-circle"></i></span>
                                </div>
                                <div class="card-body">
                                    <h5 class="video-card-title"><%# Eval("Title") %></h5>
                                    <p class="card-text video-card-description"><%# Eval("Description") %></p>
                                    <p class="card-text text-muted mt-2"><strong>အမျိုးအစား:</strong> <%# Eval("TypeName_MM") %></p>
                                </div>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
                <asp:Label ID="lblNoVideos" runat="server" Text="ဗီဒီယိုများမရှိသေးပါ" CssClass="alert alert-warning mx-auto mt-3" Visible="false"></asp:Label>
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

        <footer class="bg-success mt-5" id="tempaltemo_footer">
            <div class="w-100  py-3">
                <div class="container">
                    <div class="row pt-2">
                        <div class="col-12 text-center">
                            <p class="text-center text-light">Video Library</p>
                        </div>
                    </div>
                </div>
            </div>
        </footer>
        
        <asp:HiddenField ID="hdnIsLoggedIn" runat="server" />
        <script src="assets/js/jquery-1.11.0.min.js"></script>
        <script src="assets/js/bootstrap.bundle.min.js"></script>
        <script>
            function showVideoModal(videoUrl) {
                var isLoggedIn = $('#hdnIsLoggedIn').val() === "True";
                var embedUrl = videoUrl.replace('watch?v=', 'embed/');

                // Login ဝင်ထားရင် ဗီဒီယိုကို အပြည့်အစုံပြပါ
                if (isLoggedIn) {
                    $('#videoFrame').attr('src', embedUrl + "?autoplay=1&rel=0&controls=1&modestbranding=1");
                    $('#videoModal').modal('show');
                } else {
                    // Login မဝင်ထားရင် 10 စက္ကန့်ပဲပြပါ
                    $('#videoFrame').attr('src', embedUrl + "?autoplay=1&rel=0&controls=1&modestbranding=1");
                    $('#videoModal').modal('show');

                    setTimeout(function () {
                        $('#videoFrame').attr('src', '');
                        $('#videoModal').modal('hide');

                        Swal.fire({
                            title: 'Login ဝင်ရန်လိုအပ်သည်',
                            text: 'ဗီဒီယိုအပြည့်အစုံကြည့်ရှုရန် အကောင့်ဝင်ရန်လိုအပ်ပါသည်။',
                            icon: 'warning',
                            showCancelButton: true,
                            confirmButtonText: 'အကောင့်ဝင်ရန်',
                            cancelButtonText: 'ပယ်ဖျက်မည်'
                        }).then((result) => {
                            if (result.isConfirmed) {
                                window.location.href = 'index.aspx?showlogin=true';
                            }
                        });
                    }, 10000); // 10 စက္ကန့်
                }
            }

            $('#videoModal').on('hidden.bs.modal', function () {
                $('#videoFrame').attr('src', '');
            });
        </script>
    </form>
</body>
</html>