using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for RTF → DOTX.</summary>
public sealed class RtfToDotxLogic : ConversionPairLogicBase
{
    public override string From => "rtf";
    public override string To => "dotx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "RTF to DOTX";
}
