using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using TaskFlow_API.DTOs;
using TaskFlowTest.Infrastructure;
namespace TaskFlowTest

{
    public class TaskControllerTest: IntegrationTestBase
    {

        public TaskControllerTest(TaskFlowTestFactory factory) : base(factory) { }

        [Fact]
        public async Task GetTasks_ReturnsOkResult()
        {
            using var user1 = await CreateAuthenticatedClientAsync();
            var response = await user1.GetAsync("/api/Tasks");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task GetTask_ReturnsNotFoundForInvalidId()
        {

            var invalidTaskId = 9999; // Assuming this ID does not exist
            using var user1 = await CreateAuthenticatedClientAsync();
            var response = await user1.GetAsync($"/api/Tasks/{invalidTaskId}");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task GetTask_ReturnsOkForValidId()
        {

            // Arrange
            var taskRequest = new
            {
                Title = "Test Task",
                Description = "This is a test task."
            };
            using var user1 = await CreateAuthenticatedClientAsync();
            var createResponse = await user1.PostAsJsonAsync("/api/Tasks", taskRequest);
            createResponse.EnsureSuccessStatusCode();
            var createdTask = await createResponse.Content.ReadFromJsonAsync<TaskResponse>();

            // Now, retrieve the task by its ID -- Act
            var response = await user1.GetAsync($"/api/Tasks/{createdTask.Id}");
            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var retrievedTask = await response.Content.ReadFromJsonAsync<TaskResponse>();
            Assert.NotNull(retrievedTask);
            Assert.Equal(createdTask.Id, retrievedTask.Id);
            Assert.Equal(createdTask.Title, retrievedTask.Title);
            Assert.Equal(createdTask.Description, retrievedTask.Description);
        }

        [Fact]
        public async Task CreateTask_ReturnsCreatedResult()
        {

            var taskRequest = new
            {
                Title = "Test Task",
                Description = "This is a test task."
            };
            using var user1 = await CreateAuthenticatedClientAsync();
            var response = await user1.PostAsJsonAsync("/api/Tasks", taskRequest);
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);

            var getResponse = await user1.GetAsync("/api/Tasks");
            Assert.Equal( HttpStatusCode.OK,getResponse.StatusCode);

            using var document = JsonDocument.Parse( await getResponse.Content.ReadAsStringAsync());

            Assert.Contains(document.RootElement.EnumerateArray(), task => task.GetProperty("title").GetString() == "Test Task");

        }

        [Fact]

        public async Task UpdateTask_ReturnsNoContentResult()
        {
            // Arrange
            var taskRequest = new
            {
                Title = "Test Task",
                Description = "This is a test task."
            };
            using var user1 = await CreateAuthenticatedClientAsync();
            var createResponse = await user1.PostAsJsonAsync("/api/Tasks", taskRequest);
            createResponse.EnsureSuccessStatusCode();
            var createdTask = await createResponse.Content.ReadFromJsonAsync<TaskResponse>();
            var updateRequest = new
            {
                Title = "Updated Test Task",
                Description = "This is an updated test task."
            };
            // Act
            var response = await user1.PutAsJsonAsync($"/api/Tasks/{createdTask.Id}", updateRequest);
            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
            var getResponse = await user1.GetAsync($"/api/Tasks/{createdTask.Id}");
            getResponse.EnsureSuccessStatusCode();
            var updatedTask = await getResponse.Content.ReadFromJsonAsync<TaskResponse>();
            Assert.NotNull(updatedTask);
            Assert.Equal("Updated Test Task", updatedTask.Title);
            Assert.Equal("This is an updated test task.", updatedTask.Description);
        }

        [Fact]
        public async Task DeleteTask_ReturnsNoContentResult()
        {
            // Arrange
            var taskRequest = new
            {
                Title = "Test Task",
                Description = "This is a test task."
            };
            using var user1 = await CreateAuthenticatedClientAsync();
            var createResponse = await user1.PostAsJsonAsync("/api/Tasks", taskRequest);
            createResponse.EnsureSuccessStatusCode();
            var createdTask = await createResponse.Content.ReadFromJsonAsync<TaskResponse>();
            // Act
            var response = await user1.DeleteAsync($"/api/Tasks/{createdTask.Id}");
            // Assert
            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
            var getResponse = await user1.GetAsync($"/api/Tasks/{createdTask.Id}");
            Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
        }

        [Fact]
        public async Task DeleteTask_ReturnsNotFoundForInvalidId()
        {
            var invalidTaskId = 9999; // Assuming this ID does not exist
            using var user1 = await CreateAuthenticatedClientAsync();
            var response = await user1.DeleteAsync($"/api/Tasks/{invalidTaskId}");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task GetTask_ReturnNotFoundForTaskOfAnotherUser()
        {
            // Arrange
            var taskRequest = new
            {
                Title = "Test Task",
                Description = "This is a test task."
            };
            using var user1 = await CreateAuthenticatedClientAsync();
            var createResponse = await user1.PostAsJsonAsync("/api/Tasks", taskRequest);
            createResponse.EnsureSuccessStatusCode();
            var createdTask = await createResponse.Content.ReadFromJsonAsync<TaskResponse>();
            // Act
            using var user2 = await CreateAuthenticatedClientAsync();
            var response = await user2.GetAsync($"/api/Tasks/{createdTask.Id}");
            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task DeleteTask_DoesNotDeleteTaskOfAnotherUser()
        {
            // Arrange
            var taskRequest = new
            {
                Title = "Test Task",
                Description = "This is a test task."
            };
            using var user1 = await CreateAuthenticatedClientAsync();
            var createResponse = await user1.PostAsJsonAsync("/api/Tasks", taskRequest);
            createResponse.EnsureSuccessStatusCode();
            var createdTask = await createResponse.Content.ReadFromJsonAsync<TaskResponse>();
            // Act
            using var user2 = await CreateAuthenticatedClientAsync();
            var response = await user2.DeleteAsync($"/api/Tasks/{createdTask.Id}");
            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

            var getResponse = await user1.GetAsync($"/api/Tasks/{createdTask.Id}");
            Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        }


        [Fact]
        public async Task GetTask_WithoutAuthentication_ReturnsUnauthorized()
        {
            var invalidTaskId = 9999; // Assuming this ID does not exist
            var response = await _client.GetAsync($"/api/Tasks/{invalidTaskId}");
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task CreateTask_WithoutAuthentication_ReturnsUnauthorized()
        {
            var taskRequest = new
            {
                Title = "Test Task",
                Description = "This is a test task."
            };
            var response = await _client.PostAsJsonAsync("/api/Tasks", taskRequest);
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task UpdateTask_WithoutAuthentication_ReturnsUnauthorized()
        {
            var updateRequest = new
            {
                Title = "Updated Test Task",
                Description = "This is an updated test task."
            };
            var invalidTaskId = 9999; // Assuming this ID does not exist
            var response = await _client.PutAsJsonAsync($"/api/Tasks/{invalidTaskId}", updateRequest);
            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }


        [Fact]

        public async Task UpdateTask_RReturnsNotFoundForAnotherUser()
        {
            // Arrange
            var taskRequest = new
            {
                Title = "Test Task",
                Description = "This is a test task."
            };
            using var user1 = await CreateAuthenticatedClientAsync();
            var createResponse = await user1.PostAsJsonAsync("/api/Tasks", taskRequest);
            createResponse.EnsureSuccessStatusCode();
            var createdTask = await createResponse.Content.ReadFromJsonAsync<TaskResponse>();
            var updateRequest = new
            {
                Title = "Updated Test Task",
                Description = "This is an updated test task."
            };
            // Act
            using var user2 = await CreateAuthenticatedClientAsync();
            var response = await user2.PutAsJsonAsync($"/api/Tasks/{createdTask.Id}", updateRequest);
            // Assert
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }


    }
}
