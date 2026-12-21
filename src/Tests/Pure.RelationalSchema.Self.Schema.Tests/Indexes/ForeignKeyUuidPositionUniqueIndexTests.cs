using Pure.RelationalSchema.Abstractions.Index;
using Pure.RelationalSchema.HashCodes;
using Pure.RelationalSchema.Self.Schema.Columns;
using Pure.RelationalSchema.Self.Schema.Indexes;

namespace Pure.RelationalSchema.Self.Schema.Tests.Indexes;

public sealed record ForeignKeyUuidPositionUniqueIndexTests
{
    [Fact]
    public void IsUniqueIsTrue()
    {
        IIndex index = new ForeignKeyUuidPositionUniqueIndex();

        Assert.True(index.IsUnique.BoolValue);
    }

    [Fact]
    public void ColumnsContainsReferenceToForeignKeyColumn()
    {
        IIndex index = new ForeignKeyUuidPositionUniqueIndex();

        Assert.Contains(
            index.Columns,
            c =>
                new ColumnHash(c).SequenceEqual(
                    new ColumnHash(new ReferenceToForeignKeyColumn())
                )
        );
    }

    [Fact]
    public void ColumnsContainsPositionColumn()
    {
        IIndex index = new ForeignKeyUuidPositionUniqueIndex();

        Assert.Contains(
            index.Columns,
            c => new ColumnHash(c).SequenceEqual(new ColumnHash(new PositionColumn()))
        );
    }

    [Fact]
    public void ColumnsAreForeignKeyUuidThenPosition()
    {
        IIndex index = new ForeignKeyUuidPositionUniqueIndex();

        Assert.Equal(
            ["foreign_key_uuid", "position"],
            index.Columns.Select(c => c.Name.TextValue)
        );
    }
}
