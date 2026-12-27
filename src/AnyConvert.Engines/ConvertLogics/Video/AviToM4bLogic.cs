using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for AVI → M4B.</summary>
public sealed class AviToM4bLogic : ConversionPairLogicBase
{
    public override string From => "avi";
    public override string To => "m4b";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "AVI to M4B";
}
