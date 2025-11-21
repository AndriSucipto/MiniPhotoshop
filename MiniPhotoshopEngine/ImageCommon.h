#pragma once
#include <vector>
#include <cstdint>
#include <algorithm>

struct Image {
    int width = 0;
    int height = 0;
    int channels = 0;       // 1 = grayscale (PGM), 3 = RGB (PPM)
    std::vector<unsigned char> data;
};

// Utility to clamp 0–255
inline unsigned char clamp255(int v) {
    if (v < 0) return 0;
    if (v > 255) return 255;
    return (unsigned char)v;
}
