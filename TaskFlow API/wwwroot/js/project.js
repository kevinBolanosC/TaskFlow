import { renderPagination } from "/js/shared/pagination.js";
import { createTaskCard } from "/js/shared/taskCard.js"
import { toggleTaskCompletion } from "/js/shared/taskToggle.js";
import { setupTaskDialog } from "/js/shared/taskDialog.js";

import { getProjectPaged, deleteProject, updateProject } from "/js/shared/projectService.js";
import { deleteTask } from "/js/shared/taskService.js";
import { logout } from "/js/shared/logout.js"

import { confirmDelete } from "/js/shared/confirmDelete.js";
import { setupProjectDialog } from "/js/shared/projectDialog.js";

const logoutHeaderButton = document.getElementById("logoutButtonHeader");
const addTaskButton = document.getElementById("addTaskButton");
const taskDialog = document.getElementById("createTaskDialog");
const taskForm = document.getElementById("createTaskForm");
const tasksList = document.getElementById("tasksList");
const tasksTitle = document.getElementById("tasksTitle");

const deleteProjectButton = document.getElementById("deleteProjectButton");
const editProjectButton = document.getElementById("editProjectButton");


const editProjectDialog = document.getElementById("editProjectDialog");
const editProjectForm = document.getElementById("editProjectForm");

const pageTemplate = document.getElementById("pageTemplate");
const taskTemplate = document.getElementById("taskTemplate");


const projectId = Number( window.location.pathname.split("/").filter(Boolean).at(-1) );

if (!Number.isInteger(projectId) || projectId <= 0) {
    window.location.replace("/projects");
} else {
    loadProject(projectId);
}


const { openTaskDialog } = setupTaskDialog({ dialog: taskDialog, form: taskForm, projectId: projectId });
const { openProjectDialog } = setupProjectDialog({ dialog: editProjectDialog, form: editProjectForm, closeSelector: "[data-close-edit-project]", onSuccess: () => loadProject(projectId, 1) });

let currentProject = null;
async function loadProject(id,pageNumber = 1) {

    try {

        const pageSize = 5;
        const pagedResult = await getProjectPaged(
            id,
            pageNumber,
            pageSize
        );
        console.log(pagedResult);

        currentProject = pagedResult.items[0];

        if (!currentProject) {
            console.log("No se encontró el proyecto.");
            return;
        }
        document.getElementById("projectName").textContent = currentProject.name;
        document.getElementById("projectDescription").textContent = currentProject.description;



        const tasks = currentProject.taskItems ?? [];
        const totalTasks = pagedResult.totalCount;
        tasksTitle.textContent = `Tareas (${totalTasks})`

        tasksList.replaceChildren();

        for (const task of tasks) {

            var clone = createTaskCard(task, taskTemplate, {

                onEdit: (task) => openTaskDialog(task),

                onDelete: (task) => confirmDelete({
                    type: "tarea",
                    id: task.id,
                    deleteAction: deleteTask,
                    onSuccess: () => loadProject(projectId, 1)
                }),

                onToggle: toggleTaskCompletion

            });

            tasksList.appendChild(clone);
        }

        //Crear botones de paginación

        renderPagination(
            pagedResult.totalPages,
            pagedResult.pageNumber,
            document.getElementById("pagesList"),
            pageTemplate,
            (page) => loadProject(projectId, page)
        );

    } catch (error) {

        console.error(error);
    }
}


logoutHeaderButton.addEventListener("click", logout);


addTaskButton.addEventListener("click", () => {
    openTaskDialog();
});

deleteProjectButton.addEventListener("click", () => {
    confirmDelete({
        type: "proyecto",
        id: projectId,
        deleteAction: deleteProject,
        onSuccess: () => {
            window.location.href = "/projects";
        }
    });
});


editProjectButton.addEventListener("click", () => {

    if (!currentProject) return;

    openProjectDialog(currentProject);

});
