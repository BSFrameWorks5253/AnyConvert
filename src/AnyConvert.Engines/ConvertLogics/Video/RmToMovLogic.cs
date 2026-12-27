using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for RM → MOV.</summary>
public sealed class RmToMovLogic : ConversionPairLogicBase
{
    public override string From => "rm";
    public override string To => "mov";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "RM to MOV";
}
