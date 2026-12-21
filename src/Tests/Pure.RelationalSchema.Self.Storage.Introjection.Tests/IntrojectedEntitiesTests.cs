namespace Pure.RelationalSchema.Self.Storage.Introjection.Tests;

public sealed record IntrojectedEntitiesTests : IClassFixture<IntrojectedSchemaFixture>
{
    private readonly IntrojectedSchemaFixture _fixture;

    public IntrojectedEntitiesTests(IntrojectedSchemaFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public void ThrowExceptionOnSchemaEquals()
    {
        object entity = _fixture.Schema;

        _ = Assert.Throws<NotSupportedException>(() => entity.Equals(entity));
    }

    [Fact]
    public void ThrowExceptionOnSchemaEqualsWithAnotherType()
    {
        object entity = _fixture.Schema;

        _ = Assert.Throws<NotSupportedException>(() => entity.Equals(new object()));
    }

    [Fact]
    public void ThrowExceptionOnSchemaGetHashCode()
    {
        object entity = _fixture.Schema;

        _ = Assert.Throws<NotSupportedException>(() => entity.GetHashCode());
    }

    [Fact]
    public void ThrowExceptionOnSchemaToString()
    {
        object entity = _fixture.Schema;

        _ = Assert.Throws<NotSupportedException>(entity.ToString);
    }

    [Fact]
    public void ThrowExceptionOnTableEquals()
    {
        object entity = _fixture.Schema.Tables.First();

        _ = Assert.Throws<NotSupportedException>(() => entity.Equals(entity));
    }

    [Fact]
    public void ThrowExceptionOnTableEqualsWithAnotherType()
    {
        object entity = _fixture.Schema.Tables.First();

        _ = Assert.Throws<NotSupportedException>(() => entity.Equals(new object()));
    }

    [Fact]
    public void ThrowExceptionOnTableGetHashCode()
    {
        object entity = _fixture.Schema.Tables.First();

        _ = Assert.Throws<NotSupportedException>(() => entity.GetHashCode());
    }

    [Fact]
    public void ThrowExceptionOnTableToString()
    {
        object entity = _fixture.Schema.Tables.First();

        _ = Assert.Throws<NotSupportedException>(entity.ToString);
    }

    [Fact]
    public void ThrowExceptionOnColumnEquals()
    {
        object entity = _fixture.Schema.Tables.First().Columns.First();

        _ = Assert.Throws<NotSupportedException>(() => entity.Equals(entity));
    }

    [Fact]
    public void ThrowExceptionOnColumnEqualsWithAnotherType()
    {
        object entity = _fixture.Schema.Tables.First().Columns.First();

        _ = Assert.Throws<NotSupportedException>(() => entity.Equals(new object()));
    }

    [Fact]
    public void ThrowExceptionOnColumnGetHashCode()
    {
        object entity = _fixture.Schema.Tables.First().Columns.First();

        _ = Assert.Throws<NotSupportedException>(() => entity.GetHashCode());
    }

    [Fact]
    public void ThrowExceptionOnColumnToString()
    {
        object entity = _fixture.Schema.Tables.First().Columns.First();

        _ = Assert.Throws<NotSupportedException>(entity.ToString);
    }

    [Fact]
    public void ThrowExceptionOnColumnTypeEquals()
    {
        object entity = _fixture.Schema.Tables.First().Columns.First().Type;

        _ = Assert.Throws<NotSupportedException>(() => entity.Equals(entity));
    }

    [Fact]
    public void ThrowExceptionOnColumnTypeEqualsWithAnotherType()
    {
        object entity = _fixture.Schema.Tables.First().Columns.First().Type;

        _ = Assert.Throws<NotSupportedException>(() => entity.Equals(new object()));
    }

    [Fact]
    public void ThrowExceptionOnColumnTypeGetHashCode()
    {
        object entity = _fixture.Schema.Tables.First().Columns.First().Type;

        _ = Assert.Throws<NotSupportedException>(() => entity.GetHashCode());
    }

    [Fact]
    public void ThrowExceptionOnColumnTypeToString()
    {
        object entity = _fixture.Schema.Tables.First().Columns.First().Type;

        _ = Assert.Throws<NotSupportedException>(entity.ToString);
    }

    [Fact]
    public void ThrowExceptionOnIndexEquals()
    {
        object entity = _fixture.Schema.Tables.First().Indexes.First();

        _ = Assert.Throws<NotSupportedException>(() => entity.Equals(entity));
    }

    [Fact]
    public void ThrowExceptionOnIndexEqualsWithAnotherType()
    {
        object entity = _fixture.Schema.Tables.First().Indexes.First();

        _ = Assert.Throws<NotSupportedException>(() => entity.Equals(new object()));
    }

    [Fact]
    public void ThrowExceptionOnIndexGetHashCode()
    {
        object entity = _fixture.Schema.Tables.First().Indexes.First();

        _ = Assert.Throws<NotSupportedException>(() => entity.GetHashCode());
    }

    [Fact]
    public void ThrowExceptionOnIndexToString()
    {
        object entity = _fixture.Schema.Tables.First().Indexes.First();

        _ = Assert.Throws<NotSupportedException>(entity.ToString);
    }

    [Fact]
    public void ThrowExceptionOnForeignKeyEquals()
    {
        object entity = _fixture.Schema.ForeignKeys.First();

        _ = Assert.Throws<NotSupportedException>(() => entity.Equals(entity));
    }

    [Fact]
    public void ThrowExceptionOnForeignKeyEqualsWithAnotherType()
    {
        object entity = _fixture.Schema.ForeignKeys.First();

        _ = Assert.Throws<NotSupportedException>(() => entity.Equals(new object()));
    }

    [Fact]
    public void ThrowExceptionOnForeignKeyGetHashCode()
    {
        object entity = _fixture.Schema.ForeignKeys.First();

        _ = Assert.Throws<NotSupportedException>(() => entity.GetHashCode());
    }

    [Fact]
    public void ThrowExceptionOnForeignKeyToString()
    {
        object entity = _fixture.Schema.ForeignKeys.First();

        _ = Assert.Throws<NotSupportedException>(entity.ToString);
    }
}
