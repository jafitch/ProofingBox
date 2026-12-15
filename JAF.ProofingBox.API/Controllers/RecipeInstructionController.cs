using Castle.Core.Resource;
using JAF.ProofingBox.API.Controllers;

namespace JAF.ProofingBox.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecipeInstructionController : GenericController<RecipeInstruction, RecipeInstructionManager, ProofingBoxEntities>
    {
        public RecipeInstructionController(ILogger<RecipeInstructionController> logger, DbContextOptions<ProofingBoxEntities> options) : base(logger, options)
        {
        }
    }
}
