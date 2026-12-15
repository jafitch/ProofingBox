namespace JAF.ProofingBox.BL.Test
{
    [TestClass]
    public class utIngredient : utBase<tblIngredient>
    {

        [TestMethod]
        public async Task LoadAsyncTest()
        {
            List<Ingredient> ingredients = await new IngredientManager(options, logger).LoadAsync();
            int expected = 2;
            Assert.AreEqual(expected, ingredients.Count);
        }

        [TestMethod]
        public async Task InsertTest()
        {
            var manager = new IngredientManager(options, logger);
            var ingredient = new Ingredient
            {
                Description = "Test Ingredient",
                Category = Domain.IngredientCategory.Inclusion,
                PackageWeight = 1.0,
                PackageCost = 1.0
            };

            // Pass FALSE (or omit it) so it doesn't trigger BeginTransaction()
            Guid result = await manager.InsertAsync(ingredient, false);

            Assert.AreNotEqual(Guid.Empty, result);
        }

        [TestMethod]
        public async Task UpdateTest()
        {
            var manager = new IngredientManager(options, logger);
            Ingredient ingredient = (await manager.LoadAsync()).FirstOrDefault()!;
            Assert.IsNotNull(ingredient, "No data available to test Update.");

            ingredient.Description = "Blah blah";

            // Pass FALSE (or omit it)
            int result = await manager.UpdateAsync(ingredient, false);

            Assert.IsTrue(result > 0);
        }

        [TestMethod]
        public async Task DeleteTest()
        {
            var manager = new IngredientManager(options, logger);
            Ingredient testIngredient = new Ingredient
            {
                Description = "Test Ingredient",
                Category = Domain.IngredientCategory.Inclusion,
                PackageWeight = 1.0,
                PackageCost = 1.0
            };

            // 1. Insert with NO rollback so it persists to the DB
            Guid insertedId = await manager.InsertAsync(testIngredient, false);

            // 2. Perform the delete and DO rollback to clean up the DB
            int result = await manager.DeleteAsync(insertedId, false);

            Assert.IsTrue(result > 0);
        }

        [TestMethod]
        public async Task LoadByIdTest()
        {
            Ingredient ingredient = (await new IngredientManager(options, logger).LoadAsync()).FirstOrDefault()!;
            Assert.AreEqual(new IngredientManager(options, logger).LoadByIdAsync(ingredient.Id).Result.Id, ingredient.Id);
        }


    }
}
