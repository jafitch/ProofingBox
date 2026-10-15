using System;
using System.Collections.Generic;
using System.Text;

namespace JAF.ProofingBox.PL.Entities
{
    public class tblRecipeTag : IEntity
    {
        public Guid Id { get; set; }
        public Guid RecipeId { get; set; }
        public Guid TagId { get; set; }
        public virtual tblRecipe Recipe { get; set; } = null!;
        public virtual tblTag Tag { get; set; } = null!;

    }
}
