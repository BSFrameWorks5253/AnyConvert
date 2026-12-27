using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for BIK → FLAC.</summary>
public sealed class BikToFlacLogic : ConversionPairLogicBase
{
    public override string From => "bik";
    public override string To => "flac";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "BIK to FLAC";
}
