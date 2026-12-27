using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SGI → HEIC.</summary>
public sealed class SgiToHeicLogic : ConversionPairLogicBase
{
    public override string From => "sgi";
    public override string To => "heic";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SGI to HEIC";
}
