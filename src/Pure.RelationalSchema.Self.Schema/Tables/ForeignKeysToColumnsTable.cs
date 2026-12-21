using Pure.Primitives.Abstractions.String;
using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.Abstractions.Index;
using Pure.RelationalSchema.Abstractions.Table;
using Pure.RelationalSchema.Self.Schema.Columns;
using Pure.RelationalSchema.Self.Schema.Indexes;
using String = Pure.Primitives.String.String;

namespace Pure.RelationalSchema.Self.Schema.Tables;

public sealed record ForeignKeysToColumnsTable : ITable
{
    public IString Name => new String("foreign_keys_to_columns");

    public IEnumerable<IColumn> Columns =>
        [
            new ReferenceToForeignKeyColumn(),
            new PositionColumn(),
            new ReferencingColumnColumn(),
            new ReferencedColumnColumn(),
        ];

    public IEnumerable<IIndex> Indexes => [new ForeignKeyUuidPositionUniqueIndex()];
}
