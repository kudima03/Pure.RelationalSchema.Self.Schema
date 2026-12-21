using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.ColumnType;
using Pure.RelationalSchema.HashCodes;
using Pure.RelationalSchema.Self.Schema.Columns;

namespace Pure.RelationalSchema.Self.Schema.Tests.Columns;

public sealed record PositionColumnTests
{
    [Fact]
    public void NameIsPosition()
    {
        IColumn column = new PositionColumn();

        Assert.Equal("position", column.Name.TextValue);
    }

    [Fact]
    public void TypeIsIntColumnType()
    {
        IColumn column = new PositionColumn();

        Assert.True(
            new ColumnTypeHash(column.Type).SequenceEqual(
                new ColumnTypeHash(new IntColumnType())
            )
        );
    }
}
