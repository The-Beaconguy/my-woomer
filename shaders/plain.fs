#version 330

in vec2 fragTexCoord;
in vec4 fragColor;

uniform sampler2D texture0;
uniform vec4 colDiffuse;
uniform float brightness;

out vec4 finalColor;

vec3 applyBrightness(vec3 c)
{
    return pow(c, vec3(exp2(-brightness)));
}

void main()
{
    vec4 texelColor = texture(texture0, fragTexCoord);
    texelColor.rgb = applyBrightness(texelColor.rgb);
    finalColor =  texelColor * colDiffuse;
}
