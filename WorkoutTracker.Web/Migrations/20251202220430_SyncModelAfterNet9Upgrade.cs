using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WorkoutTracker.Web.Migrations
{
    /// <inheritdoc />
    public partial class SyncModelAfterNet9Upgrade : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "WorkoutExerciseId1",
                table: "WorkoutSets",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_WorkoutSets_WorkoutExerciseId1",
                table: "WorkoutSets",
                column: "WorkoutExerciseId1");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkoutSets_WorkoutExercises_WorkoutExerciseId1",
                table: "WorkoutSets",
                column: "WorkoutExerciseId1",
                principalTable: "WorkoutExercises",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WorkoutSets_WorkoutExercises_WorkoutExerciseId1",
                table: "WorkoutSets");

            migrationBuilder.DropIndex(
                name: "IX_WorkoutSets_WorkoutExerciseId1",
                table: "WorkoutSets");

            migrationBuilder.DropColumn(
                name: "WorkoutExerciseId1",
                table: "WorkoutSets");
        }
    }
}
