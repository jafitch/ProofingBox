using Castle.Core.Resource;
using JAF.ProofingBox.API.Controllers;

namespace JAF.ProofingBox.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecipeController : GenericController<Recipe, RecipeManager, ProofingBoxEntities>
    {
        public RecipeController(ILogger<RecipeController> logger, DbContextOptions<ProofingBoxEntities> options) : base(logger, options)
        {
        }
    }
}
