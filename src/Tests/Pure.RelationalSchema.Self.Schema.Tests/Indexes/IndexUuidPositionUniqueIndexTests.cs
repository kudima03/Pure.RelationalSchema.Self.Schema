using Pure.RelationalSchema.Abstractions.Index;
using Pure.RelationalSchema.HashCodes;
using Pure.RelationalSchema.Self.Schema.Columns;
using Pure.RelationalSchema.Self.Schema.Indexes;

namespace Pure.RelationalSchema.Self.Schema.Tests.Indexes;

public sealed record IndexUuidPositionUniqueIndexTests
{
    [Fact]
    public void IsUniqueIsTrue()
    {
        IIndex index = new IndexUuidPositionUniqueIndex();

        Assert.True(index.IsUnique.BoolValue);
    }

    [Fact]
    public void ColumnsContainsReferenceToIndexColumn()
    {
        IIndex index = new IndexUuidPositionUniqueIndex();

        Assert.Contains(
            index.Columns,
            c =>
                new ColumnHash(c).SequenceEqual(
                    new ColumnHash(new ReferenceToIndexColumn())
                )
        );
    }

    [Fact]
    public void ColumnsContainsPositionColumn()
    {
        IIndex index = new IndexUuidPositionUniqueIndex();

        Assert.Contains(
            index.Columns,
            c => new ColumnHash(c).SequenceEqual(new ColumnHash(new PositionColumn()))
        );
    }

    [Fact]
    public void ColumnsAreIndexUuidThenPosition()
    {
        IIndex index = new IndexUuidPositionUniqueIndex();

        Assert.Equal(
            ["index_uuid", "position"],
            index.Columns.Select(c => c.Name.TextValue)
        );
    }
}
