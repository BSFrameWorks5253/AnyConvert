using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for WPS → ODT.</summary>
public sealed class WpsToOdtLogic : ConversionPairLogicBase
{
    public override string From => "wps";
    public override string To => "odt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "WPS to ODT";
}
