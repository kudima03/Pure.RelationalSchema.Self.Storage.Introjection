using System.Collections;
using Pure.RelationalSchema.Abstractions.Table;
using Pure.RelationalSchema.Storage.Abstractions;

namespace Pure.RelationalSchema.Self.Storage.Introjection.Tests;

internal sealed record ReversedRows : IGrouping<ITable, IRow>
{
    private readonly IGrouping<ITable, IRow> _rows;

    public ReversedRows(IGrouping<ITable, IRow> rows)
    {
        _rows = rows;
    }

    public ITable Key => _rows.Key;

    public IEnumerator<IRow> GetEnumerator()
    {
        return _rows.Reverse().GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
