import { request } from "/js/shared/apiClient.js";




export function createProject(projectData) {

    return request("/api/projects", {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(projectData)
    });

}

export function updateProject(id, projectData) {

    return request(`/api/projects/${id}`, {
        method: "PUT",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify(projectData)
    });

}

export function deleteProject(id) {

    return request(`/api/projects/${id}`, {
        method: "DELETE"
    });

}

export async function getProjectsPaged(pageNumber = 1, pageSize = 5) {

    const response = await request(
        `/api/projects/paged?pageNumber=${pageNumber}&pageSize=${pageSize}`
    );

    return await response.json();

}

export async function getProjectPaged(id, pageNumber = 1, pageSize = 5) {
    const response = await request(
        `/api/projects/${id}/paged?pageNumber=${pageNumber}&pageSize=${pageSize}`
    );

    return await response.json();
}

