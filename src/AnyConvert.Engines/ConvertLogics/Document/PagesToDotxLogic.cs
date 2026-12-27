using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Document;

/// <summary>Conversion logic script for Pages → DOTX.</summary>
public sealed class PagesToDotxLogic : ConversionPairLogicBase
{
    public override string From => "pages";
    public override string To => "dotx";
    public override FormatCategory Category => FormatCategory.Document;
    public override string DisplayName => "Pages to DOTX";
}
