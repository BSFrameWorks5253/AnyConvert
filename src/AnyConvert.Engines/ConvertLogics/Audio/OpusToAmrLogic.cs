using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for OPUS → AMR.</summary>
public sealed class OpusToAmrLogic : ConversionPairLogicBase
{
    public override string From => "opus";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "OPUS to AMR";
}
