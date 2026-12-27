using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WTV → M4B.</summary>
public sealed class WtvToM4bLogic : ConversionPairLogicBase
{
    public override string From => "wtv";
    public override string To => "m4b";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WTV to M4B";
}
