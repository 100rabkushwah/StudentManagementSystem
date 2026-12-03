
document.addEventListener("DOMContentLoaded", function () {

    const table = document.getElementById("studentTable");
    const searchInput = document.getElementById("studentSearch");

    const prevBtn = document.getElementById("prevPage");
    const nextBtn = document.getElementById("nextPage");

    const paginationNumbers = document.getElementById("paginationNumbers");

    const showingRecords = document.getElementById("showingRecords");
    const totalRecords = document.getElementById("totalRecords");

    if (!table) return;

    const rows = Array.from(
        table.querySelectorAll("tbody tr.student-row")
    );

    const rowsPerPage = 10;

    let currentPage = 1;
    let filteredRows = [...rows];

    const tbody = table.querySelector("tbody");

    const noResults = document.createElement("tr");

    noResults.innerHTML = `
        <td colspan="7" class="text-center p-4">
            No matching students found.
        </td>
    `;

    noResults.style.display = "none";
    tbody.appendChild(noResults);

    function displayStudents() {

        const totalPages = Math.ceil(
            filteredRows.length / rowsPerPage
        );

        rows.forEach(row => {
            row.style.display = "none";
        });

        noResults.style.display =
            filteredRows.length === 0 ? "" : "none";

        if (totalPages > 0) {

            const start = (currentPage - 1) * rowsPerPage;
            const end = start + rowsPerPage;

            filteredRows.slice(start, end).forEach(row => {
                row.style.display = "";
            });

            showingRecords.textContent =
                filteredRows.slice(start, end).length;

        } else {

            showingRecords.textContent = 0;

        }

        totalRecords.textContent = filteredRows.length;

        prevBtn.disabled = currentPage === 1;
        nextBtn.disabled =
            currentPage === totalPages || totalPages === 0;

        paginationNumbers.innerHTML = "";

        for (let i = 1; i <= totalPages; i++) {

            const button = document.createElement("button");

            button.type = "button";
            button.textContent = i;
            button.className = "cyber-page-number";

            if (i === currentPage) {
                button.classList.add("active");
            }

            button.addEventListener("click", function () {

                currentPage = i;
                displayStudents();

            });

            paginationNumbers.appendChild(button);
        }
    }

    prevBtn.addEventListener("click", function () {

        if (currentPage > 1) {
            currentPage--;
            displayStudents();
        }

    });

    nextBtn.addEventListener("click", function () {

        const totalPages = Math.ceil(
            filteredRows.length / rowsPerPage
        );

        if (currentPage < totalPages) {
            currentPage++;
            displayStudents();
        }

    });

    searchInput.addEventListener("input", function () {

        const searchValue = this.value.toLowerCase().trim();

        filteredRows = rows.filter(row =>
            row.innerText.toLowerCase().includes(searchValue)
        );

        currentPage = 1;

        displayStudents();

    });

    displayStudents();

});
