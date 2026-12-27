using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WTV → AVI.</summary>
public sealed class WtvToAviLogic : ConversionPairLogicBase
{
    public override string From => "wtv";
    public override string To => "avi";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WTV to AVI";
}
