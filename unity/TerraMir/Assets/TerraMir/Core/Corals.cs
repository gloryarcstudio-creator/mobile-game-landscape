// Step U746: the corals of the reef (Core/CoralReef). On the page they are a few sticks, a smooth cap and a round plate; here a thicket of forked branches with pale tips, a ball with winding
// ridges, and a fan that forks like a tree (step U1105: the same corals that grow on the heads of the reef, Core/Reefbeds). White, as the scene gives each its colour; as large as the exported ones and at the same place
// (Runtime/BuildingView takes these shapes).
using System;
using System.Collections.Generic;

namespace TerraMir.Core
{
    public static class Corals
    {
        public const string BRANCH = "krl_branch", BRAIN = "krl_brain", FAN = "krl_fan";
        public static bool Is(string type) => type == BRANCH || type == BRAIN || type == FAN;

        public static bool Shape(string type, List<double> pos, List<double> nor, List<double> col, List<int> tri)
        {
            if (!Is(type)) return false; Herds.Youngcoral(new Sculpt(pos, nor, col, tri), type); return true;
        }
    }
}
