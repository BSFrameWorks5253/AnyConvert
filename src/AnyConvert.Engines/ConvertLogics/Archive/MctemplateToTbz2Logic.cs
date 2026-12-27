using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for Minecraft world template → TAR.BZ2.</summary>
public sealed class MctemplateToTbz2Logic : ConversionPairLogicBase
{
    public override string From => "mctemplate";
    public override string To => "tbz2";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "Minecraft world template to TAR.BZ2";
}
