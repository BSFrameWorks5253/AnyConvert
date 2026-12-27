using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for IVF → 3GP.</summary>
public sealed class IvfToThreegpLogic : ConversionPairLogicBase
{
    public override string From => "ivf";
    public override string To => "3gp";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "IVF to 3GP";
}
