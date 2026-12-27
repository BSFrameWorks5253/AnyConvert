using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Text;

/// <summary>Conversion logic script for Man page → reStructuredText.</summary>
public sealed class ManToRstLogic : ConversionPairLogicBase
{
    public override string From => "man";
    public override string To => "rst";
    public override FormatCategory Category => FormatCategory.Text;
    public override string DisplayName => "Man page to reStructuredText";
}
