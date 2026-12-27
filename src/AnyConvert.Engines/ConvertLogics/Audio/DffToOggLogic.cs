using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DFF → OGG.</summary>
public sealed class DffToOggLogic : ConversionPairLogicBase
{
    public override string From => "dff";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DFF to OGG";
}
