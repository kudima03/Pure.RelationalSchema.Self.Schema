using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.Abstractions.ForeignKey;
using Pure.RelationalSchema.Abstractions.Table;
using Pure.RelationalSchema.Self.Schema.Columns;
using Pure.RelationalSchema.Self.Schema.Tables;

namespace Pure.RelationalSchema.Self.Schema.ForeignKeys;

public sealed record ForeignKeysToColumnsReferencingColumnForeignKey : IForeignKey
{
    public ITable ReferencingTable => new ForeignKeysToColumnsTable();

    public IEnumerable<IColumn> ReferencingColumns => [new ReferencingColumnColumn()];

    public ITable ReferencedTable => new ColumnsTable();

    public IEnumerable<IColumn> ReferencedColumns => [new UuidColumn()];
}
