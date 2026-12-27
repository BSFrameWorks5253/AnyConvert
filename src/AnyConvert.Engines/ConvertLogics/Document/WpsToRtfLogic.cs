using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for WPS → RTF.</summary>
public sealed class WpsToRtfLogic : ConversionPairLogicBase
{
    public override string From => "wps";
    public override string To => "rtf";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "WPS to RTF";
}
