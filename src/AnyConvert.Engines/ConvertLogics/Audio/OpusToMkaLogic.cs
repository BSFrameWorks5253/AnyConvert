using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for OPUS → MKA.</summary>
public sealed class OpusToMkaLogic : ConversionPairLogicBase
{
    public override string From => "opus";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "OPUS to MKA";
}
