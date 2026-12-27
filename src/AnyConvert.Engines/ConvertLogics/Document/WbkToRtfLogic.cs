using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for WBK → RTF.</summary>
public sealed class WbkToRtfLogic : ConversionPairLogicBase
{
    public override string From => "wbk";
    public override string To => "rtf";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "WBK to RTF";
}
