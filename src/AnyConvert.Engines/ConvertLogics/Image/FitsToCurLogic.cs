using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for FITS → CUR.</summary>
public sealed class FitsToCurLogic : ConversionPairLogicBase
{
    public override string From => "fits";
    public override string To => "cur";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "FITS to CUR";
}
