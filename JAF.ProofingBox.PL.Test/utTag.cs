namespace JAF.ProofingBox.PL.Test
{
    [TestClass]
    public class utTag : utBase<tblTag>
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
            tblTag entity = new tblTag()
            {
                Id = Guid.NewGuid(),
                Description = "test",
                


            };
            int result = InsertTest(entity);
            Assert.AreEqual(1, result);

        }
        [TestMethod]
        public void LoadByIdTest()
        {
            tblTag entity = dc.tblTags.Where(e => e.Description == "Other").FirstOrDefault()!;
            Assert.IsNotNull(entity);
        }
        [TestMethod]
        public void UpdateTest()
        {
            // SELECT * FROM tblTag - use the first one
            tblTag entity = dc.tblTags.FirstOrDefault()!;

            // Change a property value
            entity.Description = "Test1";

            int result = dc.SaveChanges();
            Assert.IsGreaterThan(0, result);
        }
        [TestMethod]
        public void DeleteTest()
        {
            var entity = new tblTag
            {
                Id = Guid.NewGuid(),
                Description = $"Delete test {Guid.NewGuid()}",
                
            };

            dc.tblTags.Add(entity);
            dc.SaveChanges();

            dc.tblTags.Remove(entity);
            int result = dc.SaveChanges();

            Assert.IsGreaterThan(0, result);
        }
    }
}
