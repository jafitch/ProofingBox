namespace JAF.ProofingBox.BL.Models
{
    public class RecipeInstruction
    {
        public Guid Id { get; set; }
        public Guid RecipeId { get; set; }
        public int StepNumber { get; set; }
        public string Instruction { get; set; }
    }
}
