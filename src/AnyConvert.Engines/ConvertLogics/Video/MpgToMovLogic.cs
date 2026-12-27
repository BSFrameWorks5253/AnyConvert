using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MPEG → MOV.</summary>
public sealed class MpgToMovLogic : ConversionPairLogicBase
{
    public override string From => "mpg";
    public override string To => "mov";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MPEG to MOV";
}
