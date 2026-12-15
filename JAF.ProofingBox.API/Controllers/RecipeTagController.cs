using Castle.Core.Resource;
using JAF.ProofingBox.API.Controllers;

namespace JAF.ProofingBox.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecipeTagController : GenericController<RecipeTag, RecipeTagManager, ProofingBoxEntities>
    {
        public RecipeTagController(ILogger<RecipeTagController> logger, DbContextOptions<ProofingBoxEntities> options) : base(logger, options)
        {
        }
    }
}
