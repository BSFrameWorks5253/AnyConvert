using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for Musepack → OGG.</summary>
public sealed class MpcToOggLogic : ConversionPairLogicBase
{
    public override string From => "mpc";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "Musepack to OGG";
}
