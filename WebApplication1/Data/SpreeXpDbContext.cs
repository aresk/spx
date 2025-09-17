
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using SpreeXp.API.Models.Domain;
using SpreeXp.API.Models.DTO;
using SpreeXp.API.Utiliy;
using System.Reflection.Emit;
using System.Xml;
using Task = SpreeXp.API.Models.Domain.Task;

namespace SpreeXp.API.Data
{
    //DBContect Class
    // Controller <---> DbContext <---> DB
    public class SpreeXpDbContext : DbContext
    {
        public SpreeXpDbContext(DbContextOptions<SpreeXpDbContext> dbContextOptions) : base(dbContextOptions)
        {

        }

        //MAPPING
        public DbSet<Class> Class { get; set; }
        public DbSet<Person> Person { get; set; }
        public DbSet<PersonSchool> PersonSchool { get; set; }
        public DbSet<PersonType> PersonType { get; set; }
        public DbSet<School> School { get; set; }
        public DbSet<Unit> Unit { get; set; }
        public DbSet<ClassPerson> ClassPerson { get; set; }
        public DbSet<StudentUnit> StudentUnit { get; set; }
        public DbSet<ClassUnit> ClassUnit { get; set; }
        public DbSet<SpreeXp.API.Models.Domain.Task> Task { get; set; }
        public DbSet<UnitTask> UnitTask { get; set; }
        
