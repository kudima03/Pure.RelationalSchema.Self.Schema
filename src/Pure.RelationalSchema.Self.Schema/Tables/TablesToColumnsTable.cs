using Pure.Primitives.Abstractions.String;
using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.Abstractions.Index;
using Pure.RelationalSchema.Abstractions.Table;
using Pure.RelationalSchema.Self.Schema.Columns;
using Pure.RelationalSchema.Self.Schema.Indexes;
using String = Pure.Primitives.String.String;

namespace Pure.RelationalSchema.Self.Schema.Tables;

public sealed record TablesToColumnsTable : ITable
{
    public IString Name => new String("tables_to_columns");

    public IEnumerable<IColumn> Columns =>
        [
            new ReferenceToColumnColumn(),
            new ReferenceToTableColumn(),
            new PositionColumn(),
        ];

    public IEnumerable<IIndex> Indexes => [new TableUuidPositionUniqueIndex()];
}
