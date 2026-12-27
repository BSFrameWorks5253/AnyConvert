using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for WTV → MKA.</summary>
public sealed class WtvToMkaLogic : ConversionPairLogicBase
{
    public override string From => "wtv";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "WTV to MKA";
}
