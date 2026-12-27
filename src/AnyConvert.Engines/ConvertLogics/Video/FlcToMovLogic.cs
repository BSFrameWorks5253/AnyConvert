using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLIC → MOV.</summary>
public sealed class FlcToMovLogic : ConversionPairLogicBase
{
    public override string From => "flc";
    public override string To => "mov";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLIC to MOV";
}
