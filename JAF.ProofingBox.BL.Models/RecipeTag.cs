using System;
using System.Collections.Generic;
using System.Text;

namespace JAF.ProofingBox.BL.Models
{
    public class RecipeTag
    {
       public Guid Id { get; set; }
       public Guid RecipeId { get; set; }
       public Guid TagId { get; set; }

    }
}
