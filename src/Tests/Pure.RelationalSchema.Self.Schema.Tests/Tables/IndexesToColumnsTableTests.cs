using Pure.RelationalSchema.Abstractions.Table;
using Pure.RelationalSchema.HashCodes;
using Pure.RelationalSchema.Self.Schema.Columns;
using Pure.RelationalSchema.Self.Schema.Indexes;
using Pure.RelationalSchema.Self.Schema.Tables;

namespace Pure.RelationalSchema.Self.Schema.Tests.Tables;

public sealed record IndexesToColumnsTableTests
{
    [Fact]
    public void NameIsIndexesToColumns()
    {
        ITable table = new IndexesToColumnsTable();

        Assert.Equal("indexes_to_columns", table.Name.TextValue);
    }

    [Fact]
    public void ColumnsContainsReferenceToIndexColumn()
    {
        ITable table = new IndexesToColumnsTable();

        Assert.Contains(
            table.Columns,
            c =>
                new ColumnHash(c).SequenceEqual(
                    new ColumnHash(new ReferenceToIndexColumn())
                )
        );
    }

    [Fact]
    public void ColumnsContainsReferenceToColumnColumn()
    {
        ITable table = new IndexesToColumnsTable();

        Assert.Contains(
            table.Columns,
            c =>
                new ColumnHash(c).SequenceEqual(
                    new ColumnHash(new ReferenceToColumnColumn())
                )
        );
    }

    [Fact]
    public void ColumnsContainsPositionColumn()
    {
        ITable table = new IndexesToColumnsTable();

        Assert.Contains(
            table.Columns,
            c => new ColumnHash(c).SequenceEqual(new ColumnHash(new PositionColumn()))
        );
    }

    [Fact]
    public void ColumnsCountIs3()
    {
        ITable table = new IndexesToColumnsTable();

        Assert.Equal(3, table.Columns.Count());
    }

    [Fact]
    public void IndexesContainsIndexUuidPositionUniqueIndex()
    {
        ITable table = new IndexesToColumnsTable();

        Assert.Contains(
            table.Indexes,
            i =>
                new IndexHash(i).SequenceEqual(
                    new IndexHash(new IndexUuidPositionUniqueIndex())
                )
        );
    }

    [Fact]
    public void IndexesCountIs1()
    {
        ITable table = new IndexesToColumnsTable();

        _ = Assert.Single(table.Indexes);
    }
}
