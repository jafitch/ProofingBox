namespace JAF.ProofingBox.PL.Entities
{
    public class tblUser: IEntity
    {
        public Guid Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Password{ get; set; } = string.Empty;
        public virtual ICollection<tblUserData> UserData { get; set; } = new List<tblUserData>();
    }
}
