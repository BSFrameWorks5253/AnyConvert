using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DV → MOV.</summary>
public sealed class DvToMovLogic : ConversionPairLogicBase
{
    public override string From => "dv";
    public override string To => "mov";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DV to MOV";
}
