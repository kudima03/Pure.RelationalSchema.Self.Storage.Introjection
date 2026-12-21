using Pure.RelationalSchema.Abstractions.Schema;
using Pure.RelationalSchema.Abstractions.Table;
using Pure.RelationalSchema.Self.Schema;
using Pure.RelationalSchema.Self.Storage.Projection;
using Pure.RelationalSchema.Storage.Abstractions;
using Pure.RelationalSchema.Storage.PostgreSQL.Creation;
using Pure.RelationalSchema.Storage.PostgreSQL.Insertion;
using Pure.RelationalSchema.Storage.PostgreSQL.Querying;

namespace Pure.RelationalSchema.Self.Storage.Introjection.Tests;

public sealed record IntrojectedSchemaFixture : IDisposable
{
    private readonly DatabaseFixture _databaseFixture;

    public IntrojectedSchemaFixture()
    {
        _databaseFixture = new DatabaseFixture();

        IStoredSchemaDataSet schemaDataSet =
            new PostgreSqlStoredSchemaDataSetWithInsertedRows(
                new PostgreSqlStoredSchemaDataSet(
                    new PostgreSqlCreatedSchema(
                        new RelationalSchemaSchema(),
                        _databaseFixture.Connection
                    ),
                    _databaseFixture.Connection
                ),
                new SchemaProjection(new OrderedSchema()).Select<
                    IGrouping<ITable, IRow>,
                    IGrouping<ITable, IRow>
                >(group => new ReversedRows(group))
            );

        _ = schemaDataSet.Values.Sum(x => x.Count());

        Schema = new SchemasIntrojection(schemaDataSet).Single();
    }

    public ISchema Schema { get; }

    public void Dispose()
    {
        _databaseFixture.Dispose();
    }
}
