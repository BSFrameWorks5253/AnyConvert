using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for OpenXPS → OTT.</summary>
public sealed class OxpsToOttLogic : ConversionPairLogicBase
{
    public override string From => "oxps";
    public override string To => "ott";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "OpenXPS to OTT";
}
