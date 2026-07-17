document.querySelectorAll("[data-form]").forEach(function (form) {
    form.addEventListener("submit", function (event) {
        event.preventDefault();

        let isValid = true;
        const inputs = form.querySelectorAll("input[required]");

        inputs.forEach(function (input) {
            if (input.type === "radio") {
                return;
            }

            const error = input
                .closest(".form-group")
                .querySelector(".error-message");

            if (input.value.trim() === "") {
                input.classList.add("invalid");
                error.textContent = "This field is required.";
                isValid = false;
            } else {
                input.classList.remove("invalid");
                error.textContent = "";
            }
        });

        const genderInputs = form.querySelectorAll('input[name="Gender"]');

        if (genderInputs.length > 0) {
            const selectedGender = form.querySelector('input[name="Gender"]:checked');
            const genderError = form.querySelector(".gender-error");

            if (!selectedGender) {
                genderError.textContent = "Please select a gender.";
                isValid = false;
            } else {
                genderError.textContent = "";
            }
        }

        if (!isValid) {
            return;
        }

        // Build FormData from the form so antiforgery token (if present) is included.
        const formData = new FormData(form);

        // Determine target: prefer form.action, fallback to current path.
        const action = form.getAttribute("action") || window.location.pathname;
        const method = (form.getAttribute("method") || "POST").toUpperCase();

        // Send asynchronously; this prevents navigation/reload.
        fetch(action, {
            method: method,
            body: formData,
            headers: {
                // Mark as AJAX. Antiforgery token is sent in FormData if present.
                "X-Requested-With": "XMLHttpRequest"
            }
        })
            .then(function (response) {
                // Try to parse JSON; if server returns redirect or HTML, ignore parsing error.
                return response.json().catch(() => ({ status: response.status }));
            })
            .then(function (data) {
                // Show a small in-page message. Replace or adapt to your UI.
                let msg = "Request sent.";
                if (data && data.message) msg = data.message;
                showFormMessage(form, msg, "success");
                // NOTE: we do not clear inputs — they remain as requested.
            })
            .catch(function (error) {
                showFormMessage(form, "An error occurred. Try again.", "error");
                console.error("Form submit error:", error);
            });

        // Do NOT call form.submit() — keep the user on the same page.
    });
});

function showFormMessage(form, text, type) {
    let container = form.querySelector(".form-message");
    if (!container) {
        container = document.createElement("div");
        container.className = "form-message";
        container.style.marginTop = "12px";
        form.appendChild(container);
    }
    container.textContent = text;
    container.style.color = type === "success" ? "green" : "crimson";
}