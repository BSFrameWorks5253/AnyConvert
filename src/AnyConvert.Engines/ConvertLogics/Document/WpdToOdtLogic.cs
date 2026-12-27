using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for WPD → ODT.</summary>
public sealed class WpdToOdtLogic : ConversionPairLogicBase
{
    public override string From => "wpd";
    public override string To => "odt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "WPD to ODT";
}
