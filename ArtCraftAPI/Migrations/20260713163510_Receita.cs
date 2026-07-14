using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ArtCraftAPI.Migrations
{
    /// <inheritdoc />
    public partial class Receita : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Ingredientes_ReceitaDTO_ReceitaDTOId",
                table: "Ingredientes");

            migrationBuilder.DropForeignKey(
                name: "FK_Produtos_ReceitaDTO_ReceitaId",
                table: "Produtos");

            migrationBuilder.DropIndex(
                name: "IX_Ingredientes_ReceitaDTOId",
                table: "Ingredientes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ReceitaDTO",
                table: "ReceitaDTO");

            migrationBuilder.DropColumn(
                name: "ReceitaDTOId",
                table: "Ingredientes");

            migrationBuilder.RenameTable(
                name: "ReceitaDTO",
                newName: "Receitas");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Receitas",
                table: "Receitas",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "ReceitaItens",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IngredienteId = table.Column<int>(type: "int", nullable: false),
                    Quantidade = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Unidade = table.Column<int>(type: "int", nullable: false),
                    ReceitaDTOId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReceitaItens", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ReceitaItens_Ingredientes_IngredienteId",
                        column: x => x.IngredienteId,
                        principalTable: "Ingredientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ReceitaItens_Receitas_ReceitaDTOId",
                        column: x => x.ReceitaDTOId,
                        principalTable: "Receitas",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_ReceitaItens_IngredienteId",
                table: "ReceitaItens",
                column: "IngredienteId");

            migrationBuilder.CreateIndex(
                name: "IX_ReceitaItens_ReceitaDTOId",
                table: "ReceitaItens",
                column: "ReceitaDTOId");

            migrationBuilder.AddForeignKey(
                name: "FK_Produtos_Receitas_ReceitaId",
                table: "Produtos",
                column: "ReceitaId",
                principalTable: "Receitas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Produtos_Receitas_ReceitaId",
                table: "Produtos");

            migrationBuilder.DropTable(
                name: "ReceitaItens");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Receitas",
                table: "Receitas");

            migrationBuilder.RenameTable(
                name: "Receitas",
                newName: "ReceitaDTO");

            migrationBuilder.AddColumn<int>(
                name: "ReceitaDTOId",
                table: "Ingredientes",
                type: "int",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_ReceitaDTO",
                table: "ReceitaDTO",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_Ingredientes_ReceitaDTOId",
                table: "Ingredientes",
                column: "ReceitaDTOId");

            migrationBuilder.AddForeignKey(
                name: "FK_Ingredientes_ReceitaDTO_ReceitaDTOId",
                table: "Ingredientes",
                column: "ReceitaDTOId",
                principalTable: "ReceitaDTO",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Produtos_ReceitaDTO_ReceitaId",
                table: "Produtos",
                column: "ReceitaId",
                principalTable: "ReceitaDTO",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
