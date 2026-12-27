using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOV → WEBA.</summary>
public sealed class MovToWebaLogic : ConversionPairLogicBase
{
    public override string From => "mov";
    public override string To => "weba";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOV to WEBA";
}
