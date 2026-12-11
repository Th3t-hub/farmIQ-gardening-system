<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="FAQs.aspx.cs" Inherits="FarmIQ.FAQs" %>

<!DOCTYPE html>
<html lang="en">
<head runat="server">
    <title>FAQs</title>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <link rel="stylesheet" href="assets/css/bootstrap.min.css">
    <link rel="stylesheet" href="assets/css/templatemo.css">
    <link rel="stylesheet" href="assets/css/custom.css">
    <link rel="stylesheet" href="https://fonts.googleapis.com/css2?family=Roboto:wght@100;200;300;400;500;700;900&display=swap">
    <link rel="stylesheet" href="assets/css/fontawesome.min.css">
</head>
<body class="d-flex flex-column min-vh-100">
    <form id="form1" runat="server" class="flex-grow-1">
        <nav class="navbar navbar-expand-lg navbar-light shadow">
            <div class="container d-flex justify-content-between align-items-center">
                <a class="navbar-brand text-success logo h1 align-self-center" href="index.aspx">FarmIQ</a>
            </div>
        </nav>

        <main class="container mt-5">
            <div class="row">
                <div class="col-md-10 mx-auto">
                    <h2 class="text-center">မကြာခဏမေးလေ့ရှိသောမေးခွန်းများ (FAQs)</h2>
                    <hr />

