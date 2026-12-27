using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for IVF → M4R.</summary>
public sealed class IvfToM4rLogic : ConversionPairLogicBase
{
    public override string From => "ivf";
    public override string To => "m4r";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "IVF to M4R";
}
