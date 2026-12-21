
#include "grains.h"

uint64_t square(uint8_t index)
{
    if (index == 0 || index > 64) {
        return 0;
    }

    uint64_t graos = 1;

 for (int i = 1; i < index; i++) {
        graos = graos * 2;
    }

    return graos;
}

uint64_t total(void)
{
    uint64_t soma = 0;

    for (int i = 1; i <= 64; i++) {
        soma += square(i);
    }

    return soma;
}
