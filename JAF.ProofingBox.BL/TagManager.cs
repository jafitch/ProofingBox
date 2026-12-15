namespace JAF.ProofingBox.BL
{
    public class TagManager : GenericManager<tblTag>
    {
        public TagManager(DbContextOptions<ProofingBoxEntities> options, ILogger logger) : base(options, logger) { }

        public async Task<Guid> InsertAsync(Tag tag, bool rollback = false)
        {
            try
            {
                tblTag row = Map<Tag, tblTag>(tag);
                return await base.InsertAsync(row,
                                              null,
                                              rollback);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<int> UpdateAsync(Tag tag, bool rollback = false)
        {
            try
            {
                tblTag row = Map<Tag, tblTag>(tag);
                return await base.UpdateAsync(row,
                                              null,
                                              rollback);
            }
            catch (Exception)
            {
                throw;
            }
        }


        public async Task<List<Tag>> LoadAsync()
        {
            try
            {
                List<Tag> rows = new List<Tag>();
                (await base.LoadAsync())
                    .ForEach(e => rows.Add(Map<tblTag, Tag>(e)));
                return rows;
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}
