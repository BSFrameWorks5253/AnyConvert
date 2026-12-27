using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for SDW → ODT.</summary>
public sealed class SdwToOdtLogic : ConversionPairLogicBase
{
    public override string From => "sdw";
    public override string To => "odt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "SDW to ODT";
}
