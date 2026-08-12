document.addEventListener("DOMContentLoaded", () => {
    document.querySelectorAll("[data-password-toggle]").forEach((toggle) => {
        const passwordInput = document.getElementById(toggle.dataset.passwordToggle);

        if (!passwordInput) return;

        toggle.addEventListener("change", () => {
            passwordInput.type = toggle.checked ? "text" : "password";
        });
    });

    document.querySelectorAll(".account-form").forEach((form) => {
        form.addEventListener("submit", (event) => {
            event.preventDefault();
            form.classList.add("was-validated");

            if (!form.checkValidity()) return;

            form.closest(".card-body").querySelector(".account-success")?.classList.remove("d-none");
            form.reset();
            form.classList.remove("was-validated");
        });

        form.querySelectorAll("input, textarea").forEach((field) => {
            field.addEventListener("input", () => field.classList.remove("is-invalid"));
        });
    });
});
