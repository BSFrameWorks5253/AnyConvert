using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SGI → MIFF.</summary>
public sealed class SgiToMiffLogic : ConversionPairLogicBase
{
    public override string From => "sgi";
    public override string To => "miff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SGI to MIFF";
}
