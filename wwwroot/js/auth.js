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

        const genderInputs =
            form.querySelectorAll('input[name="Gender"]');

        if (genderInputs.length > 0) {
            const selectedGender =
                form.querySelector('input[name="Gender"]:checked');

            const genderError =
                form.querySelector(".gender-error");

            if (!selectedGender) {
                genderError.textContent = "Please select a gender.";
                isValid = false;
            } else {
                genderError.textContent = "";
            }
        }

        if (isValid) {
            form.submit();
        }
    });
});