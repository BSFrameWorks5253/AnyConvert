using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MPEG → MKA.</summary>
public sealed class MpgToMkaLogic : ConversionPairLogicBase
{
    public override string From => "mpg";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MPEG to MKA";
}
