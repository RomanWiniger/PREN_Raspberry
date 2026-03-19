using ETRaspby.Structs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETRaspby
{
    public class WayPoints
    {
        public PositionCart[] PointsXYZ { get; set; }
        public PositionAng[] PointsT123 { get; set; }

        /// <summary>
        /// This class creates an Array of all Points the Endefector has to reach as a Sequence.
        /// the Property "PositionAng" represents the angle of each Motor for a specific point.
        /// </summary>
        /// <param name="xVal_curr"></param>  
        /// <param name="xVal_source"></param>
        /// <param name="xVal_dest"></param>
        /// <param name="yVal_curr"></param>
        /// <param name="yVal_source"></param>
        /// <param name="yVal_dest"></param>
        /// <param name="liftOffset"></param>
        /// <param name="zVal_table"></param>
        public WayPoints(float xVal_curr, float xVal_source, float xVal_dest, float yVal_curr, float yVal_source, float yVal_dest, float liftOffset, float zVal_table )
        {   
            //
            //      [1]------>[2/4]----->[5/7]---->[8]
            //       |         |          |         |
            //      [0]       [3]        [6]       [9]
            //     init     source      dest       init
            //     
            //   Sequence of Positions correspond to the movement of the robot
            //   

            PointsXYZ = new PositionCart[10];
            PointsT123 = new PositionAng[10];

            // Pos 0
            initPos(out PointsXYZ[0]);

            // Pos 1
            setPos(out PointsXYZ[1], PointsXYZ[0].X_Pos, PointsXYZ[0].Y_Pos, (PointsXYZ[0].Z_Pos+liftOffset));

            // Pos 2
            setPos(out PointsXYZ[2], xVal_source, xVal_source, (zVal_table + liftOffset));

            // Pos 3
            setPos(out PointsXYZ[3], xVal_source, xVal_source, zVal_table);

            // Pos 4
            setPos(out PointsXYZ[4], PointsXYZ[2].X_Pos, PointsXYZ[2].Y_Pos, PointsXYZ[2].Z_Pos);       //copy Pos 2

            // Pos 5
            setPos(out PointsXYZ[5], xVal_dest, xVal_dest, (zVal_table + liftOffset));

            // Pos 6
            setPos(out PointsXYZ[6], xVal_dest, xVal_dest, zVal_table);

            // Pos 7
            setPos(out PointsXYZ[7], PointsXYZ[5].X_Pos, PointsXYZ[5].Y_Pos, PointsXYZ[5].Z_Pos);       //copy Pos 5

            // Pos 8
            setPos(out PointsXYZ[8], PointsXYZ[1].X_Pos, PointsXYZ[1].Y_Pos, PointsXYZ[1].Z_Pos);       //copy Pos 1

            // Pos 9
            initPos(out PointsXYZ[9]);


            // Convert all Cartesian values in Angels
            for (int i = 0; i < 10; i++) {
                int status = Kinematics.Delta_CalcInverse(PointsXYZ[i].X_Pos, PointsXYZ[i].Y_Pos, PointsXYZ[i].Z_Pos, out float thet1, out float thet2, out float thet3);
                PointsT123[i].Theta2_Pos = thet1;
                PointsT123[i].Theta2_Pos = thet2;
                PointsT123[i].Theta3_Pos = thet3;
            }
        }

        private void initPos(out PositionCart pos) {
            pos.X_Pos = 0;
            pos.Y_Pos = 0;
            pos.Z_Pos = 0;
        }

        private void setPos(out PositionCart pos, float x, float y, float z)
        {
            pos.X_Pos = 0;
            pos.Y_Pos = 0;
            pos.Z_Pos = 0;
        }
    }
}
