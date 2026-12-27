using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for Pocket Word → DOC.</summary>
public sealed class PswToDocLogic : ConversionPairLogicBase
{
    public override string From => "psw";
    public override string To => "doc";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "Pocket Word to DOC";
}
