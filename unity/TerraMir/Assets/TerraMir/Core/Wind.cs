// The wind (the prototype's wind: its angle a and strength s) as the steam, the drying fish and the wind chimes feel it
// (steps U52, U53). Step U79: the weather (Core/Weather.UpdateWind) gives it a new direction and strength now and then
// (ta, ts, every t seconds) and it turns toward them slowly; until then it keeps the angle it starts with and s .5.
namespace TerraMir.Core
{
    public sealed class Wind
    {
        public double A, S = .5;     // wind.a: where it blows to (x += sin a, z += cos a); wind.s: 0 calm .. 1 strong
        public double Ta, Ts = .5, T;   // wind.ta, wind.ts: what it turns toward; wind.t: seconds to the next change
    }
}
