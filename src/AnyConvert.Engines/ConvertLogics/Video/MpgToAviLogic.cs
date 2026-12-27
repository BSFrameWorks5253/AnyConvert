using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MPEG → AVI.</summary>
public sealed class MpgToAviLogic : ConversionPairLogicBase
{
    public override string From => "mpg";
    public override string To => "avi";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MPEG to AVI";
}
