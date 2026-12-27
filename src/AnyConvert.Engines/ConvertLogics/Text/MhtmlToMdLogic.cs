using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for MHTML → Markdown.</summary>
public sealed class MhtmlToMdLogic : ConversionPairLogicBase
{
    public override string From => "mhtml";
    public override string To => "md";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "MHTML to Markdown";
}
