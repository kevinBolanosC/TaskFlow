export function renderPagination(
    totalPages,
    currentPage,
    pagesList,
    pageTemplate,
    onPageChange
) {

    pagesList.replaceChildren();

    for (let i = 1; i <= totalPages; i++) {

        const clone = pageTemplate.content.cloneNode(true);

        const button = clone.querySelector(".page");

        button.textContent = i;

        if (i === currentPage) {

            button.classList.add("active");

            button.disabled = true;

            button.setAttribute("aria-current", "page");

        } else {

            button.addEventListener("click", () => {
                onPageChange(i);
            });

        }

        pagesList.appendChild(clone);
    }
}