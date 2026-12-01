using UnrealBuildTool;

public class PrisonCafeteriaREDUXTarget : TargetRules
{
	public PrisonCafeteriaREDUXTarget(TargetInfo Target) : base(Target)
	{
		DefaultBuildSettings = BuildSettingsVersion.Latest;
		IncludeOrderVersion = EngineIncludeOrderVersion.Latest;
		Type = TargetType.Game;
		ExtraModuleNames.Add("PrisonCafeteriaREDUX");
	}
}
