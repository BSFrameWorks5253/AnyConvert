using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for RAR → GZ.</summary>
public sealed class RarToGzLogic : ConversionPairLogicBase
{
    public override string From => "rar";
    public override string To => "gz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "RAR to GZ";
}
