namespace JAF.ProofingBox.BL
{
    public abstract class GenericManager<T> where T : class, IEntity
    {
        protected DbContextOptions<ProofingBoxEntities> options;
        protected readonly ILogger? logger;

        public GenericManager(DbContextOptions<ProofingBoxEntities> options)
        {
            this.options = options;
        }

        public GenericManager(DbContextOptions<ProofingBoxEntities> options, ILogger logger)
        {
            this.options = options;
            this.logger = logger;
        }

        public static string[,] ConvertData<U>(List<U> entities, string[] columns)
        {
            try
            {
                // Convert a list to a 2d array
                string[,] data = new string[entities.Count + 1, columns.Length];
                int counter = 0;

                for (int i = 0; i < columns.Length; i++)
                {
                    data[counter, i] = columns[i];
                }
                counter++;

                foreach (var entity in entities)
                {
                    for (int i = 0; i < columns.Length; i++)
                    {
                        data[counter, i] = entity?.GetType()
                                            ?.GetProperty(columns[i])
                                            ?.GetValue(entity, null)
                                            ?.ToString() ?? string.Empty;
                    }
                    counter++;
                }
                return data;

            }
            catch (Exception)
            {

                throw;
            }
        }

        public V Map<U, V>(U objfrom) where U : class
        {
            V objto = (V)Activator.CreateInstance(typeof(V))!;
            try
            {
                var ToProperties = objto.GetType().GetProperties();
                var FromProperties = objfrom.GetType().GetProperties();

                ToProperties.ToList().ForEach(o =>
                {
                    var fromp = FromProperties.FirstOrDefault(x => x.Name == o.Name);

                    if (fromp != null)
                    {
                        if (fromp.Name == "User")
                        {
                            var user1 = fromp.GetValue(objfrom);
                            string userFirstName = user1?.GetType().GetProperty("FirstName")?.GetValue(user1)?.ToString() ?? "";
                            string userLastName = user1?.GetType().GetProperty("LastName")?.GetValue(user1)?.ToString() ?? "";
                            string userId = user1?.GetType().GetProperty("UserId")?.GetValue(user1)?.ToString() ?? "";
                            User user = new User { FirstName = userFirstName, LastName = userLastName, UserId = userId };
                            o.SetValue(objto, user);
                        }
                        else
                        {
                            if (fromp.Name != "OrderItems")
                                o.SetValue(objto, fromp.GetValue(objfrom));
                            else
                            {
                                var orderItems = fromp.GetValue(objfrom) as ICollection<tblOrderItem>;
                                if (orderItems != null)
                                    o.SetValue(objto, ConvertOrderItems(orderItems));
                            }
                        }
                    }
                });

                return objto;
            }
            catch
            {
                return objto;
            }
        }


        private List<OrderItem> ConvertOrderItems(ICollection<tblOrderItem> tblOrderItems)
        {
            List<OrderItem> orderItems = new List<OrderItem>();
            tblOrderItems.ToList().ForEach(oi =>
            {
                OrderItem orderItem = new OrderItem();
                orderItem = Map<tblOrderItem, OrderItem>(oi);
                orderItem.Id = oi.Id;
                orderItem.MovieId = oi.MovieId;
                orderItem.Quantity = oi.Quantity;
                orderItem.Cost = oi.Cost;
                orderItem.Title = oi.Movie.Title;
                //orderItem.ImagePath = oi.Movie.ImagePath;
                orderItems.Add(orderItem);
            });
            return orderItems;
        }

        public async Task<T> LoadByIdAsync(Guid id)
        {
            try
            {
                return (await LoadAsync(e => e.Id == id)).FirstOrDefault()!;
            }
            catch (Exception)
            {
                throw;
            }

        }

        public async Task<List<T>> LoadAsync(Expression<Func<T, bool>>? filter = null,
                                             Expression<Func<T, object>>[]? includeProperties = null)
        {
            try
            {
                // if no filter, return all
                if (filter == null)
                    filter = e => true;

                string info = $"Get {typeof(T).Name}s - GenericManager: ";

                IQueryable<T> rows = new ProofingBoxEntities(options)
                    .Set<T>()
                    .Where(filter);

                if (includeProperties != null)
                {
                    foreach (var prop in includeProperties)
                    {
                        rows = rows.Include<T, object>(prop);
                    }
                }

                info += rows.Count() + " records returned...";
                logger?.LogWarning(info + "{UserId}", "bfoote");
                return rows.ToList();

            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<int> DeleteAsync(Guid id,
                                           bool rollback = false)
        {
            try
            {
                int results = 0;
                using (ProofingBoxEntities dc = new ProofingBoxEntities(options))
                {
                    IDbContextTransaction? transaction = null;
                    if (rollback) transaction = dc.Database.BeginTransaction();

                    T row = dc.Set<T>().FirstOrDefault(t => t.Id == id)!;

                    if (row != null)
                    {
                        dc.Set<T>().Remove(row);
                        results = dc.SaveChanges();
                    }
                    else
                    {
                        throw new Exception("Row does not exist.");
                    }

                    if (rollback) transaction?.Rollback();

                }

                return results;
            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<int> UpdateAsync(T entity,
                                         Expression<Func<T, bool>>? expression = null,
                                         bool rollback = false)
        {
            try
            {
                int results = 0;
                using (ProofingBoxEntities dc = new ProofingBoxEntities(options))
                {

                    if ((expression == null) || ((expression != null) &&
                        (!dc.Set<T>().Any(expression))))
                    {

                        IDbContextTransaction? transaction = null;
                        if (rollback) transaction = dc.Database.BeginTransaction();

                        dc.Entry(entity).State = EntityState.Modified;

                        results = dc.SaveChanges();
                        if (rollback) transaction?.Rollback();
                    }
                    else
                    {
                        // log the error
                    }
                }

                return results;
            }
            catch (Exception)
            {

                throw;
            }
        }

        public async Task<Guid> InsertAsync(T entity,
                                            Expression<Func<T, bool>>? expression = null,
                                            bool rollback = false)
        {
            try
            {
                using (ProofingBoxEntities dc = new ProofingBoxEntities(options))
                {

                    if ((expression == null) || ((expression != null) &&
                        (!dc.Set<T>().Any(expression))))
                    {

                        IDbContextTransaction? transaction = null;
                        if (rollback) transaction = dc.Database.BeginTransaction();
                        entity.Id = Guid.NewGuid();
                        dc.Set<T>().Add(entity);
                        dc.SaveChanges();
                        if (rollback) transaction?.Rollback();
                    }
                    else
                    {
                        // log the error
                    }
                }

                return entity.Id;
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
