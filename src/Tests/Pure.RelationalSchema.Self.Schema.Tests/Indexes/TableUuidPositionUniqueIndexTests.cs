using Pure.RelationalSchema.Abstractions.Index;
using Pure.RelationalSchema.HashCodes;
using Pure.RelationalSchema.Self.Schema.Columns;
using Pure.RelationalSchema.Self.Schema.Indexes;

namespace Pure.RelationalSchema.Self.Schema.Tests.Indexes;

public sealed record TableUuidPositionUniqueIndexTests
{
    [Fact]
    public void IsUniqueIsTrue()
    {
        IIndex index = new TableUuidPositionUniqueIndex();

        Assert.True(index.IsUnique.BoolValue);
    }

    [Fact]
    public void ColumnsContainsReferenceToTableColumn()
    {
        IIndex index = new TableUuidPositionUniqueIndex();

        Assert.Contains(
            index.Columns,
            c =>
                new ColumnHash(c).SequenceEqual(
                    new ColumnHash(new ReferenceToTableColumn())
                )
        );
    }

    [Fact]
    public void ColumnsContainsPositionColumn()
    {
        IIndex index = new TableUuidPositionUniqueIndex();

        Assert.Contains(
            index.Columns,
            c => new ColumnHash(c).SequenceEqual(new ColumnHash(new PositionColumn()))
        );
    }

    [Fact]
    public void ColumnsAreTableUuidThenPosition()
    {
        IIndex index = new TableUuidPositionUniqueIndex();

        Assert.Equal(
            ["table_uuid", "position"],
            index.Columns.Select(c => c.Name.TextValue)
        );
    }
}
