using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for OGV → M4B.</summary>
public sealed class OgvToM4bLogic : ConversionPairLogicBase
{
    public override string From => "ogv";
    public override string To => "m4b";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "OGV to M4B";
}
