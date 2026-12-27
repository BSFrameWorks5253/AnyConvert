using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for CUE (BIN/CUE disc image) → Modrinth modpack.</summary>
public sealed class CueToMrpackLogic : ConversionPairLogicBase
{
    public override string From => "cue";
    public override string To => "mrpack";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "CUE (BIN/CUE disc image) to Modrinth modpack";
}
