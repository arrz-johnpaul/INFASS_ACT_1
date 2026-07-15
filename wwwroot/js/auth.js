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

        if (isValid) {
            // Show alert with the current form values.
            // Detect if this is the login form by checking for login-specific ids.
            const isLogin = !!form.querySelector("#loginUsername");
            if (isLogin) {
                const username = form.querySelector("#loginUsername").value || '';
                const password = form.querySelector("#loginPassword").value || '';
                alert('Login data:\nUsername: ' + username + '\nPassword: ' + password);
            } else {
                // Register form values
                const name = form.querySelector("#name") ? form.querySelector("#name").value : '';
                const address = form.querySelector("#address") ? form.querySelector("#address").value : '';
                const gender = form.querySelector('input[name="Gender"]:checked') ? form.querySelector('input[name="Gender"]:checked').value : '';
                const age = form.querySelector("#age") ? form.querySelector("#age").value : '';
                const username = form.querySelector("#username") ? form.querySelector("#username").value : '';
                const password = form.querySelector("#password") ? form.querySelector("#password").value : '';

                alert(
                    'Register data:\n' +
                    'Name: ' + name + '\n' +
                    'Address: ' + address + '\n' +
                    'Gender: ' + gender + '\n' +
                    'Age: ' + age + '\n' +
                    'Username: ' + username + '\n' +
                    'Password: ' + password
                );
            }

            // after alert, submit the form (allow server-side flow)
            form.submit();
        }
    });
});