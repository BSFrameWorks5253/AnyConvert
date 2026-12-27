using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for Pages → DOC.</summary>
public sealed class PagesToDocLogic : ConversionPairLogicBase
{
    public override string From => "pages";
    public override string To => "doc";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "Pages to DOC";
}
