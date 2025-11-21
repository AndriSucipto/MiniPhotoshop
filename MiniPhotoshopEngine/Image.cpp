#include "pch.h"
#include "Image.h"

Image::Image() {
    width = height = channels = 0;
    type = IMAGE_GRAYSCALE;
}

Image::Image(int w, int h, int c) {
    width = w;
    height = h;
    channels = c;
    type = (c == 1) ? IMAGE_GRAYSCALE : IMAGE_RGB;
    data.resize(w * h * c);
}

unsigned char Image::getPixel(int x, int y, int c) const {
    int index = (y * width + x) * channels + c;
    return data[index];
}

void Image::setPixel(int x, int y, unsigned char value, int c) {
    int index = (y * width + x) * channels + c;
    data[index] = value;
}

bool Image::isValid() const {
    return width > 0 && height > 0 && !data.empty();
}
