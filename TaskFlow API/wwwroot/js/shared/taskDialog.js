import { createTask, updateTask } from "/js/shared/taskService.js";
import { validateForm, showValidationErrors, clearValidationErrors, setupRealtimeValidation } from "/js/shared/formValidation.js";

export function setupTaskDialog({ dialog, form, projectId = null }) {

    let editingTask = null;
    let errorContainer = dialog.querySelector(".form-error");
    const title = dialog.querySelector("#createTaskTitle");
    const submitButton = form.querySelector('button[type="submit"]');
    form.noValidate = true;


    const rules = {
        name: {
            label: "El título",
            required: true,
            maxLength: 100
        },

        description: {
            label: "La descripción",
            required: true,
            maxLength: 500
        }
    };

    setupRealtimeValidation(form, rules);

    function openTaskDialog(task = null) {

        form.reset();

        editingTask = task;

        if (task) {

            title.textContent = "Editar tarea";
            submitButton.textContent = "Guardar cambios";

            form.elements.namedItem("name").value = task.title;
            form.elements.namedItem("description").value = task.description;

        } else {

            title.textContent = "Nueva tarea";
            submitButton.textContent = "Crear tarea";

        }
        errorContainer.hidden = true;
        clearValidationErrors(form);
        dialog.showModal();
    }

    // Cerrar modal
    const closeButtons = dialog.querySelectorAll(
        "[data-close-project-modal]"
    );

    closeButtons.forEach(button => {

        button.addEventListener("click", () => {
            dialog.close();
        });

    });

    // Enviar formulario
    form.addEventListener("submit", async (event) => {

        event.preventDefault();

        const validation = validateForm(form, rules);

        showValidationErrors(form, validation.errors);

        if (!validation.isValid) {
            return;
        }

        const taskData = {
            title: validation.data.name,
            description: validation.data.description
        };

        if (editingTask) {

            taskData.isCompleted = editingTask.isCompleted;

        } else {

            taskData.projectId = projectId;

        }

        submitButton.disabled = true;
        errorContainer.hidden = true;
        errorContainer.textContent = "";


        try {

            if (editingTask) {
                await updateTask(editingTask.id, taskData);
            } else {
                await createTask(taskData);
            }


            dialog.close();

            window.location.reload();

        } catch (error) {

            console.error(error);
            
            errorContainer.textContent = error.status >= 500
                ? "Ocurrió un error en el servidor. Inténtalo nuevamente."
                : error.status === 401
                    ? "Tu sesión ha expirado. Inicia sesión nuevamente."
                    : error.message || "No se pudo guardar la tarea.";

            errorContainer.hidden = false;

            return;

        } finally {

            submitButton.disabled = false;

        }

    });

    return { openTaskDialog };
}