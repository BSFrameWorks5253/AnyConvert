using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M4S → WMV.</summary>
public sealed class M4sToWmvLogic : ConversionPairLogicBase
{
    public override string From => "m4s";
    public override string To => "wmv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M4S to WMV";
}
