using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for CAF → OGG.</summary>
public sealed class CafToOggLogic : ConversionPairLogicBase
{
    public override string From => "caf";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "CAF to OGG";
}
