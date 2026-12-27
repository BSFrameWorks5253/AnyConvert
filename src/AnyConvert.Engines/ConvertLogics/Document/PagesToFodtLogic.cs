using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for Pages → FODT.</summary>
public sealed class PagesToFodtLogic : ConversionPairLogicBase
{
    public override string From => "pages";
    public override string To => "fodt";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "Pages to FODT";
}
