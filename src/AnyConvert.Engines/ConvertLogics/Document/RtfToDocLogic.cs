using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for RTF → DOC.</summary>
public sealed class RtfToDocLogic : ConversionPairLogicBase
{
    public override string From => "rtf";
    public override string To => "doc";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "RTF to DOC";
}
