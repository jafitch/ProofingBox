using System;
using System.Collections.Generic;
using System.Text;

namespace JAF.ProofingBox.PL.Entities
{
    public partial class tblRecipe : IEntity
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int BakeTime { get; set; }
        public int BakeTemperature { get; set; }
        public int ProofTime { get; set; }
        public int BaseYield { get; set; }
        public double BaseYieldWeight { get; set; }
        public virtual ICollection<tblRecipeIngredient> RecipeIngredients { get; set; } = new List<tblRecipeIngredient>();
        public virtual ICollection<tblRecipeInstruction> RecipeInstructions { get; set; } = new List<tblRecipeInstruction>();
        public virtual ICollection<tblRecipeTag> RecipeTags { get; set; } = new List<tblRecipeTag>();

    }
}
