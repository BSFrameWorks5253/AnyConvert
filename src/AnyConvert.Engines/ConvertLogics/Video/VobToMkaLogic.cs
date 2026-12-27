using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for VOB → MKA.</summary>
public sealed class VobToMkaLogic : ConversionPairLogicBase
{
    public override string From => "vob";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "VOB to MKA";
}
