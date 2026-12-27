using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WTV → MOV.</summary>
public sealed class WtvToMovLogic : ConversionPairLogicBase
{
    public override string From => "wtv";
    public override string To => "mov";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WTV to MOV";
}
