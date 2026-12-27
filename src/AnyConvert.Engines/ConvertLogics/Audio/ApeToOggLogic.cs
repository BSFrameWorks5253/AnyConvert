using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for APE → OGG.</summary>
public sealed class ApeToOggLogic : ConversionPairLogicBase
{
    public override string From => "ape";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "APE to OGG";
}
