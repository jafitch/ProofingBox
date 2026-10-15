using System;
using System.Collections.Generic;
using System.Text;

namespace JAF.ProofingBox.PL.Entities
{
    public partial class tblRecipeInstruction: IEntity
    {
        public Guid Id { get; set; }
        public Guid RecipeId { get; set; }
        public int StepNumber { get; set; }
        public string Instruction { get; set; } = string.Empty;
        public virtual tblRecipe Recipe { get; set; } = null!;
    
    }
}
