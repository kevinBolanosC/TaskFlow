import { createProject,updateProject } from "/js/shared/projectService.js";
import { validateForm, showValidationErrors, clearValidationErrors, setupRealtimeValidation } from "/js/shared/formValidation.js";

export function setupProjectDialog({
    dialog,
    form,
    closeSelector,
    onSuccess
}) {

    let editingProject = null;
    let errorContainer = dialog.querySelector(".form-error");
    form.noValidate = true;

    const rules = {
        name: {
            label: "El nombre",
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

    // Abrir formulario
    function openProjectDialog(project = null) {

        editingProject = project;

        form.reset();

        if (editingProject) {

            form.elements.namedItem("name").value =
                editingProject.name;

            form.elements.namedItem("description").value =
                editingProject.description;

        }
        errorContainer.hidden = true;
        clearValidationErrors(form);
        dialog.showModal();
    }

    // Cerrar formulario
    const closeButtons = dialog.querySelectorAll(closeSelector);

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

        const projectData = validation.data;
            errorContainer.hidden = true;
            errorContainer.textContent = "";

        try {

            if (editingProject) {

                await updateProject(editingProject.projectId, projectData);

            } else {

                await createProject(projectData);

            }

            dialog.close();


        } catch (error) {

            console.error(error);

            errorContainer.textContent =
                error.status >= 500
                    ? "Ocurrió un error en el servidor. Inténtalo nuevamente."
                    : error.status === 401
                        ? "Tu sesión ha expirado. Inicia sesión nuevamente."
                        : error.message || "No se pudo guardar el proyecto.";

            errorContainer.hidden = false;

            return;
        }

            if (onSuccess) {
                await onSuccess();
            }
    });

    return {
        openProjectDialog
    };
}