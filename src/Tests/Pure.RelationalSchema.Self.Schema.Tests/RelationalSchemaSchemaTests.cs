using Pure.RelationalSchema.Abstractions.Schema;
using Pure.RelationalSchema.HashCodes;
using Pure.RelationalSchema.Self.Schema.ForeignKeys;
using Pure.RelationalSchema.Self.Schema.Tables;
using Pure.RelationalSchema.Storage.PostgreSQL.Creation;

namespace Pure.RelationalSchema.Self.Schema.Tests;

public sealed record RelationalSchemaSchemaTests : IClassFixture<DatabaseFixture>
{
    private readonly DatabaseFixture _fixture;

    public RelationalSchemaSchemaTests(DatabaseFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public void NameIsSchemas()
    {
        ISchema schema = new RelationalSchemaSchema();

        Assert.Equal("schemas", schema.Name.TextValue);
    }

    [Fact]
    public void TablesContains12Tables()
    {
        ISchema schema = new RelationalSchemaSchema();

        Assert.Equal(12, schema.Tables.Count());
    }

    [Fact]
    public void ForeignKeysContains16ForeignKeys()
    {
        ISchema schema = new RelationalSchemaSchema();

        Assert.Equal(16, schema.ForeignKeys.Count());
    }

    [Fact]
    public void TablesContainsColumnTypesTable()
    {
        ISchema schema = new RelationalSchemaSchema();

        Assert.Contains(
            schema.Tables,
            t => new TableHash(t).SequenceEqual(new TableHash(new ColumnTypesTable()))
        );
    }

    [Fact]
    public void TablesContainsColumnsTable()
    {
        ISchema schema = new RelationalSchemaSchema();

        Assert.Contains(
            schema.Tables,
            t => new TableHash(t).SequenceEqual(new TableHash(new ColumnsTable()))
        );
    }

    [Fact]
    public void TablesContainsIndexesTable()
    {
        ISchema schema = new RelationalSchemaSchema();

        Assert.Contains(
            schema.Tables,
            t => new TableHash(t).SequenceEqual(new TableHash(new IndexesTable()))
        );
    }

    [Fact]
    public void TablesContainsTablesTable()
    {
        ISchema schema = new RelationalSchemaSchema();

        Assert.Contains(
            schema.Tables,
            t => new TableHash(t).SequenceEqual(new TableHash(new TablesTable()))
        );
    }

    [Fact]
    public void TablesContainsForeignKeysTable()
    {
        ISchema schema = new RelationalSchemaSchema();

        Assert.Contains(
            schema.Tables,
            t => new TableHash(t).SequenceEqual(new TableHash(new ForeignKeysTable()))
        );
    }

    [Fact]
    public void TablesContainsSchemasTable()
    {
        ISchema schema = new RelationalSchemaSchema();

        Assert.Contains(
            schema.Tables,
            t => new TableHash(t).SequenceEqual(new TableHash(new SchemasTable()))
        );
    }

    [Fact]
    public void TablesContainsTablesToColumnsTable()
    {
        ISchema schema = new RelationalSchemaSchema();

        Assert.Contains(
            schema.Tables,
            t => new TableHash(t).SequenceEqual(new TableHash(new TablesToColumnsTable()))
        );
    }

    [Fact]
    public void TablesContainsTablesToIndexesTable()
    {
        ISchema schema = new RelationalSchemaSchema();

        Assert.Contains(
            schema.Tables,
            t => new TableHash(t).SequenceEqual(new TableHash(new TablesToIndexesTable()))
        );
    }

    [Fact]
    public void TablesContainsIndexesToColumnsTable()
    {
        ISchema schema = new RelationalSchemaSchema();

        Assert.Contains(
            schema.Tables,
            t =>
                new TableHash(t).SequenceEqual(new TableHash(new IndexesToColumnsTable()))
        );
    }

    [Fact]
    public void TablesContainsSchemasToTablesTable()
    {
        ISchema schema = new RelationalSchemaSchema();

        Assert.Contains(
            schema.Tables,
            t => new TableHash(t).SequenceEqual(new TableHash(new SchemasToTablesTable()))
        );
    }

    [Fact]
    public void TablesContainsSchemasToForeignKeysTable()
    {
        ISchema schema = new RelationalSchemaSchema();

        Assert.Contains(
            schema.Tables,
            t =>
                new TableHash(t).SequenceEqual(
                    new TableHash(new SchemasToForeignKeysTable())
                )
        );
    }

    [Fact]
    public void ForeignKeysContainsColumnsColumnTypesForeignKey()
    {
        ISchema schema = new RelationalSchemaSchema();

        Assert.Contains(
            schema.ForeignKeys,
            fk =>
                new ForeignKeyHash(fk).SequenceEqual(
                    new ForeignKeyHash(new ColumnsColumnTypesForeignKey())
                )
        );
    }

    [Fact]
    public void ForeignKeysContainsTablesToColumnsTableForeignKey()
    {
        ISchema schema = new RelationalSchemaSchema();

        Assert.Contains(
            schema.ForeignKeys,
            fk =>
                new ForeignKeyHash(fk).SequenceEqual(
                    new ForeignKeyHash(new TablesToColumnsTableForeignKey())
                )
        );
    }

    [Fact]
    public void ForeignKeysContainsTablesToColumnsColumnForeignKey()
    {
        ISchema schema = new RelationalSchemaSchema();

        Assert.Contains(
            schema.ForeignKeys,
            fk =>
                new ForeignKeyHash(fk).SequenceEqual(
                    new ForeignKeyHash(new TablesToColumnsColumnForeignKey())
                )
        );
    }

    [Fact]
    public void ForeignKeysContainsTablesToIndexesTableForeignKey()
    {
        ISchema schema = new RelationalSchemaSchema();

        Assert.Contains(
            schema.ForeignKeys,
            fk =>
                new ForeignKeyHash(fk).SequenceEqual(
                    new ForeignKeyHash(new TablesToIndexesTableForeignKey())
                )
        );
    }

    [Fact]
    public void ForeignKeysContainsTablesToIndexesIndexesForeignKey()
    {
        ISchema schema = new RelationalSchemaSchema();

        Assert.Contains(
            schema.ForeignKeys,
            fk =>
                new ForeignKeyHash(fk).SequenceEqual(
                    new ForeignKeyHash(new TablesToIndexesIndexesForeignKey())
                )
        );
    }

    [Fact]
    public void ForeignKeysContainsIndexesToColumnsIndexForeignKey()
    {
        ISchema schema = new RelationalSchemaSchema();

        Assert.Contains(
            schema.ForeignKeys,
            fk =>
                new ForeignKeyHash(fk).SequenceEqual(
                    new ForeignKeyHash(new IndexesToColumnsIndexForeignKey())
                )
        );
    }

    [Fact]
    public void ForeignKeysContainsIndexesToColumnsColumnForeignKey()
    {
        ISchema schema = new RelationalSchemaSchema();

        Assert.Contains(
            schema.ForeignKeys,
            fk =>
                new ForeignKeyHash(fk).SequenceEqual(
                    new ForeignKeyHash(new IndexesToColumnsColumnForeignKey())
                )
        );
    }

    [Fact]
    public void ForeignKeysContainsForeignKeysReferencingTableForeignKey()
    {
        ISchema schema = new RelationalSchemaSchema();

        Assert.Contains(
            schema.ForeignKeys,
            fk =>
                new ForeignKeyHash(fk).SequenceEqual(
                    new ForeignKeyHash(new ForeignKeysReferencingTableForeignKey())
                )
        );
    }

    [Fact]
    public void ForeignKeysContainsForeignKeysReferencedTableForeignKey()
    {
        ISchema schema = new RelationalSchemaSchema();

        Assert.Contains(
            schema.ForeignKeys,
            fk =>
                new ForeignKeyHash(fk).SequenceEqual(
                    new ForeignKeyHash(new ForeignKeysReferencedTableForeignKey())
                )
        );
    }

    [Fact]
    public void ForeignKeysContainsSchemasToTablesTableForeignKey()
    {
        ISchema schema = new RelationalSchemaSchema();

        Assert.Contains(
            schema.ForeignKeys,
            fk =>
                new ForeignKeyHash(fk).SequenceEqual(
                    new ForeignKeyHash(new SchemasToTablesTableForeignKey())
                )
        );
    }

    [Fact]
    public void ForeignKeysContainsSchemasToTablesSchemaForeignKey()
    {
        ISchema schema = new RelationalSchemaSchema();

        Assert.Contains(
            schema.ForeignKeys,
            fk =>
                new ForeignKeyHash(fk).SequenceEqual(
                    new ForeignKeyHash(new SchemasToTablesSchemaForeignKey())
                )
        );
    }

    [Fact]
    public void ForeignKeysContainsSchemasToForeignKeysForeignKeyForeignKey()
    {
        ISchema schema = new RelationalSchemaSchema();

        Assert.Contains(
            schema.ForeignKeys,
            fk =>
                new ForeignKeyHash(fk).SequenceEqual(
                    new ForeignKeyHash(new SchemasToForeignKeysForeignKeyForeignKey())
                )
        );
    }

    [Fact]
    public void ForeignKeysContainsSchemasToForeignKeysSchemaForeignKey()
    {
        ISchema schema = new RelationalSchemaSchema();

        Assert.Contains(
            schema.ForeignKeys,
            fk =>
                new ForeignKeyHash(fk).SequenceEqual(
                    new ForeignKeyHash(new SchemasToForeignKeysSchemaForeignKey())
                )
        );
    }

    [Fact]
    public void TablesContainsForeignKeysToColumnsTable()
    {
        ISchema schema = new RelationalSchemaSchema();

        Assert.Contains(
            schema.Tables,
            t =>
                new TableHash(t).SequenceEqual(
                    new TableHash(new ForeignKeysToColumnsTable())
                )
        );
    }

    [Fact]
    public void ForeignKeysContainsForeignKeysToColumnsForeignKeyForeignKey()
    {
        ISchema schema = new RelationalSchemaSchema();

        Assert.Contains(
            schema.ForeignKeys,
            fk =>
                new ForeignKeyHash(fk).SequenceEqual(
                    new ForeignKeyHash(new ForeignKeysToColumnsForeignKeyForeignKey())
                )
        );
    }

    [Fact]
    public void ForeignKeysContainsForeignKeysToColumnsReferencingColumnForeignKey()
    {
        ISchema schema = new RelationalSchemaSchema();

        Assert.Contains(
            schema.ForeignKeys,
            fk =>
                new ForeignKeyHash(fk).SequenceEqual(
                    new ForeignKeyHash(
                        new ForeignKeysToColumnsReferencingColumnForeignKey()
                    )
                )
        );
    }

    [Fact]
    public void ForeignKeysContainsForeignKeysToColumnsReferencedColumnForeignKey()
    {
        ISchema schema = new RelationalSchemaSchema();

        Assert.Contains(
            schema.ForeignKeys,
            fk =>
                new ForeignKeyHash(fk).SequenceEqual(
                    new ForeignKeyHash(
                        new ForeignKeysToColumnsReferencedColumnForeignKey()
                    )
                )
        );
    }

    [Fact]
    public void Migrate()
    {
        PostgreSqlCreatedSchema createdSchema = new PostgreSqlCreatedSchema(
            new RelationalSchemaSchema(),
            _fixture.Connection
        );
        _ = createdSchema.Name;
    }
}
