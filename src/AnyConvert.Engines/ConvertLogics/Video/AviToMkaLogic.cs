using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for AVI → MKA.</summary>
public sealed class AviToMkaLogic : ConversionPairLogicBase
{
    public override string From => "avi";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "AVI to MKA";
}
