#version 420 core

in vec2 vTexCoord;
in vec3 vNormal;
in float bright;

uniform float blendEffect;

out vec4 outputColor;

layout(binding = 0) uniform sampler2D texSampler;

vec3 sunDir = vec3(0.3,0.6,0.1);            //my imaginary sun

void main(){
    float dotProd = dot(normalize(vNormal),sunDir);
    outputColor = texture(texSampler, vTexCoord)*max(min(dotProd*1.7,1.7),0.5);

    vec4 newCol = outputColor;
    outputColor.r*=bright;
    outputColor.g*=bright*2.0;
    outputColor.b*=bright*4.0;

    outputColor = mix(newCol,outputColor,blendEffect);

    //if(outputColor.a<0.5) discard;
}