#ifndef TERRAMIR_COASTAL_WATER
#define TERRAMIR_COASTAL_WATER

// Positions are in metres, all pigments are in linear light.
float2 CoastSwellUV(float2 p, float t)
{
    return float2(.128*p.x+.083*p.y, -.063*p.x+.144*p.y) + float2(-.024*t,.010*t);
}
float2 CoastChopUV(float2 p, float t)
{
    return float2(.208*p.y-.051*p.x,.202*p.x+.095*p.y) + float2(.013*t,-.019*t);
}
float CoastBreaker(float depth, float phase)
{
    float life = frac(phase);
    float envelope = sin(3.14159265*life);
    float front = lerp(.57,.022,life);
    float width = .05 + .060*life;
    return envelope*envelope * (1.-smoothstep(width*.18,width,abs(depth-front)));
}

float4 ShadeCoast(float2 p, float t, float depth, float up, float detail, float tropic, float snow,
                  float3 swell, float3 chop, float3 coastColor, float3 oceanColor, float2 alphaRange, float opticalRange)
{
    float slopeX = ((swell.x-.5)*1.45 + (chop.y-.5)*.49)*detail;
    float slopeZ = ((swell.y-.5)*1.12 + (chop.x-.5)*.51)*detail;
    float optical = max(.01,opticalRange)*(1.+tropic*.12);
    float absorb = 1.-exp(-depth/optical);
    float shoal = .5+.24*sin(.53*p.x+.21*p.y)+.16*sin(.26*p.x-.43*p.y)+.10*sin(.27*p.y);
    // Turquoise shelf, peacock-blue channel and cobalt offshore water share one continuous depth ramp.
    float3 sandwater=coastColor*float3(.90,1.-.13*snow,1.+.055*snow);
    float3 shelf=lerp(float3(.008,.376,.39),float3(.011,.50,.41),shoal);
    float3 channel=lerp(float3(.006,.161,.32),float3(.011,.241,.374),shoal);
    float3 deep=oceanColor*float3(1.-.13*snow,1.-.18*snow,1.+.07*snow);
    float3 sea=lerp(sandwater,shelf,smoothstep(.04,.40,absorb));
    sea=lerp(sea,channel,smoothstep(.26,.72,absorb));
    sea=lerp(sea,deep,smoothstep(.58,.98,absorb));

    // Broad sky reflection changes across the swell. Limit its contrast in distant pixels.
    float rippleLight = (.62*slopeZ-.31*slopeX);
    sea *= 1.+.15*rippleLight;
    float reflection = (.026+.082*(1.-up)*(1.-up))*(.45+.55*smoothstep(-.27,.44,rippleLight));
    sea = lerp(sea,float3(.31,.53,.64),reflection);
    float crest = smoothstep(.34,.69,rippleLight)*detail;
    sea += float3(.012,.024,.027)*crest;
    // The light network belongs in sunlit shallows. Its strength decays toward deep water.
    float caustics = swell.z*(.44+.56*chop.z);
    float sandLight = caustics*exp(-1.85*depth)*smoothstep(.06,.27,depth)*detail;
    sea += float3(.078,.132,.089)*sandLight;
    // Slow refracted light follows the newly edited bottom along the edge of a bank.
    float shallowBand = smoothstep(.08,.38,depth)*(1.-smoothstep(.85,2.1,depth));
    float crossWave = sin(p.x*2.7 + p.y*1.6 + .83*t + 1.7*chop.x);
    float alongWave = sin(p.y*2.2 - p.x*.91 - .59*t + 1.5*swell.y);
    float filaments = 1.-smoothstep(.035,.22,abs(crossWave+.74*alongWave));
    sea += float3(.014,.032,.026)*filaments*shallowBand*detail;
    sea = lerp(sea, float3(.012,.43,.48), shallowBand*.085*(.5+.5*shoal));
    // A broad pulse travels inward and dissolves in pieces. It is not a permanent white outline.
    float along = .18*sin(.40*p.x+.15*p.y)+.11*sin(.17*p.x-.32*p.y);
    float phase = t*.16+along+(swell.x-.5)*.12;
    float tongues = smoothstep(.23,.66,.42*swell.x+.40*chop.y+.18*swell.z);
    float foam = (CoastBreaker(depth,phase)+.36*CoastBreaker(depth,phase+.48))*tongues;
    foam *= smoothstep(.0,.032,depth)*detail;
    sea = lerp(sea,float3(.63,.77,.71),foam*.73);
    float opacity = lerp(alphaRange.x,alphaRange.y,smoothstep(0.,.86,absorb));
    opacity = lerp(opacity, .84, .48*smoothstep(.04,.40,depth)*(1.-smoothstep(.85,1.8,depth)));
    opacity = max(opacity+.16*sandLight,foam*.64);
    return float4(sea,opacity*smoothstep(0.,.019,depth));
}
#endif
