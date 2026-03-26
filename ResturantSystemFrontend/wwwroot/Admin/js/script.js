document.addEventListener("DOMContentLoaded", function () {
    buildSidebar();
    buildTopbar();
    highlightActiveMenu();
});

function buildSidebar() {
    const sidebar = document.getElementById("sidebar");
    if (!sidebar) return;

    const menuItems = [
        { id: "dashboard", label: "Dashboard", icon: "bi-speedometer2", href: urls.dashboard },
        { id: "menu", label: "Menu", icon: "bi-journal-richtext", href: urls.menu },
        { id: "orders", label: "Orders", icon: "bi-receipt-cutoff", href: urls.orders },
        { id: "tables", label: "Tables", icon: "bi-grid-3x3-gap-fill", href: urls.tables },
        { id: "reservations", label: "Reservations", icon: "bi-calendar-event", href: urls.reservations },
        { id: "inventory", label: "Inventory", icon: "bi-box-seam", href: urls.inventory },
        { id: "reports", label: "Reports", icon: "bi-graph-up", href: urls.reports }
    ];

    const currentPage = document.body.dataset.page || "";

    let navLinksHtml = "";
    menuItems.forEach(item => {
        const isActive = item.id === currentPage ? " active" : "";
        navLinksHtml += `
            <a class="nav-link${isActive}" href="${item.href}" data-menu-id="${item.id}">
                <i class="bi ${item.icon}"></i>
                <span>${item.label}</span>
            </a>
        `;
    });

    sidebar.innerHTML = `
        <div class="sidebar-brand">
            <div class="sidebar-brand-icon">
                <i class="bi bi-shop"></i>
            </div>
            <div class="sidebar-brand-text">
                <span class="sidebar-brand-title">Restaurant Admin</span>
                <span class="sidebar-brand-subtitle">Control Panel</span>
            </div>
        </div>
        <div class="sidebar-menu">
            ${navLinksHtml}
        </div>
        <div class="sidebar-footer">
            <span>Logged in as Admin</span>
        </div>
    `;
}

function buildTopbar() {
    const topbar = document.getElementById("topbar");
    if (!topbar) return;

    const pageTitleMap = {
        dashboard: "Dashboard",
        menu: "Menu",
        orders: "Orders",
        tables: "Tables",
        reservations: "Reservations",
        inventory: "Inventory",
        reports: "Reports"
    };

    const currentPage = document.body.dataset.page || "";
    const pageTitle = pageTitleMap[currentPage] || "Dashboard";

    topbar.innerHTML = `
        <nav class="navbar navbar-expand-lg topbar-navbar">
            <div class="container-fluid">
                <button class="sidebar-toggle-btn d-lg-none" type="button" aria-label="Toggle sidebar">
                    <i class="bi bi-list"></i>
                </button>

                <div class="d-flex flex-column ms-2">
                    <span class="topbar-title">${pageTitle}</span>
                    <span class="topbar-subtitle">Restaurant Management Panel</span>
                </div>

                <div class="ms-auto d-flex align-items-center gap-3">
                    <button class="btn btn-sm btn-outline-secondary d-none d-sm-inline-flex">
                        <i class="bi bi-bell"></i>
                    </button>
                    <div class="d-flex align-items-center">
                        <span class="me-2 small text-muted d-none d-sm-inline">Admin</span>
                        <span class="badge text-bg-light rounded-circle">
                            <i class="bi bi-person"></i>
                        </span>
                    </div>
                </div>
            </div>
        </nav>
    `;

    initSidebarToggle();
}

function highlightActiveMenu() {
    const currentPage = document.body.dataset.page || "";
    if (!currentPage) return;

    const links = document.querySelectorAll("#sidebar .nav-link");
    links.forEach(link => {
        const id = link.getAttribute("data-menu-id");
        if (id === currentPage) {
            link.classList.add("active");
        } else {
            link.classList.remove("active");
        }
    });
}

function initSidebarToggle() {
    const toggleBtn = document.querySelector(".sidebar-toggle-btn");
    if (!toggleBtn) return;

    toggleBtn.addEventListener("click", () => {
        document.body.classList.toggle("sidebar-open");
    });

    document.addEventListener("click", (event) => {
        const isOpen = document.body.classList.contains("sidebar-open");
        if (!isOpen) return;

        const sidebar = document.getElementById("sidebar");
        const isClickInsideSidebar = sidebar && sidebar.contains(event.target);
        const isClickOnToggle = toggleBtn.contains(event.target);

        if (!isClickInsideSidebar && !isClickOnToggle) {
            document.body.classList.remove("sidebar-open");
        }
    });
}

