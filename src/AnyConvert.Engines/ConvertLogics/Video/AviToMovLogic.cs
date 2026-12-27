using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for AVI → MOV.</summary>
public sealed class AviToMovLogic : ConversionPairLogicBase
{
    public override string From => "avi";
    public override string To => "mov";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "AVI to MOV";
}
