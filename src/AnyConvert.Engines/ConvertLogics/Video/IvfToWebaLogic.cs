using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for IVF → WEBA.</summary>
public sealed class IvfToWebaLogic : ConversionPairLogicBase
{
    public override string From => "ivf";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "IVF to WEBA";
}
