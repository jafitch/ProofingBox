namespace JAF.ProofingBox.PL.Test
{
    [TestClass]
    public abstract class utBase<T> where T : class
    {
        public required ProofingBoxEntities dc;
        protected IDbContextTransaction? transaction;
        private IConfigurationRoot configuration;
        private DbContextOptions<ProofingBoxEntities> options;

        protected utBase()
        {
            //Get the database options from appsettings.json
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json");
            configuration = builder.Build();
            options = new DbContextOptionsBuilder<ProofingBoxEntities>()
                .UseSqlServer(configuration.GetConnectionString("ProofingBoxConnection"))
                .UseLazyLoadingProxies()
                .Options;
            dc = new ProofingBoxEntities(options);

        }

        public List<T> Load()
        {
            return dc.Set<T>().ToList();
        }
        public void Load(int expected)
        {
            Assert.HasCount(expected, dc.Set<T>().ToList());

        }
        public int InsertTest(T entity)
        {
            dc.Set<T>().Add(entity);
            return dc.SaveChanges();
        }
        public int UpdateTest(T entity)
        {
            dc.Entry(entity).State = EntityState.Modified;
            return dc.SaveChanges();
        }
        public int DeleteTest(T entity)
        {
            dc.Set<T>().Remove(entity);
            return dc.SaveChanges();
        }
        [TestInitialize]
        public void Initialize()
        {

            transaction = dc.Database.BeginTransaction();
        }
        [TestCleanup]
        public void Cleanup()
        {
            transaction?.Rollback();
            transaction?.Dispose();
            dc = null!;
        }
    }
}
