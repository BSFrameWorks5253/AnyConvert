using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Data;

/// <summary>Conversion logic script for Final Cut Pro XML → ACT (Adobe Color Table).</summary>
public sealed class FcpxmlToActLogic : ConversionPairLogicBase
{
    public override string From => "fcpxml";
    public override string To => "act";
    public override FormatCategory Category => FormatCategory.Data;
    public override string DisplayName => "Final Cut Pro XML to ACT (Adobe Color Table)";
}
