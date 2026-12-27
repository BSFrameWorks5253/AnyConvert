using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for TS → MOV.</summary>
public sealed class TsToMovLogic : ConversionPairLogicBase
{
    public override string From => "ts";
    public override string To => "mov";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "TS to MOV";
}
