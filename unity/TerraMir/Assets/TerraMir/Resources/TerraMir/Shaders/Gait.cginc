// Step U800: the legs of an animal on its way (Core/Gait, Runtime/Gaits). texcoord1 of a corner: how far down its leg it is, when that leg's turn is, and which way the animal looks (along x and z);
// step: where the animal is in its step, how far a foot goes, how high it is lifted. All of it 0 for whatever does not walk.
#ifndef TERRAMIR_GAIT
#define TERRAMIR_GAIT

void Walk(inout appdata_full v, float4 step)
{
    float down = v.texcoord1.x, at = step.x + v.texcoord1.y;
    v.vertex.xz += v.texcoord1.zw * (sin(at) * step.y * down);
    v.vertex.y += max(0, cos(at)) * step.z * down * down;
}

#endif
