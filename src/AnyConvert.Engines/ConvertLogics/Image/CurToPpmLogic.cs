using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CUR → PPM.</summary>
public sealed class CurToPpmLogic : ConversionPairLogicBase
{
    public override string From => "cur";
    public override string To => "ppm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CUR to PPM";
}
