#define _CRT_SECURE_NO_WARNINGS
#include "pch.h"

#include "MiniPhotoshopAPI.h"
#include "Image.h"
#include "ImageIO.h"

#include <string>
#include <algorithm>
#include <cctype>
#include <memory>

using namespace std;

// Helper: check extension lowercased
static string get_lower_ext(const string& path) {
    auto pos = path.find_last_of('.');
    if (pos == string::npos) return "";
    string ext = path.substr(pos);
    for (auto& c : ext) c = (char)tolower((unsigned char)c);
    return ext;
}

// MP_LoadImage: use ImageIO::LoadImage which supports PGM/PPM/BMP (as implemented)
void* MP_LoadImage(const char* filename) {
    if (!filename) return nullptr;
    string fname(filename);
    Image img = ImageIO::LoadImage(fname);
    if (!img.isValid()) return nullptr;
    // allocate a copy on heap and return pointer
    Image* p = new Image(img);
    return static_cast<void*>(p);
}

bool MP_SaveImage(const char* filename, void* image) {
    if (!filename || !image) return false;
    Image* p = static_cast<Image*>(image);
    string fname(filename);
    // delegate to ImageIO::SaveImage which inspects extension
    return ImageIO::SaveImage(fname, *p);
}

int MP_GetWidth(void* image) {
    if (!image) return 0;
    Image* p = static_cast<Image*>(image);
    return p->width;
}

int MP_GetHeight(void* image) {
    if (!image) return 0;
    Image* p = static_cast<Image*>(image);
    return p->height;
}

int MP_GetChannels(void* image) {
    if (!image) return 0;
    Image* p = static_cast<Image*>(image);
    return p->channels;
}

unsigned char* MP_GetBuffer(void* image) {
    if (!image) return nullptr;
    Image* p = static_cast<Image*>(image);
    if (p->data.empty()) return nullptr;
    return p->data.data();
}

void MP_FreeImage(void* image) {
    if (!image) return;
    Image* p = static_cast<Image*>(image);
    delete p;
}

// ---------- Basic operations ----------
// helper clamp
static inline unsigned char clamp_uc(int v) {
    if (v < 0) return 0;
    if (v > 255) return 255;
    return (unsigned char)v;
}

// Convert to grayscale. Behavior:
// - if image is grayscale (channels==1) -> no-op (return true)
// - if image is RGB (channels==3) -> compute luminosity gray and write as RGB gray (keep channels==3)
bool MP_ApplyGrayscale(void* image) {
    if (!image) return false;
    Image* p = static_cast<Image*>(image);
    if (!p->isValid()) return false;
    if (p->channels == 1) return true; // already grayscale

    if (p->channels >= 3) {
        int w = p->width;
        int h = p->height;
        int ch = p->channels;
        size_t total = (size_t)w * h * ch;
        // If channels > 3 (unlikely) we only process first 3 channels and copy gray to first 3
        for (size_t i = 0; i < (size_t)w * h; ++i) {
            size_t idx = i * ch;
            int r = p->data[idx + 0];
            int g = p->data[idx + 1];
            int b = p->data[idx + 2];
            int gray = (int)(0.299 * r + 0.587 * g + 0.114 * b + 0.5);
            unsigned char g8 = clamp_uc(gray);
            // write back to first 3 channels
            p->data[idx + 0] = g8;
            p->data[idx + 1] = g8;
            p->data[idx + 2] = g8;
            // if more channels exist (alpha), keep them unchanged
        }
        return true;
    }
    return false;
}

// Negative (invert). Supports both grayscale and RGB (applies to every channel)
bool MP_ApplyNegative(void* image) {
    if (!image) return false;
    Image* p = static_cast<Image*>(image);
    if (!p->isValid()) return false;
    int ch = p->channels;
    size_t total = (size_t)p->width * p->height * ch;
    for (size_t i = 0; i < total; ++i) {
        p->data[i] = (unsigned char)(255 - p->data[i]);
    }
    return true;
}

// Brightness: add delta to each channel (delta can be negative). Clamp to [0,255]
bool MP_ApplyBrightness(void* image, int delta) {
    if (!image) return false;
    Image* p = static_cast<Image*>(image);
    if (!p->isValid()) return false;
    int ch = p->channels;
    size_t total_pixels = (size_t)p->width * p->height;
    for (size_t i = 0; i < total_pixels; ++i) {
        size_t idx = i * ch;
        for (int c = 0; c < ch; ++c) {
            int v = (int)p->data[idx + c] + delta;
            p->data[idx + c] = clamp_uc(v);
        }
    }
    return true;
}
