using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for MHTML → reStructuredText.</summary>
public sealed class MhtmlToRstLogic : ConversionPairLogicBase
{
    public override string From => "mhtml";
    public override string To => "rst";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "MHTML to reStructuredText";
}
