#version 420 core

in flat int texID;

in vec2 vTexCoord;
in vec3 vNormal;

out vec4 outputColor;


layout(binding = 0) uniform sampler2D texSampler;

vec3 sunDir = vec3(0.3,0.7,0.4);            //my imaginary sun

void main(){
    float dotProd = dot(normalize(vNormal),sunDir);
    //outputColor = vec4(texID,0.0,0.0,1.0);
    float brightnessMod = (dotProd/2.0+0.5) * 1.2;
    outputColor = texture(texSampler, vTexCoord)*vec4(brightnessMod,brightnessMod,brightnessMod,1.0);
    if(outputColor.a<0.2) discard;
}