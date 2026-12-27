using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PFM → TGA.</summary>
public sealed class PfmToTgaLogic : ConversionPairLogicBase
{
    public override string From => "pfm";
    public override string To => "tga";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PFM to TGA";
}
