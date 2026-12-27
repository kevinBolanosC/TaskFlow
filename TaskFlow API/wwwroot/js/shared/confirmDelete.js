
export async function confirmDelete({
    type,
    id,
    deleteAction,
    onSuccess
}) {

    const result = await Swal.fire({
        title: "¿Estás seguro?",
        text: `¿Deseas eliminar este ${type}?`,
        icon: "warning",
        showCancelButton: true,
        confirmButtonText: "Eliminar",
        cancelButtonText: "Cancelar",
        confirmButtonColor: "#dc2626"
    });

    if (!result.isConfirmed) {
        return;
    }

    try {

        await deleteAction(id);

        await Swal.fire({
            title: "Eliminado",
            text: type === "tarea" ? "La tarea se eliminó correctamente." : "El proyecto se eliminó correctamente.",
            icon: "success"
        });

    } catch (error) {

        console.error(error);

        const message =
            error.status === 409 && type === "proyecto"
                ? "No se puede eliminar el proyecto porque tiene tareas asociadas."
                : error.status >= 500
                    ? "Ocurrió un error en el servidor."
                    : error.message || "No se pudo eliminar el elemento.";


        await Swal.fire({
            title: "Error",
            text: message,
            icon: "error"
        });
    }
    if (onSuccess) {
       await onSuccess();
    }
}