namespace JAF.ProofingBox.BL
{
    public class RecipeManager : GenericManager<tblRecipe>
    {
        private readonly DbContextOptions<ProofingBoxEntities> _options;
        private readonly Microsoft.Extensions.Logging.ILogger _logger;

        public RecipeManager(DbContextOptions<ProofingBoxEntities> options, Microsoft.Extensions.Logging.ILogger logger) : base(options, logger)
        {
            _options = options;
            _logger = logger;
        }
        public async Task<Guid> InsertAsync(Recipe recipe, bool rollback = false)
        {
            try
            {
                tblRecipe row = Map<Recipe, tblRecipe>(recipe);
                return await base.InsertAsync(row,
                                              null,
                                              rollback);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<int> UpdateAsync(Recipe recipe, bool rollback = false)
        {
            try
            {
                tblRecipe row = Map<Recipe, tblRecipe>(recipe);
                return await base.UpdateAsync(row,
                                              null,
                                              rollback);
            }
            catch (Exception)
            {
                throw;
            }
        }


        public async Task<List<Recipe>> LoadAsync()
        {
            try
            {
                List<Recipe> rows = new List<Recipe>();
                (await base.LoadAsync())
                    .ForEach(e => rows.Add(Map<tblRecipe, Recipe>(e)));
                return rows;
            }
            catch (Exception)
            {
                throw;
            }
        }

    }

}
