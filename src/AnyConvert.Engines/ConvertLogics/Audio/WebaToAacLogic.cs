using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WEBA → AAC.</summary>
public sealed class WebaToAacLogic : ConversionPairLogicBase
{
    public override string From => "weba";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WEBA to AAC";
}
