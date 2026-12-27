using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for IVF → M4B.</summary>
public sealed class IvfToM4bLogic : ConversionPairLogicBase
{
    public override string From => "ivf";
    public override string To => "m4b";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "IVF to M4B";
}
