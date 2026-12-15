using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace JAF.ProofingBox.PL.Migrations
{
    /// <inheritdoc />
    public partial class initialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tblIngredient",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Description = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    Category = table.Column<int>(type: "int", nullable: false),
                    PackageWeight = table.Column<double>(type: "float", nullable: false),
                    PackageCost = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblIngredient_Id", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblRecipe",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Name = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Description = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false),
                    BakeTime = table.Column<int>(type: "int", nullable: false),
                    BakeTemperature = table.Column<int>(type: "int", nullable: false),
                    ProofTime = table.Column<int>(type: "int", nullable: false),
                    BaseYield = table.Column<int>(type: "int", nullable: false),
                    BaseYieldWeight = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblRecipe_Id", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblTag",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Description = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblTag_Id", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblUser",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserName = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Password = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblUser_Id", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "tblRecipeIngredient",
                columns: table => new
                {
                    RecipeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IngredientId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BakersPercentage = table.Column<double>(type: "float", nullable: false),
                    BaseWeight = table.Column<double>(type: "float", nullable: false)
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
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RecipeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    StepNumber = table.Column<int>(type: "int", nullable: false),
                    Instruction = table.Column<string>(type: "varchar(500)", unicode: false, maxLength: 500, nullable: false)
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
                    RecipeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TagId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false)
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
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FirstName = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: false),
                    Address = table.Column<string>(type: "varchar(250)", unicode: false, maxLength: 250, nullable: true),
                    City = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true),
                    State = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: true),
                    ZipCode = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    Phone = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tblUserData_Id", x => x.Id);
                    table.ForeignKey(
                        name: "FK_tblUserData_tblUser_UserId",
                        column: x => x.UserId,
                        principalTable: "tblUser",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "tblIngredient",
                columns: new[] { "Id", "Category", "Description", "PackageCost", "PackageWeight" },
                values: new object[,]
                {
                    { new Guid("88d8a0f9-e387-438c-adda-76e48486d62d"), 2, "Other Water", 0.087499999999999994, 28317.0 },
                    { new Guid("ce5429d4-eab0-49a9-a192-20d5eb6b2bcf"), 1, "Other flour", 3.0, 5.0 }
                });

            migrationBuilder.InsertData(
                table: "tblRecipe",
                columns: new[] { "Id", "BakeTemperature", "BakeTime", "BaseYield", "BaseYieldWeight", "Description", "Name", "ProofTime" },
                values: new object[,]
                {
                    { new Guid("1dcba673-ecf3-4ed2-966c-091722571735"), 450, 50, 1, 1005.0, "A classic sourdough bread recipe.", "Test Bread", 24 },
                    { new Guid("a4e687e2-fdf2-4d42-ae26-571703217b19"), 450, 50, 20, 2019.0, "Other", "Other", 24 }
                });

            migrationBuilder.InsertData(
                table: "tblTag",
                columns: new[] { "Id", "Description" },
                values: new object[,]
                {
                    { new Guid("735ebfef-84e3-44db-9e0a-0b068a71d64c"), "Other" },
                    { new Guid("9fe0a111-a21a-491e-b6b2-63406ee03cf9"), "Sourdough" }
                });

            migrationBuilder.InsertData(
                table: "tblUser",
                columns: new[] { "Id", "Password", "UserName" },
                values: new object[,]
                {
                    { new Guid("416fec4a-a3c9-46a0-9f1b-865eed33581a"), "0JQeaNqPOBUf+Gph/Fn3xc+fyqI=", "Other" },
                    { new Guid("42f8c47d-5349-4a17-a7fe-a3f552813446"), "0DPiKuNIrrVmD8IUCuw1hQxNqZc=", "admin" },
                    { new Guid("7e8d97eb-5ed0-4d36-b3c6-b79caccdf134"), "k1qPsarxDzffHnPAnswhLcO4qwg=", "jfitch" }
                });

            migrationBuilder.InsertData(
                table: "tblRecipeIngredient",
                columns: new[] { "IngredientId", "RecipeId", "BakersPercentage", "BaseWeight", "Id" },
                values: new object[,]
                {
                    { new Guid("88d8a0f9-e387-438c-adda-76e48486d62d"), new Guid("1dcba673-ecf3-4ed2-966c-091722571735"), 0.025000000000000001, 300.0, new Guid("bb486238-9f99-4587-acdb-2b5fe25c609a") },
                    { new Guid("ce5429d4-eab0-49a9-a192-20d5eb6b2bcf"), new Guid("1dcba673-ecf3-4ed2-966c-091722571735"), 0.25, 500.0, new Guid("93dfb7c2-1b3b-408f-bd4e-db1b23248757") }
                });

            migrationBuilder.InsertData(
                table: "tblRecipeInstruction",
                columns: new[] { "Id", "Instruction", "RecipeId", "StepNumber" },
                values: new object[,]
                {
                    { new Guid("04d89e52-e3a7-4cfa-ba41-78bc77a9eed4"), "Mix flour and water.", new Guid("1dcba673-ecf3-4ed2-966c-091722571735"), 0 },
                    { new Guid("2688ca78-f50f-461a-864a-d3cd375f78fe"), "Knead the dough.", new Guid("1dcba673-ecf3-4ed2-966c-091722571735"), 0 },
                    { new Guid("8ea499b6-c875-452d-9c5a-4192f5a00adf"), "Other.", new Guid("a4e687e2-fdf2-4d42-ae26-571703217b19"), 0 }
                });

            migrationBuilder.InsertData(
                table: "tblRecipeTag",
                columns: new[] { "RecipeId", "TagId", "Id" },
                values: new object[,]
                {
                    { new Guid("1dcba673-ecf3-4ed2-966c-091722571735"), new Guid("9fe0a111-a21a-491e-b6b2-63406ee03cf9"), new Guid("28bc8244-8adb-4786-af54-0eece21e5a04") },
                    { new Guid("a4e687e2-fdf2-4d42-ae26-571703217b19"), new Guid("735ebfef-84e3-44db-9e0a-0b068a71d64c"), new Guid("c6e6b5c7-ae2e-4b8d-b6ab-94259696cd04") }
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
