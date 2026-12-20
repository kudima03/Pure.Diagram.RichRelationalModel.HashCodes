using System.Collections;
using Pure.Diagram.RelationalModel.Abstractions;
using Pure.Diagram.RichRelationalModel.Abstractions;
using Pure.HashCodes;
using Pure.Primitives.Abstractions.Guid;
using Pure.Primitives.Abstractions.String;
using Pure.Primitives.Random.String;
using Guid = Pure.Primitives.Guid.Guid;
using String = Pure.Primitives.String.String;

namespace Pure.Diagram.RichRelationalModel.HashCodes.Tests;

public sealed record DiagramSeriesRichRelationalModelHashTests
{
    private readonly byte[] _typePrefix =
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

    [Fact]
    public void ProduceCorrectHashFromModel()
    {
        IGuid id = new Guid();
        IGuid diagramId = new Guid();
        IString label = new RandomString();
        IString source = new RandomString();
        IString color = new RandomString();

        IDiagramSeriesRichRelationalModel model = new DiagramSeriesRichRelationalModel(
            id,
            diagramId,
            label,
            source,
            color
        );

        IEnumerable<byte> expected = new DeterminedHash(
            _typePrefix
                .Concat(new DeterminedHash(id))
                .Concat(new DeterminedHash(diagramId))
                .Concat(new DeterminedHash(label))
                .Concat(new DeterminedHash(source))
                .Concat(new DeterminedHash(color))
        );

        Assert.Equal(expected, new DiagramSeriesRichRelationalModelHash(model));
    }

