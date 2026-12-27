using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WTV → M4V.</summary>
public sealed class WtvToM4vLogic : ConversionPairLogicBase
{
    public override string From => "wtv";
    public override string To => "m4v";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WTV to M4V";
}
