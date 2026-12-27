using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for WPS → DOTM.</summary>
public sealed class WpsToDotmLogic : ConversionPairLogicBase
{
    public override string From => "wps";
    public override string To => "dotm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "WPS to DOTM";
}
