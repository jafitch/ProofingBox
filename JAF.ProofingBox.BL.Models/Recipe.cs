namespace JAF.ProofingBox.BL.Models
{
    public class Recipe
    {
        public Guid Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public int BakeTime { get; set; }
        public int BakeTemperature { get; set; }
        public int ProofTime { get; set; }
        public int BaseYield { get; set; }
        public double BaseYieldWeight { get; set; }
    }
}
