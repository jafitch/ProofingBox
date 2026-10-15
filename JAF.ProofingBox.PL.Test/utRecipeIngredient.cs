namespace JAF.ProofingBox.PL.Test
{
    [TestClass]
    public class utRecipeIngredient : utBase<tblRecipeIngredient>
    {


        [TestMethod]
        public void LoadTest()
        {
            Load(2);
        }
        [TestMethod]
        public void InsertTest()
        {

            var testRecipe = new tblRecipe
            {
                Id = Guid.NewGuid(),
                Name = "test",
                Description = "Test",
                BakeTemperature = 350,
                BakeTime = 30,
                ProofTime = 60,
                BaseYield = 1,
                BaseYieldWeight = 1.0
            };
            dc.tblRecipes.Add(testRecipe);
            dc.SaveChanges();
            var testIngredient = new tblIngredient
            {
                Id = Guid.NewGuid(),
                Description = $"Delete test {Guid.NewGuid()}",
                Category = IngredientCategory.Flour,
                PackageWeight = 1.0,
                PackageCost = 1.0
            };
            dc.tblIngredients.Add(testIngredient);
            dc.SaveChanges();
            //create the row that will be inserted
            tblRecipeIngredient entity = new tblRecipeIngredient()
            {
                Id = Guid.NewGuid(),
                RecipeId = testRecipe.Id,
                IngredientId = testIngredient.Id,
                BakersPercentage = 100.0,
                BaseWeight = 1.0



            };
            int result = InsertTest(entity);
            Assert.AreEqual(1, result);

        }
        [TestMethod]
        public void LoadByIdTest()
        {
           tblRecipeIngredient item=base.Load()!.FirstOrDefault()!;
            tblRecipeIngredient entity = dc.tblRecipeIngredients.Where(e => e.Id==item.Id).FirstOrDefault()!;
           Assert.IsNotNull(entity);
        }
        
        
    }
}
