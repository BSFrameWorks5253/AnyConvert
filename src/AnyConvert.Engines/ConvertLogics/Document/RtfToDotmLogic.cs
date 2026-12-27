using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for RTF → DOTM.</summary>
public sealed class RtfToDotmLogic : ConversionPairLogicBase
{
    public override string From => "rtf";
    public override string To => "dotm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "RTF to DOTM";
}
