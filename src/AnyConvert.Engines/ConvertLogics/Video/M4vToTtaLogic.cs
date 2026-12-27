using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M4V → TTA.</summary>
public sealed class M4vToTtaLogic : ConversionPairLogicBase
{
    public override string From => "m4v";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M4V to TTA";
}
