using System.Transactions;

namespace JAF.ProofingBox.BL.Test
{
    [TestClass]
    public abstract class utBase<T> where T : class
    {
        public required ProofingBoxEntities dc;
        protected IDbContextTransaction? transaction;
        private TransactionScope? _transactionScope;
        private IConfigurationRoot configuration;
        protected DbContextOptions<ProofingBoxEntities> options;
        protected readonly ILogger logger;


        public utBase()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json");

            configuration = builder.Build();

            options = new DbContextOptionsBuilder<ProofingBoxEntities>()
                .UseNpgsql(configuration.GetConnectionString("ProofingBoxConnection"))
                .UseLazyLoadingProxies()
                .Options;

            dc = new ProofingBoxEntities(options);
        }

        [TestInitialize]
        public void Initialize()
        {
            transaction = dc.Database.BeginTransaction();
            _transactionScope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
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
