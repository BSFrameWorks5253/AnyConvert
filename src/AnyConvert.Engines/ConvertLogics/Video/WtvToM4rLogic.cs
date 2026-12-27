using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WTV → M4R.</summary>
public sealed class WtvToM4rLogic : ConversionPairLogicBase
{
    public override string From => "wtv";
    public override string To => "m4r";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WTV to M4R";
}
