using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for RTF → FODT.</summary>
public sealed class RtfToFodtLogic : ConversionPairLogicBase
{
    public override string From => "rtf";
    public override string To => "fodt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "RTF to FODT";
}
