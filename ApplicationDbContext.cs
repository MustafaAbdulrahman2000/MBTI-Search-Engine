using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MBTI_Search_Engine.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;

namespace MBTI_Search_Engine
{
    public class ApplicationDbContext: DbContext
    {
        public DbSet<CharacterFictionalEntity> fictionalCharacters { get; set; } = null!;
        public DbSet<CharacterRealEntity> realCharacters { get; set; } = null!;
        public DbSet<QuestionEntity> questions { get; set; } = null!;
        public DbSet<TestEntity> tests { get; set; } = null!;
        public DbSet<TestQuestionsEntity> testQuestions { get; set; } = null!;
        public DbSet<TypeCategoryEntity> typeCategories { get; set; } = null!;
        public DbSet<TypeComparisonDetailsEntity> typeComparisonDetails { get; set; } = null!;
        public DbSet<TypeComparisonEntity> typeComparisons { get; set; } = null!;
        public DbSet<TypeDetailsEntity> typeDetails { get; set; } = null!;
        public DbSet<TypeEntity> types { get; set; } = null!;
        public DbSet<TypeMatcherEntity> typeMatchers { get; set; } = null!;
        public DbSet<UserAccountEntity> userAccounts { get; set; } = null!;
        public DbSet<UserRatioEntity> userRatios { get; set; } = null!;
        public DbSet<UserProfileEntity> userProfiles { get; set; } = null!;

        public ApplicationDbContext()
        {
            this.Database.SetCommandTimeout(1000);
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);

            var ConnectionString = @"Data Source=DESKTOP-5Q8NS4L\SQLEXPRESS;Initial Catalog=MBTI_Search_Engine_Database;Integrated Security=True";
            
            optionsBuilder.UseSqlServer(ConnectionString);
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(TypeEntityTypeConfiguration).Assembly);
        }

    }
}
