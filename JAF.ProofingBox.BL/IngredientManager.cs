namespace JAF.ProofingBox.BL
{
    public class IngredientManager : GenericManager<tblIngredient>
    {
        private readonly DbContextOptions<ProofingBoxEntities> _options;
        private readonly Microsoft.Extensions.Logging.ILogger _logger;

        public IngredientManager(DbContextOptions<ProofingBoxEntities> options, Microsoft.Extensions.Logging.ILogger logger) : base(options, logger)
        {
            _options = options;
            _logger = logger;
        }
        public async Task<Guid> InsertAsync(Ingredient ingredient, bool rollback = false)
        {
            try
            {
                tblIngredient row = Map<Ingredient, tblIngredient>(ingredient);
                return await base.InsertAsync(row,
                                              null,
                                              rollback);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<int> UpdateAsync(Ingredient ingredient, bool rollback = false)
        {
            try
            {
                tblIngredient row = Map<Ingredient, tblIngredient>(ingredient);
                return await base.UpdateAsync(row,
                                              null,
                                              rollback);
            }
            catch (Exception)
            {
                throw;
            }
        }


        public async Task<List<Ingredient>> LoadAsync()
        {
            try
            {
                List<Ingredient> rows = new List<Ingredient>();
                (await base.LoadAsync())
                    .ForEach(e => rows.Add(Map<tblIngredient, Ingredient>(e)));
                return rows;
            }
            catch (Exception)
            {
                throw;
            }
        }

    }

}
