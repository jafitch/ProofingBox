using System;
using System.Collections.Generic;
using System.Text;

namespace JAF.ProofingBox.PL.Entities
{
    public class tblTag: IEntity
    {
        public Guid Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public virtual ICollection<tblRecipeTag> RecipeTags { get; set; } = new List<tblRecipeTag>();
    }
}
