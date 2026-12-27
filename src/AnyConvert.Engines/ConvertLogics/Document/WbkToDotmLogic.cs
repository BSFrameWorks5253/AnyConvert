using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for WBK → DOTM.</summary>
public sealed class WbkToDotmLogic : ConversionPairLogicBase
{
    public override string From => "wbk";
    public override string To => "dotm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "WBK to DOTM";
}
