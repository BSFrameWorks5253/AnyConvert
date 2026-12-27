using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for OpenXPS → ODT.</summary>
public sealed class OxpsToOdtLogic : ConversionPairLogicBase
{
    public override string From => "oxps";
    public override string To => "odt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "OpenXPS to ODT";
}
