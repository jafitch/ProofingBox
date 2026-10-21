using JAF.ProofingBox.Domain;
using JAF.ProofingBox.PL.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Security.Cryptography;
namespace JAF.ProofingBox.PL.Data
{
    public class ProofingBoxEntities : DbContext
    {
        Guid[] recipeId = new Guid[2];
        Guid[] ingredientId = new Guid[2];
        Guid[] recipeIngredientId = new Guid[2];
        Guid[] recipeInstruction = new Guid[3];
        Guid[] tagId = new Guid[2];
        Guid[] recipeTagId = new Guid[2];
        Guid[] userId = new Guid[3];
        Guid[] userDataId = new Guid[3];

        public virtual DbSet<tblUser> tblUsers { get; set; }
        public virtual DbSet<tblUserData> tblUserDatas { get; set; }
        public virtual DbSet<tblRecipe> tblRecipes { get; set; }

        public virtual DbSet<tblIngredient> tblIngredients { get; set; }

        public virtual DbSet<tblRecipeInstruction> tblRecipeInstructions { get; set; }

        public virtual DbSet<tblRecipeIngredient> tblRecipeIngredients { get; set; }
        public virtual DbSet<tblTag> tblTags { get; set; }
        public virtual DbSet<tblRecipeTag> tblRecipeTags { get; set; }


