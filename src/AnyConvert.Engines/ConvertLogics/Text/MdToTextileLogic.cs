using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Markdown → Textile.</summary>
public sealed class MdToTextileLogic : ConversionPairLogicBase
{
    public override string From => "md";
    public override string To => "textile";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Markdown to Textile";
}
