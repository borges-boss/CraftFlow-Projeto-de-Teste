using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ArtCraftAPI.Migrations
{
    /// <inheritdoc />
    public partial class Ingradientes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_IngredienteDTO_ReceitaDTO_ReceitaDTOId",
                table: "IngredienteDTO");

            migrationBuilder.DropPrimaryKey(
                name: "PK_IngredienteDTO",
                table: "IngredienteDTO");

            migrationBuilder.RenameTable(
                name: "IngredienteDTO",
                newName: "Ingredientes");

            migrationBuilder.RenameIndex(
                name: "IX_IngredienteDTO_ReceitaDTOId",
                table: "Ingredientes",
                newName: "IX_Ingredientes_ReceitaDTOId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Ingredientes",
                table: "Ingredientes",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Ingredientes_ReceitaDTO_ReceitaDTOId",
                table: "Ingredientes",
                column: "ReceitaDTOId",
                principalTable: "ReceitaDTO",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Ingredientes_ReceitaDTO_ReceitaDTOId",
                table: "Ingredientes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Ingredientes",
                table: "Ingredientes");

            migrationBuilder.RenameTable(
                name: "Ingredientes",
                newName: "IngredienteDTO");

            migrationBuilder.RenameIndex(
                name: "IX_Ingredientes_ReceitaDTOId",
                table: "IngredienteDTO",
                newName: "IX_IngredienteDTO_ReceitaDTOId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_IngredienteDTO",
                table: "IngredienteDTO",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_IngredienteDTO_ReceitaDTO_ReceitaDTOId",
                table: "IngredienteDTO",
                column: "ReceitaDTOId",
                principalTable: "ReceitaDTO",
                principalColumn: "Id");
        }
    }
}
