using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for RTF → DOCM.</summary>
public sealed class RtfToDocmLogic : ConversionPairLogicBase
{
    public override string From => "rtf";
    public override string To => "docm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "RTF to DOCM";
}
