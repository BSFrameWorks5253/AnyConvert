using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for USM → M4R.</summary>
public sealed class UsmToM4rLogic : ConversionPairLogicBase
{
    public override string From => "usm";
    public override string To => "m4r";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "USM to M4R";
}
