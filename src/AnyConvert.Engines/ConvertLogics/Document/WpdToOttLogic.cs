using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for WPD → OTT.</summary>
public sealed class WpdToOttLogic : ConversionPairLogicBase
{
    public override string From => "wpd";
    public override string To => "ott";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "WPD to OTT";
}
