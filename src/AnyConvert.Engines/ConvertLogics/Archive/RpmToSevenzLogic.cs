using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for RPM → 7Z.</summary>
public sealed class RpmToSevenzLogic : ConversionPairLogicBase
{
    public override string From => "rpm";
    public override string To => "7z";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "RPM to 7Z";
}
