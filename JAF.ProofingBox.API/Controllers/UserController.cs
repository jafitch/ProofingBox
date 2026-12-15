using Castle.Core.Resource;
using JAF.ProofingBox.API.Controllers;

namespace JAF.ProofingBox.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : GenericController<User, UserManager, ProofingBoxEntities>
    {
        public UserController(ILogger<UserController> logger, DbContextOptions<ProofingBoxEntities> options) : base(logger, options)
        {
        }
    }
}
