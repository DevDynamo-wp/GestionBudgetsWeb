using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionBudgetsWeb.Migrations
{
    /// <inheritdoc />
    public partial class CorrigerRelationsBudget : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Operations_Budgets_BudgetMensuelId",
                table: "Operations");

            migrationBuilder.DropForeignKey(
                name: "FK_Plafonds_Budgets_BudgetMensuelId",
                table: "Plafonds");

            migrationBuilder.DropIndex(
                name: "IX_Plafonds_BudgetMensuelId",
                table: "Plafonds");

            migrationBuilder.DropIndex(
                name: "IX_Operations_BudgetMensuelId",
                table: "Operations");

            migrationBuilder.DropColumn(
                name: "BudgetMensuelId",
                table: "Plafonds");

            migrationBuilder.DropColumn(
                name: "BudgetMensuelId",
                table: "Operations");

            migrationBuilder.CreateIndex(
                name: "IX_Operations_BudgetId",
                table: "Operations",
                column: "BudgetId");

            migrationBuilder.AddForeignKey(
                name: "FK_Operations_Budgets_BudgetId",
                table: "Operations",
                column: "BudgetId",
                principalTable: "Budgets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Plafonds_Budgets_BudgetId",
                table: "Plafonds",
                column: "BudgetId",
                principalTable: "Budgets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Operations_Budgets_BudgetId",
                table: "Operations");

            migrationBuilder.DropForeignKey(
                name: "FK_Plafonds_Budgets_BudgetId",
                table: "Plafonds");

            migrationBuilder.DropIndex(
                name: "IX_Operations_BudgetId",
                table: "Operations");

            migrationBuilder.AddColumn<int>(
                name: "BudgetMensuelId",
                table: "Plafonds",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "BudgetMensuelId",
                table: "Operations",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Plafonds_BudgetMensuelId",
                table: "Plafonds",
                column: "BudgetMensuelId");

            migrationBuilder.CreateIndex(
                name: "IX_Operations_BudgetMensuelId",
                table: "Operations",
                column: "BudgetMensuelId");

            migrationBuilder.AddForeignKey(
                name: "FK_Operations_Budgets_BudgetMensuelId",
                table: "Operations",
                column: "BudgetMensuelId",
                principalTable: "Budgets",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Plafonds_Budgets_BudgetMensuelId",
                table: "Plafonds",
                column: "BudgetMensuelId",
                principalTable: "Budgets",
                principalColumn: "Id");
        }
    }
}
