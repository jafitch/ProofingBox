namespace JAF.ProofingBox.BL
{
    public class RecipeTagManager : GenericManager<tblRecipeTag>
    {
        private readonly DbContextOptions<ProofingBoxEntities> _options;
        private readonly Microsoft.Extensions.Logging.ILogger _logger;

        public RecipeTagManager(DbContextOptions<ProofingBoxEntities> options, Microsoft.Extensions.Logging.ILogger logger) : base(options, logger)
        {
            _options = options;
            _logger = logger;
        }
        public async Task<Guid> InsertAsync(RecipeTag recipetag, bool rollback = false)
        {
            try
            {
                tblRecipeTag row = Map<RecipeTag, tblRecipeTag>(recipetag);
                return await base.InsertAsync(row,
                                              null,
                                              rollback);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<int> UpdateAsync(RecipeTag recipetag, bool rollback = false)
        {
            try
            {
                tblRecipeTag row = Map<RecipeTag, tblRecipeTag>(recipetag);
                return await base.UpdateAsync(row,
                                              null,
                                              rollback);
            }
            catch (Exception)
            {
                throw;
            }
        }


        public async Task<List<RecipeTag>> LoadAsync()
        {
            try
            {
                List<RecipeTag> rows = new List<RecipeTag>();
                (await base.LoadAsync())
                    .ForEach(e => rows.Add(Map<tblRecipeTag, RecipeTag>(e)));
                return rows;
            }
            catch (Exception)
            {
                throw;
            }
        }

    }

}
