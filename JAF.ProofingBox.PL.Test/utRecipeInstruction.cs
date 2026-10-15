namespace JAF.ProofingBox.PL.Test
{
    [TestClass]
    public class utRecipeInstruction : utBase<tblRecipeInstruction>
    {


        [TestMethod]
        public void LoadTest()
        {
            Load(3);
        }
        [TestMethod]
        public void InsertTest()
        {

            //create the row that will be inserted
            tblRecipe testRecipe = new tblRecipe()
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
            tblRecipeInstruction entity = new tblRecipeInstruction()
            {
                Id = Guid.NewGuid(),
                RecipeId = testRecipe.Id,
                StepNumber = 1,
                Instruction = "Mix flour and water"



            };
            dc.tblRecipes.Add(testRecipe);
            dc.SaveChanges();
            int result = InsertTest(entity);
            Assert.AreEqual(1, result);

        }
        [TestMethod]
        public void LoadByIdTest()
        {
            tblRecipeInstruction item = base.Load()!.FirstOrDefault()!;
            tblRecipeInstruction entity = dc.tblRecipeInstructions.Where(e => e.Id == item.Id).FirstOrDefault()!;
            Assert.IsNotNull(entity);
        }
        [TestMethod]
        public void UpdateTest()
        {
            // SELECT * FROM tblRecipeInstruction - use the first one
            tblRecipeInstruction entity = dc.tblRecipeInstructions.FirstOrDefault()!;

            // Change a property value
            entity.Instruction = "test";

            int result = dc.SaveChanges();
            Assert.IsGreaterThan(0, result);
        }
        [TestMethod]
        public void DeleteTest()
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
            var entity = new tblRecipeInstruction
            {
                Id = Guid.NewGuid(),
                RecipeId = testRecipe.Id,
                StepNumber = 1,
                Instruction = "Mix flour and water"
            };

            dc.tblRecipeInstructions.Add(entity);
            dc.SaveChanges();

            dc.tblRecipeInstructions.Remove(entity);
            int result = dc.SaveChanges();

            Assert.IsGreaterThan(0, result);
        }
    }
}
