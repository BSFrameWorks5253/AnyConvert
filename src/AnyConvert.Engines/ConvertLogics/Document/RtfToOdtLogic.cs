using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for RTF → ODT.</summary>
public sealed class RtfToOdtLogic : ConversionPairLogicBase
{
    public override string From => "rtf";
    public override string To => "odt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "RTF to ODT";
}
