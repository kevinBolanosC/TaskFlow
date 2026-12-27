const loginForm = document.getElementById("loginForm");
const message = document.getElementById("message");
const loginButton = document.getElementById("loginButton");
const loginContainer = document.querySelector(".login-container");

const RegisterButtonHeader = document.getElementById("registerButtonHeader");

loginForm.addEventListener("submit", async function (event) {

    event.preventDefault();

    const email = document.getElementById("email").value;
    const password = document.getElementById("password").value;

    loginButton.disabled = true;
    message.textContent = "Iniciando sesión...";

    try {

        const response = await fetch("/login?useCookies=true", {

            method: "POST",

            headers: {
                "Content-Type": "application/json"
            },

            credentials: "same-origin",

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
            window.location.href = "/projects";
        }

    }
    catch (error) {

        message.textContent = "Ocurrió un error de conexión.";
        console.error(error);

    }
    finally {
        loginButton.disabled = false;

    }
});

RegisterButtonHeader.addEventListener("click", function () { window.location.href = "/register"; });



