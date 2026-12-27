using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for FITS → DDS.</summary>
public sealed class FitsToDdsLogic : ConversionPairLogicBase
{
    public override string From => "fits";
    public override string To => "dds";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "FITS to DDS";
}
