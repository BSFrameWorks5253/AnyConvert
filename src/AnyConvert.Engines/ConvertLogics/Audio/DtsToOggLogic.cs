using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DTS → OGG.</summary>
public sealed class DtsToOggLogic : ConversionPairLogicBase
{
    public override string From => "dts";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DTS to OGG";
}
