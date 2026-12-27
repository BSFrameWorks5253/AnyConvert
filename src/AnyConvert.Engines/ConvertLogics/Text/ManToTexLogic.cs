using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Man page → LaTeX.</summary>
public sealed class ManToTexLogic : ConversionPairLogicBase
{
    public override string From => "man";
    public override string To => "tex";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Man page to LaTeX";
}
