using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for TIFF → PSB.</summary>
public sealed class TiffToPsbLogic : ConversionPairLogicBase
{
    public override string From => "tiff";
    public override string To => "psb";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "TIFF to PSB";
}
