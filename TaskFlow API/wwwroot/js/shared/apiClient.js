let csrfTokenPromise = null;




export async function request(url, options = {}) {


    const method = (options.method ?? "GET").toUpperCase();

    const headers = new Headers(options.headers);

    if (!["GET", "HEAD", "OPTIONS"].includes(method)) {

        const csrfToken = await getCsrfToken();

        headers.set("X-CSRF-TOKEN", csrfToken);

    }




    const response = await fetch(url, {
        credentials: "same-origin",
        ...options,
        headers
    });

    //la sesión expiró o el usuario no esta autentificado
    if (response.status === 401) {

        window.location.replace("/");

        throw new Error("La sesión ha expirado.");
    }


    if (!response.ok) {

        let errorData = null;

        try {
            errorData = await response.json();
        } catch {
            // La respuesta no contiene JSON válido.
        }

        const validationError = errorData?.errors
            ? Object.values(errorData.errors).flat()[0]
            : null;

        const message =
            errorData?.message ||
            errorData?.detail ||
            validationError ||
            `Error HTTP: ${response.status}`;

        const error = new Error(message);

        error.status = response.status;
        error.details = errorData;

        throw error;
    }

    return response;
}


async function getCsrfToken() {

    if (!csrfTokenPromise) {

        csrfTokenPromise = request("/api/csrf-token")
            .then(response => response.json())
            .then(data => data.token)
            .catch(error => {
                csrfTokenPromise = null;
                throw error;
            });
    }

    return csrfTokenPromise;
}