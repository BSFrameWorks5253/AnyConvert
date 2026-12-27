using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for Pages → ODT.</summary>
public sealed class PagesToOdtLogic : ConversionPairLogicBase
{
    public override string From => "pages";
    public override string To => "odt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "Pages to ODT";
}
