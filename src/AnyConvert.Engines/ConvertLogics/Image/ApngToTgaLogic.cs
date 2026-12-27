using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for APNG → TGA.</summary>
public sealed class ApngToTgaLogic : ConversionPairLogicBase
{
    public override string From => "apng";
    public override string To => "tga";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "APNG to TGA";
}
