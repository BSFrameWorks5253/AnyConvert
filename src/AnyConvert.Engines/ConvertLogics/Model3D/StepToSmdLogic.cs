using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for STEP → Studiomdl data (SMD).</summary>
public sealed class StepToSmdLogic : ConversionPairLogicBase
{
    public override string From => "step";
    public override string To => "smd";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "STEP to Studiomdl data (SMD)";
}
