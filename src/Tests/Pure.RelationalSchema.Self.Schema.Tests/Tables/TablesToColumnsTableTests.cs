using Pure.RelationalSchema.Abstractions.Table;
using Pure.RelationalSchema.HashCodes;
using Pure.RelationalSchema.Self.Schema.Columns;
using Pure.RelationalSchema.Self.Schema.Indexes;
using Pure.RelationalSchema.Self.Schema.Tables;

namespace Pure.RelationalSchema.Self.Schema.Tests.Tables;

public sealed record TablesToColumnsTableTests
{
    [Fact]
    public void NameIsTablesToColumns()
    {
        ITable table = new TablesToColumnsTable();

        Assert.Equal("tables_to_columns", table.Name.TextValue);
    }

    [Fact]
    public void ColumnsContainsReferenceToColumnColumn()
    {
        ITable table = new TablesToColumnsTable();

        Assert.Contains(
            table.Columns,
            c =>
                new ColumnHash(c).SequenceEqual(
                    new ColumnHash(new ReferenceToColumnColumn())
                )
        );
    }

    [Fact]
    public void ColumnsContainsReferenceToTableColumn()
    {
        ITable table = new TablesToColumnsTable();

        Assert.Contains(
            table.Columns,
            c =>
                new ColumnHash(c).SequenceEqual(
                    new ColumnHash(new ReferenceToTableColumn())
                )
        );
    }

    [Fact]
    public void ColumnsContainsPositionColumn()
    {
        ITable table = new TablesToColumnsTable();

        Assert.Contains(
            table.Columns,
            c => new ColumnHash(c).SequenceEqual(new ColumnHash(new PositionColumn()))
        );
    }

    [Fact]
    public void ColumnsCountIs3()
    {
        ITable table = new TablesToColumnsTable();

        Assert.Equal(3, table.Columns.Count());
    }

    [Fact]
    public void IndexesContainsTableUuidPositionUniqueIndex()
    {
        ITable table = new TablesToColumnsTable();

        Assert.Contains(
            table.Indexes,
            i =>
                new IndexHash(i).SequenceEqual(
                    new IndexHash(new TableUuidPositionUniqueIndex())
                )
        );
    }

    [Fact]
    public void IndexesCountIs1()
    {
        ITable table = new TablesToColumnsTable();

        _ = Assert.Single(table.Indexes);
    }
}