        public DbSet<PersonItem> PersonItem { get; set; }
        public DbSet<StudentTask> StudentTask { get; set; }
        public DbSet<XpSizeDescription> XpSizeDescription { get; set; }
        public DbSet<PendingEmail> PendingEmail { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("public");
            modelBuilder.HasDefaultSchema("spx");

            //THIS WORKS WITH SINGLE WORD making UnitController class mapped as unitcontroller to PG DB
            //make sure that Entity names are lowercase
            foreach (var entity in modelBuilder.Model.GetEntityTypes())
            {
                // Convert table names to lowercase
                entity.SetTableName(entity.GetTableName().ToLowerInvariant());

                // Convert column names to lowercase
                foreach (var property in entity.GetProperties())
                {
                    property.SetColumnName(property.GetColumnName().ToLowerInvariant());
                }

                //set Id as identity PK
                var idProperty = entity.GetProperties()
                                        .FirstOrDefault(p => p.Name.Equals("Id", StringComparison.OrdinalIgnoreCase));

                if (idProperty != null)
                {
                    entity.SetPrimaryKey(idProperty);
                    idProperty.ValueGenerated = ValueGenerated.OnAdd; // Configure auto-generation for the primary key
                }
            }

            //ALTERNATIVE TO single word DB
            /*
             * 
            foreach (var entity in modelBuilder.Model.GetEntityTypes())
            {
                // Convert table names to snake_case
                entity.SetTableName(NamingConvention.ToSnakeCase(entity.GetTableName()));

                // Convert column names to snake_case
                foreach (var property in entity.GetProperties())
                {
                    property.SetColumnName(NamingConvention.ToSnakeCase(property.GetColumnName()));
                }

                // Set Id as identity PK
                var idProperty = entity.GetProperties()
                                       .FirstOrDefault(p => p.Name.Equals("Id", StringComparison.OrdinalIgnoreCase));

                if (idProperty != null)
                {
                    entity.SetPrimaryKey(idProperty);
                    idProperty.ValueGenerated = ValueGenerated.OnAdd; // Configure auto-generation for the primary key
                }
            }*/



            /*
            modelBuilder.Entity<MyEntity>()
            .HasKey(e => e.Id); // Configures the Id as the primary key

            modelBuilder.Entity<MyEntity>()
                .Property(e => e.Id)
                .ValueGeneratedOnAdd(); // Ensures Id is auto-generated
            */

            base.OnModelCreating(modelBuilder);

            //Generate the data for Person type
            var personTypeList = new List<PersonType>()
            {
                new PersonType()
                {
                    Id = 1,
                    Type = "Admin"
                },
                new PersonType()
                {
                    Id = 2,
                    Type = "Student"
                },
                new PersonType()
                {
                    Id = 3,
                    Type = "Teacher"
                }
            };

            // Seed difficulties to the database
            modelBuilder.Entity<PersonType>().HasData(personTypeList);
            //modelBuilder.Entity<Person>().HasData(personList);

            ///custom
            // Configure the unique index on SchoolId and PersonId
            modelBuilder.Entity<PersonSchool>()
                .HasIndex(ps => new { ps.SchoolId, ps.PersonId })
                .IsUnique()
                .HasDatabaseName("IX_personschool_schoolid_personid"); // Custom index name

            // Define relationships
            modelBuilder.Entity<PersonSchool>()
                .HasOne(ps => ps.School)
                .WithMany() // Assuming a school can have many person-school relationships
                .HasForeignKey(ps => ps.SchoolId);

            modelBuilder.Entity<PersonSchool>()
                .HasOne(ps => ps.Person)
                .WithMany() // Assuming a person can have many person-school relationships
                .HasForeignKey(ps => ps.PersonId);


            //unique person username
            /*modelBuilder.Entity<Person>()
                .HasIndex(p => p.Username)
                .HasDatabaseName("IX_person_username")
                .IsUnique();*/

            // Configure unique constraint for Username
            modelBuilder.Entity<Person>()
                .HasIndex(p => p.Username)
                .IsUnique();

         /*   modelBuilder.Entity<ItemInventory>()
           .Property(i => i.TagJson)
           .HasColumnType("jsonb"); // Configure TagJson as jsonb

            modelBuilder.Entity<ItemInventory>()
           .Property(i => i.DetailJson)
           .HasColumnType("jsonb"); // Configure TagJson as jsonb
         */
            /*
            modelBuilder.Entity<BattlePassItem>()
            .Property(i => i.DetailJson)
            .HasColumnType("jsonb"); // Configure TagJson as jsonb

            modelBuilder.Entity<PersonItem>()
            .Property(i => i.DetailJson)
            .HasColumnType("jsonb"); // Configure TagJson as jsonb

            modelBuilder.Entity<PersonItem>()
          .Property(i => i.DetailJson)
          .HasColumnType("jsonb"); // Configure TagJson as jsonb
            */

            //Decide on this table ToDo:
            modelBuilder.Entity<Unit>(entity =>
            {
                // Primary Key
                entity.HasKey(e => e.Id);

            });


            // Apply the custom converter to JObject properties
            /*modelBuilder.Entity<ItemInventory>()
                .Property(p => p.DetailJson)
                .HasConversion(new JObjectToJsonbConverter());

            modelBuilder.Entity<ItemInventory>()
                .Property(p => p.TagJson)
                .HasConversion(new JObjectToJsonbConverter());
            */

        } //on model creating

        /* protected override void Up(MigrationBuilder migrationBuilder)
         {
             migrationBuilder.EnsureSchema(
                 name: "my_schema");

             // Your entity tables configuration
             migrationBuilder.CreateTable(
                 name: "MyEntities",
                 schema: "my_schema",
                 columns: table => new
                 {
                     Id = table.Column<int>(type: "integer", nullable: false)
                         .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.SerialColumn),
                     Name = table.Column<string>(type: "text", nullable: true)
                 },
                 constraints: table =>
                 {
                     table.PrimaryKey("PK_MyEntities", x => x.Id);
                 });

             // Move the migrations history table to the public schema
             migrationBuilder.Sql("ALTER TABLE \"__EFMigrationsHistory\" SET SCHEMA public;");
         }
        */



        public static class NamingConvention
        {
            public static string ToSnakeCase(string pascalCase)
            {
                if (string.IsNullOrEmpty(pascalCase)) return pascalCase;

                var snakeCase = System.Text.RegularExpressions.Regex.Replace(
                    pascalCase,
                    "([a-z])([A-Z])",
                    "$1_$2").ToLower();

                return snakeCase;
            }
        }


    }
}
