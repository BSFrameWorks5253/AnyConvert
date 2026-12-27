using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for STEP → GLB.</summary>
public sealed class StepToGlbLogic : ConversionPairLogicBase
{
    public override string From => "step";
    public override string To => "glb";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "STEP to GLB";
}
