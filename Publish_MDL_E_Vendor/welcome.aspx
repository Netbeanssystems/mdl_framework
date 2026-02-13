<%@ Page Language="C#" AutoEventWireup="true" CodeFile="welcome.aspx.cs" Inherits="Publish_MDL_E_Vendor_welcome" %>

<!DOCTYPE html>
<html lang="en">

<head>
    <meta charset="UTF-8">
    <title>Online Vendor Registration | Mazagon Dock Shipbuilders Ltd.</title>
<%--    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.2.2/dist/css/bootstrap.min.css" rel="stylesheet">--%>
     <link href="~/Content/bootstrap.min.css" rel="stylesheet" runat="server" />

    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0-beta3/css/all.min.css">
    <style>
        :root {
            --primary-color: #1a2a53;
            --accent-color: #1a2a53;
            --background-color: #f0f2f5;
            --text-color: #333;
            --box-shadow: 0 4px 12px rgba(0, 0, 0, 0.08);
            --transition: all 0.3s ease-in-out;
        }

        body {
            background-color: var(--background-color);
            font-family: 'Segoe UI', Arial, sans-serif;
            margin: 0;
            padding-top: 140px;
            line-height: 1.6;
            color: var(--text-color);
        }

        .site-header {
            background-color: var(--primary-color);
            color: white;
            padding: 1rem 2rem;
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            z-index: 1000;
            display: flex;
            justify-content: space-between;
            align-items: center;
        }

        .header-content img {
            height: 70px;
            max-width: 100%;
        }

        /* Strong visible focus for links and buttons */
        a:focus,
        button:focus {
            outline: 3px solid red;
            /* bright red border */
            outline-offset: 3px;
            /* little gap around element */
            border-radius: 4px;
            /* rounded outline for readability */
        }



        /* Focus visible on the whole tile */
        .action-card a:focus {
            outline: 3px solid red;
            outline-offset: -3px;
        }

        /* Language switcher */
        .language-switcher button {
            background-color: transparent;
            color: white;
            border: 1px solid white;
            padding: 8px 15px;
            border-radius: 20px;
            cursor: pointer;
            transition: background-color 0.3s, color 0.3s;
            font-size: 20px;
        }

        .language-switcher button:hover,
        .language-switcher button:focus {
            background-color: var(--primary-color);
            color: white;
            outline: 2px solid red;
            outline-offset: 2px;

        }

        .main-container {
            padding: 2.5rem 1.5rem;
            min-height: 70vh;
        }

        .page-title {
            text-align: center;
            margin-bottom: 2.5rem;
            font-size: 1.8rem;
            font-weight: 600;
        }

        .card-container {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(280px, 1fr));
            gap: 2rem;
        }

        .action-card {
            background-color: white;
            border-radius: 12px;
            box-shadow: var(--box-shadow);
            text-align: center;
            transition: var(--transition);
            height: 100%;
        }

        .action-card:hover {
            transform: translateY(-8px);
            box-shadow: 0 8px 24px rgba(0, 0, 0, 0.15);
            outline: 2px solid red;
        }

        .action-card a {
            display: block;
            width: 100%;
            height: 100%;
            text-decoration: none;
            color: var(--primary-color);
            font-weight: 600;
            border-radius: 12px;
            /* match card shape */
            padding: 2.5rem 1.5rem;
            /* move padding here instead of .action-card */
        }

        .action-card .icon {
            font-size: 2.5rem;
            color: var(--accent-color);
            margin-bottom: 1rem;
        }

        .action-card h2 {
            font-size: 1.5rem;
        }

        .link-footer {
            text-align: center;
            margin-top: 4rem;
        }

        .link-footer a {
            color: var(--primary-color);
            font-weight: 600;
            text-decoration: none;
            transition: color 0.2s ease-in-out;
        }

        .link-footer a:hover {
            color: var(--accent-color);
            text-decoration: underline;
        }

        .site-footer {
            background-color: var(--primary-color);
            color: white;
            text-align: center;
            font-size: 14px;
            padding: 0.5rem 0;
        }
    </style>
</head>

