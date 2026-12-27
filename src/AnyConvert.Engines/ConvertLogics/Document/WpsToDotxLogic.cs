using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for WPS → DOTX.</summary>
public sealed class WpsToDotxLogic : ConversionPairLogicBase
{
    public override string From => "wps";
    public override string To => "dotx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "WPS to DOTX";
}
