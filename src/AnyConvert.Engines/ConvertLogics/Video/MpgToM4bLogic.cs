using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MPEG → M4B.</summary>
public sealed class MpgToM4bLogic : ConversionPairLogicBase
{
    public override string From => "mpg";
    public override string To => "m4b";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MPEG to M4B";
}
