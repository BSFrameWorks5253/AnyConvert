using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DV → AVI.</summary>
public sealed class DvToAviLogic : ConversionPairLogicBase
{
    public override string From => "dv";
    public override string To => "avi";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DV to AVI";
}
