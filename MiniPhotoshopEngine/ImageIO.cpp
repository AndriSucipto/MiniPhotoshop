#include "pch.h"
#include "ImageIO.h"
#include <fstream>
#include <sstream>
#include <iostream>

namespace ImageIO {

    Image LoadImage(const std::string& filename) {
        // Tentukan format berdasarkan ekstensi
        if (filename.ends_with(".pgm"))
            return LoadPGM(filename);
        if (filename.ends_with(".ppm"))
            return LoadPPM(filename);
        if (filename.ends_with(".bmp"))
            return LoadBMP(filename);

        // RAW perlu input manual, sementara return kosong
        return Image();
    }

    bool SaveImage(const std::string& filename, const Image& img) {
        if (filename.ends_with(".pgm"))
            return SavePGM(filename, img);
        if (filename.ends_with(".ppm"))
            return SavePPM(filename, img);

        return false;
    }

    // -----------------------
    // Format PGM - TO DO
    // -----------------------
    Image LoadPGM(const std::string& filename) {
        std::ifstream file(filename, std::ios::binary);
        if (!file.is_open()) {
            std::cout << "Gagal membuka file: " << filename << "\n";
            return Image();
        }

        std::string magic;
        file >> magic;

        if (magic != "P2" && magic != "P5") {
            std::cout << "Format PGM tidak dikenal\n";
            return Image();
        }

        // Lewati komentar
        char ch;
        file >> std::ws;
        ch = file.peek();
        while (ch == '#') {
            std::string dummy;
            std::getline(file, dummy);
            ch = file.peek();
        }

        int width, height, maxval;
        file >> width >> height >> maxval;
        file.get(); // skip newline

        Image img(width, height, 1); // grayscale

        if (magic == "P2") {
            // TEXT VERSION
            for (int i = 0; i < width * height; i++) {
                int pixel;
                file >> pixel;
                img.data[i] = static_cast<unsigned char>(pixel);
            }
        }
        else {
            // BINARY VERSION (P5)
            file.read(reinterpret_cast<char*>(img.data.data()), width * height);
        }

        file.close();
        return img;
    }


    bool SavePGM(const std::string& filename, const Image& img) {
        if (img.channels != 1) {
            std::cout << "SavePGM hanya untuk grayscale\n";
            return false;
        }

        std::ofstream file(filename, std::ios::binary);
        if (!file.is_open()) {
            std::cout << "Gagal menulis file: " << filename << "\n";
            return false;
        }

        // Tulis header P5 (binary)
        file << "P5\n";
        file << img.width << " " << img.height << "\n255\n";

        // Tulis pixel
        file.write(reinterpret_cast<const char*>(img.data.data()), img.width * img.height);

        file.close();
        return true;
    }


    // -----------------------
    // Format PPM - TO DO
    // -----------------------
    Image LoadPPM(const std::string& filename) {
        std::cout << "LoadPPM belum diimplementasi\n";
        return Image();
    }

    bool SavePPM(const std::string& filename, const Image& img) {
        std::cout << "SavePPM belum diimplementasi\n";
        return false;
    }

    // -----------------------
    // Format BMP - TO DO
    // -----------------------
    Image LoadBMP(const std::string& filename) {
        std::cout << "LoadBMP belum diimplementasi\n";
        return Image();
    }

    // -----------------------
    // Format RAW - TO DO
    // -----------------------
    Image LoadRAW(const std::string& filename, int width, int height, int channels) {
        std::cout << "LoadRAW belum diimplementasi\n";
        return Image();
    }

}
