using Pure.Primitives.Abstractions.String;
using Pure.Primitives.Bool;
using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.Abstractions.ForeignKey;
using Pure.RelationalSchema.Abstractions.Schema;
using Pure.RelationalSchema.Abstractions.Table;
using Pure.RelationalSchema.ColumnType;
using ModelColumn = Pure.RelationalSchema.Column.Column;
using ModelForeignKey = Pure.RelationalSchema.ForeignKey.ForeignKey;
using ModelIndex = Pure.RelationalSchema.Index.Index;
using ModelSchema = Pure.RelationalSchema.Schema.Schema;
using ModelTable = Pure.RelationalSchema.Table.Table;
using String = Pure.Primitives.String.String;

namespace Pure.RelationalSchema.Self.Storage.Introjection.Tests;

internal sealed record OrderedSchema : ISchema
{
    private readonly ISchema _schema;

    public OrderedSchema()
    {
        IColumn[] columns =
        [
            .. Enumerable
                .Range(0, 12)
                .Select(x => new ModelColumn(
                    new String($"c{11 - x}"),
                    new IntColumnType()
                )),
        ];
        IColumn name = new ModelColumn(new String("name"), new StringColumnType());
        IColumn id = new ModelColumn(new String("id"), new IntColumnType());
        ITable child = new ModelTable(
            new String("child"),
            [.. columns, name, id],
            [
                new ModelIndex(new False(), [columns[11], columns[2], name]),
                new ModelIndex(new True(), [name, columns[2], columns[11]]),
            ]
        );
        ITable parent = new ModelTable(
            new String("parent"),
            [name, id],
            [new ModelIndex(new True(), [id, name])]
        );
        _schema = new ModelSchema(
            new String("ordered"),
            [child, parent],
            [
                new ModelForeignKey(child, [name, id], parent, [name, id]),
                new ModelForeignKey(child, [id, name], parent, [name, id]),
                new ModelForeignKey(child, [name, id], parent, [id, name]),
            ]
        );
    }

    public IString Name => _schema.Name;

    public IEnumerable<ITable> Tables => _schema.Tables;

    public IEnumerable<IForeignKey> ForeignKeys => _schema.ForeignKeys;
}
