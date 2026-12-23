(function () {
    function recalcDisplayOrder() {
        var order = 0;
        $("#exerciseTableBody .exercise-row").each(function () {
            $(this).find(".display-order-input").val(order);
            order++;
        });
    }

    function addExerciseRow() {
        var nextIndexValue = parseInt($("#nextExerciseIndex").val(), 10) || 0;
        var templateHtml = $("#exerciseRowTemplate").html();
        var rowHtml = templateHtml.replace(/__index__/g, nextIndexValue);
        $("#exerciseTableBody").append(rowHtml);
        $("#nextExerciseIndex").val(nextIndexValue + 1);
        recalcDisplayOrder();
    }

    $(function () {
        if (!$("#exerciseTableBody").length) {
            return; // not a workout builder page
        }

        // Add Exercise
        $("#addExerciseButton").on("click", function () {
            addExerciseRow();
        });

        // Remove / move
        $("#exerciseTableBody").on("click", ".remove-exercise-button", function () {
            $(this).closest(".exercise-row").remove();
            recalcDisplayOrder();
        });

        $("#exerciseTableBody").on("click", ".move-up-button", function () {
            var currentRow = $(this).closest(".exercise-row");
            var previousRow = currentRow.prev(".exercise-row");
            if (previousRow.length) {
                currentRow.insertBefore(previousRow);
                recalcDisplayOrder();
            }
        });

        $("#exerciseTableBody").on("click", ".move-down-button", function () {
            var currentRow = $(this).closest(".exercise-row");
            var nextRow = currentRow.next(".exercise-row");
            if (nextRow.length) {
                currentRow.insertAfter(nextRow);
                recalcDisplayOrder();
            }
        });

        // Only recalc display order on the workout form submit,
        // not every form on the page.
        $("form[asp-action='Create'], form[asp-action='Edit']").on("submit", function () {
            recalcDisplayOrder();
        });

        // Open Add Motion modal
        $("#addMotionButton").on("click", function () {
            $("#newMotionName").val("");
            $("#newMotionMuscleGroup").val("");
            $("#newMotionDescription").val("");

            var modalEl = document.getElementById("addMotionModal");
            if (modalEl) {
                var modal = new bootstrap.Modal(modalEl);
                modal.show();
            }
        });

        // Save Motion via AJAX
        $("#saveMotionButton").on("click", function () {
            var name = $("#newMotionName").val().toString().trim();
            if (!name) {
                alert("A motion name is required.");
                return;
            }

            var primaryMuscleGroup = $("#newMotionMuscleGroup").val().toString().trim();
            var description = $("#newMotionDescription").val().toString().trim();

            // Use anti-forgery token from the main form
            var token = $('input[name="__RequestVerificationToken"]').first().val();

            $.ajax({
                url: "/WorkoutMotions/CreateInline",
                method: "POST",
                data: {
                    __RequestVerificationToken: token,
                    name: name,
                    primaryMuscleGroup: primaryMuscleGroup,
                    description: description
                }
            })
                .done(function (result) {
                    if (!result || !result.id) {
                        alert("Unable to create motion. Please try again.");
                        return;
                    }

                    // Add the new motion to all motion dropdowns
                    var newOption = $("<option>")
                        .val(result.id)
                        .text(result.name);

                    $('select[name$=".WorkoutMotionId"]').each(function () {
                        $(this).append(newOption.clone());
                    });

                    // Close modal
                    var modalEl = document.getElementById("addMotionModal");
                    if (modalEl) {
                        var modalInstance = bootstrap.Modal.getInstance(modalEl);
                        if (modalInstance) {
                            modalInstance.hide();
                        }
                    }
                })
                .fail(function () {
                    alert("Error creating motion. Please try again.");
                });
        });

        recalcDisplayOrder();
    });
})();
