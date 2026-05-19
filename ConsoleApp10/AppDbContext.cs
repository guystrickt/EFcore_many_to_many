using EfCoreExample.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace EfCoreExample.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<ContactTag> ContactTags { get; set; }

        public string DbPath { get; }

        public AppDbContext()
        {
            var folder = Environment.CurrentDirectory;
            DbPath = $"Data Source={Path.Join(folder, "app.db")}";
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite(DbPath);
            optionsBuilder.LogTo(Console.WriteLine, LogLevel.Information);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ContactTag>(entity =>
            {
                entity.HasKey(ct => new { ct.ContactId, ct.TagId });

                entity.HasOne(ct => ct.Contact)
                      .WithMany(c => c.ContactTags)
                      .HasForeignKey(ct => ct.ContactId)
                      .OnDelete(DeleteBehavior.Cascade); 

                entity.HasOne(ct => ct.Tag)
                      .WithMany(t => t.ContactTags)
                      .HasForeignKey(ct => ct.TagId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Department>().HasData(
                new Department { Id = 1, Name = "IT" },
                new Department { Id = 2, Name = "HR" }
            );

            modelBuilder.Entity<Contact>().HasData(
                new Contact { Id = 1, FullName = "Иван Иванов", Email = "ivan.ivanov@example.com", DepartmentId = 1 },
                new Contact { Id = 2, FullName = "Петр Петров", Email = "petr.petrov@example.com", DepartmentId = 1 },
                new Contact { Id = 3, FullName = "Мария Сидорова", Email = "maria.sidorova@example.com", DepartmentId = 2 }
            );
        }
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Tags",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 80, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tags", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ContactTags",
                columns: table => new
                {
                    ContactId = table.Column<int>(type: "INTEGER", nullable: false),
                    TagId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ContactTags", x => new { x.ContactId, x.TagId });
                    table.ForeignKey(
                        name: "FK_ContactTags_Contacts_ContactId",
                        column: x => x.ContactId,
                        principalTable: "Contacts",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ContactTags_Tags_TagId",
                        column: x => x.TagId,
                        principalTable: "Tags",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.AddColumn<int>(
                name: "ContactId1",
                table: "Departments",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Departments_ContactId1",
                table: "Departments",
                column: "ContactId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Departments_Contacts_ContactId1",
                table: "Departments",
                column: "ContactId1",
                principalTable: "Contacts",
                principalColumn: "Id");
        }

    }
}
