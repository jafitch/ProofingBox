namespace JAF.ProofingBox.PL.Test
{
    [TestClass]
    public class utRecipe : utBase<tblRecipe>
    {


        [TestMethod]
        public void LoadTest()
        {
            Load(2);
        }
        [TestMethod]
        public void InsertTest()
        {

            //create the row that will be inserted
            tblRecipe entity = new tblRecipe()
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
            int result = InsertTest(entity);
            Assert.AreEqual(1, result);

        }
        [TestMethod]
        public void LoadByIdTest()
        {
            tblRecipe entity = dc.tblRecipes.Where(e => e.Description == "Other").FirstOrDefault()!;
            Assert.IsNotNull(entity);
        }
        [TestMethod]
        public void UpdateTest()
        {
            // SELECT * FROM tblRecipe - use the first one
            tblRecipe entity = dc.tblRecipes.FirstOrDefault()!;

            // Change a property value
            entity.Description = "Test1";

            int result = dc.SaveChanges();
            Assert.IsGreaterThan(0, result);
        }
        [TestMethod]
        public void DeleteTest()
        {
            var entity = new tblRecipe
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

            dc.tblRecipes.Add(entity);
            dc.SaveChanges();

            dc.tblRecipes.Remove(entity);
            int result = dc.SaveChanges();

            Assert.IsGreaterThan(0, result);
        }
    }
}
