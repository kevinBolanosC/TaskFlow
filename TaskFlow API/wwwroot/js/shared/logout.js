import { request } from "/js/shared/apiClient.js";



export async function logout() {

    try {
        await request("/logout", {
            method: "POST"
        });

        window.location.replace("/");

    } catch (error) {
        console.error("Error al cerrar sesión:", error);
        await Swal.fire({
            title: "Error",
            text: "Error al cerrar sesión.",
            icon: "error",
            confirmButtonColor: "#4f46e5"
        });
    }
}
