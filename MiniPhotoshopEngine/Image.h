#pragma once
#include <vector>
#include <string>

enum ImageType {
    IMAGE_BINARY,
    IMAGE_GRAYSCALE,
    IMAGE_RGB
};

class Image {
public:
    int width;
    int height;
    int channels; // 1 = grayscale, 3 = RGB
    ImageType type;

    std::vector<unsigned char> data; // buffer pixel

    Image();
    Image(int w, int h, int c);

    unsigned char getPixel(int x, int y, int c = 0) const;
    void setPixel(int x, int y, unsigned char value, int c = 0);

    bool isValid() const;
};
