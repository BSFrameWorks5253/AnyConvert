using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for BIK → MKV.</summary>
public sealed class BikToMkvLogic : ConversionPairLogicBase
{
    public override string From => "bik";
    public override string To => "mkv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "BIK to MKV";
}
