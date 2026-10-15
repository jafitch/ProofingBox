using JAF.ProofingBox.Domain;
namespace JAF.ProofingBox.PL.Entities
{
    
    public partial class tblIngredient : IEntity
    {
        public Guid Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public IngredientCategory Category { get; set; }
        public double PackageWeight { get; set; }
        public double PackageCost { get; set; }
        public virtual ICollection<tblRecipeIngredient> RecipeIngredients { get; set; } = new List<tblRecipeIngredient>();
    }
}