    [Fact]
    public void ProduceCorrectHashFromValues()
    {
        IDiagramSeriesRichRelationalModel model = new DiagramSeriesRichRelationalModel(
            new Guid(),
            new Guid(),
            new RandomString(),
            new RandomString(),
            new RandomString()
        );

        DiagramSeriesRichRelationalModelHash expected =
            new DiagramSeriesRichRelationalModelHash(model);
        DiagramSeriesRichRelationalModelHash actual =
            new DiagramSeriesRichRelationalModelHash(
                model.Id,
                model.DiagramId,
                (model as IDiagramSeriesRelationalModel).Label,
                (model as IDiagramSeriesRelationalModel).Source,
                (model as IDiagramSeriesRelationalModel).Color
            );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHash()
    {
        IDiagramSeriesRichRelationalModel model = new DiagramSeriesRichRelationalModel(
            new Guid(),
            new Guid(),
            new RandomString(),
            new RandomString(),
            new RandomString()
        );

        DiagramSeriesRichRelationalModelHash expected =
            new DiagramSeriesRichRelationalModelHash(model);
        DiagramSeriesRichRelationalModelHash actual =
            new DiagramSeriesRichRelationalModelHash(
                new DeterminedHash(model.Id),
                model.DiagramId,
                (model as IDiagramSeriesRelationalModel).Label,
                (model as IDiagramSeriesRelationalModel).Source,
                (model as IDiagramSeriesRelationalModel).Color
            );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromDiagramIdHash()
    {
        IDiagramSeriesRichRelationalModel model = new DiagramSeriesRichRelationalModel(
            new Guid(),
            new Guid(),
            new RandomString(),
            new RandomString(),
            new RandomString()
        );

        DiagramSeriesRichRelationalModelHash expected =
            new DiagramSeriesRichRelationalModelHash(model);
        DiagramSeriesRichRelationalModelHash actual =
            new DiagramSeriesRichRelationalModelHash(
                model.Id,
                new DeterminedHash(model.DiagramId),
                (model as IDiagramSeriesRelationalModel).Label,
                (model as IDiagramSeriesRelationalModel).Source,
                (model as IDiagramSeriesRelationalModel).Color
            );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashDiagramIdHash()
    {
        IDiagramSeriesRichRelationalModel model = new DiagramSeriesRichRelationalModel(
            new Guid(),
            new Guid(),
            new RandomString(),
            new RandomString(),
            new RandomString()
        );

        DiagramSeriesRichRelationalModelHash expected =
            new DiagramSeriesRichRelationalModelHash(model);
        DiagramSeriesRichRelationalModelHash actual =
            new DiagramSeriesRichRelationalModelHash(
                new DeterminedHash(model.Id),
                new DeterminedHash(model.DiagramId),
                (model as IDiagramSeriesRelationalModel).Label,
                (model as IDiagramSeriesRelationalModel).Source,
                (model as IDiagramSeriesRelationalModel).Color
            );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromLabelHash()
    {
        IDiagramSeriesRichRelationalModel model = new DiagramSeriesRichRelationalModel(
            new Guid(),
            new Guid(),
            new RandomString(),
            new RandomString(),
            new RandomString()
        );

        DiagramSeriesRichRelationalModelHash expected =
            new DiagramSeriesRichRelationalModelHash(model);
        DiagramSeriesRichRelationalModelHash actual =
            new DiagramSeriesRichRelationalModelHash(
                model.Id,
                model.DiagramId,
                new DeterminedHash((model as IDiagramSeriesRelationalModel).Label),
                (model as IDiagramSeriesRelationalModel).Source,
                (model as IDiagramSeriesRelationalModel).Color
            );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashLabelHash()
    {
        IDiagramSeriesRichRelationalModel model = new DiagramSeriesRichRelationalModel(
            new Guid(),
            new Guid(),
            new RandomString(),
            new RandomString(),
            new RandomString()
        );

        DiagramSeriesRichRelationalModelHash expected =
            new DiagramSeriesRichRelationalModelHash(model);
        DiagramSeriesRichRelationalModelHash actual =
            new DiagramSeriesRichRelationalModelHash(
                new DeterminedHash(model.Id),
                model.DiagramId,
                new DeterminedHash((model as IDiagramSeriesRelationalModel).Label),
                (model as IDiagramSeriesRelationalModel).Source,
                (model as IDiagramSeriesRelationalModel).Color
            );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromDiagramIdHashLabelHash()
    {
        IDiagramSeriesRichRelationalModel model = new DiagramSeriesRichRelationalModel(
            new Guid(),
            new Guid(),
            new RandomString(),
            new RandomString(),
            new RandomString()
        );

        DiagramSeriesRichRelationalModelHash expected =
            new DiagramSeriesRichRelationalModelHash(model);
        DiagramSeriesRichRelationalModelHash actual =
            new DiagramSeriesRichRelationalModelHash(
                model.Id,
                new DeterminedHash(model.DiagramId),
                new DeterminedHash((model as IDiagramSeriesRelationalModel).Label),
                (model as IDiagramSeriesRelationalModel).Source,
                (model as IDiagramSeriesRelationalModel).Color
            );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashDiagramIdHashLabelHash()
    {
        IDiagramSeriesRichRelationalModel model = new DiagramSeriesRichRelationalModel(
            new Guid(),
            new Guid(),
            new RandomString(),
            new RandomString(),
            new RandomString()
        );

        DiagramSeriesRichRelationalModelHash expected =
            new DiagramSeriesRichRelationalModelHash(model);
        DiagramSeriesRichRelationalModelHash actual =
            new DiagramSeriesRichRelationalModelHash(
                new DeterminedHash(model.Id),
                new DeterminedHash(model.DiagramId),
                new DeterminedHash((model as IDiagramSeriesRelationalModel).Label),
                (model as IDiagramSeriesRelationalModel).Source,
                (model as IDiagramSeriesRelationalModel).Color
            );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromSourceHash()
    {
        IDiagramSeriesRichRelationalModel model = new DiagramSeriesRichRelationalModel(
            new Guid(),
            new Guid(),
            new RandomString(),
            new RandomString(),
            new RandomString()
        );

        DiagramSeriesRichRelationalModelHash expected =
            new DiagramSeriesRichRelationalModelHash(model);
        DiagramSeriesRichRelationalModelHash actual =
            new DiagramSeriesRichRelationalModelHash(
                model.Id,
                model.DiagramId,
                (model as IDiagramSeriesRelationalModel).Label,
                new DeterminedHash((model as IDiagramSeriesRelationalModel).Source),
                (model as IDiagramSeriesRelationalModel).Color
            );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashSourceHash()
    {
        IDiagramSeriesRichRelationalModel model = new DiagramSeriesRichRelationalModel(
            new Guid(),
            new Guid(),
            new RandomString(),
            new RandomString(),
            new RandomString()
        );

        DiagramSeriesRichRelationalModelHash expected =
            new DiagramSeriesRichRelationalModelHash(model);
        DiagramSeriesRichRelationalModelHash actual =
            new DiagramSeriesRichRelationalModelHash(
                new DeterminedHash(model.Id),
                model.DiagramId,
                (model as IDiagramSeriesRelationalModel).Label,
                new DeterminedHash((model as IDiagramSeriesRelationalModel).Source),
                (model as IDiagramSeriesRelationalModel).Color
            );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromDiagramIdHashSourceHash()
    {
        IDiagramSeriesRichRelationalModel model = new DiagramSeriesRichRelationalModel(
            new Guid(),
            new Guid(),
            new RandomString(),
            new RandomString(),
            new RandomString()
        );

        DiagramSeriesRichRelationalModelHash expected =
            new DiagramSeriesRichRelationalModelHash(model);
        DiagramSeriesRichRelationalModelHash actual =
            new DiagramSeriesRichRelationalModelHash(
                model.Id,
                new DeterminedHash(model.DiagramId),
                (model as IDiagramSeriesRelationalModel).Label,
                new DeterminedHash((model as IDiagramSeriesRelationalModel).Source),
                (model as IDiagramSeriesRelationalModel).Color
            );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashDiagramIdHashSourceHash()
    {
        IDiagramSeriesRichRelationalModel model = new DiagramSeriesRichRelationalModel(
            new Guid(),
            new Guid(),
            new RandomString(),
            new RandomString(),
            new RandomString()
        );

        DiagramSeriesRichRelationalModelHash expected =
            new DiagramSeriesRichRelationalModelHash(model);
        DiagramSeriesRichRelationalModelHash actual =
            new DiagramSeriesRichRelationalModelHash(
                new DeterminedHash(model.Id),
                new DeterminedHash(model.DiagramId),
                (model as IDiagramSeriesRelationalModel).Label,
                new DeterminedHash((model as IDiagramSeriesRelationalModel).Source),
                (model as IDiagramSeriesRelationalModel).Color
            );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromLabelHashSourceHash()
    {
        IDiagramSeriesRichRelationalModel model = new DiagramSeriesRichRelationalModel(
            new Guid(),
            new Guid(),
            new RandomString(),
            new RandomString(),
            new RandomString()
        );

        DiagramSeriesRichRelationalModelHash expected =
            new DiagramSeriesRichRelationalModelHash(model);
        DiagramSeriesRichRelationalModelHash actual =
            new DiagramSeriesRichRelationalModelHash(
                model.Id,
                model.DiagramId,
                new DeterminedHash((model as IDiagramSeriesRelationalModel).Label),
                new DeterminedHash((model as IDiagramSeriesRelationalModel).Source),
                (model as IDiagramSeriesRelationalModel).Color
            );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashLabelHashSourceHash()
    {
        IDiagramSeriesRichRelationalModel model = new DiagramSeriesRichRelationalModel(
            new Guid(),
            new Guid(),
            new RandomString(),
            new RandomString(),
            new RandomString()
        );

        DiagramSeriesRichRelationalModelHash expected =
            new DiagramSeriesRichRelationalModelHash(model);
        DiagramSeriesRichRelationalModelHash actual =
            new DiagramSeriesRichRelationalModelHash(
                new DeterminedHash(model.Id),
                model.DiagramId,
                new DeterminedHash((model as IDiagramSeriesRelationalModel).Label),
                new DeterminedHash((model as IDiagramSeriesRelationalModel).Source),
                (model as IDiagramSeriesRelationalModel).Color
            );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromDiagramIdHashLabelHashSourceHash()
    {
        IDiagramSeriesRichRelationalModel model = new DiagramSeriesRichRelationalModel(
            new Guid(),
            new Guid(),
            new RandomString(),
            new RandomString(),
            new RandomString()
        );

        DiagramSeriesRichRelationalModelHash expected =
            new DiagramSeriesRichRelationalModelHash(model);
        DiagramSeriesRichRelationalModelHash actual =
            new DiagramSeriesRichRelationalModelHash(
                model.Id,
                new DeterminedHash(model.DiagramId),
                new DeterminedHash((model as IDiagramSeriesRelationalModel).Label),
                new DeterminedHash((model as IDiagramSeriesRelationalModel).Source),
                (model as IDiagramSeriesRelationalModel).Color
            );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashDiagramIdHashLabelHashSourceHash()
    {
        IDiagramSeriesRichRelationalModel model = new DiagramSeriesRichRelationalModel(
            new Guid(),
            new Guid(),
            new RandomString(),
            new RandomString(),
            new RandomString()
        );

        DiagramSeriesRichRelationalModelHash expected =
            new DiagramSeriesRichRelationalModelHash(model);
        DiagramSeriesRichRelationalModelHash actual =
            new DiagramSeriesRichRelationalModelHash(
                new DeterminedHash(model.Id),
                new DeterminedHash(model.DiagramId),
                new DeterminedHash((model as IDiagramSeriesRelationalModel).Label),
                new DeterminedHash((model as IDiagramSeriesRelationalModel).Source),
                (model as IDiagramSeriesRelationalModel).Color
            );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromColorHash()
    {
        IDiagramSeriesRichRelationalModel model = new DiagramSeriesRichRelationalModel(
            new Guid(),
            new Guid(),
            new RandomString(),
            new RandomString(),
            new RandomString()
        );

        DiagramSeriesRichRelationalModelHash expected =
            new DiagramSeriesRichRelationalModelHash(model);
        DiagramSeriesRichRelationalModelHash actual =
            new DiagramSeriesRichRelationalModelHash(
                model.Id,
                model.DiagramId,
                (model as IDiagramSeriesRelationalModel).Label,
                (model as IDiagramSeriesRelationalModel).Source,
                new DeterminedHash((model as IDiagramSeriesRelationalModel).Color)
            );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashColorHash()
    {
        IDiagramSeriesRichRelationalModel model = new DiagramSeriesRichRelationalModel(
            new Guid(),
            new Guid(),
            new RandomString(),
            new RandomString(),
            new RandomString()
        );

        DiagramSeriesRichRelationalModelHash expected =
            new DiagramSeriesRichRelationalModelHash(model);
        DiagramSeriesRichRelationalModelHash actual =
            new DiagramSeriesRichRelationalModelHash(
                new DeterminedHash(model.Id),
                model.DiagramId,
                (model as IDiagramSeriesRelationalModel).Label,
                (model as IDiagramSeriesRelationalModel).Source,
                new DeterminedHash((model as IDiagramSeriesRelationalModel).Color)
            );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromDiagramIdHashColorHash()
    {
        IDiagramSeriesRichRelationalModel model = new DiagramSeriesRichRelationalModel(
            new Guid(),
            new Guid(),
            new RandomString(),
            new RandomString(),
            new RandomString()
        );

        DiagramSeriesRichRelationalModelHash expected =
            new DiagramSeriesRichRelationalModelHash(model);
        DiagramSeriesRichRelationalModelHash actual =
            new DiagramSeriesRichRelationalModelHash(
                model.Id,
                new DeterminedHash(model.DiagramId),
                (model as IDiagramSeriesRelationalModel).Label,
                (model as IDiagramSeriesRelationalModel).Source,
                new DeterminedHash((model as IDiagramSeriesRelationalModel).Color)
            );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashDiagramIdHashColorHash()
    {
        IDiagramSeriesRichRelationalModel model = new DiagramSeriesRichRelationalModel(
            new Guid(),
            new Guid(),
            new RandomString(),
            new RandomString(),
            new RandomString()
        );

        DiagramSeriesRichRelationalModelHash expected =
            new DiagramSeriesRichRelationalModelHash(model);
        DiagramSeriesRichRelationalModelHash actual =
            new DiagramSeriesRichRelationalModelHash(
                new DeterminedHash(model.Id),
                new DeterminedHash(model.DiagramId),
                (model as IDiagramSeriesRelationalModel).Label,
                (model as IDiagramSeriesRelationalModel).Source,
                new DeterminedHash((model as IDiagramSeriesRelationalModel).Color)
            );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromLabelHashColorHash()
    {
        IDiagramSeriesRichRelationalModel model = new DiagramSeriesRichRelationalModel(
            new Guid(),
            new Guid(),
            new RandomString(),
            new RandomString(),
            new RandomString()
        );

        DiagramSeriesRichRelationalModelHash expected =
            new DiagramSeriesRichRelationalModelHash(model);
        DiagramSeriesRichRelationalModelHash actual =
            new DiagramSeriesRichRelationalModelHash(
                model.Id,
                model.DiagramId,
                new DeterminedHash((model as IDiagramSeriesRelationalModel).Label),
                (model as IDiagramSeriesRelationalModel).Source,
                new DeterminedHash((model as IDiagramSeriesRelationalModel).Color)
            );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashLabelHashColorHash()
    {
        IDiagramSeriesRichRelationalModel model = new DiagramSeriesRichRelationalModel(
            new Guid(),
            new Guid(),
            new RandomString(),
            new RandomString(),
            new RandomString()
        );

        DiagramSeriesRichRelationalModelHash expected =
            new DiagramSeriesRichRelationalModelHash(model);
        DiagramSeriesRichRelationalModelHash actual =
            new DiagramSeriesRichRelationalModelHash(
                new DeterminedHash(model.Id),
                model.DiagramId,
                new DeterminedHash((model as IDiagramSeriesRelationalModel).Label),
                (model as IDiagramSeriesRelationalModel).Source,
                new DeterminedHash((model as IDiagramSeriesRelationalModel).Color)
            );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromDiagramIdHashLabelHashColorHash()
    {
        IDiagramSeriesRichRelationalModel model = new DiagramSeriesRichRelationalModel(
            new Guid(),
            new Guid(),
            new RandomString(),
            new RandomString(),
            new RandomString()
        );

        DiagramSeriesRichRelationalModelHash expected =
            new DiagramSeriesRichRelationalModelHash(model);
        DiagramSeriesRichRelationalModelHash actual =
            new DiagramSeriesRichRelationalModelHash(
                model.Id,
                new DeterminedHash(model.DiagramId),
                new DeterminedHash((model as IDiagramSeriesRelationalModel).Label),
                (model as IDiagramSeriesRelationalModel).Source,
                new DeterminedHash((model as IDiagramSeriesRelationalModel).Color)
            );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashDiagramIdHashLabelHashColorHash()
    {
        IDiagramSeriesRichRelationalModel model = new DiagramSeriesRichRelationalModel(
            new Guid(),
            new Guid(),
            new RandomString(),
            new RandomString(),
            new RandomString()
        );

        DiagramSeriesRichRelationalModelHash expected =
            new DiagramSeriesRichRelationalModelHash(model);
        DiagramSeriesRichRelationalModelHash actual =
            new DiagramSeriesRichRelationalModelHash(
                new DeterminedHash(model.Id),
                new DeterminedHash(model.DiagramId),
                new DeterminedHash((model as IDiagramSeriesRelationalModel).Label),
                (model as IDiagramSeriesRelationalModel).Source,
                new DeterminedHash((model as IDiagramSeriesRelationalModel).Color)
            );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromSourceHashColorHash()
    {
        IDiagramSeriesRichRelationalModel model = new DiagramSeriesRichRelationalModel(
            new Guid(),
            new Guid(),
            new RandomString(),
            new RandomString(),
            new RandomString()
        );

        DiagramSeriesRichRelationalModelHash expected =
            new DiagramSeriesRichRelationalModelHash(model);
        DiagramSeriesRichRelationalModelHash actual =
            new DiagramSeriesRichRelationalModelHash(
                model.Id,
                model.DiagramId,
                (model as IDiagramSeriesRelationalModel).Label,
                new DeterminedHash((model as IDiagramSeriesRelationalModel).Source),
                new DeterminedHash((model as IDiagramSeriesRelationalModel).Color)
            );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashSourceHashColorHash()
    {
        IDiagramSeriesRichRelationalModel model = new DiagramSeriesRichRelationalModel(
            new Guid(),
            new Guid(),
            new RandomString(),
            new RandomString(),
            new RandomString()
        );

        DiagramSeriesRichRelationalModelHash expected =
            new DiagramSeriesRichRelationalModelHash(model);
        DiagramSeriesRichRelationalModelHash actual =
            new DiagramSeriesRichRelationalModelHash(
                new DeterminedHash(model.Id),
                model.DiagramId,
                (model as IDiagramSeriesRelationalModel).Label,
                new DeterminedHash((model as IDiagramSeriesRelationalModel).Source),
                new DeterminedHash((model as IDiagramSeriesRelationalModel).Color)
            );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromDiagramIdHashSourceHashColorHash()
    {
        IDiagramSeriesRichRelationalModel model = new DiagramSeriesRichRelationalModel(
            new Guid(),
            new Guid(),
            new RandomString(),
            new RandomString(),
            new RandomString()
        );

        DiagramSeriesRichRelationalModelHash expected =
            new DiagramSeriesRichRelationalModelHash(model);
        DiagramSeriesRichRelationalModelHash actual =
            new DiagramSeriesRichRelationalModelHash(
                model.Id,
                new DeterminedHash(model.DiagramId),
                (model as IDiagramSeriesRelationalModel).Label,
                new DeterminedHash((model as IDiagramSeriesRelationalModel).Source),
                new DeterminedHash((model as IDiagramSeriesRelationalModel).Color)
            );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashDiagramIdHashSourceHashColorHash()
    {
        IDiagramSeriesRichRelationalModel model = new DiagramSeriesRichRelationalModel(
            new Guid(),
            new Guid(),
            new RandomString(),
            new RandomString(),
            new RandomString()
        );

        DiagramSeriesRichRelationalModelHash expected =
            new DiagramSeriesRichRelationalModelHash(model);
        DiagramSeriesRichRelationalModelHash actual =
            new DiagramSeriesRichRelationalModelHash(
                new DeterminedHash(model.Id),
                new DeterminedHash(model.DiagramId),
                (model as IDiagramSeriesRelationalModel).Label,
                new DeterminedHash((model as IDiagramSeriesRelationalModel).Source),
                new DeterminedHash((model as IDiagramSeriesRelationalModel).Color)
            );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromLabelHashSourceHashColorHash()
    {
        IDiagramSeriesRichRelationalModel model = new DiagramSeriesRichRelationalModel(
            new Guid(),
            new Guid(),
            new RandomString(),
            new RandomString(),
            new RandomString()
        );

        DiagramSeriesRichRelationalModelHash expected =
            new DiagramSeriesRichRelationalModelHash(model);
        DiagramSeriesRichRelationalModelHash actual =
            new DiagramSeriesRichRelationalModelHash(
                model.Id,
                model.DiagramId,
                new DeterminedHash((model as IDiagramSeriesRelationalModel).Label),
                new DeterminedHash((model as IDiagramSeriesRelationalModel).Source),
                new DeterminedHash((model as IDiagramSeriesRelationalModel).Color)
            );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromIdHashLabelHashSourceHashColorHash()
    {
        IDiagramSeriesRichRelationalModel model = new DiagramSeriesRichRelationalModel(
            new Guid(),
            new Guid(),
            new RandomString(),
            new RandomString(),
            new RandomString()
        );

        DiagramSeriesRichRelationalModelHash expected =
            new DiagramSeriesRichRelationalModelHash(model);
        DiagramSeriesRichRelationalModelHash actual =
            new DiagramSeriesRichRelationalModelHash(
                new DeterminedHash(model.Id),
                model.DiagramId,
                new DeterminedHash((model as IDiagramSeriesRelationalModel).Label),
                new DeterminedHash((model as IDiagramSeriesRelationalModel).Source),
                new DeterminedHash((model as IDiagramSeriesRelationalModel).Color)
            );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromDiagramIdHashLabelHashSourceHashColorHash()
    {
        IDiagramSeriesRichRelationalModel model = new DiagramSeriesRichRelationalModel(
            new Guid(),
            new Guid(),
            new RandomString(),
            new RandomString(),
            new RandomString()
        );

        DiagramSeriesRichRelationalModelHash expected =
            new DiagramSeriesRichRelationalModelHash(model);
        DiagramSeriesRichRelationalModelHash actual =
            new DiagramSeriesRichRelationalModelHash(
                model.Id,
                new DeterminedHash(model.DiagramId),
                new DeterminedHash((model as IDiagramSeriesRelationalModel).Label),
                new DeterminedHash((model as IDiagramSeriesRelationalModel).Source),
                new DeterminedHash((model as IDiagramSeriesRelationalModel).Color)
            );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceCorrectHashFromAllHashes()
    {
        IDiagramSeriesRichRelationalModel model = new DiagramSeriesRichRelationalModel(
            new Guid(),
            new Guid(),
            new RandomString(),
            new RandomString(),
            new RandomString()
        );

        DiagramSeriesRichRelationalModelHash expected =
            new DiagramSeriesRichRelationalModelHash(model);
        DiagramSeriesRichRelationalModelHash actual =
            new DiagramSeriesRichRelationalModelHash(
                new DeterminedHash(model.Id),
                new DeterminedHash(model.DiagramId),
                new DeterminedHash((model as IDiagramSeriesRelationalModel).Label),
                new DeterminedHash((model as IDiagramSeriesRelationalModel).Source),
                new DeterminedHash((model as IDiagramSeriesRelationalModel).Color)
            );

        Assert.True(expected.SequenceEqual(actual));
    }

    [Fact]
    public void ProduceDifferentHashForDifferentColor()
    {
        IGuid id = new Guid();
        IGuid diagramId = new Guid();
        IString label = new RandomString();
        IString source = new RandomString();

        DiagramSeriesRichRelationalModelHash first =
            new DiagramSeriesRichRelationalModelHash(
                id,
                diagramId,
                label,
                source,
                new String("#1F77B4")
            );
        DiagramSeriesRichRelationalModelHash second =
            new DiagramSeriesRichRelationalModelHash(
                id,
                diagramId,
                label,
                source,
                new String("#FF7F0E")
            );

        Assert.False(first.SequenceEqual(second));
    }

    [Fact]
    public void ProduceSameHashForSameColor()
    {
        IGuid id = new Guid();
        IGuid diagramId = new Guid();
        IString label = new RandomString();
        IString source = new RandomString();

        DiagramSeriesRichRelationalModelHash first =
            new DiagramSeriesRichRelationalModelHash(
                id,
                diagramId,
                label,
                source,
                new String("#1F77B4")
            );
        DiagramSeriesRichRelationalModelHash second =
            new DiagramSeriesRichRelationalModelHash(
                id,
                diagramId,
                label,
                source,
                new String("#1F77B4")
            );

        Assert.True(first.SequenceEqual(second));
    }

    [Fact]
    public void ProduceDifferentHashForModelsDifferingOnlyInColor()
    {
        IGuid id = new Guid();
        IGuid diagramId = new Guid();
        IString label = new RandomString();
        IString source = new RandomString();

        IDiagramSeriesRichRelationalModel first = new DiagramSeriesRichRelationalModel(
            id,
            diagramId,
            label,
            source,
            new String("#1F77B4")
        );
        IDiagramSeriesRichRelationalModel second = new DiagramSeriesRichRelationalModel(
            id,
            diagramId,
            label,
            source,
            new String("#FF7F0E")
        );

        Assert.False(
            new DiagramSeriesRichRelationalModelHash(first).SequenceEqual(
                new DiagramSeriesRichRelationalModelHash(second)
            )
        );
    }

    [Fact]
    public void EnumeratesAsUntyped()
    {
        IDiagramSeriesRichRelationalModel model = new DiagramSeriesRichRelationalModel(
            new Guid(),
            new Guid(),
            new RandomString(),
            new RandomString(),
            new RandomString()
        );

        IEnumerable hashEnumerable = new DiagramSeriesRichRelationalModelHash(model);
        IEnumerator<byte> expectedHash = new DeterminedHash(
            _typePrefix
                .Concat(new DeterminedHash(model.Id))
                .Concat(new DeterminedHash(model.DiagramId))
                .Concat(
                    new DeterminedHash((model as IDiagramSeriesRelationalModel).Label)
                )
                .Concat(
                    new DeterminedHash((model as IDiagramSeriesRelationalModel).Source)
                )
                .Concat(
                    new DeterminedHash((model as IDiagramSeriesRelationalModel).Color)
                )
        ).GetEnumerator();

        bool equal = true;

        foreach (object item in hashEnumerable)
        {
            _ = expectedHash.MoveNext();
            if ((byte)item != expectedHash.Current)
            {
                equal = false;
                break;
            }
        }

        Assert.True(equal);
    }

    [Fact]
    public void ProducesCorrectHash()
    {
        IDiagramSeriesRichRelationalModel model = new DiagramSeriesRichRelationalModel(
            new Guid(),
            new Guid(),
            new RandomString(),
            new RandomString(),
            new RandomString()
        );

        IEnumerable<byte> expectedHash = new DeterminedHash(
            _typePrefix
                .Concat(new DeterminedHash(model.Id))
                .Concat(new DeterminedHash(model.DiagramId))
                .Concat(
                    new DeterminedHash((model as IDiagramSeriesRelationalModel).Label)
                )
                .Concat(
                    new DeterminedHash((model as IDiagramSeriesRelationalModel).Source)
                )
                .Concat(
                    new DeterminedHash((model as IDiagramSeriesRelationalModel).Color)
                )
        );

        Assert.Equal(expectedHash, new DiagramSeriesRichRelationalModelHash(model));
    }
}
