using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for CUE (BIN/CUE disc image) → Minecraft world template.</summary>
public sealed class CueToMctemplateLogic : ConversionPairLogicBase
{
    public override string From => "cue";
    public override string To => "mctemplate";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "CUE (BIN/CUE disc image) to Minecraft world template";
}
