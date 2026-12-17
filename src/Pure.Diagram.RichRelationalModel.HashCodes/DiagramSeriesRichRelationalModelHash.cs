using System.Collections;
using Pure.Diagram.RelationalModel.Abstractions;
using Pure.Diagram.RichRelationalModel.Abstractions;
using Pure.HashCodes;
using Pure.HashCodes.Abstractions;
using Pure.Primitives.Abstractions.Guid;
using Pure.Primitives.Abstractions.String;

namespace Pure.Diagram.RichRelationalModel.HashCodes;

public sealed record DiagramSeriesRichRelationalModelHash : IDeterminedHash
{
    private static readonly byte[] TypePrefix =
    [
        148,
        26,
        157,
        1,
        61,
        231,
        240,
        121,
        184,
        126,
        28,
        232,
        138,
        37,
        101,
        163,
    ];

    private readonly IDeterminedHash _idHash;

    private readonly IDeterminedHash _diagramIdHash;

    private readonly IDeterminedHash _labelHash;

    private readonly IDeterminedHash _sourceHash;

    private readonly IDeterminedHash _colorHash;

    public DiagramSeriesRichRelationalModelHash(IDiagramSeriesRichRelationalModel model)
        : this(
            model.Id,
            model.DiagramId,
            (model as IDiagramSeriesRelationalModel).Label,
            (model as IDiagramSeriesRelationalModel).Source,
            (model as IDiagramSeriesRelationalModel).Color
        )
    { }

    public DiagramSeriesRichRelationalModelHash(
        IGuid id,
        IGuid diagramId,
        IString label,
        IString source,
        IString color
    )
        : this(new DeterminedHash(id), diagramId, label, source, color) { }

    public DiagramSeriesRichRelationalModelHash(
        IDeterminedHash idHash,
        IGuid diagramId,
        IString label,
        IString source,
        IString color
    )
        : this(idHash, new DeterminedHash(diagramId), label, source, color) { }

    public DiagramSeriesRichRelationalModelHash(
        IGuid id,
        IDeterminedHash diagramIdHash,
        IString label,
        IString source,
        IString color
    )
        : this(new DeterminedHash(id), diagramIdHash, label, source, color) { }

    public DiagramSeriesRichRelationalModelHash(
        IGuid id,
        IGuid diagramId,
        IDeterminedHash labelHash,
        IString source,
        IString color
    )
        : this(new DeterminedHash(id), diagramId, labelHash, source, color) { }

    public DiagramSeriesRichRelationalModelHash(
        IGuid id,
        IGuid diagramId,
        IString label,
        IDeterminedHash sourceHash,
        IString color
    )
        : this(new DeterminedHash(id), diagramId, label, sourceHash, color) { }

    public DiagramSeriesRichRelationalModelHash(
        IGuid id,
        IGuid diagramId,
        IString label,
        IString source,
        IDeterminedHash colorHash
    )
        : this(new DeterminedHash(id), diagramId, label, source, colorHash) { }

    public DiagramSeriesRichRelationalModelHash(
        IDeterminedHash idHash,
        IDeterminedHash diagramIdHash,
        IString label,
        IString source,
        IString color
    )
        : this(idHash, diagramIdHash, new DeterminedHash(label), source, color) { }

    public DiagramSeriesRichRelationalModelHash(
        IDeterminedHash idHash,
        IGuid diagramId,
        IDeterminedHash labelHash,
        IString source,
        IString color
    )
        : this(idHash, new DeterminedHash(diagramId), labelHash, source, color) { }

    public DiagramSeriesRichRelationalModelHash(
        IGuid id,
        IDeterminedHash diagramIdHash,
        IDeterminedHash labelHash,
        IString source,
        IString color
    )
        : this(new DeterminedHash(id), diagramIdHash, labelHash, source, color) { }

    public DiagramSeriesRichRelationalModelHash(
        IDeterminedHash idHash,
        IGuid diagramId,
        IString label,
        IDeterminedHash sourceHash,
        IString color
    )
        : this(idHash, new DeterminedHash(diagramId), label, sourceHash, color) { }

    public DiagramSeriesRichRelationalModelHash(
        IGuid id,
        IDeterminedHash diagramIdHash,
        IString label,
        IDeterminedHash sourceHash,
        IString color
    )
        : this(new DeterminedHash(id), diagramIdHash, label, sourceHash, color) { }

    public DiagramSeriesRichRelationalModelHash(
        IGuid id,
        IGuid diagramId,
        IDeterminedHash labelHash,
        IDeterminedHash sourceHash,
        IString color
    )
        : this(new DeterminedHash(id), diagramId, labelHash, sourceHash, color) { }

    public DiagramSeriesRichRelationalModelHash(
        IDeterminedHash idHash,
        IGuid diagramId,
        IString label,
        IString source,
        IDeterminedHash colorHash
    )
        : this(idHash, new DeterminedHash(diagramId), label, source, colorHash) { }

    public DiagramSeriesRichRelationalModelHash(
        IGuid id,
        IDeterminedHash diagramIdHash,
        IString label,
        IString source,
        IDeterminedHash colorHash
    )
        : this(new DeterminedHash(id), diagramIdHash, label, source, colorHash) { }

    public DiagramSeriesRichRelationalModelHash(
        IGuid id,
        IGuid diagramId,
        IDeterminedHash labelHash,
        IString source,
        IDeterminedHash colorHash
    )
        : this(new DeterminedHash(id), diagramId, labelHash, source, colorHash) { }

    public DiagramSeriesRichRelationalModelHash(
        IGuid id,
        IGuid diagramId,
        IString label,
        IDeterminedHash sourceHash,
        IDeterminedHash colorHash
    )
        : this(new DeterminedHash(id), diagramId, label, sourceHash, colorHash) { }

