using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DV → M4B.</summary>
public sealed class DvToM4bLogic : ConversionPairLogicBase
{
    public override string From => "dv";
    public override string To => "m4b";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DV to M4B";
}
