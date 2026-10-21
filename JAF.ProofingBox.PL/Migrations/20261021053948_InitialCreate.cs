using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace JAF.ProofingBox.PL.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tblIngredient",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Description = table.Column<string>(type: "character varying(100)", unicode: false, maxLength: 100, nullable: false),
                    Category = table.Column<int>(type: "integer", nullable: false),
                    PackageWeight = table.Column<double>(type: "double precision", nullable: false),
                    PackageCost = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblIngredient_Id", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblRecipe",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Name = table.Column<string>(type: "character varying(50)", unicode: false, maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "character varying(250)", unicode: false, maxLength: 250, nullable: false),
                    BakeTime = table.Column<int>(type: "integer", nullable: false),
                    BakeTemperature = table.Column<int>(type: "integer", nullable: false),
                    ProofTime = table.Column<int>(type: "integer", nullable: false),
                    BaseYield = table.Column<int>(type: "integer", nullable: false),
                    BaseYieldWeight = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblRecipe_Id", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblTag",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    Description = table.Column<string>(type: "character varying(50)", unicode: false, maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTag_Id", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblUser",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserName = table.Column<string>(type: "character varying(50)", unicode: false, maxLength: 50, nullable: false),
                    Password = table.Column<string>(type: "character varying(250)", unicode: false, maxLength: 250, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblUser_Id", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblRecipeIngredient",
                columns: table => new
                {
                    RecipeId = table.Column<Guid>(type: "uuid", nullable: false),
                    IngredientId = table.Column<Guid>(type: "uuid", nullable: false),
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    BakersPercentage = table.Column<double>(type: "double precision", nullable: false),
                    BaseWeight = table.Column<double>(type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblRecipeIngredient", x => new { x.RecipeId, x.IngredientId });
                    table.ForeignKey(
                        name: "FK_tblRecipeIngredient_tblIngredient_IngredientId",
                        column: x => x.IngredientId,
                        principalTable: "tblIngredient",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tblRecipeIngredient_tblRecipe_RecipeId",
                        column: x => x.RecipeId,
                        principalTable: "tblRecipe",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblRecipeInstruction",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    RecipeId = table.Column<Guid>(type: "uuid", nullable: false),
                    StepNumber = table.Column<int>(type: "integer", nullable: false),
                    Instruction = table.Column<string>(type: "character varying(500)", unicode: false, maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblRecipeInstruction_Id", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblRecipeInstruction_tblRecipe_RecipeId",
                        column: x => x.RecipeId,
                        principalTable: "tblRecipe",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "tblRecipeTag",
                columns: table => new
                {
                    RecipeId = table.Column<Guid>(type: "uuid", nullable: false),
                    TagId = table.Column<Guid>(type: "uuid", nullable: false),
                    Id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblRecipeTag", x => new { x.RecipeId, x.TagId });
                    table.ForeignKey(
                        name: "FK_tblRecipeTag_tblRecipe_RecipeId",
                        column: x => x.RecipeId,
                        principalTable: "tblRecipe",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_tblRecipeTag_tblTag_TagId",
                        column: x => x.TagId,
                        principalTable: "tblTag",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "tblUserData",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    FirstName = table.Column<string>(type: "character varying(50)", unicode: false, maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "character varying(250)", unicode: false, maxLength: 250, nullable: false),
                    Address = table.Column<string>(type: "character varying(250)", unicode: false, maxLength: 250, nullable: true),
                    City = table.Column<string>(type: "character varying(100)", unicode: false, maxLength: 100, nullable: true),
                    State = table.Column<string>(type: "character varying(50)", unicode: false, maxLength: 50, nullable: true),
                    ZipCode = table.Column<string>(type: "character varying(20)", unicode: false, maxLength: 20, nullable: true),
                    Phone = table.Column<string>(type: "character varying(20)", unicode: false, maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "character varying(100)", unicode: false, maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblUserData_Id", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblUserData_tblUser_UserId",
                        column: x => x.UserId,
                        principalTable: "tblUser",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "tblIngredient",
                columns: new[] { "Id", "Category", "Description", "PackageCost", "PackageWeight" },
                values: new object[,]
                {
                    { new Guid("6d80dac2-b513-47aa-a082-de1d2c1e397c"), 2, "Other Water", 0.087499999999999994, 28317.0 },
                    { new Guid("730948e7-0724-4a72-a29c-fa32ff84cfea"), 1, "Other flour", 3.0, 5.0 }
                });

            migrationBuilder.InsertData(
                table: "tblRecipe",
                columns: new[] { "Id", "BakeTemperature", "BakeTime", "BaseYield", "BaseYieldWeight", "Description", "Name", "ProofTime" },
                values: new object[,]
                {
                    { new Guid("3ccda79e-376f-479f-ac2c-ddeb6a52e543"), 450, 50, 20, 2019.0, "Other", "Other", 24 },
                    { new Guid("5a92fbad-c847-4ec6-afc9-00753df7261f"), 450, 50, 1, 1005.0, "A classic sourdough bread recipe.", "Test Bread", 24 }
                });

            migrationBuilder.InsertData(
                table: "tblTag",
                columns: new[] { "Id", "Description" },
                values: new object[,]
                {
                    { new Guid("2c38edbc-4159-4417-82c4-02f569eff39e"), "Other" },
                    { new Guid("fa4bab4f-14a0-45e3-8a8f-9569af957fc3"), "Sourdough" }
                });

            migrationBuilder.InsertData(
                table: "tblUser",
                columns: new[] { "Id", "Password", "UserName" },
                values: new object[,]
                {
                    { new Guid("0cfa3f42-a56c-4765-a017-51a4526cf9d3"), "0JQeaNqPOBUf+Gph/Fn3xc+fyqI=", "Other" },
                    { new Guid("5802efc0-7256-4f81-a6fe-4c613e612c23"), "0DPiKuNIrrVmD8IUCuw1hQxNqZc=", "admin" },
                    { new Guid("b4219247-740b-4078-84de-b2d2f43146c1"), "k1qPsarxDzffHnPAnswhLcO4qwg=", "jfitch" }
                });

            migrationBuilder.InsertData(
                table: "tblRecipeIngredient",
                columns: new[] { "IngredientId", "RecipeId", "BakersPercentage", "BaseWeight", "Id" },
                values: new object[,]
                {
                    { new Guid("6d80dac2-b513-47aa-a082-de1d2c1e397c"), new Guid("5a92fbad-c847-4ec6-afc9-00753df7261f"), 0.025000000000000001, 300.0, new Guid("390bb421-c4ec-49e8-b17a-86efb416e369") },
                    { new Guid("730948e7-0724-4a72-a29c-fa32ff84cfea"), new Guid("5a92fbad-c847-4ec6-afc9-00753df7261f"), 0.25, 500.0, new Guid("5620c3e1-0642-4a54-9cd8-59b5c25b2ba1") }
                });

            migrationBuilder.InsertData(
                table: "tblRecipeInstruction",
                columns: new[] { "Id", "Instruction", "RecipeId", "StepNumber" },
                values: new object[,]
                {
                    { new Guid("6665bd74-c330-4cc6-9b00-5e9b396a713d"), "Knead the dough.", new Guid("5a92fbad-c847-4ec6-afc9-00753df7261f"), 0 },
                    { new Guid("a4499c06-6a58-469a-95a9-8af1fbe0f09b"), "Other.", new Guid("3ccda79e-376f-479f-ac2c-ddeb6a52e543"), 0 },
                    { new Guid("a90143ad-5a3a-445a-a1ae-5f82068c7595"), "Mix flour and water.", new Guid("5a92fbad-c847-4ec6-afc9-00753df7261f"), 0 }
                });

            migrationBuilder.InsertData(
                table: "tblRecipeTag",
                columns: new[] { "RecipeId", "TagId", "Id" },
                values: new object[,]
                {
                    { new Guid("3ccda79e-376f-479f-ac2c-ddeb6a52e543"), new Guid("2c38edbc-4159-4417-82c4-02f569eff39e"), new Guid("6573ce33-db6f-474c-9456-2c4ef133db6b") },
                    { new Guid("5a92fbad-c847-4ec6-afc9-00753df7261f"), new Guid("fa4bab4f-14a0-45e3-8a8f-9569af957fc3"), new Guid("63497f7d-2d74-48f5-885a-60eb29eb8a05") }
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblRecipeIngredient_IngredientId",
                table: "tblRecipeIngredient",
                column: "IngredientId");

            migrationBuilder.CreateIndex(
                name: "IX_tblRecipeInstruction_RecipeId",
                table: "tblRecipeInstruction",
                column: "RecipeId");

            migrationBuilder.CreateIndex(
                name: "IX_tblRecipeTag_TagId",
                table: "tblRecipeTag",
                column: "TagId");

            migrationBuilder.CreateIndex(
                name: "IX_tblUserData_UserId",
                table: "tblUserData",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "tblRecipeIngredient");

            migrationBuilder.DropTable(
                name: "tblRecipeInstruction");

            migrationBuilder.DropTable(
                name: "tblRecipeTag");

            migrationBuilder.DropTable(
                name: "tblUserData");

            migrationBuilder.DropTable(
                name: "tblIngredient");

            migrationBuilder.DropTable(
                name: "tblRecipe");

            migrationBuilder.DropTable(
                name: "tblTag");

            migrationBuilder.DropTable(
                name: "tblUser");
        }
    }
}