    public DiagramSeriesRichRelationalModelHash(
        IDeterminedHash idHash,
        IDeterminedHash diagramIdHash,
        IDeterminedHash labelHash,
        IString source,
        IString color
    )
        : this(idHash, diagramIdHash, labelHash, new DeterminedHash(source), color) { }

    public DiagramSeriesRichRelationalModelHash(
        IDeterminedHash idHash,
        IDeterminedHash diagramIdHash,
        IString label,
        IDeterminedHash sourceHash,
        IString color
    )
        : this(idHash, diagramIdHash, new DeterminedHash(label), sourceHash, color) { }

    public DiagramSeriesRichRelationalModelHash(
        IDeterminedHash idHash,
        IGuid diagramId,
        IDeterminedHash labelHash,
        IDeterminedHash sourceHash,
        IString color
    )
        : this(idHash, new DeterminedHash(diagramId), labelHash, sourceHash, color) { }

    public DiagramSeriesRichRelationalModelHash(
        IGuid id,
        IDeterminedHash diagramIdHash,
        IDeterminedHash labelHash,
        IDeterminedHash sourceHash,
        IString color
    )
        : this(new DeterminedHash(id), diagramIdHash, labelHash, sourceHash, color) { }

    public DiagramSeriesRichRelationalModelHash(
        IDeterminedHash idHash,
        IDeterminedHash diagramIdHash,
        IString label,
        IString source,
        IDeterminedHash colorHash
    )
        : this(idHash, diagramIdHash, new DeterminedHash(label), source, colorHash) { }

    public DiagramSeriesRichRelationalModelHash(
        IDeterminedHash idHash,
        IGuid diagramId,
        IDeterminedHash labelHash,
        IString source,
        IDeterminedHash colorHash
    )
        : this(idHash, new DeterminedHash(diagramId), labelHash, source, colorHash) { }

    public DiagramSeriesRichRelationalModelHash(
        IGuid id,
        IDeterminedHash diagramIdHash,
        IDeterminedHash labelHash,
        IString source,
        IDeterminedHash colorHash
    )
        : this(new DeterminedHash(id), diagramIdHash, labelHash, source, colorHash) { }

    public DiagramSeriesRichRelationalModelHash(
        IDeterminedHash idHash,
        IGuid diagramId,
        IString label,
        IDeterminedHash sourceHash,
        IDeterminedHash colorHash
    )
        : this(idHash, new DeterminedHash(diagramId), label, sourceHash, colorHash) { }

    public DiagramSeriesRichRelationalModelHash(
        IGuid id,
        IDeterminedHash diagramIdHash,
        IString label,
        IDeterminedHash sourceHash,
        IDeterminedHash colorHash
    )
        : this(new DeterminedHash(id), diagramIdHash, label, sourceHash, colorHash) { }

    public DiagramSeriesRichRelationalModelHash(
        IGuid id,
        IGuid diagramId,
        IDeterminedHash labelHash,
        IDeterminedHash sourceHash,
        IDeterminedHash colorHash
    )
        : this(new DeterminedHash(id), diagramId, labelHash, sourceHash, colorHash) { }

    public DiagramSeriesRichRelationalModelHash(
        IDeterminedHash idHash,
        IDeterminedHash diagramIdHash,
        IDeterminedHash labelHash,
        IDeterminedHash sourceHash,
        IString color
    )
        : this(idHash, diagramIdHash, labelHash, sourceHash, new DeterminedHash(color))
    { }

    public DiagramSeriesRichRelationalModelHash(
        IDeterminedHash idHash,
        IDeterminedHash diagramIdHash,
        IDeterminedHash labelHash,
        IString source,
        IDeterminedHash colorHash
    )
        : this(idHash, diagramIdHash, labelHash, new DeterminedHash(source), colorHash)
    { }

    public DiagramSeriesRichRelationalModelHash(
        IDeterminedHash idHash,
        IDeterminedHash diagramIdHash,
        IString label,
        IDeterminedHash sourceHash,
        IDeterminedHash colorHash
    )
        : this(idHash, diagramIdHash, new DeterminedHash(label), sourceHash, colorHash)
    { }

    public DiagramSeriesRichRelationalModelHash(
        IDeterminedHash idHash,
        IGuid diagramId,
        IDeterminedHash labelHash,
        IDeterminedHash sourceHash,
        IDeterminedHash colorHash
    )
        : this(idHash, new DeterminedHash(diagramId), labelHash, sourceHash, colorHash)
    { }

    public DiagramSeriesRichRelationalModelHash(
        IGuid id,
        IDeterminedHash diagramIdHash,
        IDeterminedHash labelHash,
        IDeterminedHash sourceHash,
        IDeterminedHash colorHash
    )
        : this(new DeterminedHash(id), diagramIdHash, labelHash, sourceHash, colorHash)
    { }

    public DiagramSeriesRichRelationalModelHash(
        IDeterminedHash idHash,
        IDeterminedHash diagramIdHash,
        IDeterminedHash labelHash,
        IDeterminedHash sourceHash,
        IDeterminedHash colorHash
    )
    {
        _idHash = idHash;
        _diagramIdHash = diagramIdHash;
        _labelHash = labelHash;
        _sourceHash = sourceHash;
        _colorHash = colorHash;
    }

    public IEnumerator<byte> GetEnumerator()
    {
        return new DeterminedHash(
            TypePrefix
                .Concat(_idHash)
                .Concat(_diagramIdHash)
                .Concat(_labelHash)
                .Concat(_sourceHash)
                .Concat(_colorHash)
        ).GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
