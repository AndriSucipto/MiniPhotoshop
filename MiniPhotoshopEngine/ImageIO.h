#pragma once
#include <string>
#include "Image.h"

namespace ImageIO {

    // Membaca file gambar (PGM, PPM, BMP, RAW)
    Image LoadImage(const std::string& filename);

    // Menyimpan gambar ke file (otomatis tentukan format dari ekstensi)
    bool SaveImage(const std::string& filename, const Image& img);

    // Membaca file PGM
    Image LoadPGM(const std::string& filename);

    // Membaca file PPM
    Image LoadPPM(const std::string& filename);

    // Membaca file BMP
    Image LoadBMP(const std::string& filename);

    // Membaca file RAW (perlu width/height manual dari user)
    Image LoadRAW(const std::string& filename, int width, int height, int channels);

    // Menyimpan versi PGM/PPM
    bool SavePGM(const std::string& filename, const Image& img);
    bool SavePPM(const std::string& filename, const Image& img);
}
#pragma once
