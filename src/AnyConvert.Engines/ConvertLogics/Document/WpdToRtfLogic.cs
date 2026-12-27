using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for WPD → RTF.</summary>
public sealed class WpdToRtfLogic : ConversionPairLogicBase
{
    public override string From => "wpd";
    public override string To => "rtf";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "WPD to RTF";
}
