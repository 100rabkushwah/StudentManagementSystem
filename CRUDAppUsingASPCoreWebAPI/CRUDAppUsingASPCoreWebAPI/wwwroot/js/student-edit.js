
$(document).ready(function () {

    $("form").on("submit", function () {

        if (!$(this).valid()) {
            return;
        }

        var button = $(this).find(".btn-update");

        button.html(
            '<i class="bi bi-hourglass-split"></i> Updating...'
        );

        button.prop("disabled", true);

    });

});
