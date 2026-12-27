using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for WPS → OTT.</summary>
public sealed class WpsToOttLogic : ConversionPairLogicBase
{
    public override string From => "wps";
    public override string To => "ott";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "WPS to OTT";
}
