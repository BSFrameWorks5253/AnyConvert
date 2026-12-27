using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DTS → AAC.</summary>
public sealed class DtsToAacLogic : ConversionPairLogicBase
{
    public override string From => "dts";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DTS to AAC";
}
