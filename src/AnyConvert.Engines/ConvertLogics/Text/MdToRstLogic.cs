using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Markdown → reStructuredText.</summary>
public sealed class MdToRstLogic : ConversionPairLogicBase
{
    public override string From => "md";
    public override string To => "rst";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Markdown to reStructuredText";
}
