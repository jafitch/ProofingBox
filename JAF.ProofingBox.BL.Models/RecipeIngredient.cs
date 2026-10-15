namespace JAF.ProofingBox.BL.Models
{
    public class RecipeIngredient
    {
        public Guid Id { get; set; }
        public Guid RecipeId { get; set; }
        public Guid IngredientId { get; set; }
        public double BakersPercentage { get; set; }
        public double BaseWeight { get; set; }
    }
}
