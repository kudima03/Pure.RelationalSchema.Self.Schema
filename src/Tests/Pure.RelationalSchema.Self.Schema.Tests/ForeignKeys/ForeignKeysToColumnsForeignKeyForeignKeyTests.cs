using Pure.RelationalSchema.Abstractions.ForeignKey;
using Pure.RelationalSchema.HashCodes;
using Pure.RelationalSchema.Self.Schema.Columns;
using Pure.RelationalSchema.Self.Schema.ForeignKeys;
using Pure.RelationalSchema.Self.Schema.Tables;

namespace Pure.RelationalSchema.Self.Schema.Tests.ForeignKeys;

public sealed record ForeignKeysToColumnsForeignKeyForeignKeyTests
{
    [Fact]
    public void ReferencingTableIsForeignKeysToColumnsTable()
    {
        IForeignKey fk = new ForeignKeysToColumnsForeignKeyForeignKey();

        Assert.True(
            new TableHash(fk.ReferencingTable).SequenceEqual(
                new TableHash(new ForeignKeysToColumnsTable())
            )
        );
    }

    [Fact]
    public void ReferencedTableIsForeignKeysTable()
    {
        IForeignKey fk = new ForeignKeysToColumnsForeignKeyForeignKey();

        Assert.True(
            new TableHash(fk.ReferencedTable).SequenceEqual(
                new TableHash(new ForeignKeysTable())
            )
        );
    }

    [Fact]
    public void ReferencingColumnsContainsReferenceToForeignKeyColumn()
    {
        IForeignKey fk = new ForeignKeysToColumnsForeignKeyForeignKey();

        Assert.Contains(
            fk.ReferencingColumns,
            c =>
                new ColumnHash(c).SequenceEqual(
                    new ColumnHash(new ReferenceToForeignKeyColumn())
                )
        );
    }

    [Fact]
    public void ReferencingColumnsCountIs1()
    {
        IForeignKey fk = new ForeignKeysToColumnsForeignKeyForeignKey();

        _ = Assert.Single(fk.ReferencingColumns);
    }

    [Fact]
    public void ReferencedColumnsContainsUuidColumn()
    {
        IForeignKey fk = new ForeignKeysToColumnsForeignKeyForeignKey();

        Assert.Contains(
            fk.ReferencedColumns,
            c => new ColumnHash(c).SequenceEqual(new ColumnHash(new UuidColumn()))
        );
    }

    [Fact]
    public void ReferencedColumnsCountIs1()
    {
        IForeignKey fk = new ForeignKeysToColumnsForeignKeyForeignKey();

        _ = Assert.Single(fk.ReferencedColumns);
    }
}
