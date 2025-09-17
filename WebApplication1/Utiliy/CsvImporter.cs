namespace SpreeXp.API.Utiliy
{
    using CsvHelper;
    using CsvHelper.Configuration;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore.Metadata;
    using SpreeXp.API.Data;
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Reflection;
    using System.Threading.Tasks;

    public class CsvImporter
    {
        private readonly SpreeXpDbContext _context;

        public CsvImporter(SpreeXpDbContext context)
        {
            _context = context;
        }

        public async Task ImportCsvAsync(string filePath, string tableName, IEnumerable<string> columnNames)
        {
            // Validate input
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
            {
                throw new ArgumentException("Invalid file path.");
            }

            if (string.IsNullOrWhiteSpace(tableName))
            {
                throw new ArgumentException("Table name cannot be empty.");
            }

            if (columnNames == null || !columnNames.Any())
            {
                throw new ArgumentException("Column names cannot be empty.");
            }

            // Read CSV file
            var records = new List<Dictionary<string, string>>();
            using (var reader = new StreamReader(filePath))
            using (var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)))
            {
                var csvRecords = csv.GetRecords<dynamic>().ToList();

                foreach (var record in csvRecords)
                {
                    var recordDict = new Dictionary<string, string>();
                    var recordExpando = record as IDictionary<string, object>;
                    if (recordExpando != null)
                    {
                        foreach (var kvp in recordExpando)
                        {
                            recordDict[kvp.Key] = kvp.Value?.ToString();
                        }
                    }
                    records.Add(recordDict);
                }
            }

            // Map CSV data to database table
            foreach (var record in records)
            {
                var entity = CreateEntity(tableName, columnNames, record);
                if (entity != null)
                {
                    _context.Add(entity);
                }
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {

            }
        }
        /*
        private object CreateEntity(string tableName, IEnumerable<string> columnNames, IDictionary<string, string> record)
        {
            var entityType = _context.Model.FindEntityType(tableName);
            if (entityType == null) return null;

            var entity = Activator.CreateInstance(entityType.ClrType);
            var properties = entityType.GetProperties().ToDictionary(p => p.Name, p => p);

            foreach (var columnName in columnNames)
            {
                if (properties.TryGetValue(columnName, out var property))
                {
                    if (record.TryGetValue(columnName, out var value))
                    {
                        var convertedValue = Convert.ChangeType(value, property.ClrType);
                        var propertyInfo = entityType.ClrType.GetProperty(property.Name);
                        if (propertyInfo != null)
                        {
                            propertyInfo.SetValue(entity, convertedValue);
                        }
                    }
                }
            }

            return entity;
        }*/

        private object CreateEntity(string tableName, IEnumerable<string> columnNames, IDictionary<string, string> record)
        {
            // Find entity type by table name
            IEntityType entityType = null;

            foreach (var type in _context.Model.GetEntityTypes())
            {
                if (string.Equals(type.GetTableName(), tableName, StringComparison.OrdinalIgnoreCase))
                {
                    entityType = type;
                    break;
                }
            }

            if (entityType == null) return null;

            var entity = Activator.CreateInstance(entityType.ClrType);

            // Case-insensitive dictionary for properties
            //var properties = entityType.GetProperties().ToDictionary(p => p.Name.ToLowerInvariant(), p => p);
            var properties = entityType.GetProperties()
                .ToDictionary(p => p.Name, p => p);

            //foreach (var columnName in columnNames.Select(name => name.ToLowerInvariant()))
            foreach (var columnName in columnNames.Select(name => name))
            {
                if (properties.TryGetValue(columnName, out var property))
                {
                    if (record.TryGetValue(columnName, out var value))
                    {
                        var convertedValue = Convert.ChangeType(value, property.ClrType);
                        var propertyInfo = entityType.ClrType.GetProperty(property.Name);
                        if (propertyInfo != null)
                        {
                            propertyInfo.SetValue(entity, convertedValue);
                        }
                    }
                }
            }

            return entity;
        }
    }


}
