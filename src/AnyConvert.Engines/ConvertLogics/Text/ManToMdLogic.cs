using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Man page → Markdown.</summary>
public sealed class ManToMdLogic : ConversionPairLogicBase
{
    public override string From => "man";
    public override string To => "md";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Man page to Markdown";
}