        public ProofingBoxEntities(DbContextOptions<ProofingBoxEntities> options) : base(options)
        {


        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning));
        }

        public ProofingBoxEntities()
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            base.OnModelCreating(modelBuilder);

            CreateUsers(modelBuilder);
            CreateUserDatas(modelBuilder);
            CreateRecipes(modelBuilder);
            CreateIngredients(modelBuilder);
            CreateRecipeInstructions(modelBuilder);
            CreateRecipeIngredients(modelBuilder);
            CreateTags(modelBuilder);
            CreateRecipeTags(modelBuilder);
            
            modelBuilder.Entity<tblRecipeIngredient>()
                .HasKey(ri => new { ri.RecipeId, ri.IngredientId });
            modelBuilder.Entity<tblRecipeIngredient>()
                .HasOne(ri => ri.Recipe)
                .WithMany(r => r.RecipeIngredients)
                .HasForeignKey(ri => ri.RecipeId)
                .OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<tblRecipeIngredient>()
                .HasOne(ri => ri.Ingredient)
                .WithMany(i => i.RecipeIngredients)
                .HasForeignKey(ri => ri.IngredientId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<tblRecipeTag>()
                .HasKey(rt => new { rt.RecipeId, rt.TagId });
            modelBuilder.Entity<tblRecipeTag>()
                .HasOne(rt => rt.Recipe)
                .WithMany(r => r.RecipeTags)
                .HasForeignKey(rt => rt.RecipeId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<tblRecipeTag>()
                .HasOne(rt => rt.Tag)
                .WithMany(t => t.RecipeTags)
                .HasForeignKey(rt => rt.TagId)
                .OnDelete(DeleteBehavior.Restrict);

        }

        private void CreateUserDatas(ModelBuilder modelBuilder)
        {
            for (int i = 0; i < userDataId.Length; i++)
                userDataId[i] = Guid.NewGuid();
            modelBuilder.Entity<tblUserData>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_tblUserData_Id");
                entity.ToTable("tblUserData");
                entity.Property(e => e.Id).ValueGeneratedNever();
                entity.Property(e => e.FirstName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.LastName)
                    .IsRequired()
                    .HasMaxLength(250)
                    .IsUnicode(false);
                entity.Property(e => e.Address)
                    .HasMaxLength(250)
                    .IsUnicode(false);
                entity.Property(e => e.City)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.Property(e => e.State)
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.ZipCode)
                    .HasMaxLength(20)
                    .IsUnicode(false);
                entity.Property(e => e.Phone)
                    .HasMaxLength(20)
                    .IsUnicode(false);
                entity.Property(e => e.Email)
                    .HasMaxLength(100)
                    .IsUnicode(false);
                entity.HasOne(d => d.User)
                    .WithMany(p => p.UserData)
                    .HasForeignKey(d => d.UserId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_tblUserData_tblUser_UserId");
            });
            List<tblUserData> UserData = new List<tblUserData>
            {
                new tblUserData {Id = userDataId[0], UserId = userId[0], FirstName = "Jeffrey", LastName = "Fitch", Address = "641 Fern St", City = "Kaukauna", State = "WI", ZipCode = "54130", Phone = "319-651-3521", Email = "jeffrey.a.fitch@gmail.com" },
                new tblUserData {Id = userDataId[1], UserId = userId[1], FirstName = "Other", LastName = "Other", Address = "Other", City = "Other", State = "Other", ZipCode = "Other", Phone = "Other", Email = "other@aol.com" },
                new tblUserData {Id = userDataId[2], UserId = userId[2], FirstName = "Admin", LastName = "User", Address = "123 Main St", City = "Anytown", State = "CA", ZipCode = "12345", Phone = "555-555-5555", Email = "admin@aol.com" }
            };
        }

        private void CreateUsers(ModelBuilder modelBuilder)
        {
            for (int i = 0; i < userId.Length; i++)
                userId[i] = Guid.NewGuid();
            modelBuilder.Entity<tblUser>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_tblUser_Id");
                entity.ToTable("tblUser");
                entity.Property(e => e.Id).ValueGeneratedNever();
                entity.Property(e => e.UserName)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.Password)
                    .IsRequired()
                    .HasMaxLength(250)
                    .IsUnicode(false);
            });
            modelBuilder.Entity<tblUser>().HasData(
                new tblUser { Id = userId[0], UserName = "jfitch", Password = GetHash("pudding") },
                new tblUser { Id = userId[1], UserName = "Other", Password = GetHash("other") },
                new tblUser { Id = userId[2], UserName = "admin", Password = GetHash("admin") }
            );
        }

        private static string GetHash(string Password)
        {
            var hasher = SHA1.Create();
            var hashbytes = System.Text.Encoding.UTF8.GetBytes(Password);
            return Convert.ToBase64String(hasher.ComputeHash(hashbytes));

        }

        private void CreateRecipes(ModelBuilder modelBuilder)
        {
            for (int i = 0; i < recipeId.Length; i++)
                recipeId[i] = Guid.NewGuid();
            modelBuilder.Entity<tblRecipe>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_tblRecipe_Id");
                entity.ToTable("tblRecipe");
                entity.Property(e => e.Id).ValueGeneratedNever();
                entity.Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false);
                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(250)
                    .IsUnicode(false);
            });
            List<tblRecipe> Recipes = new List<tblRecipe>
            {
                new tblRecipe {Id = recipeId[0], Name = "Test Bread", Description = "A classic sourdough bread recipe.",ProofTime=24,BakeTemperature=450,BakeTime=50,BaseYield=1,BaseYieldWeight=1005},
                new tblRecipe {Id = recipeId[1], Name = "Other", Description = "Other",BakeTemperature=450,BakeTime=50,ProofTime=24,BaseYield=20,BaseYieldWeight=2019}
            };
            modelBuilder.Entity<tblRecipe>().HasData(Recipes);
        }
        
        private void CreateIngredients(ModelBuilder modelBuilder)
        {
            for (int i = 0; i < ingredientId.Length; i++)
                ingredientId[i] = Guid.NewGuid();
            modelBuilder.Entity<tblIngredient>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_tblIngredient_Id");
                entity.ToTable("tblIngredient");
                entity.Property(e => e.Id).ValueGeneratedNever();
                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(100)
                    .IsUnicode(false);
            });

            List<tblIngredient> Ingredients = new List<tblIngredient>
            {
                new tblIngredient {Id = ingredientId[0], Description = "Other flour",Category=IngredientCategory.Flour, PackageWeight = 5.0, PackageCost = 3.0},
                new tblIngredient {Id = ingredientId[1], Description = "Other Water",Category=IngredientCategory.Liquid, PackageWeight = 28317, PackageCost = 0.0875}
            };
            modelBuilder.Entity<tblIngredient>().HasData(Ingredients);
        }

        private void CreateRecipeInstructions(ModelBuilder modelBuilder)
        {
            for (int i = 0; i < recipeInstruction.Length; i++)
                recipeInstruction[i] = Guid.NewGuid();
            modelBuilder.Entity<tblRecipeInstruction>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_tblRecipeInstruction_Id");
                entity.ToTable("tblRecipeInstruction");
                entity.Property(e => e.Id).ValueGeneratedNever();
                entity.Property(e => e.Instruction)
                    .IsRequired()
                    .HasMaxLength(500)
                    .IsUnicode(false);
            });
            List<tblRecipeInstruction> RecipeInstructions = new List<tblRecipeInstruction>
            {
                new tblRecipeInstruction {Id = recipeInstruction[0], RecipeId = recipeId[0], Instruction = "Mix flour and water."},
                new tblRecipeInstruction {Id = recipeInstruction[1], RecipeId = recipeId[0], Instruction = "Knead the dough."},
                new tblRecipeInstruction {Id = recipeInstruction[2], RecipeId = recipeId[1], Instruction = "Other."}
            };
            modelBuilder.Entity<tblRecipeInstruction>().HasData(RecipeInstructions);
        }
        private void CreateRecipeIngredients(ModelBuilder modelBuilder)
        {
            for (int i = 0; i < recipeIngredientId.Length; i++)
                recipeIngredientId[i] = Guid.NewGuid();
            modelBuilder.Entity<tblRecipeIngredient>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_tblRecipeIngredient_Id");
                entity.ToTable("tblRecipeIngredient");
                entity.Property(e => e.Id).ValueGeneratedNever();
            });
            List<tblRecipeIngredient> RecipeIngredients = new List<tblRecipeIngredient>
            {
                new tblRecipeIngredient {Id = recipeIngredientId[0], RecipeId = recipeId[0], IngredientId = ingredientId[0], BaseWeight = 500.0,BakersPercentage=.25},
                new tblRecipeIngredient {Id = recipeIngredientId[1], RecipeId = recipeId[0], IngredientId = ingredientId[1], BaseWeight = 300.0,BakersPercentage=.025}
            };
            modelBuilder.Entity<tblRecipeIngredient>().HasData(RecipeIngredients);
        }
        private void CreateTags(ModelBuilder modelBuilder)
        {
            for (int i = 0; i < tagId.Length; i++)
                tagId[i] = Guid.NewGuid();
            modelBuilder.Entity<tblTag>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_tblTag_Id");
                entity.ToTable("tblTag");
                entity.Property(e => e.Id).ValueGeneratedNever();
                entity.Property(e => e.Description)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false);
            });
            List<tblTag> Tags = new List<tblTag>
            {
                new tblTag {Id = tagId[0], Description = "Sourdough"},
                new tblTag {Id = tagId[1], Description = "Other"}
            };
            
            modelBuilder.Entity<tblTag>().HasData(Tags);
        }
        private void CreateRecipeTags(ModelBuilder modelBuilder)
        {
            for (int i = 0; i < recipeTagId.Length; i++)
                recipeTagId[i] = Guid.NewGuid();
            modelBuilder.Entity<tblRecipeTag>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("PK_tblRecipeTag_Id");
                entity.ToTable("tblRecipeTag");
                entity.Property(e => e.Id).ValueGeneratedNever();
            });
            List<tblRecipeTag> RecipeTags = new List<tblRecipeTag>
            {
                new tblRecipeTag {Id = recipeTagId[0], RecipeId = recipeId[0], TagId = tagId[0]},
                new tblRecipeTag {Id = recipeTagId[1], RecipeId = recipeId[1], TagId = tagId[1]}
            };
            
            modelBuilder.Entity<tblRecipeTag>().HasData(RecipeTags);
        }
    }
}

