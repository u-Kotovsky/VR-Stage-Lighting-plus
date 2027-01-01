#define IF(a, b, c) lerp(b, c, step((fixed) (a), 0));

// Returns instanced _DMXChannel
uint getDMXChannel()
{
    return (uint) round(UNITY_ACCESS_INSTANCED_PROP(Props, _DMXChannel));  
}

#ifdef DMXTranslate
    uint getDMXTranslateChannel()
    {
        return (uint) round(UNITY_ACCESS_INSTANCED_PROP(Props, _DMXTranslateChannel));  
    }
    uint isDMXTranslateChannel()
    {
        return (uint) UNITY_ACCESS_INSTANCED_PROP(Props, _EnableDMXTranslateChannel);
    }
#endif

#ifndef LASER
    uint checkPanInvertY()
    {
        return (uint) UNITY_ACCESS_INSTANCED_PROP(Props, _PanInvert);
    }
    uint checkTiltInvertZ()
    {
        return (uint) UNITY_ACCESS_INSTANCED_PROP(Props, _TiltInvert);
    }
#endif

/**
 * Get DMX value by channel in texture
 * @param DMXChannel 
 * @param _DecodedTexture 
 * @return DMX value, range(0, 1) ex.: 0, 0.2 .. 1
 */
half getValueAtCoords(uint DMXChannel, sampler2D _DecodedTexture)
{
    uint channelIndex = DMXChannel;// - 1;

    if (channelIndex >= 16384) // 128*128 = 16384
        return 0.0h;

    uint x = channelIndex % 128; // todo: have a place for constant width/height of read texture, or use ST?
    uint y = channelIndex / 128;

    float u = (x + 0.5) / 128.0; // center of pixel
    float v = (y + 0.5) / 128.0;
    
    float4 decoded = tex2Dlod(_DecodedTexture, float4(u, v, 0, 0));
    return decoded.r; // r is either fallback or new dmx data
}

/**
 * Get DMX value by channel in texture
 * @param DMXChannel 
 * @param _Tex 
 * @return DMX value, range(0, 1) ex.: 0, 0.2 .. 1
 */
half getValueAtCoordsRaw(uint DMXChannel, sampler2D _Tex)
{
    return getValueAtCoords(DMXChannel, _Tex);
}

/////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////

#if defined(VOLUMETRIC_YES) || defined(PROJECTION_YES) || defined(FIXTURE_EMIT) || defined(FIXTURE_SHADOWCAST) || defined(VRSL_SURFACE) || defined(VRSL_FLARE)
    half getMinMaxPan()
    {
        return UNITY_ACCESS_INSTANCED_PROP(Props,_MaxMinPanAngle);
    }
    half getMinMaxTilt()
    {
        return UNITY_ACCESS_INSTANCED_PROP(Props,_MaxMinTiltAngle);
    }
    half getStartDMXChannel(int offset)
    {
        return UNITY_ACCESS_INSTANCED_PROP(Props, _DMXChannel) + offset;
    }
#endif

uint isDMX()
{
    return UNITY_ACCESS_INSTANCED_PROP(Props, _EnableDMX);
}

#ifndef LASER
    uint isStrobe()
    {
        return UNITY_ACCESS_INSTANCED_PROP(Props,_EnableStrobe);
    }

    uint instancedGOBOSelection()
    {
        return UNITY_ACCESS_INSTANCED_PROP(Props,_ProjectionSelection);
    }

    half getOffsetX()
    {
        return UNITY_ACCESS_INSTANCED_PROP(Props,_FixtureRotationX);
    }

    half getOffsetY()
    {
        return UNITY_ACCESS_INSTANCED_PROP(Props,_FixtureBaseRotationY);
    }

    half getStrobeFreq()
    {
        return UNITY_ACCESS_INSTANCED_PROP(Props,_StrobeFreq);
    }
#endif
half4 getEmissionColor()
{
    return UNITY_ACCESS_INSTANCED_PROP(Props,_Emission);
}

