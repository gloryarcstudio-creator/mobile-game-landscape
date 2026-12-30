// Step U1138: four numbers from 0 to 1 that belong to a square of the ground or to a block of space. The sum that stood here before threw large broken numbers about, and where the compiler had reckoned the square's
// neighbour in another order the last digit differed and with it the luck: a stone was cut by a ruler along the side of its square. These are whole numbers under 2 to the 23rd, which have no last digit to lose.
#ifndef TERRAMIR_LUCK
#define TERRAMIR_LUCK
float4 Perm(float4 x) { x=(x*34.+1.)*x; return x-289.*floor(x/289.); }
// p: whole numbers (Core/Crags.cs has the same sum)
float4 Luck(float2 p) { p=floor(p+.5); p-=289.*floor(p/289.); return frac((Perm(Perm(Perm(p.xxxx)+p.yyyy+float4(0.,1.,2.,3.))+float4(0.,67.,139.,211.))+.5)/289.); }
float4 Flake(float3 p) { p=floor(p+.5); p-=289.*floor(p/289.); return frac((Perm(Perm(Perm(Perm(p.xxxx)+p.yyyy)+p.zzzz+float4(0.,1.,2.,3.))+float4(0.,67.,139.,211.))+.5)/289.); }
#endif
