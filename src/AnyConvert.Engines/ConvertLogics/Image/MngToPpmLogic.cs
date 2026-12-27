using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MNG → PPM.</summary>
public sealed class MngToPpmLogic : ConversionPairLogicBase
{
    public override string From => "mng";
    public override string To => "ppm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MNG to PPM";
}
