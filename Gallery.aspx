<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Gallery.aspx.cs" Inherits="FarmIQ.Gallery" %>
<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <title>အပင်ပြခန်း</title>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <link rel="stylesheet" href="assets/css/bootstrap.min.css">
    <link rel="stylesheet" href="assets/css/templatemo.css">
    <link rel="stylesheet" href="assets/css/custom.css">
    <link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Roboto:wght@100;200;300;400;500;700;900&display=swap">
    <link rel="stylesheet" href="assets/css/fontawesome.min.css">
    <style>
        .gallery-card {
            box-shadow: 0 4px 8px rgba(0,0,0,0.1);
            transition: transform 0.3s;
            cursor: pointer;
            height: 100%;
        }
        .gallery-card:hover {
            transform: scale(1.02);
        }
        .gallery-card img {
            width: 100%;
            height: auto;
            border-bottom: 1px solid #ddd;
        }
        .modal-footer .btn {
            width: 100%;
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
            <h2 class="text-center">အပင်ပြခန်း</h2>
            <hr />

            <!-- Gallery row -->
            <div class="row g-4">
                <asp:Repeater ID="rpGallery" runat="server">
                    <ItemTemplate>
                        <div class="col-lg-4 col-md-6 col-sm-12">
                            <div class="card gallery-card h-100" 
                                 data-bs-toggle="modal" 
                                 data-bs-target="#photoModal"
                                 onclick='setModalImage("<%# Eval("ImagePath", "images/gallery/{0}") %>", "<%# Eval("Title") %>", "<%# Eval("Description") %>", "<%# Eval("Username") %>")'>
                                <img src='<%# Eval("ImagePath", "images/gallery/{0}") %>' alt='<%# Eval("Title") %>' />
                                <div class="card-body">
                                    <h5 class="card-title"><%# Eval("Title") %></h5>
                                    <p class="card-text text-muted">တင်သူ: <%# Eval("Username") %></p>
                                </div>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
            
            <asp:Label ID="lblNoPhotos" runat="server" Text="ပြခန်းတွင် ပုံများမရှိသေးပါ" CssClass="alert alert-warning mx-auto mt-3" Visible="false"></asp:Label>
        </main>
        
        <!-- Modal -->
        <div class="modal fade" id="photoModal" tabindex="-1" aria-labelledby="photoModalLabel" aria-hidden="true">
            <div class="modal-dialog modal-lg modal-dialog-centered">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title" id="photoModalLabel"></h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                    </div>
                    <div class="modal-body text-center">
                        <img id="modalImage" class="img-fluid" src="" alt="Gallery Image" />
                        <p id="modalDescription" class="mt-3"></p>
                    </div>
                    <div class="modal-footer">
                        <a id="btnDownload" href="javascript:void(0)" class="btn btn-primary">ပုံဒေါင်းလုပ်ဆွဲရန်</a>
                        <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">ပိတ်မည်</button>
                    </div>


                </div>
            </div>
        </div>

        <footer class="bg-success mt-5" id="tempaltemo_footer">
            <div class="w-100  py-3">
                <div class="container">
                    <div class="row pt-2">
                        <div class="col-12 text-center">
                            <p class="text-center text-light">Gallery Of Farm IQ</p>
                        </div>
                    </div>
                </div>
            </div>
        </footer>
        <script src="assets/js/jquery-1.11.0.min.js"></script>
        <script src="assets/js/bootstrap.bundle.min.js"></script>
        <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
<script>
    function setModalImage(imageUrl, title, description, username) {
        document.getElementById('photoModalLabel').innerText = title;
        document.getElementById('modalImage').src = imageUrl;
        document.getElementById('modalDescription').innerText = description + " (တင်သူ: " + username + ")";

        var isLoggedIn = '<%= Session["UserID"] != null ? "true" : "false" %>';

        if (isLoggedIn === "true") {
            // ✅ Login ဝင်ထားရင် → href ကို ပုံ url သတ်မှတ်
            let btn = document.getElementById('btnDownload');
            btn.href = imageUrl;
            btn.setAttribute("download", "");
            btn.onclick = null; // alert မထပ်ဖို့
            btn.innerText = "ပုံဒေါင်းလုပ်ဆွဲရန်";
        } else {
            // ❌ Login မဝင်ရင် → Alert function သတ်မှတ်
            let btn = document.getElementById('btnDownload');
            btn.href = "javascript:void(0)";
            btn.removeAttribute("download");
            btn.onclick = function () { showLoginAlert(); };
            btn.innerText = "ပုံဒေါင်းလုပ်ဆွဲရန်";
        }
    }

    function showLoginAlert() {
        Swal.fire({
            icon: 'warning',
            title: 'အကောင့်မဝင်ထားပါ',
            text: 'ပုံဒေါင်းလုပ်ဆွဲရန် အရင် အကောင့်ဝင်ပါ',
            confirmButtonText: 'Login သို့သွားမည်'
        }).then((result) => {
            if (result.isConfirmed) {
                window.location.href = "index.aspx?showlogin=true";
            }
        });
    }
</script>

    </form>
</body>
</html>
