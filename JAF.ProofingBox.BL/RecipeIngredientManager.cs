namespace JAF.ProofingBox.BL
{
    public class RecipeIngredientManager : GenericManager<tblRecipeIngredient>
    {
        private readonly DbContextOptions<ProofingBoxEntities> _options;
        private readonly Microsoft.Extensions.Logging.ILogger _logger;

        public RecipeIngredientManager(DbContextOptions<ProofingBoxEntities> options, Microsoft.Extensions.Logging.ILogger logger) : base(options, logger)
        {
            _options = options;
            _logger = logger;
        }
        public async Task<Guid> InsertAsync(RecipeIngredient recipeingredient, bool rollback = false)
        {
            try
            {
                tblRecipeIngredient row = Map<RecipeIngredient, tblRecipeIngredient>(recipeingredient);
                return await base.InsertAsync(row,
                                              null,
                                              rollback);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<int> UpdateAsync(RecipeIngredient recipeingredient, bool rollback = false)
        {
            try
            {
                tblRecipeIngredient row = Map<RecipeIngredient, tblRecipeIngredient>(recipeingredient);
                return await base.UpdateAsync(row,
                                              null,
                                              rollback);
            }
            catch (Exception)
            {
                throw;
            }
        }


        public async Task<List<RecipeIngredient>> LoadAsync()
        {
            try
            {
                List<RecipeIngredient> rows = new List<RecipeIngredient>();
                (await base.LoadAsync())
                    .ForEach(e => rows.Add(Map<tblRecipeIngredient, RecipeIngredient>(e)));
                return rows;
            }
            catch (Exception)
            {
                throw;
            }
        }

    }

}
