namespace JAF.ProofingBox.BL
{
    public class RecipeInstructionManager : GenericManager<tblRecipeInstruction>
    {
        private readonly DbContextOptions<ProofingBoxEntities> _options;
        private readonly Microsoft.Extensions.Logging.ILogger _logger;

        public RecipeInstructionManager(DbContextOptions<ProofingBoxEntities> options, Microsoft.Extensions.Logging.ILogger logger) : base(options, logger)
        {
            _options = options;
            _logger = logger;
        }
        public async Task<Guid> InsertAsync(RecipeInstruction recipeinstruction, bool rollback = false)
        {
            try
            {
                tblRecipeInstruction row = Map<RecipeInstruction, tblRecipeInstruction>(recipeinstruction);
                return await base.InsertAsync(row,
                                              null,
                                              rollback);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<int> UpdateAsync(RecipeInstruction recipeinstruction, bool rollback = false)
        {
            try
            {
                tblRecipeInstruction row = Map<RecipeInstruction, tblRecipeInstruction>(recipeinstruction);
                return await base.UpdateAsync(row,
                                              null,
                                              rollback);
            }
            catch (Exception)
            {
                throw;
            }
        }


        public async Task<List<RecipeInstruction>> LoadAsync()
        {
            try
            {
                List<RecipeInstruction> rows = new List<RecipeInstruction>();
                (await base.LoadAsync())
                    .ForEach(e => rows.Add(Map<tblRecipeInstruction, RecipeInstruction>(e)));
                return rows;
            }
            catch (Exception)
            {
                throw;
            }
        }

    }

}
