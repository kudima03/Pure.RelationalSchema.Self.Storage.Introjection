using Pure.RelationalSchema.Abstractions.Column;
using Pure.RelationalSchema.Abstractions.Schema;
using Pure.RelationalSchema.HashCodes;

namespace Pure.RelationalSchema.Self.Storage.Introjection.Tests;

public sealed record ColumnOrderTests : IClassFixture<IntrojectedSchemaFixture>
{
    private readonly IntrojectedSchemaFixture _fixture;

    public ColumnOrderTests(IntrojectedSchemaFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public void KeepColumnOrderOfTables()
    {
        Assert.Equal(
            TableColumns(new OrderedSchema()),
            TableColumns(_fixture.Schema)
        );
    }

    [Fact]
    public void KeepColumnOrderOfIndexes()
    {
        Assert.Equal(
            IndexColumns(new OrderedSchema()),
            IndexColumns(_fixture.Schema)
        );
    }

    [Fact]
    public void KeepColumnPairOrderOfForeignKeys()
    {
        Assert.Equal(
            ForeignKeyColumns(new OrderedSchema()),
            ForeignKeyColumns(_fixture.Schema)
        );
    }

    [Fact]
    public void KeepSchemaHash()
    {
        Assert.True(
            new SchemaHash(new OrderedSchema()).SequenceEqual(
                new SchemaHash(_fixture.Schema)
            )
        );
    }

    private static IEnumerable<string> TableColumns(ISchema schema)
    {
        return schema
            .Tables.Select(table => $"{table.Name.TextValue}({Names(table.Columns)})")
            .Order(StringComparer.Ordinal);
    }

    private static IEnumerable<string> IndexColumns(ISchema schema)
    {
        return schema
            .Tables.SelectMany(table =>
                table.Indexes.Select(index =>
                    $"{table.Name.TextValue}({Names(index.Columns)})"
                    + $" unique: {index.IsUnique.BoolValue}"
                )
            )
            .Order(StringComparer.Ordinal);
    }

    private static IEnumerable<string> ForeignKeyColumns(ISchema schema)
    {
        return schema
            .ForeignKeys.Select(foreignKey =>
                $"{foreignKey.ReferencingTable.Name.TextValue}"
                + $"({Names(foreignKey.ReferencingColumns)})"
                + $" -> {foreignKey.ReferencedTable.Name.TextValue}"
                + $"({Names(foreignKey.ReferencedColumns)})"
            )
            .Order(StringComparer.Ordinal);
    }

    private static string Names(IEnumerable<IColumn> columns)
    {
        return string.Join(", ", columns.Select(column => column.Name.TextValue));
    }
}
