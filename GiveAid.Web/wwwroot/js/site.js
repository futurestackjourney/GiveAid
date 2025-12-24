document.addEventListener("DOMContentLoaded", () => {

    /* ===================== NAVBAR SCROLL ===================== */
    const navbar = document.getElementById("navbarContainer");

    if (navbar && navbar.classList.contains("home-page")) {
        const updateNavbar = () => {
            navbar.classList.toggle("nav-scrolled", window.scrollY > 30);
        };

        window.addEventListener("scroll", updateNavbar, { passive: true });
        updateNavbar();
    }

    /* ===================== LOGIN MODAL ===================== */
    const modal = document.getElementById("loginModal");
    const closeIcon = modal.querySelector("i");

    function showModal() {
        modal.style.display = "flex";
        setTimeout(() => modal.classList.add("show"), 10);
    }

    function hideModal() {
        modal.classList.remove("show");
        setTimeout(() => modal.style.display = "none", 300);
    }

    closeIcon.addEventListener("click", hideModal);

    modal.addEventListener("click", function (e) {
        if (e.target === modal) {
            // disabled
        }
    });

    document.addEventListener("keydown", function (e) {
        if (e.key === "Escape") {
            e.preventDefault();
        }
    });

    ///* ===================== AUTH LINK INTERCEPT ===================== */
    document.addEventListener("click", async function (e) {
        const link = e.target.closest("a");
        if (!link) return;

        const href = link.getAttribute("href");
        if (!href || href.startsWith("http") || href.startsWith("#")) return;

        e.preventDefault();

        try {
            const response = await fetch(href, {
                method: "GET",
                credentials: "include"
            });

            if (response.redirected && response.url.includes("/Auth/Login")) {
                showModal();
                return;
            }

            window.location.href = href;

        } catch (error) {
            console.error(error);
        }
    });




    /* ===================== PROFILE DROPDOWN ===================== */
    const profileIcon = document.querySelector(".profile-icon");
    const dropdownMenu = document.querySelector(".dropdown-menu");
    const closeBtn = document.querySelector(".profile-close-icon");

    const closeDropdown = () => {
        if (!dropdownMenu) return;
        dropdownMenu.classList.remove("show");
        setTimeout(() => (dropdownMenu.style.display = "none"), 200);
    };

    profileIcon?.addEventListener("click", (e) => {
        e.preventDefault();
        e.stopPropagation();

        if (dropdownMenu.style.display === "block") {
            closeDropdown();
        } else {
            dropdownMenu.style.display = "block";
            requestAnimationFrame(() => dropdownMenu.classList.add("show"));
        }
    });

    closeBtn?.addEventListener("click", (e) => {
        e.stopPropagation();
        closeDropdown();
    });

    dropdownMenu?.addEventListener("click", (e) => e.stopPropagation());

    document.addEventListener("click", closeDropdown);

    /* ===================== SPONSOR ANIMATION ===================== */
    const track = document.getElementById("partnerTrack");
    if (track) {
        const speed = 0.5;
        let position = 0;

        [...track.children].forEach(el => track.appendChild(el.cloneNode(true)));

        const animate = () => {
            position -= speed;
            track.style.transform = `translateX(${position}px)`;

            const first = track.children[0];
            const width = first.offsetWidth + parseInt(getComputedStyle(first).marginRight || 0);

            if (Math.abs(position) >= width) {
                track.appendChild(first);
                position += width;
            }

            requestAnimationFrame(animate);
        };

        animate();
    }

    /* ===================== SCROLL ANIMATIONS ===================== */
    const observer = new IntersectionObserver((entries, obs) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                entry.target.classList.add("in-view");
                obs.unobserve(entry.target);
            }
        });
    }, { threshold: 0.1 });

    document.querySelectorAll(".animate-on-scroll").forEach(el => observer.observe(el));

    /* ===================== PASSWORD TOGGLE ===================== */
    const setupPasswordToggle = (inputId, toggleId) => {
        const input = document.getElementById(inputId);
        const toggle = document.getElementById(toggleId);

        if (!input || !toggle) return;

        input.addEventListener("input", () => {
            toggle.style.display = input.value ? "block" : "none";
            if (!input.value) {
                input.type = "password";
                toggle.classList.replace("bi-eye", "bi-eye-slash");
            }
        });

        toggle.addEventListener("click", () => {
            const isHidden = input.type === "password";
            input.type = isHidden ? "text" : "password";
            toggle.classList.toggle("bi-eye", isHidden);
            toggle.classList.toggle("bi-eye-slash", !isHidden);
        });
    };

    setupPasswordToggle("password", "togglePassword");
    setupPasswordToggle("confirmPassword", "toggleConfirmPassword");



});
//--------------------- DOM LOADED ENDED ------------------//



//-- FAQS ACCORDION FUNCTIONALITY --//
const faqItems = document.querySelectorAll(".faq-item");

faqItems.forEach(item => {
    const question = item.querySelector(".faq-question");

    question.addEventListener("click", () => {
        const isActive = item.classList.contains("active");

        faqItems.forEach(i => {
            i.classList.remove("active");
            i.querySelector(".faq-answer").style.maxHeight = null;
        });

        if (!isActive) {
            item.classList.add("active");
            const answer = item.querySelector(".faq-answer");
            answer.style.maxHeight = answer.scrollHeight + "px";
        }
    });
});


//--------------------- GLOBAL ALERT MODAL SYSTEM ------------------//
function openModal({ title, message, type = "success" }) {
    const modal = document.getElementById("ga-modal");
    const icon = document.getElementById("gaModalIcon");
    const modalTitle = document.getElementById("gaModalTitle");
    const modalMessage = document.getElementById("gaModalMessage");

    modalTitle.textContent = title;
    modalMessage.textContent = message;

    icon.className = "ga-modal-icon";

    if (type === "success") {
        icon.classList.add("ga-success");
        icon.innerHTML = "✓";
    } else if (type === "warning") {
        icon.classList.add("ga-warning");
        icon.innerHTML = "!";
    } else if (type === "error") {
        icon.classList.add("ga-error");
        icon.innerHTML = "×";
    }

    modal.style.display = "flex";
}

function closeModal() {
    document.getElementById("ga-modal").style.display = "none";
}

// Close on outside click
document.getElementById("ga-modal").addEventListener("click", function (e) {
    if (e.target === this) closeModal();
});




const cardInput = document.getElementById("cardNumber");
const cardLogo = document.querySelector(".card-logo");

cardInput.addEventListener("input", function () {
    const value = this.value.replace(/\s+/g, "");

    // Format spacing (optional but recommended)
    //this.value = value.replace(/(\d{4})(?=\d)/g, "$1 ");

    let logo = '<i class="bi bi-credit-card"></i>';

    if (/^4/.test(value)) {
        logo = '<img src="/images/visa.png" alt="Visa" />';
    }
    else if (/^5[1-5]/.test(value)) {
        logo = '<img src="/images/mastercard.png" alt="Mastercard" />';
    }
    else if (/^3[47]/.test(value)) {
        logo = '<img src="/images/cards/amex.svg" alt="Amex" />';
    }
    else if (/^6(?:011|5)/.test(value)) {
        logo = '<img src="/images/cards/discover.svg" alt="Discover" />';
    }

    cardLogo.innerHTML = logo;
});





