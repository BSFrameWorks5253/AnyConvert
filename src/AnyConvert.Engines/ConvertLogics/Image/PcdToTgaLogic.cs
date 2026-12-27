using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Photo CD → TGA.</summary>
public sealed class PcdToTgaLogic : ConversionPairLogicBase
{
    public override string From => "pcd";
    public override string To => "tga";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Photo CD to TGA";
}
