using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLV → MKA.</summary>
public sealed class FlvToMkaLogic : ConversionPairLogicBase
{
    public override string From => "flv";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLV to MKA";
}
