using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AMR → OGG.</summary>
public sealed class AmrToOggLogic : ConversionPairLogicBase
{
    public override string From => "amr";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AMR to OGG";
}
