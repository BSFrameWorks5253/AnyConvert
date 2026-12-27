using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Audio;

/// <summary>Conversion logic script for DFF → OPUS.</summary>
public sealed class DffToOpusLogic : ConversionPairLogicBase
{
    public override string From => "dff";
    public override string To => "opus";
    public override FormatCategory Category => FormatCategory.Audio;
    public override string DisplayName => "DFF to OPUS";
}
