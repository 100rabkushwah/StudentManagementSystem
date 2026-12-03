
$(document).ready(function () {

    // =================================
    // DELETE BUTTON - SWEET ALERT
    // =================================

    $("#deleteBtn").click(function () {

        Swal.fire({

            title: "Are you sure?",
            text: "Do you really want to delete this student?",
            icon: "warning",

            showCancelButton: true,
            confirmButtonColor: "#e11d48",
            cancelButtonColor: "#64748b",

            confirmButtonText: "Yes, Delete!",
            cancelButtonText: "Cancel",

            background: "#1e1b35",
            color: "#ffffff"

        }).then((result) => {

            if (result.isConfirmed) {

                // Actual Delete action
                const studentId = $("#studentId").text();

                window.location.href =
                    "/Student/Delete?id=" +
                    encodeURIComponent(studentId);

            }

        });

    });


    // =================================
    // STUDENT PAGINATION
    // =================================

    const dataElement = document.getElementById("students-data");

    if (!dataElement) return;

    const students = JSON.parse(dataElement.textContent);

    let currentIndex = students.findIndex(
        s => String(s.id) === String($("#studentId").text())
    );

    if (currentIndex === -1 || students.length === 0) return;


    // Display Student Information
    function showStudent(index) {

        const student = students[index];

        $("#studentName").text(student.studentName);
        $("#studentId").text(student.id);

        $("#nameValue").text(student.studentName);
        $("#genderValue").text(student.studentGender);
        $("#ageValue").text(student.age);
        $("#standardValue").text(student.standard);
        $("#fatherValue").text(student.father);

        // Update Edit URL
        const editUrl = $(".btn-edit").data("edit-url");

        $(".btn-edit").attr(
            "href",
            editUrl + "?id=" + encodeURIComponent(student.id)
        );

        currentIndex = index;

        renderPagination();
    }


    // Generate Pagination
    function renderPagination() {

        const total = students.length;

        let pages = [];

        if (total <= 7) {

            for (let i = 1; i <= total; i++) {
                pages.push(i);
            }

        } else {

            pages.push(1);

            if (currentIndex + 1 > 3) {
                pages.push("...");
            }

            let start = Math.max(2, currentIndex);
            let end = Math.min(total - 1, currentIndex + 2);

            for (let i = start; i <= end; i++) {
                pages.push(i);
            }

            if (currentIndex + 1 < total - 2) {
                pages.push("...");
            }

            pages.push(total);
        }


        $("#pageNumbers").empty();

        pages.forEach(function (page) {

            if (page === "...") {

                $("#pageNumbers").append(
                    '<span class="page-dots">...</span>'
                );

            } else {

                const button = $("<button>", {

                    type: "button",
                    text: page,
                    class: page === currentIndex + 1
                        ? "active"
                        : ""

                });

                button.click(function () {

                    showStudent(page - 1);

                });

                $("#pageNumbers").append(button);

            }

        });


        // Previous Button
        $("#prevBtn").prop("disabled", currentIndex === 0);

        // Next Button
        $("#nextBtn").prop(
            "disabled",
            currentIndex === total - 1
        );

    }


    // Previous Student
    $("#prevBtn").click(function () {

        if (currentIndex > 0) {

            showStudent(currentIndex - 1);

        }

    });


    // Next Student
    $("#nextBtn").click(function () {

        if (currentIndex < students.length - 1) {

            showStudent(currentIndex + 1);

        }

    });


    // Initial Pagination
    renderPagination();

});
