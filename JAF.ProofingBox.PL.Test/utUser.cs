namespace JAF.ProofingBox.PL.Test
{
    [TestClass]
    public class utUser : utBase<tblUser>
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
            tblUser entity = new tblUser()
            {
                Id = Guid.NewGuid(),
                UserName = "test",
                Password = "test"


            };
            int result = InsertTest(entity);
            Assert.AreEqual(1, result);

        }
        [TestMethod]
        public void LoadByIdTest()
        {
            tblUser entity = dc.tblUsers.Where(e => e.UserName == "Other").FirstOrDefault()!;
            Assert.IsNotNull(entity);
        }
        [TestMethod]
        public void UpdateTest()
        {
            // SELECT * FROM tblUser - use the first one
            tblUser entity = dc.tblUsers.FirstOrDefault()!;

            // Change a property value
            entity.UserName = "Test1";

            int result = dc.SaveChanges();
            Assert.IsTrue(result > 0);
        }
        [TestMethod]
        public void DeleteTest()
        {
            var entity = new tblUser
            {
                Id = Guid.NewGuid(),
                UserName = "test",
                Password = "test"
            };

            dc.tblUsers.Add(entity);
            dc.SaveChanges();

            dc.tblUsers.Remove(entity);
            int result = dc.SaveChanges();

            Assert.IsTrue(result > 0);
        }
    }
}
