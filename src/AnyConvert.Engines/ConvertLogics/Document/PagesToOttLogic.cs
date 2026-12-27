using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for Pages → OTT.</summary>
public sealed class PagesToOttLogic : ConversionPairLogicBase
{
    public override string From => "pages";
    public override string To => "ott";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "Pages to OTT";
}
