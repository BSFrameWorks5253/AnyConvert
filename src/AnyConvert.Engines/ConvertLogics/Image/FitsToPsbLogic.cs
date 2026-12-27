using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for FITS → PSB.</summary>
public sealed class FitsToPsbLogic : ConversionPairLogicBase
{
    public override string From => "fits";
    public override string To => "psb";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "FITS to PSB";
}
