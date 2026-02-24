#version 420 core

in vec2 vTexCoord;
//in vec3 vNormal;

out vec4 outputColor;

layout(binding = 1) uniform samplerCube sky;

layout(binding = 0) uniform sampler2D dudv;

vec3 sunDir = vec3(0.3,0.6,0.1);            //my imaginary sun
//uniform float blend;

uniform float time;

float noise(vec2 pos){
    return fract(sin(dot(pos,vec2(12.9898,78.233)))*43758.5453);
}

void main(){
    //float dotProd = dot(normalize(vNormal),sunDir);
    vec4 dudvSample = texture(dudv,vTexCoord*20.0+vec2(time/2.0,time)/16.0);
    dudvSample -= texture(dudv,vTexCoord/4.0+vec2(-time/2.0,time/3.0)/16.0);
    vec3 samplePoint = normalize(vec3(dudvSample.x,1.0,dudvSample.y));
    outputColor = texture(sky, samplePoint);
    if(noise(vTexCoord)>0.8) discard;
}