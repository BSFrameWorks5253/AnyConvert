using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for WBK → DOTX.</summary>
public sealed class WbkToDotxLogic : ConversionPairLogicBase
{
    public override string From => "wbk";
    public override string To => "dotx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "WBK to DOTX";
}
