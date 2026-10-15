using System;
using System.Collections.Generic;
using System.Text;

namespace JAF.ProofingBox.PL.Entities
{
    public partial class tblRecipeIngredient: IEntity
    {
        public Guid Id { get; set; }
        public Guid RecipeId { get; set; }
        public Guid IngredientId { get; set; }
        public double BakersPercentage { get; set; }
        public double BaseWeight { get; set; }
        public virtual tblIngredient Ingredient { get; set; } = null!;
        public virtual tblRecipe Recipe { get; set; } = null!;
    
    }
}
