using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for SDW → OTT.</summary>
public sealed class SdwToOttLogic : ConversionPairLogicBase
{
    public override string From => "sdw";
    public override string To => "ott";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "SDW to OTT";
}
