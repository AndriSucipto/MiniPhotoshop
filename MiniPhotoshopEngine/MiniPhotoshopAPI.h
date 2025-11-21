#pragma once

#ifdef MINI_PHOTOSHOP_API_EXPORTS
#define API __declspec(dllexport)
#else
#define API __declspec(dllimport)
#endif

#ifdef __cplusplus
extern "C" {
#endif

	// Load / Save (PGM = grayscale, PPM = RGB)
	API void* MP_LoadImage(const char* filename); // returns pointer to Image (opaque)
	API bool  MP_SaveImage(const char* filename, void* image); // save, deduce format from ext

	// Info
	API int   MP_GetWidth(void* image);
	API int   MP_GetHeight(void* image);
	API int   MP_GetChannels(void* image);
	API unsigned char* MP_GetBuffer(void* image); // pointer to raw pixel data (owned by image)

	// Memory
	API void  MP_FreeImage(void* image);

	// Basic operations (in-place on the image buffer)
	API bool MP_ApplyGrayscale(void* image);       // convert RGB -> grayscale (if channels==3 => convert to 3-channel gray)
	API bool MP_ApplyNegative(void* image);        // invert pixels
	API bool MP_ApplyBrightness(void* image, int delta); // add delta to each channel (clamped)

#ifdef __cplusplus
}
#endif
