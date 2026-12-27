using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DFF → AAC.</summary>
public sealed class DffToAacLogic : ConversionPairLogicBase
{
    public override string From => "dff";
    public override string To => "aac";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DFF to AAC";
}
