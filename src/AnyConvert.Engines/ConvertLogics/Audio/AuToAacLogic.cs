using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for AU → AAC.</summary>
public sealed class AuToAacLogic : ConversionPairLogicBase
{
    public override string From => "au";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "AU to AAC";
}
