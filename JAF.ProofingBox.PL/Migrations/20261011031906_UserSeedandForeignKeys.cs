using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace JAF.ProofingBox.PL.Migrations
{
    /// <inheritdoc />
    public partial class UserSeedandForeignKeys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblRecipeIngredient_tblIngredient_IngredientId",
                table: "tblRecipeIngredient");

            migrationBuilder.DropForeignKey(
                name: "FK_tblRecipeTag_tblRecipe_RecipeId",
                table: "tblRecipeTag");

            migrationBuilder.DropForeignKey(
                name: "FK_tblRecipeTag_tblTag_TagId",
                table: "tblRecipeTag");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tblRecipeTag_Id",
                table: "tblRecipeTag");

            migrationBuilder.DropIndex(
                name: "IX_tblRecipeTag_RecipeId",
                table: "tblRecipeTag");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tblRecipeIngredient_Id",
                table: "tblRecipeIngredient");

            migrationBuilder.DropIndex(
                name: "IX_tblRecipeIngredient_RecipeId",
                table: "tblRecipeIngredient");

            migrationBuilder.DeleteData(
                table: "tblRecipeIngredient",
                keyColumn: "Id",
                keyValue: new Guid("03fc7a8c-d9c6-4d06-914b-b09384509d21"));

            migrationBuilder.DeleteData(
                table: "tblRecipeIngredient",
                keyColumn: "Id",
                keyValue: new Guid("970babc7-15e4-45f9-a53f-60481d2a12f0"));

            migrationBuilder.DeleteData(
                table: "tblRecipeInstruction",
                keyColumn: "Id",
                keyValue: new Guid("2dffda1a-6570-49f8-9273-0f1f6a0b6c59"));

            migrationBuilder.DeleteData(
                table: "tblRecipeInstruction",
                keyColumn: "Id",
                keyValue: new Guid("61f3069e-7a76-4aff-b550-df53e4b5f719"));

            migrationBuilder.DeleteData(
                table: "tblRecipeInstruction",
                keyColumn: "Id",
                keyValue: new Guid("abad1662-b401-4f85-9cb7-74363adfdbcf"));

            migrationBuilder.DeleteData(
                table: "tblRecipeTag",
                keyColumn: "Id",
                keyValue: new Guid("123cf67a-35ba-4e90-9c30-708e817da4fe"));

            migrationBuilder.DeleteData(
                table: "tblRecipeTag",
                keyColumn: "Id",
                keyValue: new Guid("2035c883-2af9-4fa3-bacb-9676e2b65109"));

            migrationBuilder.DeleteData(
                table: "tblIngredient",
                keyColumn: "Id",
                keyValue: new Guid("2921774c-372e-43ed-9469-31fd06714ebf"));

            migrationBuilder.DeleteData(
                table: "tblIngredient",
                keyColumn: "Id",
                keyValue: new Guid("d1456e88-6670-4d7a-9fc0-2b7809ded310"));

            migrationBuilder.DeleteData(
                table: "tblRecipe",
                keyColumn: "Id",
                keyValue: new Guid("c532c6b6-c360-43f6-9503-c771c2ad2cda"));

            migrationBuilder.DeleteData(
                table: "tblRecipe",
                keyColumn: "Id",
                keyValue: new Guid("fac00d6f-196c-4c40-af28-a6706de9d116"));

            migrationBuilder.DeleteData(
                table: "tblTag",
                keyColumn: "Id",
                keyValue: new Guid("6ae62cf6-8497-42d2-b712-cb0b0b8bf8fe"));

            migrationBuilder.DeleteData(
                table: "tblTag",
                keyColumn: "Id",
                keyValue: new Guid("a1c20203-a835-4e61-a266-4ab35c670cba"));

            migrationBuilder.AddPrimaryKey(
                name: "PK_tblRecipeTag",
                table: "tblRecipeTag",
                columns: new[] { "RecipeId", "TagId" });

            migrationBuilder.AddPrimaryKey(
                name: "PK_tblRecipeIngredient",
                table: "tblRecipeIngredient",
                columns: new[] { "RecipeId", "IngredientId" });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "Address", "City", "ConcurrencyStamp", "Email", "EmailConfirmed", "FirstName", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "Phone", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "State", "TwoFactorEnabled", "UserName", "ZipCode" },
                values: new object[] { "a1b2c3d4-e5f6-7890-1234-56789abcdef0", 0, null, null, "13c8954f-21ed-466f-9b29-c2dd01638daf", "baker@proofingbox.com", true, "Demo", "User", false, null, "BAKER@PROOFINGBOX.COM", "BAKER@PROOFINGBOX.COM", "AQAAAAIAAYagAAAAEMURFDELmdNBHcg6xt8VXGrnYcFitrSt953YIhWfaHccstU9GMRobQhuhxjUrt9mlA==", null, null, false, "8ae7b33c-81c0-4e3c-8fa9-aaa1502ba9f9", null, false, "baker@proofingbox.com", null });

            migrationBuilder.InsertData(
                table: "tblIngredient",
                columns: new[] { "Id", "Category", "Description", "PackageCost", "PackageWeight" },
                values: new object[,]
                {
                    { new Guid("0bbf7e1b-0740-4612-bf72-948c8ad2ea3c"), 2, "Other Water", 0.087499999999999994, 28317.0 },
                    { new Guid("e074814c-0160-40c5-a5d2-5e8ac7f49ba2"), 1, "Other flour", 3.0, 5.0 }
                });

            migrationBuilder.InsertData(
                table: "tblRecipe",
                columns: new[] { "Id", "BakeTemperature", "BakeTime", "BaseYield", "BaseYieldWeight", "Description", "Name", "ProofTime" },
                values: new object[,]
                {
                    { new Guid("01bea815-fe68-4de5-8751-ecacb6a82329"), 450, 50, 1, 1005.0, "A classic sourdough bread recipe.", "Test Bread", 24 },
                    { new Guid("e2760206-e957-43e0-ab80-251edeb0bbdc"), 450, 50, 20, 2019.0, "Other", "Other", 24 }
                });

            migrationBuilder.InsertData(
                table: "tblTag",
                columns: new[] { "Id", "Description" },
                values: new object[,]
                {
                    { new Guid("98b6e8ac-9410-477e-91ec-bd08b5f528e4"), "Sourdough" },
                    { new Guid("e5a2cbe4-5b00-41e5-85c4-91ba2d5482b9"), "Other" }
                });

            migrationBuilder.InsertData(
                table: "tblRecipeIngredient",
                columns: new[] { "IngredientId", "RecipeId", "BakersPercentage", "BaseWeight", "Id" },
                values: new object[,]
                {
                    { new Guid("0bbf7e1b-0740-4612-bf72-948c8ad2ea3c"), new Guid("01bea815-fe68-4de5-8751-ecacb6a82329"), 0.025000000000000001, 300.0, new Guid("f1315b76-3ea0-4c7f-97e4-ce39ab7a1df5") },
                    { new Guid("e074814c-0160-40c5-a5d2-5e8ac7f49ba2"), new Guid("01bea815-fe68-4de5-8751-ecacb6a82329"), 0.25, 500.0, new Guid("dc1bebab-0c68-403a-bd0e-2bcf8d7079ef") }
                });

            migrationBuilder.InsertData(
                table: "tblRecipeInstruction",
                columns: new[] { "Id", "Instruction", "RecipeId", "StepNumber" },
                values: new object[,]
                {
                    { new Guid("5a1b6684-9c63-4907-817d-d769e19b7b46"), "Mix flour and water.", new Guid("01bea815-fe68-4de5-8751-ecacb6a82329"), 0 },
                    { new Guid("9867bd99-1f41-4e4d-88c1-e7533fcfc7a6"), "Knead the dough.", new Guid("01bea815-fe68-4de5-8751-ecacb6a82329"), 0 },
                    { new Guid("c4144122-e514-4808-ade8-a454ee9e831d"), "Other.", new Guid("e2760206-e957-43e0-ab80-251edeb0bbdc"), 0 }
                });

            migrationBuilder.InsertData(
                table: "tblRecipeTag",
                columns: new[] { "RecipeId", "TagId", "Id" },
                values: new object[,]
                {
                    { new Guid("01bea815-fe68-4de5-8751-ecacb6a82329"), new Guid("98b6e8ac-9410-477e-91ec-bd08b5f528e4"), new Guid("2ebafad7-9510-4e3f-85ab-872c3048129f") },
                    { new Guid("e2760206-e957-43e0-ab80-251edeb0bbdc"), new Guid("e5a2cbe4-5b00-41e5-85c4-91ba2d5482b9"), new Guid("57b4199b-0c10-457d-999d-2c497f59575a") }
                });

            migrationBuilder.AddForeignKey(
                name: "FK_tblRecipeIngredient_tblIngredient_IngredientId",
                table: "tblRecipeIngredient",
                column: "IngredientId",
                principalTable: "tblIngredient",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tblRecipeTag_tblRecipe_RecipeId",
                table: "tblRecipeTag",
                column: "RecipeId",
                principalTable: "tblRecipe",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_tblRecipeTag_tblTag_TagId",
                table: "tblRecipeTag",
                column: "TagId",
                principalTable: "tblTag",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_tblRecipeIngredient_tblIngredient_IngredientId",
                table: "tblRecipeIngredient");

            migrationBuilder.DropForeignKey(
                name: "FK_tblRecipeTag_tblRecipe_RecipeId",
                table: "tblRecipeTag");

            migrationBuilder.DropForeignKey(
                name: "FK_tblRecipeTag_tblTag_TagId",
                table: "tblRecipeTag");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tblRecipeTag",
                table: "tblRecipeTag");

            migrationBuilder.DropPrimaryKey(
                name: "PK_tblRecipeIngredient",
                table: "tblRecipeIngredient");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "a1b2c3d4-e5f6-7890-1234-56789abcdef0");

            migrationBuilder.DeleteData(
                table: "tblRecipeIngredient",
                keyColumns: new[] { "IngredientId", "RecipeId" },
                keyValues: new object[] { new Guid("0bbf7e1b-0740-4612-bf72-948c8ad2ea3c"), new Guid("01bea815-fe68-4de5-8751-ecacb6a82329") });

            migrationBuilder.DeleteData(
                table: "tblRecipeIngredient",
                keyColumns: new[] { "IngredientId", "RecipeId" },
                keyValues: new object[] { new Guid("e074814c-0160-40c5-a5d2-5e8ac7f49ba2"), new Guid("01bea815-fe68-4de5-8751-ecacb6a82329") });

            migrationBuilder.DeleteData(
                table: "tblRecipeInstruction",
                keyColumn: "Id",
                keyValue: new Guid("5a1b6684-9c63-4907-817d-d769e19b7b46"));

            migrationBuilder.DeleteData(
                table: "tblRecipeInstruction",
                keyColumn: "Id",
                keyValue: new Guid("9867bd99-1f41-4e4d-88c1-e7533fcfc7a6"));

            migrationBuilder.DeleteData(
                table: "tblRecipeInstruction",
                keyColumn: "Id",
                keyValue: new Guid("c4144122-e514-4808-ade8-a454ee9e831d"));

            migrationBuilder.DeleteData(
                table: "tblRecipeTag",
                keyColumns: new[] { "RecipeId", "TagId" },
                keyValues: new object[] { new Guid("01bea815-fe68-4de5-8751-ecacb6a82329"), new Guid("98b6e8ac-9410-477e-91ec-bd08b5f528e4") });

            migrationBuilder.DeleteData(
                table: "tblRecipeTag",
                keyColumns: new[] { "RecipeId", "TagId" },
                keyValues: new object[] { new Guid("e2760206-e957-43e0-ab80-251edeb0bbdc"), new Guid("e5a2cbe4-5b00-41e5-85c4-91ba2d5482b9") });

            migrationBuilder.DeleteData(
                table: "tblIngredient",
                keyColumn: "Id",
                keyValue: new Guid("0bbf7e1b-0740-4612-bf72-948c8ad2ea3c"));

            migrationBuilder.DeleteData(
                table: "tblIngredient",
                keyColumn: "Id",
                keyValue: new Guid("e074814c-0160-40c5-a5d2-5e8ac7f49ba2"));

            migrationBuilder.DeleteData(
                table: "tblRecipe",
                keyColumn: "Id",
                keyValue: new Guid("01bea815-fe68-4de5-8751-ecacb6a82329"));

            migrationBuilder.DeleteData(
                table: "tblRecipe",
                keyColumn: "Id",
                keyValue: new Guid("e2760206-e957-43e0-ab80-251edeb0bbdc"));

            migrationBuilder.DeleteData(
                table: "tblTag",
                keyColumn: "Id",
                keyValue: new Guid("98b6e8ac-9410-477e-91ec-bd08b5f528e4"));

            migrationBuilder.DeleteData(
                table: "tblTag",
                keyColumn: "Id",
                keyValue: new Guid("e5a2cbe4-5b00-41e5-85c4-91ba2d5482b9"));

            migrationBuilder.AddPrimaryKey(
                name: "PK_tblRecipeTag_Id",
                table: "tblRecipeTag",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_tblRecipeIngredient_Id",
                table: "tblRecipeIngredient",
                column: "Id");

            migrationBuilder.InsertData(
                table: "tblIngredient",
                columns: new[] { "Id", "Category", "Description", "PackageCost", "PackageWeight" },
                values: new object[,]
                {
                    { new Guid("2921774c-372e-43ed-9469-31fd06714ebf"), 1, "Other flour", 3.0, 5.0 },
                    { new Guid("d1456e88-6670-4d7a-9fc0-2b7809ded310"), 2, "Other Water", 0.087499999999999994, 28317.0 }
                });

            migrationBuilder.InsertData(
                table: "tblRecipe",
                columns: new[] { "Id", "BakeTemperature", "BakeTime", "BaseYield", "BaseYieldWeight", "Description", "Name", "ProofTime" },
                values: new object[,]
                {
                    { new Guid("c532c6b6-c360-43f6-9503-c771c2ad2cda"), 450, 50, 20, 2019.0, "Other", "Other", 24 },
                    { new Guid("fac00d6f-196c-4c40-af28-a6706de9d116"), 450, 50, 1, 1005.0, "A classic sourdough bread recipe.", "Test Bread", 24 }
                });

            migrationBuilder.InsertData(
                table: "tblTag",
                columns: new[] { "Id", "Description" },
                values: new object[,]
                {
                    { new Guid("6ae62cf6-8497-42d2-b712-cb0b0b8bf8fe"), "Sourdough" },
                    { new Guid("a1c20203-a835-4e61-a266-4ab35c670cba"), "Other" }
                });

            migrationBuilder.InsertData(
                table: "tblRecipeIngredient",
                columns: new[] { "Id", "BakersPercentage", "BaseWeight", "IngredientId", "RecipeId" },
                values: new object[,]
                {
                    { new Guid("03fc7a8c-d9c6-4d06-914b-b09384509d21"), 0.025000000000000001, 300.0, new Guid("d1456e88-6670-4d7a-9fc0-2b7809ded310"), new Guid("fac00d6f-196c-4c40-af28-a6706de9d116") },
                    { new Guid("970babc7-15e4-45f9-a53f-60481d2a12f0"), 0.25, 500.0, new Guid("2921774c-372e-43ed-9469-31fd06714ebf"), new Guid("fac00d6f-196c-4c40-af28-a6706de9d116") }
                });

            migrationBuilder.InsertData(
                table: "tblRecipeInstruction",
                columns: new[] { "Id", "Instruction", "RecipeId", "StepNumber" },
                values: new object[,]
                {
                    { new Guid("2dffda1a-6570-49f8-9273-0f1f6a0b6c59"), "Other.", new Guid("c532c6b6-c360-43f6-9503-c771c2ad2cda"), 0 },
                    { new Guid("61f3069e-7a76-4aff-b550-df53e4b5f719"), "Knead the dough.", new Guid("fac00d6f-196c-4c40-af28-a6706de9d116"), 0 },
                    { new Guid("abad1662-b401-4f85-9cb7-74363adfdbcf"), "Mix flour and water.", new Guid("fac00d6f-196c-4c40-af28-a6706de9d116"), 0 }
                });

            migrationBuilder.InsertData(
                table: "tblRecipeTag",
                columns: new[] { "Id", "RecipeId", "TagId" },
                values: new object[,]
                {
                    { new Guid("123cf67a-35ba-4e90-9c30-708e817da4fe"), new Guid("fac00d6f-196c-4c40-af28-a6706de9d116"), new Guid("6ae62cf6-8497-42d2-b712-cb0b0b8bf8fe") },
                    { new Guid("2035c883-2af9-4fa3-bacb-9676e2b65109"), new Guid("c532c6b6-c360-43f6-9503-c771c2ad2cda"), new Guid("a1c20203-a835-4e61-a266-4ab35c670cba") }
                });

            migrationBuilder.CreateIndex(
                name: "IX_tblRecipeTag_RecipeId",
                table: "tblRecipeTag",
                column: "RecipeId");

            migrationBuilder.CreateIndex(
                name: "IX_tblRecipeIngredient_RecipeId",
                table: "tblRecipeIngredient",
                column: "RecipeId");

            migrationBuilder.AddForeignKey(
                name: "FK_tblRecipeIngredient_tblIngredient_IngredientId",
                table: "tblRecipeIngredient",
                column: "IngredientId",
                principalTable: "tblIngredient",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tblRecipeTag_tblRecipe_RecipeId",
                table: "tblRecipeTag",
                column: "RecipeId",
                principalTable: "tblRecipe",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_tblRecipeTag_tblTag_TagId",
                table: "tblRecipeTag",
                column: "TagId",
                principalTable: "tblTag",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
