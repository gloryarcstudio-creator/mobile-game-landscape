// The wind (the prototype's wind: its angle a and strength s) as the steam, the drying fish and the wind chimes feel it
// (steps U52, U53). Until the weather comes it keeps the angle it starts with and a middling strength (s .5).
namespace TerraMir.Core
{
    public sealed class Wind
    {
        public double A, S = .5;     // wind.a: where it blows to (x += sin a, z += cos a); wind.s: 0 calm .. 1 strong
    }
}
