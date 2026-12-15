using Castle.Core.Resource;
using JAF.ProofingBox.API.Controllers;

namespace JAF.ProofingBox.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecipeIngredientController : GenericController<RecipeIngredient, RecipeIngredientManager, ProofingBoxEntities>
    {
        public RecipeIngredientController(ILogger<RecipeIngredientController> logger, DbContextOptions<ProofingBoxEntities> options) : base(logger, options)
        {
        }
    }
}
