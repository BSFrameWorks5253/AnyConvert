using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for BAK → DOC.</summary>
public sealed class BakToDocLogic : ConversionPairLogicBase
{
    public override string From => "bak";
    public override string To => "doc";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "BAK to DOC";
}
