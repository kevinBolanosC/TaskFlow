
import { updateTask } from "/js/shared/taskService.js";


export async function toggleTaskCompletion(
    task,
    checkbox,
    taskStatus,
    taskName
) {
    const newStatus = checkbox.checked;

    checkbox.disabled = true;

    try {

        const taskData = {
            title: task.title,
            description: task.description,
            isCompleted: newStatus
        };

        await updateTask(task.id, taskData);
        task.isCompleted = newStatus;

        taskStatus.textContent = newStatus
            ? "Completada"
            : "Pendiente";

        taskName.classList.toggle("completed", newStatus);

    } catch (error) {
        console.error(error);

        checkbox.checked = task.isCompleted;

        await Swal.fire({
            title: "Error",
            text: "No se pudo actualizar la tarea.",
            icon: "error"
        });

    } finally {
        checkbox.disabled = false;
    }
}