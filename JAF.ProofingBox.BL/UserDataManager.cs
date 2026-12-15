namespace JAF.ProofingBox.BL
{
    public class UserDataManager : GenericManager<tblUserData>
    {
        private readonly DbContextOptions<ProofingBoxEntities> _options;
        private readonly Microsoft.Extensions.Logging.ILogger _logger;

        public UserDataManager(DbContextOptions<ProofingBoxEntities> options, Microsoft.Extensions.Logging.ILogger logger) : base(options, logger)
        {
            _options = options;
            _logger = logger;
        }
        public async Task<Guid> InsertAsync(UserData userdata, bool rollback = false)
        {
            try
            {
                tblUserData row = Map<UserData, tblUserData>(userdata);
                return await base.InsertAsync(row,
                                              null,
                                              rollback);
            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<int> UpdateAsync(UserData userdata, bool rollback = false)
        {
            try
            {
                tblUserData row = Map<UserData, tblUserData>(userdata);
                return await base.UpdateAsync(row,
                                              null,
                                              rollback);
            }
            catch (Exception)
            {
                throw;
            }
        }


        public async Task<List<UserData>> LoadAsync()
        {
            try
            {
                List<UserData> rows = new List<UserData>();
                (await base.LoadAsync())
                    .ForEach(e => rows.Add(Map<tblUserData, UserData>(e)));
                return rows;
            }
            catch (Exception)
            {
                throw;
            }
        }
        
    }

}