<div class="accordion" id="faqAccordion">
                        <div class="accordion-item">
                            <h2 class="accordion-header" id="headingOne">
                                <button class="accordion-button" type="button" data-bs-toggle="collapse" data-bs-target="#collapseOne" aria-expanded="true" aria-controls="collapseOne">
                                    FarmIQ ဆိုတာ ဘာလဲ?
                                </button>
                            </h2>
                            <div id="collapseOne" class="accordion-collapse collapse show" aria-labelledby="headingOne" data-bs-parent="#faqAccordion">
                                <div class="accordion-body">
                                    FarmIQ သည် တစ်နိုင်တစ်ပိုင် စိုက်ပျိုးသူများအတွက် အပင်စိုက်ပျိုးနည်းလမ်းများ၊ ဗဟုသုတများ နှင့် အကြံပြုချက်များကို မျှဝေပေးသော ဝက်ဘ်ဆိုက်တစ်ခု ဖြစ်ပါသည်။
                                </div>
                            </div>
                        </div>
                        <div class="accordion-item">
                            <h2 class="accordion-header" id="headingTwo">
                                <button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#collapseTwo" aria-expanded="false" aria-controls="collapseTwo">
                                    Live Chat ကို ဘယ်လိုအသုံးပြုနိုင်လဲ?
                                </button>
                            </h2>
                            <div id="collapseTwo" class="accordion-collapse collapse" aria-labelledby="headingTwo" data-bs-parent="#faqAccordion">
                                <div class="accordion-body">
                                    ဝက်ဘ်ဆိုက်တွင် အကောင့်ဝင်ပြီးပါက Admin နှင့် စိုက်ပျိုးရေးနှင့်ပတ်သက်သော ကိစ္စရပ်များကို တိုက်ရိုက်မေးမြန်းဆွေးနွေးနိုင်ပါသည်။
                                </div>
                            </div>
                        </div>
                        <div class="accordion-item">
                            <h2 class="accordion-header" id="headingThree">
                                <button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#collapseThree" aria-expanded="false" aria-controls="collapseThree">
                                    အကောင့်မဝင်ဘဲ စာကြည့်တိုက်မှ စာအုပ်များဖတ်နိုင်ပါသလား?
                                </button>
                            </h2>
                            <div id="collapseThree" class="accordion-collapse collapse" aria-labelledby="headingThree" data-bs-parent="#faqAccordion">
                                <div class="accordion-body">
                                    အကောင့်ဝင်ရောက်မှသာ စာအုပ်များကို ဖတ်ရှုနိုင်ပါမည်။
                                </div>
                            </div>
                        </div>
                        <div class="accordion-item">
                            <h2 class="accordion-header" id="headingFour">
                                <button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#collapseFour" aria-expanded="false" aria-controls="collapseFour">
                                    စိုက်ပျိုးနည်းလမ်းအကြံပေးစနစ်ကို ဘယ်လိုအသုံးပြုရမလဲ?
                                </button>
                            </h2>
                            <div id="collapseFour" class="accordion-collapse collapse" aria-labelledby="headingFour" data-bs-parent="#faqAccordion">
                                <div class="accordion-body">
                                    အပင်အမျိုးအစား၊ မြေအမျိုးအစားနှင့် ရာသီဥတုကို ရွေးချယ်ပေးခြင်းဖြင့် သင့်တော်သော စိုက်ပျိုးနည်းလမ်းများကို အကြံပြုချက်ရယူနိုင်ပါသည်။
                                </div>
                            </div>
                        </div>
                        <div class="accordion-item">
                            <h2 class="accordion-header" id="headingFive">
                                <button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#collapseFive" aria-expanded="false" aria-controls="collapseFive">
                                    အပင်ရောဂါများကို ဘယ်လိုရှာဖွေနိုင်လဲ?
                                </button>
                            </h2>
                            <div id="collapseFive" class="accordion-collapse collapse" aria-labelledby="headingFive" data-bs-parent="#faqAccordion">
                                <div class="accordion-body">
                                    အပင်အမျိုးအစားနှင့် ရောဂါလက္ခဏာများကို ရွေးချယ်ပေးခြင်းဖြင့် ဖြစ်နိုင်သော အပင်ရောဂါများနှင့် ကုသနည်းများကို ရှာဖွေနိုင်ပါသည်။
                                </div>
                            </div>
                        </div>
                        <div class="accordion-item">
                            <h2 class="accordion-header" id="headingSix">
                                <button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#collapseSix" aria-expanded="false" aria-controls="collapseSix">
                                    အကောင့်မဝင်ဘဲ စာအုပ်များကြည့်လို့ရလား?
                                </button>
                            </h2>
                            <div id="collapseSix" class="accordion-collapse collapse" aria-labelledby="headingSix" data-bs-parent="#faqAccordion">
                                <div class="accordion-body">
                                    အကောင့်မဝင်ဘဲ စာအုပ်စာရင်းကိုတော့ ကြည့်လို့ရပါတယ်။ ဒါပေမယ့် စာအုပ်ကို download လုပ်ဖို့ သို့မဟုတ် ဖတ်ဖို့အတွက်တော့ အကောင့်ဝင်ရန်လိုအပ်ပါသည်။
                                </div>
                            </div>
                        </div>
                        <div class="accordion-item">
                            <h2 class="accordion-header" id="headingSeven">
                                <button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#collapseSeven" aria-expanded="false" aria-controls="collapseSeven">
                                    Password မေ့သွားရင် ဘာလုပ်ရမလဲ?
                                </button>
                            </h2>
                            <div id="collapseSeven" class="accordion-collapse collapse" aria-labelledby="headingSeven" data-bs-parent="#faqAccordion">
                                <div class="accordion-body">
                                    Login page မှာရှိတဲ့ "လျှို့ဝှက်နံပါတ်မေ့နေလား?" ကိုနှိပ်ပြီး သင့် email ကိုဖြည့်ပေးပါ။ password ပြန်လည်သတ်မှတ်ရန်အတွက် link ကို သင့် email သို့ ပို့ပေးပါမည်။
                                </div>
                            </div>
                        </div>
                        <div class="accordion-item">
                            <h2 class="accordion-header" id="headingEight">
                                <button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#collapseEight" aria-expanded="false" aria-controls="collapseEight">
                                    Admin နဲ့တိုက်ရိုက်စကားပြောလို့ရလား?
                                </button>
                            </h2>
                            <div id="collapseEight" class="accordion-collapse collapse" aria-labelledby="headingEight" data-bs-parent="#faqAccordion">
                                <div class="accordion-body">
                                    ရပါတယ်။ အကောင့်ဝင်ပြီးပါက "Live Chatbox" မှတစ်ဆင့် Admin နှင့် တိုက်ရိုက်စကားပြောနိုင်ပါသည်။
                                </div>
                            </div>
                        </div>
                        <div class="accordion-item">
                            <h2 class="accordion-header" id="headingNine">
                                <button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#collapseNine" aria-expanded="false" aria-controls="collapseNine">
                                    ကိုယ်ရေးအချက်အလက်များကို ဘယ်လိုပြင်ဆင်ရမလဲ?
                                </button>
                            </h2>
                            <div id="collapseNine" class="accordion-collapse collapse" aria-labelledby="headingNine" data-bs-parent="#faqAccordion">
                                <div class="accordion-body">
                                    Login ဝင်ပြီးပါက ညာဘက်အပေါ်ထောင့်ရှိ သင့် username ကိုနှိပ်၍ "ကိုယ်ရေးအချက်အလက်" page မှတစ်ဆင့် ပြင်ဆင်နိုင်ပါသည်။
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </main>
    </form>       

    <footer class="bg-dark mt-auto" id="tempaltemo_footer">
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

    <script src="assets/js/jquery-1.11.0.min.js"></script>
    <script src="assets/js/jquery-migrate-1.2.1.min.js"></script>
    <script src="assets/js/bootstrap.bundle.min.js"></script>
</body>

</html>