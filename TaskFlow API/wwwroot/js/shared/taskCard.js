export function createTaskCard(task, template, handlers) {

    const clone = template.content.cloneNode(true);

    const card = clone.querySelector(".task-card");
    const taskName = clone.querySelector(".task-name");
    const taskStatus = clone.querySelector(".task-status");
    const checkbox = clone.querySelector(".task-checkbox");

    const editButton = clone.querySelector(".edit-button");
    const deleteButton = clone.querySelector(".delete-button");

    // Asignar información
    taskName.textContent = task.title;

    taskStatus.textContent = task.isCompleted ? "Completada" : "Pendiente";

    checkbox.checked = task.isCompleted;

    card.dataset.taskId = task.id;

    taskName.classList.toggle("completed", task.isCompleted);

    // Configurar eventos
    editButton.addEventListener("click", () => {
        handlers.onEdit(task);
    });

    deleteButton.addEventListener("click", () => {
        handlers.onDelete(task);
    });

    checkbox.addEventListener("change", () => {
        handlers.onToggle(task, checkbox, taskStatus, taskName);
    });

    return clone;
}