#ifndef LASER
    half getConeWidth()
    {
        return UNITY_ACCESS_INSTANCED_PROP(Props,_ConeWidth) - 1.0;
    }

    uint isGOBOSpin()
    {
        return UNITY_ACCESS_INSTANCED_PROP(Props,_EnableSpin);
    }

    half getConeLength()
    {
        return UNITY_ACCESS_INSTANCED_PROP(Props, _ConeLength);
    }
    half getMaxConeLength(uint DMXChannel)
    {
        #ifdef VOLUMETRIC_YES
        half mcl = UNITY_ACCESS_INSTANCED_PROP(Props, _MaxConeLength);
        return isDMX() == 1 && _EnableExtraChannels == 1 ? mcl + (getValueAtCoords(DMXChannel+1, _Udon_DMXGridRenderTexture) * 4) : mcl;
        #else
        return UNITY_ACCESS_INSTANCED_PROP(Props, _MaxConeLength);
        #endif
    }
#endif

half getGlobalIntensity()
{
    return lerp(1.0,UNITY_ACCESS_INSTANCED_PROP(Props, _GlobalIntensity), UNITY_ACCESS_INSTANCED_PROP(Props, _GlobalIntensityBlend));
}

half getFinalIntensity()
{
    return UNITY_ACCESS_INSTANCED_PROP(Props, _FinalIntensity);
}
#ifndef LASER
    half getStrobeOutputValue(uint dmxChannel)
    {
        half strobe = getValueAtCoords(dmxChannel, _Udon_DMXGridStrobeOutput);
        //check if we should even be strobing at all.
        strobe = IF(isDMX() == 1, strobe, 1);
        strobe = IF(isStrobe() == 1, strobe, 1);
            
        return strobe;
    }

    half GetStrobeOutput(uint DMXChannel)
    {
        //half phase = getValueAtCoordsRaw(DMXChannel + 6, _Udon_DMXGridStrobeTimer);
        //half status = getValueAtCoords(DMXChannel + 6, _Udon_DMXGridRenderTexture);

        half strobe = getValueAtCoords(DMXChannel + 6, _Udon_DMXGridStrobeOutput);
        //half strobe = (sin(phase));//Get sin wave
        //strobe = IF(strobe > 0.0, 1.0, 0.0);//turn to square wave
        //strobe = saturate(strobe);

        //strobe = IF(status > 0.2, strobe, 1); //minimum channel threshold set
        
        //check if we should even be strobing at all.
        strobe = IF(isDMX() == 1, strobe, 1);
        strobe = IF(isStrobe() == 1, strobe, 1);
        
        return strobe;
    }

    half GetStrobeOutputFiveCH(uint DMXChannel)
    {
        // half phase = getValueAtCoordsRaw(DMXChannel + 4, _Udon_DMXGridStrobeTimer);
        // half status = getValueAtCoords(DMXChannel + 4, _Udon_DMXGridRenderTexture);

        half strobe = getValueAtCoords(DMXChannel + 4, _Udon_DMXGridStrobeOutput);
        // strobe = IF(strobe > 0.0, 1.0, 0.0);//turn to square wave
        //strobe = saturate(strobe);

        // strobe = IF(status > 0.2, strobe, 1); //minimum channel threshold set
        
        //check if we should even be strobing at all.
        strobe = IF(isDMX() == 1, strobe, 1);
        strobe = IF(isStrobe() == 1, strobe, 1);
        
        return strobe;
    }

    half getDMXGoboSelection(uint DMXChannel)
    {
        half goboSelect = 30.0;

        #if defined(PROJECTION_MOVER) || defined (VOLUMETRIC_YES) 
            goboSelect = IF(UNITY_ACCESS_INSTANCED_PROP(Props, _LegacyGoboRange) > 0, 42.5, goboSelect);
        #endif

        uint value = round(((getValueAtCoords(DMXChannel + 11, _Udon_DMXGridRenderTexture))*255)/goboSelect);
        value = isDMX() > 0.0 ? value : instancedGOBOSelection();
        return clamp(value, 1, 8) -0.1;
    }

    half getGoboSpinSpeed (uint DMXChannel)
    {
        #if defined(PROJECTION_YES) || defined(VOLUMETRIC_YES)
            half status = getValueAtCoords(DMXChannel + 10, _Udon_DMXGridRenderTexture);
            half phase = getValueAtCoordsRaw(DMXChannel + 10, _Udon_DMXGridSpinTimer);
            phase = checkPanInvertY() == 1 ? -phase : phase;
            return status > 0.5 ? -phase * 4 : phase * 4;
        #endif
        return 0.0;
    }

    //function for getting the Intensity Value (Channel 6)
    half GetDMXIntensity(uint DMXChannel, half multiplier)
    {
        return getValueAtCoords(DMXChannel + 5, _Udon_DMXGridRenderTexture) * multiplier;
    }

    half GetDMXChannel(uint DMXChannel)
    {
        return getValueAtCoords(DMXChannel, _Udon_DMXGridRenderTexture);
    }

    /**
     * Convert coarse and fine to value
     * @param coarse 8bit
     * @param fine 8bit
     * @return 16bit value
     */
    half getDmxWithFine(half coarse, half fine)
    {
        // Calculate fine channel using bit shifting (ty happyrobot33!)
        uint inputValue = uint(round(coarse * 255.0));
        inputValue = inputValue << 8;
        uint fineValue = uint(round(fine * 255.0));
        inputValue = inputValue + fineValue;
        coarse = inputValue / 65535.;
        return coarse + (fine / 256.0);
    }

    /**
     * Get pan value in degrees by via start channel 0
     * With fine channel next to it
     * @param dmxChannel start channel
     * @return pan in degrees
     */
    half GetPanValue(uint dmxChannel)
    {
        half inputValue = getValueAtCoords(dmxChannel, _Udon_DMXGridRenderTextureMovement);

        #if defined(VOLUMETRIC_YES) || defined(PROJECTION_YES) || defined(FIXTURE_EMIT) || defined(FIXTURE_SHADOWCAST) || defined(VRSL_SURFACE) || defined(VRSL_FLARE)
            return IF(isDMX() == 1, ((getMinMaxPan() * 2) * (inputValue)) - getMinMaxPan(), 0.0);
        #else
            return IF(isDMX() == 1, ((_MaxMinPanAngle * 2) * (inputValue)) - _MaxMinPanAngle, 0.0);
        #endif
    }

    half getDmxTilt(uint dmxChannel)
    {
        half value = getValueAtCoords(dmxChannel, _Udon_DMXGridRenderTextureMovement);
        
        #if defined(VOLUMETRIC_YES) || defined(PROJECTION_YES) || defined(FIXTURE_EMIT) || defined(FIXTURE_SHADOWCAST) || defined(VRSL_SURFACE) || defined(VRSL_FLARE)
        return IF(isDMX() == 1, ((getMinMaxTilt() * 2) * value) - getMinMaxTilt(), 0.0);
        #else
        return IF(isDMX() == 1, ((_MaxMinTiltAngle * 2) * value) - _MaxMinTiltAngle, 0.0);
        #endif
    }

    /**
     * Get tilt value in degrees by via start channel 2
     * With fine channel next to it
     * @param dmxChannel start channel
     * @return tilt in degrees
     */
    half GetTiltValue(uint dmxChannel)
    {
        return getDmxTilt(dmxChannel + 2);
    }

    // Get color from DMX grid 
    half3 getDmxColorValue(uint dmxChannel, sampler2D tex)
    {
        half3 color = half3(0,0,0);

        color.r = getValueAtCoords(dmxChannel + 0, tex);
        color.g = getValueAtCoords(dmxChannel + 1, tex);
        color.b = getValueAtCoords(dmxChannel + 2, tex);
    
        return color;
    }

    //Function for getting the RGB Color Value (Channels 4, 5, and 6)
    half4 GetDMXColor(uint dmxChannel)
    {
        half3 color = getDmxColorValue(dmxChannel + 7, _Udon_DMXGridRenderTexture);

        #if defined(PROJECTION_YES)
            color.r *= _RedMultiplier;
            color.g *= _BlueMultiplier;
            color.b *= _GreenMultiplier;
        #endif

        return lerp(fixed4(0,0,0,1), half4(color,1), GetDMXIntensity(dmxChannel, _FixtureMaxIntensity));
    }

    // Get cone width from DMX grid (dmxOffset: 4)
    half getDMXConeWidth(uint DMXChannel) //Motor Speed Channel// CHANNEL 5
    {
        const half inputValue = getValueAtCoords(DMXChannel + 4, _Udon_DMXGridRenderTexture);
        const half DMXWidth = lerp(0, 5.5, inputValue) - 1.5;
        return IF(isDMX() == 1, DMXWidth, getConeWidth());
    }
#endif