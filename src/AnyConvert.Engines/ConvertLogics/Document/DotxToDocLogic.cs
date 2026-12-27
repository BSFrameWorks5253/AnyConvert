using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for DOTX → DOC.</summary>
public sealed class DotxToDocLogic : ConversionPairLogicBase
{
    public override string From => "dotx";
    public override string To => "doc";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "DOTX to DOC";
}
