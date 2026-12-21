using System.Collections;
using System.Globalization;
using Pure.RelationalSchema.Self.Schema.Columns;
using Pure.RelationalSchema.Storage.Abstractions;

namespace Pure.RelationalSchema.Self.Storage.Introjection.Internals;

internal sealed record RowsByPosition : IEnumerable<IRow>
{
    private readonly IEnumerable<IRow> _rows;

    public RowsByPosition(IEnumerable<IRow> rows)
    {
        _rows = rows;
    }

    public IEnumerator<IRow> GetEnumerator()
    {
        return _rows
            .OrderBy(row =>
                int.Parse(
                    row.Cells[new PositionColumn()].Value.TextValue,
                    CultureInfo.InvariantCulture
                )
            )
            .GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
