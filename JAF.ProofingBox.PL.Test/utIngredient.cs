namespace JAF.ProofingBox.PL.Test
{
    [TestClass]
    public class utIngredient : utBase<tblIngredient>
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
            tblIngredient entity = new tblIngredient()
            {
                Id = Guid.NewGuid(),
                Description = "test",
                Category = IngredientCategory.Flour,
                PackageWeight = 1.0,
                PackageCost =1.0


            };
            int result = InsertTest(entity);
            Assert.AreEqual(1, result);

        }
        [TestMethod]
        public void LoadByIdTest()
        {
            // Create test data for this test
            var ingredient = new tblIngredient()
            {
                Id = Guid.NewGuid(),
                Description = "Other Flour",
                Category = IngredientCategory.Flour,
                PackageWeight = 2.0,
                PackageCost = 5.0
            };
            dc.tblIngredients.Add(ingredient);
            dc.SaveChanges();

            // Now look for the ingredient we just created
            tblIngredient entity = dc.tblIngredients.Where(e => e.Description == "Other Flour").FirstOrDefault();
            Assert.IsNotNull(entity);
        }
        [TestMethod]
        public void UpdateTest()
        {
            // SELECT * FROM tblIngredient - use the first one
            tblIngredient entity = dc.tblIngredients.FirstOrDefault()!;

            // Change a property value
            entity.Description = "Test1";

            int result = dc.SaveChanges();
            Assert.IsTrue(result > 0);
        }
        [TestMethod]
        public void DeleteTest()
        {
            var entity = new tblIngredient
            {
                Id = Guid.NewGuid(),
                Description = $"Delete test {Guid.NewGuid()}",
                Category = IngredientCategory.Flour,
                PackageWeight = 1.0,
                PackageCost = 1.0
            };

            dc.tblIngredients.Add(entity);
            dc.SaveChanges();

            dc.tblIngredients.Remove(entity);
            int result = dc.SaveChanges();

            Assert.IsTrue(result > 0);
        }
    }
}
