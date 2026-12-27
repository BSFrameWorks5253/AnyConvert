using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOV → OGG.</summary>
public sealed class MovToOggLogic : ConversionPairLogicBase
{
    public override string From => "mov";
    public override string To => "ogg";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOV to OGG";
}
