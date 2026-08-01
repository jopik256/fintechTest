using Microsoft.EntityFrameworkCore;
using fintechTest.Models.Entities;

namespace fintechTest.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Operation> Operations { get; set; }
        public DbSet<Event> Events { get; set; }

        public async Task EnsureTablesCreatedAsync()
        {
            await Database.ExecuteSqlRawAsync(@"
                CREATE TABLE IF NOT EXISTS Operations (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    OperationId TEXT NOT NULL UNIQUE,
                    Amount TEXT NOT NULL,
                    Currency TEXT NOT NULL DEFAULT 'RUB',
                    Description TEXT NOT NULL,
                    Status TEXT NOT NULL DEFAULT 'CREATED',
                    ProviderPaymentId TEXT NULL,
                    UpdatedAt TEXT NULL,
                    CreatedAt TEXT NULL
                );
            ");

            await Database.ExecuteSqlRawAsync(@"
                CREATE TABLE IF NOT EXISTS Events (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    OperationIdFK INTEGER NOT NULL,
                    Type TEXT NOT NULL,
                    FromStatus TEXT NULL,
                    ToStatus TEXT NOT NULL,
                    Message TEXT NOT NULL,
                    OccurredAt TEXT NOT NULL,
                    FOREIGN KEY (OperationIdFK) REFERENCES Operations(Id) ON DELETE CASCADE
                );
            ");

            // Индексы
            await Database.ExecuteSqlRawAsync(@"
                CREATE INDEX IF NOT EXISTS IX_Operations_Status ON Operations(Status);
                CREATE INDEX IF NOT EXISTS IX_Operations_OperationId ON Operations(OperationId);
            ");
        }
    }
}
