using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Final Cut Pro XML → JSON Lines.</summary>
public sealed class FcpxmlToJsonlLogic : ConversionPairLogicBase
{
    public override string From => "fcpxml";
    public override string To => "jsonl";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Final Cut Pro XML to JSON Lines";
}
