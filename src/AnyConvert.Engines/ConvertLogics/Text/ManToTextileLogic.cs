using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Man page → Textile.</summary>
public sealed class ManToTextileLogic : ConversionPairLogicBase
{
    public override string From => "man";
    public override string To => "textile";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Man page to Textile";
}
