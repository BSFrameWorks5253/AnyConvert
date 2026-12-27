using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for IVF → AVI.</summary>
public sealed class IvfToAviLogic : ConversionPairLogicBase
{
    public override string From => "ivf";
    public override string To => "avi";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "IVF to AVI";
}
