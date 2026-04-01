using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Boberhead;

public class BoberProperties
{
    public class Bober
    {
        public float phase1Hp = 800f;
        public float totalHp = 4000f;
    }

    public class LogBober
    {
        public float delay = 0.6f;
        public float speed = 500f;
        public int count = 30;
    }

    public class Waves
    {
        public float delay = 1.37f;
        public float radialIncreaseSpeed = 50f;
        public float horizontalSpeed = 180f;
        public int waveCount = 10;
        public float angleBetweenSticks = 15f;
        public float angleEmpty = 38f;
        public float angleSin = 8f;
    }

    public class Leaf
    {
        public float delay = 2.73f;
        public float ySpeed = 50f;
        public float windStrength = 100f;
        public float windSpeed = 1.23f;
        public List<int> leavesToSpawnParryable = [0];
        public List<float> possibleX = [-500f, -400f, -300f, -200f, -100f, 0f, 100f, 200f, 300f];
        public float xDiff = 50f;
    }
}
