using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for Pages → DOTM.</summary>
public sealed class PagesToDotmLogic : ConversionPairLogicBase
{
    public override string From => "pages";
    public override string To => "dotm";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "Pages to DOTM";
}
