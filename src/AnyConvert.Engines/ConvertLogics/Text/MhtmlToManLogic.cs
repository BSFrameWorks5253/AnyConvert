using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for MHTML → Man page.</summary>
public sealed class MhtmlToManLogic : ConversionPairLogicBase
{
    public override string From => "mhtml";
    public override string To => "man";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "MHTML to Man page";
}
