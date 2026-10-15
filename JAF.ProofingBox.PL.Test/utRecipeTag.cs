namespace JAF.ProofingBox.PL.Test
{
    [TestClass]
    public class utRecipeTag : utBase<tblRecipeTag>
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
            var testTag= new tblTag
            {
                Id = Guid.NewGuid(),
                Description = "Test Tag"
            };
            dc.tblTags.Add(testTag);
            dc.SaveChanges();
            //create the row that will be inserted
            tblRecipeTag entity = new tblRecipeTag()
            {
                Id = Guid.NewGuid(),
                RecipeId = testRecipe.Id,
                TagId = testTag.Id,




            };
            int result = InsertTest(entity);
            Assert.AreEqual(1, result);

        }
        [TestMethod]
        public void LoadByIdTest()
        {
            tblRecipeTag item = base.Load()!.FirstOrDefault()!;
            tblRecipeTag entity = dc.tblRecipeTags.Where(e => e.Id == item.Id).FirstOrDefault()!;
            Assert.IsNotNull(entity);
        }


    }
}
