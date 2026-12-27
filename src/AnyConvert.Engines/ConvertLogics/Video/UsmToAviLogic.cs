using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for USM → AVI.</summary>
public sealed class UsmToAviLogic : ConversionPairLogicBase
{
    public override string From => "usm";
    public override string To => "avi";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "USM to AVI";
}
