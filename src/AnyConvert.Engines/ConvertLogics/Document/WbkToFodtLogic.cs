using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for WBK → FODT.</summary>
public sealed class WbkToFodtLogic : ConversionPairLogicBase
{
    public override string From => "wbk";
    public override string To => "fodt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "WBK to FODT";
}
