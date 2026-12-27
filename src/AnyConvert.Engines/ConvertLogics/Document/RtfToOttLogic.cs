using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for RTF → OTT.</summary>
public sealed class RtfToOttLogic : ConversionPairLogicBase
{
    public override string From => "rtf";
    public override string To => "ott";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "RTF to OTT";
}
