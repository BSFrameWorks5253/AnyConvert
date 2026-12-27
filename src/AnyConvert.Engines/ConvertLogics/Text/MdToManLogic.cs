using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Markdown → Man page.</summary>
public sealed class MdToManLogic : ConversionPairLogicBase
{
    public override string From => "md";
    public override string To => "man";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Markdown to Man page";
}
