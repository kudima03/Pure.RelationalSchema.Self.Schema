using Pure.RelationalSchema.Abstractions.ForeignKey;
using Pure.RelationalSchema.HashCodes;
using Pure.RelationalSchema.Self.Schema.Columns;
using Pure.RelationalSchema.Self.Schema.ForeignKeys;
using Pure.RelationalSchema.Self.Schema.Tables;

namespace Pure.RelationalSchema.Self.Schema.Tests.ForeignKeys;

public sealed record ForeignKeysToColumnsReferencingColumnForeignKeyTests
{
    [Fact]
    public void ReferencingTableIsForeignKeysToColumnsTable()
    {
        IForeignKey fk = new ForeignKeysToColumnsReferencingColumnForeignKey();

        Assert.True(
            new TableHash(fk.ReferencingTable).SequenceEqual(
                new TableHash(new ForeignKeysToColumnsTable())
            )
        );
    }

    [Fact]
    public void ReferencedTableIsColumnsTable()
    {
        IForeignKey fk = new ForeignKeysToColumnsReferencingColumnForeignKey();

        Assert.True(
            new TableHash(fk.ReferencedTable).SequenceEqual(
                new TableHash(new ColumnsTable())
            )
        );
    }

    [Fact]
    public void ReferencingColumnsContainsReferencingColumnColumn()
    {
        IForeignKey fk = new ForeignKeysToColumnsReferencingColumnForeignKey();

        Assert.Contains(
            fk.ReferencingColumns,
            c =>
                new ColumnHash(c).SequenceEqual(
                    new ColumnHash(new ReferencingColumnColumn())
                )
        );
    }

    [Fact]
    public void ReferencingColumnsCountIs1()
    {
        IForeignKey fk = new ForeignKeysToColumnsReferencingColumnForeignKey();

        _ = Assert.Single(fk.ReferencingColumns);
    }

    [Fact]
    public void ReferencedColumnsContainsUuidColumn()
    {
        IForeignKey fk = new ForeignKeysToColumnsReferencingColumnForeignKey();

        Assert.Contains(
            fk.ReferencedColumns,
            c => new ColumnHash(c).SequenceEqual(new ColumnHash(new UuidColumn()))
        );
    }

    [Fact]
    public void ReferencedColumnsCountIs1()
    {
        IForeignKey fk = new ForeignKeysToColumnsReferencingColumnForeignKey();

        _ = Assert.Single(fk.ReferencedColumns);
    }
}
