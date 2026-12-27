using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M4S → 3GP.</summary>
public sealed class M4sToThreegpLogic : ConversionPairLogicBase
{
    public override string From => "m4s";
    public override string To => "3gp";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M4S to 3GP";
}
