using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for DDS → TGA.</summary>
public sealed class DdsToTgaLogic : ConversionPairLogicBase
{
    public override string From => "dds";
    public override string To => "tga";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "DDS to TGA";
}
