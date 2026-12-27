using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for BIK → WEBM.</summary>
public sealed class BikToWebmLogic : ConversionPairLogicBase
{
    public override string From => "bik";
    public override string To => "webm";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "BIK to WEBM";
}
