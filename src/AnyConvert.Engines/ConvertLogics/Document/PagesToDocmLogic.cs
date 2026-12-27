using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for Pages → DOCM.</summary>
public sealed class PagesToDocmLogic : ConversionPairLogicBase
{
    public override string From => "pages";
    public override string To => "docm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "Pages to DOCM";
}