<body>
    <header class="site-header">
        <div class="header-content">
            <a href="/">
                <img src="/Assets/images/logo.svg" alt="MDL Logo">
            </a>
        </div>
        <!-- Language Switcher -->
        <div class="language-switcher">
            <button id="switchBtn" class="btn" title="Switch to Hindi" type="button" onclick="openConfirmModal()">
                
			हिन्दी
            </button>
        </div>
    </header>

    <main class="main-container">
        <div class="container">
            <h1 class="page-title" id="pageTitle">
                <span data-lang="hindi">ऑनलाइन विक्रेता पंजीकरण</span>
                <span data-lang="english">Online Vendor Registration</span>
            </h1>

            <div class="card-container">
                <div class="action-card">
                    <a href="index.aspx?msg=N" aria-label="Register as new vendor">
                        <i class="fas fa-user-plus icon" aria-hidden="true"></i>
                        <h2>
                            <span data-lang="hindi">नया विक्रेता</span>
                            <span data-lang="english">New Vendor</span>
                        </h2>
                    </a>
                </div>
                <div class="action-card">
                    <a href="index.aspx?msg=R" aria-label="Renew vendor registration">
                        <i class="fas fa-sync-alt icon" aria-hidden="true"></i>
                        <h2>
                            <span data-lang="hindi">विक्रेता का नवीनीकरण</span>
                            <span data-lang="english">Renew Vendor</span>
                        </h2>
                    </a>
                </div>
                <div class="action-card">
                    <a href="index.aspx?msg=E" aria-label="Access existing vendor account">
                        <i class="fas fa-user-check icon" aria-hidden="true"></i>
                        <h2>
                            <span data-lang="hindi">मौजूदा विक्रेता</span>
                            <span data-lang="english">Existing Vendor</span>
                        </h2>
                    </a>
                </div>
            </div>

            <div class="link-footer">
                <h3>
                    <a href="/images/pdf/Checklist_for_Supplier_230525.pdf" target="_blank">
                        <i class="fas fa-clipboard-list" aria-hidden="true"></i>
                        <span data-lang="hindi">आपूर्तिकर्ता के लिए जांच सूची</span>
                        <span data-lang="english">Check List for Supplier</span>
                    </a>
                </h3>
            </div>
        </div>
    </main>

    <footer class="site-footer">
        <div class="container">
            <p class="mb-0">Copyright © 2025 MDL. All Rights Reserved.</p>
        </div>
    </footer>

    <!-- Accessible Modal -->
    <div class="modal fade" id="langConfirmModal" tabindex="-1" aria-labelledby="langConfirmTitle" aria-modal="true"
        role="dialog">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content">
                <div class="modal-header">
                    <h2 class="modal-title fs-5" id="langConfirmTitle">
                        <span data-lang="english">Confirm Language Change</span>
                        <span data-lang="hindi">भाषा परिवर्तन की पुष्टि करें</span>
                    </h2>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body" id="langConfirmMessage">
                    <!-- This will be set dynamically by JS -->
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">
                        <span data-lang="english">Cancel</span>
                        <span data-lang="hindi">रद्द करें</span>
                    </button>
                    <button type="button" class="btn btn-primary" id="confirmLangSwitch">
                        <span data-lang="english">Yes, Change</span>
                        <span data-lang="hindi">हाँ, बदलें</span>
                    </button>
                </div>
            </div>
        </div>
    </div>


    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.2.2/dist/js/bootstrap.bundle.min.js"></script>
    <script>
        let currentLang = "english"; // default

        function openConfirmModal() {
            const targetLang = (currentLang === "english") ? "hindi" : "english";
            const message = (targetLang === "hindi")
                ? "Do you want to change website language to Hindi?"
                : "क्या आप वेबसाइट की भाषा अंग्रेजी में बदलना चाहते हैं?";

            document.getElementById("langConfirmMessage").textContent = message;

            // Show modal
            const modal = new bootstrap.Modal(document.getElementById("langConfirmModal"));
            modal.show();

            // Handle confirm button
            document.getElementById("confirmLangSwitch").onclick = function () {
                modal.hide();
                currentLang = targetLang;
                updateLanguage();
            };
        }

        function updateLanguage() {
            // Toggle text display
            document.querySelectorAll("[data-lang]").forEach(el => {
                el.style.display = (el.dataset.lang === currentLang) ? "inline" : "none";
            });

            // Update button text & title
            const switchBtn = document.getElementById("switchBtn");
            switchBtn.textContent = (currentLang === "english") ? " हिन्दी" : "English";
			switchBtn.title= (currentLang === "english") ? "Switch to Hindi" : "Switch to English";

            // Update html lang
            document.documentElement.setAttribute("lang", currentLang === "english" ? "en" : "hi");

            // Update page title
            document.title = (currentLang === "english")
                ? "Online Vendor Registration | Mazagon Dock Shipbuilders Ltd."
                : "ऑनलाइन विक्रेता पंजीकरण | मझगांव डॉक शिपबिल्डर्स लिमिटेड";
				
		

            // Move focus to main heading so SR users know language changed
            document.getElementById("pageTitle").focus();
        }

        // Initialize
        window.onload = function () {
            updateLanguage();
            // Make heading programmatically focusable
            document.getElementById("pageTitle").setAttribute("tabindex", "-1");
        };
    </script>
</body>

</html>