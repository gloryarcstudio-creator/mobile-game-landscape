// Step U1141: wood from close by. The picture of the planks was painted for houses as large as a thumb, and the settlers' houses have none at all: a step from the wall their paint was a sheet of plastic. There one sees
// the fibres run along the board, dark lines where the paint has sunk in, lighter and darker lengths. From the usual height nothing of this is reached.
#ifndef TERRAMIR_FIBRES
#define TERRAMIR_FIBRES
#include "Luck.cginc"
float _GroundFine;
float Weft(float2 p) { float2 c = floor(p), f = p - c; f = f * f * (3 - 2 * f); return lerp(lerp(Luck(c).x, Luck(c + float2(1, 0)).x, f.x), lerp(Luck(c + float2(0, 1)).x, Luck(c + float2(1, 1)).x, f.x), f.y); }
// how light it is there, about 1; uv: along the grain and across it, in tiles of the picture of the boards (Core/Planks); strength: .3 under paint, .6 bare wood, 0 none
float Fibres(float2 uv, float strength)
{
    float2 dx = ddx(uv), dy = ddy(uv); float wide = max(abs(dx.y), abs(dy.y)), light = 1, near = strength < .01 ? 0 : _GroundFine * (1 - smoothstep(.0045, .0110, wide));
    UNITY_BRANCH if (near > .004)
    {
        float2 q = uv * float2(5.5, 74); q.y += (Weft(uv * float2(3.1, 9)) - .5) * 5.2; float vein = Weft(q), hair = Weft(uv * float2(19, 210) + 31);
        light = 1 + ((vein - .5) * .34 + (hair - .5) * .20 * (1 - smoothstep(.0015, .0040, wide)) - .30 * smoothstep(.80, .97, vein)) * (.45 + .55 * strength) * near;
    }
    return light;
}
#endif
