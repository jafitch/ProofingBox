using Castle.Core.Resource;
using JAF.ProofingBox.API.Controllers;

namespace JAF.ProofingBox.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TagController : GenericController<Tag, TagManager, ProofingBoxEntities>
    {
        public TagController(ILogger<TagController> logger, DbContextOptions<ProofingBoxEntities> options) : base(logger, options)
        {
        }
    }
}
