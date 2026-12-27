using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for WPS → DOCM.</summary>
public sealed class WpsToDocmLogic : ConversionPairLogicBase
{
    public override string From => "wps";
    public override string To => "docm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "WPS to DOCM";
}
