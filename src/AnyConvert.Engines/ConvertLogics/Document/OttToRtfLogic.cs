using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for OTT → RTF.</summary>
public sealed class OttToRtfLogic : ConversionPairLogicBase
{
    public override string From => "ott";
    public override string To => "rtf";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "OTT to RTF";
}
