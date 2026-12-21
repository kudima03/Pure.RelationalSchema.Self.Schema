using Pure.RelationalSchema.Abstractions.Table;
using Pure.RelationalSchema.HashCodes;
using Pure.RelationalSchema.Self.Schema.Columns;
using Pure.RelationalSchema.Self.Schema.Indexes;
using Pure.RelationalSchema.Self.Schema.Tables;

namespace Pure.RelationalSchema.Self.Schema.Tests.Tables;

public sealed record ForeignKeysToColumnsTableTests
{
    [Fact]
    public void NameIsForeignKeysToColumns()
    {
        ITable table = new ForeignKeysToColumnsTable();

        Assert.Equal("foreign_keys_to_columns", table.Name.TextValue);
    }

    [Fact]
    public void ColumnsContainsReferenceToForeignKeyColumn()
    {
        ITable table = new ForeignKeysToColumnsTable();

        Assert.Contains(
            table.Columns,
            c =>
                new ColumnHash(c).SequenceEqual(
                    new ColumnHash(new ReferenceToForeignKeyColumn())
                )
        );
    }

    [Fact]
    public void ColumnsContainsPositionColumn()
    {
        ITable table = new ForeignKeysToColumnsTable();

        Assert.Contains(
            table.Columns,
            c => new ColumnHash(c).SequenceEqual(new ColumnHash(new PositionColumn()))
        );
    }

    [Fact]
    public void ColumnsContainsReferencingColumnColumn()
    {
        ITable table = new ForeignKeysToColumnsTable();

        Assert.Contains(
            table.Columns,
            c =>
                new ColumnHash(c).SequenceEqual(
                    new ColumnHash(new ReferencingColumnColumn())
                )
        );
    }

    [Fact]
    public void ColumnsContainsReferencedColumnColumn()
    {
        ITable table = new ForeignKeysToColumnsTable();

        Assert.Contains(
            table.Columns,
            c =>
                new ColumnHash(c).SequenceEqual(
                    new ColumnHash(new ReferencedColumnColumn())
                )
        );
    }

    [Fact]
    public void ColumnsCountIs4()
    {
        ITable table = new ForeignKeysToColumnsTable();

        Assert.Equal(4, table.Columns.Count());
    }

    [Fact]
    public void IndexesContainsForeignKeyUuidPositionUniqueIndex()
    {
        ITable table = new ForeignKeysToColumnsTable();

        Assert.Contains(
            table.Indexes,
            i =>
                new IndexHash(i).SequenceEqual(
                    new IndexHash(new ForeignKeyUuidPositionUniqueIndex())
                )
        );
    }

    [Fact]
    public void IndexesCountIs1()
    {
        ITable table = new ForeignKeysToColumnsTable();

        _ = Assert.Single(table.Indexes);
    }
}
