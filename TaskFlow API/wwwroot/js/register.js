const registerForm = document.getElementById("registerForm");
const message = document.getElementById("message");
const registerButton = document.getElementById("registerButton");
const loginContainer = document.querySelector(".login-container");

const loginButtonHeader = document.getElementById("loginButtonHeader");
const FormTitle = document.getElementById("formTitle");

registerForm.addEventListener("submit", async function (event) {

    event.preventDefault();

    const email = document.getElementById("email").value;
    const password = document.getElementById("password").value;

    registerButton.disabled = true;
    message.textContent = "Registrando...";

    try {

        const response = await fetch("/register", {

            method: "POST",

            headers: {
                "Content-Type": "application/json"
            },

            body: JSON.stringify({
                email: email,
                password: password
            })

        });

        if (!response.ok) {
            message.textContent = "Correo o contraseña incorrectos.";
            return;
        }
        if (response.ok) {
            window.location.href = "/index.html";
        }

    }
    catch (error) {

        message.textContent = "Ocurrió un error de conexión.";
        console.error(error);

    }
    finally {

        registerButton.disabled = false;

    }
});
    loginButtonHeader.addEventListener("click", function () { window.location.href = "/index.html"; });

