import { request } from "/js/shared/apiClient.js";


export function createTask(taskData) {

    return request("/api/tasks", {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(taskData)
    });

}

export function updateTask(id, taskData) {

    return request(`/api/tasks/${id}`, {
        method: "PUT",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(taskData)
    });

}

export function deleteTask(id) {

    return request(`/api/tasks/${id}`, {
        method: "DELETE"
    });

}

export async function getTasksPaged(pageNumber = 1, pageSize = 5) {

    const response = await request(
        `/api/tasks/paged?pageNumber=${pageNumber}&pageSize=${pageSize}`
    );

    return await response.json();

}