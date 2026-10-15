using JAF.ProofingBox.Domain;
using JAF.ProofingBox.PL.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Security.Cryptography;
namespace JAF.ProofingBox.PL.Data
{
    public class ProofingBoxEntities : IdentityDbContext<ApplicationUser>
    {
        Guid[] recipeId = new Guid[2];
        Guid[] ingredientId = new Guid[2];
        Guid[] recipeIngredientId = new Guid[2];
        Guid[] recipeInstruction = new Guid[3];
        Guid[] tagId = new Guid[2];
        Guid[] recipeTagId = new Guid[2];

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

            CreateRecipes(modelBuilder);
            CreateIngredients(modelBuilder);
            CreateRecipeInstructions(modelBuilder);
            CreateRecipeIngredients(modelBuilder);
            CreateTags(modelBuilder);
            CreateRecipeTags(modelBuilder);
            CreateDefaultUser(modelBuilder);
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
        private void CreateDefaultUser(ModelBuilder modelBuilder)
        {
            var hasher = new PasswordHasher<ApplicationUser>();

            // 1. Create the user object with a hardcoded string ID
            var demoUser = new ApplicationUser
            {
                Id = "a1b2c3d4-e5f6-7890-1234-56789abcdef0",
                UserName = "baker@proofingbox.com",
                NormalizedUserName = "BAKER@PROOFINGBOX.COM", // Identity requires normalized fields
                Email = "baker@proofingbox.com",
                NormalizedEmail = "BAKER@PROOFINGBOX.COM",
                EmailConfirmed = true,
                FirstName = "Demo",
                LastName = "User"
            };

            // 2. Hash the password
            demoUser.PasswordHash = hasher.HashPassword(demoUser, "Sourdough123!");

            // 3. Seed it to the database
            modelBuilder.Entity<ApplicationUser>().HasData(demoUser);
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

