
$(document).ready(function () {

    $("form").on("submit", function () {

        if (!$(this).valid()) {
            return;
        }

        var button = $(this).find(".btn-save");

        button.html(
            '<i class="bi bi-hourglass-split"></i> Saving...'
        );

        button.prop("disabled", true);

    });

});
