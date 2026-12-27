export function validateForm(form, rules) {

    const formData = new FormData(form);
    const data = {};
    const errors = {};

    for (const [fieldName, rule] of Object.entries(rules)) {

        const value = String(formData.get(fieldName) ?? "").trim();

        data[fieldName] = value;

        if (rule.required && !value) {

            errors[fieldName] = `${rule.label} es obligatorio.`;

        } else if (rule.maxLength && value.length > rule.maxLength) {

            errors[fieldName] =
                `${rule.label} no puede superar ${rule.maxLength} caracteres.`;

        }
    }

    return {
        isValid: Object.keys(errors).length === 0,
        data,
        errors
    };
}



export function showValidationErrors(form, errors) {

    clearValidationErrors(form);

    for (const [fieldName, message] of Object.entries(errors)) {

        const input = form.elements.namedItem(fieldName);

        const errorElement = form.querySelector(
            `[data-error-for="${fieldName}"]`
        );

        if (input) {
            input.setAttribute("aria-invalid", "true");
        }

        if (errorElement) {
            errorElement.textContent = message;
            errorElement.hidden = false;
        }
    }
}

export function clearValidationErrors(form) {

    const errorElements = form.querySelectorAll("[data-error-for]");

    errorElements.forEach(element => {
        element.textContent = "";
        element.hidden = true;
    });

    const inputs = form.querySelectorAll('[aria-invalid="true"]');

    inputs.forEach(input => {
        input.removeAttribute("aria-invalid");
    });
}



export function setupRealtimeValidation(form, rules) {

    form.addEventListener("input", (event) => {

        const field = event.target;
        const fieldName = field.name;

        if (!rules[fieldName]) {
            return;
        }

        const validation = validateForm(form, {
            [fieldName]: rules[fieldName]
        });

        const errorMessage = validation.errors[fieldName];

        const errorElement = form.querySelector(
            `[data-error-for="${fieldName}"]`
        );

        if (errorMessage) {

            field.setAttribute("aria-invalid", "true");

            if (errorElement) {
                errorElement.textContent = errorMessage;
                errorElement.hidden = false;
            }

        } else {

            field.removeAttribute("aria-invalid");

            if (errorElement) {
                errorElement.textContent = "";
                errorElement.hidden = true;
            }
        }
    });
}