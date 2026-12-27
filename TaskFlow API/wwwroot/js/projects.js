import { renderPagination } from "/js/shared/pagination.js";
import { getProjectsPaged, createProject } from "/js/shared/projectService.js";
import { logout } from "/js/shared/logout.js";
import { setupProjectDialog } from "/js/shared/projectDialog.js";


const logoutHeaderButton = document.getElementById("logoutButtonHeader");
const openProjectButton = document.getElementById("addProjectButton");
const projectDialog = document.getElementById("createProjectDialog");
const projectForm = document.getElementById("createProjectForm");
const projectsList = document.getElementById("projectsList");
const pagesList = document.getElementById("pagesList");
const template = document.getElementById("projectTemplate");
const pageTemplate = document.getElementById("pageTemplate");


const { openProjectDialog } = setupProjectDialog( { dialog: projectDialog, form: projectForm, closeSelector: "[data-close-project-modal]", onSuccess: () => loadProjects(1) });


async function loadProjects(pageNumber = 1) {

    try {

        const pageSize = 5;

        //Consultar los proyectos paginados
        const pagedResult = await getProjectsPaged(pageNumber, pageSize);

        const projects = pagedResult.items;

        console.log(projects);


        //Limpiar los proyectos anteriores

        projectsList.replaceChildren();


        //Construir las tarjetas

        for (const project of projects) {

            const clone = template.content.cloneNode(true);

            const card = clone.querySelector(".project-card");
            const name = clone.querySelector(".project-name");
            const description = clone.querySelector(".project-description");

            const taskCount = clone.querySelector(".project-task-count");
            const completedCount = clone.querySelector(".project-completed-count");
            const progressBar = clone.querySelector(".project-progress-bar");

            const openButton = clone.querySelector(".project-open-button");


            //Información del proyecto

            name.textContent = project.name;
            description.textContent = project.description;

            card.dataset.projectId = project.projectId;


            //Estadísticas

            const tasks = project.taskItems ?? [];

            const totalTasks = tasks.length;

            const completedTasks = tasks.filter(
                task => task.isCompleted
            ).length;

            const progress = totalTasks === 0
                ? 0
                : Math.round((completedTasks / totalTasks) * 100);


            taskCount.textContent = `${totalTasks} tareas`;

            completedCount.textContent =
                `${completedTasks}/${totalTasks} completadas`;

            progressBar.style.width = `${progress}%`;


            //Configurar botón

            openButton.setAttribute(
                "aria-label",
                `Abrir proyecto ${project.name}`
            );

            openButton.addEventListener("click", () => {

                window.location.href = `/projects/${project.projectId}`;

            });


            //Agregar tarjeta

            projectsList.appendChild(clone);
        }

        //Crear botones de paginación

        renderPagination(
            pagedResult.totalPages,
            pagedResult.pageNumber,
            document.getElementById("pagesList"),
            pageTemplate,
            (page) => loadProjects(page)
        );

    } catch (error) {

        console.error("Error al cargar los proyectos:", error);

    }
}





logoutHeaderButton.addEventListener("click", logout);

openProjectButton.addEventListener("click", () => {
    openProjectDialog();
});



loadProjects();