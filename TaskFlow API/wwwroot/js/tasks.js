import { renderPagination } from "/js/shared/pagination.js";
import { createTaskCard } from "/js/shared/taskCard.js";
import { toggleTaskCompletion } from "/js/shared/taskToggle.js";
import { setupTaskDialog } from "/js/shared/taskDialog.js";
import { deleteTask, getTasksPaged } from "/js/shared/taskService.js";
import { logout } from "/js/shared/logout.js"
import { confirmDelete } from "/js/shared/confirmDelete.js";

const logoutHeaderButton = document.getElementById("logoutButtonHeader");
const addTaskButton = document.getElementById("addTaskButton")
const taskDialog = document.getElementById("createTaskDialog");
const taskForm = document.getElementById("createTaskForm");
const tasksList = document.getElementById("tasksList");
const taskTemplate = document.getElementById("taskTemplate");
const pageTemplate = document.getElementById("pageTemplate");

const { openTaskDialog } = setupTaskDialog({ dialog: taskDialog, form: taskForm });



async function loadTasks(pageNumber = 1)
{
    try
    { 
        const pageSize = 5;
        const pagedResult = await getTasksPaged(pageNumber, pageSize);
        const tasks = pagedResult.items;

        console.log("Paginación:", {
            pageNumber: pagedResult.pageNumber,
            pageSize: pagedResult.pageSize,
            totalCount: pagedResult.totalCount,
            totalPages: pagedResult.totalPages,
            tasks: pagedResult.items.map(t => ({
                id: t.id,
                title: t.title
            }))
        });





     tasksList.replaceChildren();

        for (const task of tasks) {


        var clone = createTaskCard(task, taskTemplate, {

            onEdit: (task) => openTaskDialog(task),

            onDelete: (task) => confirmDelete({
                type: "tarea",
                id: task.id,
                deleteAction: deleteTask,
                onSuccess: () => loadTasks(1)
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
            (page) => loadTasks(page)
        );

    } catch (error) {

        console.error("Error al cargar las tareas:", error);

    }

}


logoutHeaderButton.addEventListener("click", logout);


addTaskButton.addEventListener("click", () => {
    openTaskDialog();
});

loadTasks();