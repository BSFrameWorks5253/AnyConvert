using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for USM → MOV.</summary>
public sealed class UsmToMovLogic : ConversionPairLogicBase
{
    public override string From => "usm";
    public override string To => "mov";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "USM to MOV";
}
