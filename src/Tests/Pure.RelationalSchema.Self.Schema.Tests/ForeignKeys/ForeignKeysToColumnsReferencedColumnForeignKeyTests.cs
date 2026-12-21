using Pure.RelationalSchema.Abstractions.ForeignKey;
using Pure.RelationalSchema.HashCodes;
using Pure.RelationalSchema.Self.Schema.Columns;
using Pure.RelationalSchema.Self.Schema.ForeignKeys;
using Pure.RelationalSchema.Self.Schema.Tables;

namespace Pure.RelationalSchema.Self.Schema.Tests.ForeignKeys;

public sealed record ForeignKeysToColumnsReferencedColumnForeignKeyTests
{
    [Fact]
    public void ReferencingTableIsForeignKeysToColumnsTable()
    {
        IForeignKey fk = new ForeignKeysToColumnsReferencedColumnForeignKey();

        Assert.True(
            new TableHash(fk.ReferencingTable).SequenceEqual(
                new TableHash(new ForeignKeysToColumnsTable())
            )
        );
    }

    [Fact]
    public void ReferencedTableIsColumnsTable()
    {
        IForeignKey fk = new ForeignKeysToColumnsReferencedColumnForeignKey();

        Assert.True(
            new TableHash(fk.ReferencedTable).SequenceEqual(
                new TableHash(new ColumnsTable())
            )
        );
    }

    [Fact]
    public void ReferencingColumnsContainsReferencedColumnColumn()
    {
        IForeignKey fk = new ForeignKeysToColumnsReferencedColumnForeignKey();

        Assert.Contains(
            fk.ReferencingColumns,
            c =>
                new ColumnHash(c).SequenceEqual(
                    new ColumnHash(new ReferencedColumnColumn())
                )
        );
    }

    [Fact]
    public void ReferencingColumnsCountIs1()
    {
        IForeignKey fk = new ForeignKeysToColumnsReferencedColumnForeignKey();

        _ = Assert.Single(fk.ReferencingColumns);
    }

    [Fact]
    public void ReferencedColumnsContainsUuidColumn()
    {
        IForeignKey fk = new ForeignKeysToColumnsReferencedColumnForeignKey();

        Assert.Contains(
            fk.ReferencedColumns,
            c => new ColumnHash(c).SequenceEqual(new ColumnHash(new UuidColumn()))
        );
    }

    [Fact]
    public void ReferencedColumnsCountIs1()
    {
        IForeignKey fk = new ForeignKeysToColumnsReferencedColumnForeignKey();

        _ = Assert.Single(fk.ReferencedColumns);
    }
}
