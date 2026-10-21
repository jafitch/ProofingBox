namespace JAF.ProofingBox.PL.Test
{
    [TestClass]
    public class utUserData : utBase<tblUserData>
    {


        [TestMethod]
        public void LoadTest()
        {
            // Create test data for this test
            tblUser testUser = new tblUser()
            {
                Id = Guid.NewGuid(),
                UserName = "loadtest",
                Password = "password"
            };
            dc.tblUsers.Add(testUser);
            dc.SaveChanges();

            var userData = new tblUserData()
            {
                Id = Guid.NewGuid(),
                UserId = testUser.Id,
                FirstName = "LoadTest",
                LastName = "User",
                Address = "123 Test St",
                City = "Testville",
                State = "TS",
                ZipCode = "12345",
                Phone = "123-456-7890",
                Email = "load@aol.com"
            };
            dc.tblUserDatas.Add(userData);
            dc.SaveChanges();

            // Test that we can load records from the database
            var records = dc.tblUserDatas.ToList();
            Assert.IsTrue(records.Count >= 1);
        }
        [TestMethod]
        public void InsertTest()
        {

            // Create a valid tblUser first
            tblUser testUser = new tblUser()
            {
                Id = Guid.NewGuid(),
                UserName = "testuser",
                Password = "password"
            };
            dc.tblUsers.Add(testUser);
            dc.SaveChanges();

            //create the row that will be inserted
            tblUserData entity = new tblUserData()
            {
                Id = Guid.NewGuid(),
                UserId = testUser.Id,
                FirstName = "Test",
                LastName = "User",
                Address = "123 Test St",
                City = "Testville",
                State = "TS",
                ZipCode = "12345",
                Phone = "123-456-7890",
                Email = "test@aol.com"


            };
            int result = InsertTest(entity);
            Assert.AreEqual(1, result);

        }
        [TestMethod]
        public void LoadByIdTest()
        {
            // Create test data for this test
            tblUser testUser = new tblUser()
            {
                Id = Guid.NewGuid(),
                UserName = "byidtest",
                Password = "password"
            };
            dc.tblUsers.Add(testUser);
            dc.SaveChanges();

            var userData = new tblUserData()
            {
                Id = Guid.NewGuid(),
                UserId = testUser.Id,
                FirstName = "Other",
                LastName = "User",
                Address = "123 Test St",
                City = "Testville",
                State = "TS",
                ZipCode = "12345",
                Phone = "123-456-7890",
                Email = "other@aol.com"
            };
            dc.tblUserDatas.Add(userData);
            dc.SaveChanges();

            // Look for the record we just created
            tblUserData entity = dc.tblUserDatas.Where(e => e.FirstName == "Other").FirstOrDefault();
            Assert.IsNotNull(entity);
        }
        [TestMethod]
        public void UpdateTest()
        {
            // Get the first existing user data record
            tblUserData entity = dc.tblUserDatas.FirstOrDefault();
            if (entity == null)
            {
                // Create a test user and user data if none exist
                tblUser testUser = new tblUser()
                {
                    Id = Guid.NewGuid(),
                    UserName = "updateuser",
                    Password = "password"
                };
                dc.tblUsers.Add(testUser);
                dc.SaveChanges();

                entity = new tblUserData()
                {
                    Id = Guid.NewGuid(),
                    UserId = testUser.Id,
                    FirstName = "UpdateTest",
                    LastName = "User",
                    Address = "123 Test St",
                    City = "Testville",
                    State = "TS",
                    ZipCode = "12345",
                    Phone = "123-456-7890",
                    Email = "update@aol.com"
                };
                dc.tblUserDatas.Add(entity);
                dc.SaveChanges();
            }

            // Change a property value
            entity.FirstName = "Test1";

            int result = dc.SaveChanges();
            Assert.IsTrue(result > 0);
        }
        [TestMethod]
        public void DeleteTest()
        {
            // Create a valid tblUser first
            tblUser testUser = new tblUser()
            {
                Id = Guid.NewGuid(),
                UserName = "deleteuser",
                Password = "password"
            };
            dc.tblUsers.Add(testUser);
            dc.SaveChanges();

            var entity = new tblUserData
            {
                Id = Guid.NewGuid(),
                UserId = testUser.Id,
                FirstName = "Test",
                LastName = "User",
                Address = "123 Test St",
                State = "TS",
                City = "Testville",
                ZipCode = "12345",
                Phone = "123-456-7890",
                Email = "test@aol.com"
            };

            dc.tblUserDatas.Add(entity);
            dc.SaveChanges();

            dc.tblUserDatas.Remove(entity);
            int result = dc.SaveChanges();

            Assert.IsTrue(result > 0);
        }
    }
}
