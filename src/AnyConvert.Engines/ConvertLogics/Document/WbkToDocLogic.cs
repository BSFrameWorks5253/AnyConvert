using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for WBK → DOC.</summary>
public sealed class WbkToDocLogic : ConversionPairLogicBase
{
    public override string From => "wbk";
    public override string To => "doc";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "WBK to DOC";
}
