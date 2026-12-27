using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using TaskFlow_API.Data;
using TaskFlow_API.DTOs;
using TaskFlow_API.Models;
using TaskFlowTest.Infrastructure;

namespace TaskFlowTest
{
    public class ProjectControllerTest : IntegrationTestBase
    {
        public ProjectControllerTest(TaskFlowTestFactory factory) : base(factory) {}

        [Fact]
        public async Task GetProjects_ReturnsOkResult()
        {
            using var user1 = await CreateAuthenticatedClientAsync();
            var response = await user1.GetAsync("/api/Projects");

            Assert.Equal(
                HttpStatusCode.OK,
                response.StatusCode);
        }
        [Fact]
        public async Task GetProjects_WithoutAuthentication_ReturnsUnauthorized()
        {
            var response = await _client.GetAsync("/api/Projects");

            Assert.Equal(   
                HttpStatusCode.Unauthorized,
                response.StatusCode);
        }

        [Fact]
        public async Task GetProject_ReturnsNotFoundForInvalidId()
        {
            using var user1 = await CreateAuthenticatedClientAsync();
            var invalidProjectId = 9999; // Assuming this ID does not exist
            var response = await user1.GetAsync($"/api/Projects/{invalidProjectId}");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task GetProject_EhithoutAuthentication_ReturnsUnauthorized()
        {
            var invalidProjectId = 9999; // Assuming this ID does not exist
            var response = await _client.GetAsync($"/api/Projects/{invalidProjectId}");
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task GetProject_ReturnsOkForValidId()
        {
            // Arrange
            var projectRequest = new
            {
                Name = "Test Project",
                Description = "This is a test project."
            };
            using var user1 = await CreateAuthenticatedClientAsync();
            var createResponse = await user1.PostAsJsonAsync("/api/Projects", projectRequest);
            createResponse.EnsureSuccessStatusCode();
            var createdProject = await createResponse.Content.ReadFromJsonAsync<ProjectResponse>();
            // Now, retrieve the project by its ID -- Act
            var response = await user1.GetAsync($"/api/Projects/{createdProject.ProjectId}");
            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var retrievedProject = await response.Content.ReadFromJsonAsync<ProjectResponse>();
            Assert.NotNull(retrievedProject);
            Assert.Equal(createdProject.ProjectId, retrievedProject.ProjectId);
            Assert.Equal(createdProject.Name, retrievedProject.Name);
            Assert.Equal(createdProject.Description, retrievedProject.Description);
        }

        [Fact]
        public async Task CreateProject_ReturnsCreatedResult()
        {
            // Arrange
            var projectRequest = new
            {
                Name = "New Project",
                Description = "This is a new project.",
                TaskItems = new List<int>() { }
            };
            using var user1 = await CreateAuthenticatedClientAsync();
            // Act
            var response = await user1.PostAsJsonAsync("/api/Projects", projectRequest);
            // Assert
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            var createdProject = await response.Content.ReadFromJsonAsync<ProjectResponse>();
            Assert.NotNull(createdProject);
            Assert.Equal(projectRequest.Name, createdProject.Name);
            Assert.Equal(projectRequest.Description, createdProject.Description);
        }

        [Fact]
        public async Task DeleteProject_ReturnsNotFoundForInvalidId()
        {
            var invalidProjectId = 9999; // Assuming this ID does not exist
            using var user1 = await CreateAuthenticatedClientAsync();
            var response = await user1.DeleteAsync($"/api/Projects/{invalidProjectId}");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task DeleteProject_ReturnsNoContentResult()
        {
            // Arrange
            var projectRequest = new
            {
                Name = "Test Project",
                Description = "This is a test project."
            };
            using var user1 = await CreateAuthenticatedClientAsync();
            var createResponse = await user1.PostAsJsonAsync("/api/Projects", projectRequest);
            createResponse.EnsureSuccessStatusCode();
            var createdProject = await createResponse.Content.ReadFromJsonAsync<ProjectResponse>();
            // Act
            var response = await user1.DeleteAsync($"/api/Projects/{createdProject.ProjectId}");
            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        }

        public async Task<List<int>> CreateTasksForProjectAsync(HttpClient user)
        {
            var taskIds = new List<int>();
            for (int i = 1; i <= 3; i++)
            {
                var taskRequest = new
                {
                    Title = $"Task {i}",
                    Description = $"This is task {i}."
                };
                var createTaskResponse = await user.PostAsJsonAsync("/api/Tasks", taskRequest);
                createTaskResponse.EnsureSuccessStatusCode();
                var createdTask = await createTaskResponse.Content.ReadFromJsonAsync<TaskResponse>();
                taskIds.Add(createdTask.Id);
            }
            return taskIds;
        }

        [Fact]
        public async Task UpdateProject_ReturnsNoContentResult()
        {
            // Arrange
            using var user1 = await CreateAuthenticatedClientAsync();
            var taskIds = await CreateTasksForProjectAsync(user1);
            var projectRequest = new
            {
                Name = "Test Project",
                Description = "This is a test project.",
                TaskItems = taskIds
            };
            var createResponse = await user1.PostAsJsonAsync("/api/Projects", projectRequest);
            createResponse.EnsureSuccessStatusCode();
            var createdProject = await createResponse.Content.ReadFromJsonAsync<ProjectResponse>();
            var updateRequest = new
            {
                Name = "Updated Test Project",
                Description = "This is an updated test project.",
                TaskItems = taskIds.Take(2).ToList()
            };
            // Act
            var response = await user1.PutAsJsonAsync($"/api/Projects/{createdProject.ProjectId}", updateRequest);
            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
            var getResponse = await user1.GetAsync($"/api/Projects/{createdProject.ProjectId}");
            getResponse.EnsureSuccessStatusCode();
            var updatedProject = await getResponse.Content.ReadFromJsonAsync<ProjectResponse>();
            Assert.NotNull(updatedProject);
            Assert.Equal("Updated Test Project", updatedProject.Name);
            Assert.Equal("This is an updated test project.", updatedProject.Description);
            Assert.Equal(2, updatedProject.TaskItems.Count);

            //Validate that the removed task exists and is not associated with the project anymore
            var removedTaskId = taskIds.Last();
            var getRemovedTaskResponse = await user1.GetAsync($"/api/Tasks/{removedTaskId}");
            getRemovedTaskResponse.EnsureSuccessStatusCode();
            var removedTask = await getRemovedTaskResponse.Content.ReadFromJsonAsync<TaskResponse>();
            Assert.Null(removedTask.ProjectId);
        }

        [Fact]
        public async Task UpdateProject_ReturnsNotFoundForInvalidId()
        {
            using var user1 = await CreateAuthenticatedClientAsync();
            var invalidProjectId = 9999; // Assuming this ID does not exist
            var updateRequest = new
            {
                Name = "Updated Test Project",
                Description = "This is an updated test project.",
                TaskItems = new List<int>() { 1, 2 }
            };
            var response = await user1.PutAsJsonAsync($"/api/Projects/{invalidProjectId}", updateRequest);
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task UpdateProject_ReturnsNotFound_WhenProjectBelongsToAnotherUser()
        {
            // Arrange
            using var user1 = await CreateAuthenticatedClientAsync();
            using var user2 = await CreateAuthenticatedClientAsync();
            var taskIds = await CreateTasksForProjectAsync(user1);
            var projectRequest = new
            {
                Name = "Test Project",
                Description = "This is a test project.",
                TaskItems = taskIds
            };
            var createResponse = await user1.PostAsJsonAsync("/api/Projects", projectRequest);
            createResponse.EnsureSuccessStatusCode();
            var createdProject = await createResponse.Content.ReadFromJsonAsync<ProjectResponse>();
            var updateRequest = new
            {
                Name = "Updated Test Project",
                Description = "This is an updated test project.",
                TaskItems = taskIds.Take(2).ToList()
            };
            // Act
            var response = await user2.PutAsJsonAsync($"/api/Projects/{createdProject.ProjectId}", updateRequest);
            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task UpdateProject_ReturnsBadRequestForInvalidData()
        {
            // Arrange
            using var user1 = await CreateAuthenticatedClientAsync();
            var taskIds = await CreateTasksForProjectAsync(user1);
            var projectRequest = new
            {
                Name = "Test Project",
                Description = "This is a test project.",
                TaskItems = taskIds
            };
            var createResponse = await user1.PostAsJsonAsync("/api/Projects", projectRequest);
            createResponse.EnsureSuccessStatusCode();
            var createdProject = await createResponse.Content.ReadFromJsonAsync<ProjectResponse>();
            var updateRequest = new
            {
                Name = "",
                Description = "This is an updated test project.",
                TaskItems = new List<int>() { 1, 2 }
            };
            // Act
            var response = await user1.PutAsJsonAsync($"/api/Projects/{createdProject.ProjectId}", updateRequest);
            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]

        public async Task CreateProject_ReturnsBadRequestForInvalidData()
        {
            // Arrange
            var projectRequest = new
            {
                Name = "",
                Description = "This is a new project."
            };
            using var user1 = await CreateAuthenticatedClientAsync();
            // Act
            var response = await user1.PostAsJsonAsync("/api/Projects", projectRequest);
            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        }

        [Fact]

        public async Task CreateProject_ReturnConflictForTaskAssociation()

        {
            using var user1 = await CreateAuthenticatedClientAsync();
            // Arrange
            var taskIds = await CreateTasksForProjectAsync(user1);
            var projectRequest1 = new
            {
                Name = "Test Project 1",
                Description = "This is a test project 1.",
                TaskItems = taskIds
            };
            var createResponse1 = await user1.PostAsJsonAsync("/api/Projects", projectRequest1);
            createResponse1.EnsureSuccessStatusCode();
            var createdProject1 = await createResponse1.Content.ReadFromJsonAsync<ProjectResponse>();
            var projectRequest2 = new
            {
                Name = "Test Project 2",
                Description = "This is a test project 2.",
                TaskItems = taskIds
            };
            // Act
            var response2 = await user1.PostAsJsonAsync("/api/Projects", projectRequest2);
            // Assert
            Assert.Equal(HttpStatusCode.Conflict, response2.StatusCode);
        }

        [Fact]
        public async Task UpdateProject_ReturnsConflictForTaskAssociation()
        {
            // Arrange
            using var user1 = await CreateAuthenticatedClientAsync();
            var taskIds = await CreateTasksForProjectAsync(user1);
            var projectRequest1 = new
            {
                Name = "Test Project 1",
                Description = "This is a test project 1.",
                TaskItems = taskIds
            };
            var createResponse1 = await user1.PostAsJsonAsync("/api/Projects", projectRequest1);
            createResponse1.EnsureSuccessStatusCode();
            var createdProject1 = await createResponse1.Content.ReadFromJsonAsync<ProjectResponse>();
            var projectRequest2 = new
            {
                Name = "Test Project 2",
                Description = "This is a test project 2.",
                TaskItems = new List<int>() { }
            };
            var createResponse2 = await user1.PostAsJsonAsync("/api/Projects", projectRequest2);
            createResponse2.EnsureSuccessStatusCode();
            var createdProject2 = await createResponse2.Content.ReadFromJsonAsync<ProjectResponse>();
            var updateRequest = new
            {
                Name = "Updated Test Project 2",
                Description = "This is an updated test project 2.",
                TaskItems = taskIds
            };
            // Act
            var response = await user1.PutAsJsonAsync($"/api/Projects/{createdProject2.ProjectId}", updateRequest);
            // Assert
            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        }

        [Fact]

        public async Task DeleteProject_ReturnConflictForAssociatedTasks()
        {
            using var user1 = await CreateAuthenticatedClientAsync();
            var taskIds = await CreateTasksForProjectAsync(user1);
            var projectRequest = new
            {
                Name = "Test Project",
                Description = "This is a test project.",
                TaskItems = taskIds
            };
            var createResponse = await user1.PostAsJsonAsync("/api/Projects", projectRequest);
            createResponse.EnsureSuccessStatusCode();
            var createdProject = await createResponse.Content.ReadFromJsonAsync<ProjectResponse>();

            // Act
            var response = await user1.DeleteAsync($"/api/Projects/{createdProject.ProjectId}");
            // Assert
            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);

        }

        [Fact]
        public async Task GetProject_ReturnsNotFound_WhenProjectBelongsToAnotherUser()
        {
            // Arrange

            using var user1 = await CreateAuthenticatedClientAsync();
            using var user2 = await CreateAuthenticatedClientAsync();

            // Crear un proyecto con el usuario 1
            var projectRequest = new
            {
                Name = "Private Project",
                Description = "This project belongs to user 1"
            };

            var createResponse = await user1.PostAsJsonAsync(
                "/api/projects",
                projectRequest);

            Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

            // Obtener el ID del proyecto creado
            using var json = JsonDocument.Parse(
                await createResponse.Content.ReadAsStringAsync());

            var projectId = json.RootElement
                .GetProperty("projectId")
                .GetInt32();

            // Act

            // Intentar consultar el proyecto usando el usuario 2
            var response = await user2.GetAsync(
                $"/api/projects/{projectId}");

            // Assert

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task DeleteProject_DoesNotDeleteProject_WhenUserIsNotOwner()
        {
            // Arrange

            using var user1 = await CreateAuthenticatedClientAsync();
            using var user2 = await CreateAuthenticatedClientAsync();

            var projectRequest = new
            {
                Name = "Private Project",
                Description = "Project owned by user 1"
            };

            var createResponse = await user1.PostAsJsonAsync(
                "/api/projects",
                projectRequest);

            Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

            using var json = JsonDocument.Parse(
                await createResponse.Content.ReadAsStringAsync());

            var projectId = json.RootElement
                .GetProperty("projectId")
                .GetInt32();

            // Act

            // Usuario 2 intenta eliminar el proyecto del usuario 1
            var deleteResponse = await user2.DeleteAsync(
                $"/api/projects/{projectId}");

            // Assert

            Assert.Equal(HttpStatusCode.NotFound, deleteResponse.StatusCode);

            // Comprobar que el proyecto todavía existe
            var getResponse = await user1.GetAsync(
                $"/api/projects/{projectId}");

            Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        }


        [Fact]
        public async Task CreateProject_WithoutCsrfToken_ReturnsBadRequest()
        {
            // Arrange
            using var user1 = await CreateAuthenticatedClientAsync(
                includeCsrf: false);

            var projectRequest = new
            {
                Name = "CSRF Test Project",
                Description = "Testing antiforgery protection."
            };

            // Comprobar que el usuario sí está autenticado
            var getResponse = await user1.GetAsync("/api/projects");

            Assert.Equal(
                HttpStatusCode.OK,
                getResponse.StatusCode);

            // Act
            var response = await user1.PostAsJsonAsync("/api/projects", projectRequest);

            // Assert
            Assert.Equal( HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task CreateProject_ReturnsBadRequest_WhenTaskBelongsToAnotherUser()
        {
            // Arrange
            using var user1 = await CreateAuthenticatedClientAsync();
            using var user2 = await CreateAuthenticatedClientAsync();

            // Usuario 1 crea una tarea
            var taskRequest = new
            {
                Title = "Private Task",
                Description = "Task owned by user 1"
            };

            var taskResponse = await user1.PostAsJsonAsync(
                "/api/tasks",
                taskRequest
            );

            Assert.Equal(HttpStatusCode.Created, taskResponse.StatusCode);

            var task = await taskResponse.Content.ReadFromJsonAsync<TaskResponse>();

            Assert.NotNull(task);

            // Usuario 2 intenta asociar la tarea a su proyecto
            var projectRequest = new
            {
                Name = "Unauthorized Project",
                Description = "Testing task ownership",
                TaskItems = new List<int> { task.Id }
            };

            // Act
            var response = await user2.PostAsJsonAsync("/api/projects", projectRequest );

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }


        [Fact]
        public async Task CreateTask_ReturnsBadRequest_WhenProjectBelongsToAnotherUser()
        {
            // Arrange
            using var user1 = await CreateAuthenticatedClientAsync();
            using var user2 = await CreateAuthenticatedClientAsync();

            // Usuario 1 crea un proyecto
            var projectRequest = new
            {
                Name = "Private Project",
                Description = "Project owned by user 1"
            };

            var projectResponse = await user1.PostAsJsonAsync(
                "/api/projects",
                projectRequest
            );

            Assert.Equal(HttpStatusCode.Created, projectResponse.StatusCode);

            var project = await projectResponse.Content
                .ReadFromJsonAsync<ProjectResponse>();

            Assert.NotNull(project);

            // Usuario 2 intenta crear una tarea en ese proyecto
            var taskRequest = new
            {
                Title = "Unauthorized Task",
                Description = "Testing project ownership",
                ProjectId = project.ProjectId
            };

            // Act
            var response = await user2.PostAsJsonAsync(
                "/api/tasks",
                taskRequest
            );

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }


    }
}



