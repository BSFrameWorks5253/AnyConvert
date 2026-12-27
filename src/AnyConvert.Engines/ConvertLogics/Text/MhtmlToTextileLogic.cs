using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for MHTML → Textile.</summary>
public sealed class MhtmlToTextileLogic : ConversionPairLogicBase
{
    public override string From => "mhtml";
    public override string To => "textile";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "MHTML to Textile";
}
