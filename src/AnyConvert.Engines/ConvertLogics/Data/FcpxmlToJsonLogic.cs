using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Final Cut Pro XML → JSON.</summary>
public sealed class FcpxmlToJsonLogic : ConversionPairLogicBase
{
    public override string From => "fcpxml";
    public override string To => "json";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Final Cut Pro XML to JSON";
}
