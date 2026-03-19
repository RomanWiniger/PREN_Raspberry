using System;

namespace ETRaspby
{
    internal class Kinematics
    {
        // robot geometry
        // (look at pics above for explanation)
        private const float e = 115.0f;     // end effector
        private const float f = 457.3f;     // base
        private const float re = 232.0f;
        private const float rf = 112.0f;

        // trigonometric constants
        private static readonly float sqrt3 = (float)Math.Sqrt(3.0);
        private const float pi = 3.141592653f;    // PI
        private static readonly float sin120 = sqrt3 / 2.0f;
        private const float cos120 = -0.5f;
        private static readonly float tan60 = sqrt3;
        private const float sin30 = 0.5f;
        private static readonly float tan30 = 1.0f / sqrt3;

        // forward kinematics: (theta1, theta2, theta3) -> (x0, y0, z0)
        // returned status: 0=OK, -1=non-existing position
        public static int Delta_CalcForward(float theta1, float theta2, float theta3,
                                            out float x0, out float y0, out float z0)
        {
            // default outputs in case of failure
            x0 = y0 = z0 = 0f;

            float t = (f - e) * tan30 / 2.0f;
            double dtr = pi / 180.0; // degrees to radians

            double t1 = theta1 * dtr;
            double t2 = theta2 * dtr;
            double t3 = theta3 * dtr;

            float y1 = -(t + rf * (float)Math.Cos(t1));
            float z1 = -rf * (float)Math.Sin(t1);

            float y2 = (t + rf * (float)Math.Cos(t2)) * sin30;
            float x2 = y2 * tan60;
            float z2 = -rf * (float)Math.Sin(t2);

            float y3 = (t + rf * (float)Math.Cos(t3)) * sin30;
            float x3 = -y3 * tan60;
            float z3 = -rf * (float)Math.Sin(t3);

            float dnm = (y2 - y1) * x3 - (y3 - y1) * x2;

            float w1 = y1 * y1 + z1 * z1;
            float w2 = x2 * x2 + y2 * y2 + z2 * z2;
            float w3 = x3 * x3 + y3 * y3 + z3 * z3;

            // x = (a1*z + b1)/dnm
            float a1 = (z2 - z1) * (y3 - y1) - (z3 - z1) * (y2 - y1);
            float b1 = -((w2 - w1) * (y3 - y1) - (w3 - w1) * (y2 - y1)) / 2.0f;

            // y = (a2*z + b2)/dnm;
            float a2 = -(z2 - z1) * x3 + (z3 - z1) * x2;
            float b2 = ((w2 - w1) * x3 - (w3 - w1) * x2) / 2.0f;

            // a*z^2 + b*z + c = 0
            float a = a1 * a1 + a2 * a2 + dnm * dnm;
            float b = 2.0f * (a1 * b1 + a2 * (b2 - y1 * dnm) - z1 * dnm * dnm);
            float c = (b2 - y1 * dnm) * (b2 - y1 * dnm) + b1 * b1 + dnm * dnm * (z1 * z1 - re * re);

            // discriminant
            double disc = (double)b * b - 4.0 * (double)a * c;
            if (disc < 0.0) return -1; // non-existing point

            z0 = -(float)(0.5 * ((double)b + Math.Sqrt(disc)) / a);
            x0 = (a1 * z0 + b1) / dnm;
            y0 = (a2 * z0 + b2) / dnm;
            return 0;
        }

        // inverse kinematics
        // helper functions, calculates angle theta1 (for YZ-plane)
        // returns 0 if OK, -1 if non-existing point
        private static int Delta_CalcAngleYZ(float x0, float y0, float z0, out float theta)
        {
            theta = 0f;

            float y1 = -0.5f * 0.57735f * f; // f/2 * tg 30
            y0 -= 0.5f * 0.57735f * e;       // shift center to edge

            // z = a + b*y
            float a = (x0 * x0 + y0 * y0 + z0 * z0 + rf * rf - re * re - y1 * y1) / (2.0f * z0);
            float b = (y1 - y0) / z0;

            // discriminant
            double d = -((double)(a + b * y1) * (a + b * y1)) + rf * (b * b * rf + rf);
            if (d < 0.0) return -1; // non-existing point

            float yj = (float)((y1 - a * b - Math.Sqrt(d)) / (b * b + 1.0));
            float zj = a + b * yj;

            double angle = 180.0 * Math.Atan(-zj / (y1 - yj)) / pi + ((yj > y1) ? 180.0 : 0.0);
            theta = (float)angle;
            return 0;
        }

        // inverse kinematics: (x0, y0, z0) -> (theta1, theta2, theta3)
        // returned status: 0=OK, -1=non-existing position
        public static int Delta_CalcInverse(float x0, float y0, float z0,
                                            out float theta1, out float theta2, out float theta3)
        {
            theta1 = theta2 = theta3 = 0f;
            int status = Delta_CalcAngleYZ(x0, y0, z0, out theta1);
            if (status == 0)
                status = Delta_CalcAngleYZ(x0 * cos120 + y0 * sin120, y0 * cos120 - x0 * sin120, z0, out theta2); // rotate coords to +120 deg
            if (status == 0)
                status = Delta_CalcAngleYZ(x0 * cos120 - y0 * sin120, y0 * cos120 + x0 * sin120, z0, out theta3); // rotate coords to -120 deg
            return status;
        }

    }

}