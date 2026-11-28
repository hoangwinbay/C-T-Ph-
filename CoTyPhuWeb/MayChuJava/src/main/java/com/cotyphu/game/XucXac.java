package com.cotyphu.game;

import java.util.concurrent.ThreadLocalRandom;

public class XucXac {

    public int[] tungHaiXucXac() {
        int d1 = ThreadLocalRandom.current().nextInt(1, 7);
        int d2 = ThreadLocalRandom.current().nextInt(1, 7);
        return new int[]{d1, d2};
    }

    public boolean laXucXacDoi(int d1, int d2) {
        return d1 == d2;
    }
}
