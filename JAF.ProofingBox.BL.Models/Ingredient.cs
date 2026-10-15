namespace JAF.ProofingBox.BL.Models
{
    public class Ingredient
    {
        public Guid Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public IngredientCategory Category{ get; set; }
        public double PackageWeight { get; set; }
        public double PackageCost { get; set; }

    }
}
