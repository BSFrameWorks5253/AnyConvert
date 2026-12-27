using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for AVI → M4V.</summary>
public sealed class AviToM4vLogic : ConversionPairLogicBase
{
    public override string From => "avi";
    public override string To => "m4v";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "AVI to M4V";
}
