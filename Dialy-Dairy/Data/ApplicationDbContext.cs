using Dialy_Dairy.Models;
using Microsoft.EntityFrameworkCore;

namespace Dialy_Dairy.Data {
    public class ApplicationDbContext:DbContext {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options ) : base(options) {

        }
        public DbSet<DiaryEntry> DiaryEntries { get; set; }
       
        protected override void OnModelCreating(ModelBuilder modelBuilder) {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<DiaryEntry>().HasData(
                new DiaryEntry { 
                    Id = 1,
                    Title = "went hiking",
                    Content="learned new things",
                    CreatedOn=DateTime.Now 
                },
                new DiaryEntry { 
                    Id = 2,
                    Title = "Read a book",
                    Content = "Finished reading C# in Depth",
                    CreatedOn = DateTime.Now 
                },
                new DiaryEntry { 
                    Id = 3,
                    Title = "Cooked dinner",
                    Content = "Tried a new pasta recipe",
                    CreatedOn = DateTime.Now 
                },
                new DiaryEntry { Id = 4, 
                    Title = "Watched a movie",
                    Content = "Watched Inception and loved it",
                    CreatedOn = DateTime.Now 
                },
                new DiaryEntry { Id = 5,
                    Title = "Gym session",
                    Content = "Completed a 1-hour workout", 
                    CreatedOn = DateTime.Now 
                }
            );
        }
    }
}
