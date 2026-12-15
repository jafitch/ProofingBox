using Castle.Core.Resource;
using JAF.ProofingBox.API.Controllers;

namespace JAF.ProofingBox.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IngredientController : GenericController<Ingredient, IngredientManager, ProofingBoxEntities>
    {
        public IngredientController(ILogger<IngredientController> logger, DbContextOptions<ProofingBoxEntities> options) : base(logger, options)
        {
        }
    }
}
