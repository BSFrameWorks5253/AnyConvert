using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for OPUS → M4B.</summary>
public sealed class OpusToM4bLogic : ConversionPairLogicBase
{
    public override string From => "opus";
    public override string To => "m4b";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "OPUS to M4B";
}
