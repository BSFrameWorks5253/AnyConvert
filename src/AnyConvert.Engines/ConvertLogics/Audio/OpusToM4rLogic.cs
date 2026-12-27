using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for OPUS → M4R.</summary>
public sealed class OpusToM4rLogic : ConversionPairLogicBase
{
    public override string From => "opus";
    public override string To => "m4r";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "OPUS to M4R";
}
