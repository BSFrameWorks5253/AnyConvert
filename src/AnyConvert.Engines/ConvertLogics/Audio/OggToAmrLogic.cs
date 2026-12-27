using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for OGG → AMR.</summary>
public sealed class OggToAmrLogic : ConversionPairLogicBase
{
    public override string From => "ogg";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "OGG to AMR";
}
