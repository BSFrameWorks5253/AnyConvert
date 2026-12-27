using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for WMA → AAC.</summary>
public sealed class WmaToAacLogic : ConversionPairLogicBase
{
    public override string From => "wma";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "WMA to AAC";
}
