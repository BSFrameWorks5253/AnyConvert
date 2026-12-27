using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for QOI → TGA.</summary>
public sealed class QoiToTgaLogic : ConversionPairLogicBase
{
    public override string From => "qoi";
    public override string To => "tga";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "QOI to TGA";
}
