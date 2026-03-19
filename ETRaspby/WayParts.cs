using ETRaspby.Structs;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace ETRaspby
{

    public class WayParts
    {
        const float FactorStepper = 1000.0f;

        public int CurrentDataset { get; set; }

        public int ID { get; set; }

        public WaySteps[] Steps { get; set; }
        public WayAngle[] Angle { get; set; }
        public bool[] Done { get; set; }
        public bool[] Error { get; set; }

        public bool[] Coil_Act { get; set; }
        private WayPoints Points { get; set; }

        /// <summary>
        /// This Class calculates the Motor-Angle-Delta between each Point. 
        /// In Addition the Angle-Deltas are calculated in MotorSteps. 
        /// </summary>
        /// <param name="points"></param>
        public WayParts(WayPoints points)
        {
            //       X--[1]--->X---[4]--->X---[7]-->X
            //       |         |          |         |
            //      [0]      [2/3]      [5/6]      [8]
            //       |         |          |         |
            //       X         X          X         X
            //     init     source      dest       init
            //     
            //   Sequence of Positions correspond to the movement of the robot
            //   Coil Activation is set in Element: 3,4,5
            Points = points;

            Steps = new WaySteps[9];
            Angle = new WayAngle[9];
            Coil_Act = new bool[] {false, false, false, true, true, true, false, false, false};
            Done = new bool[] { false, false, false, false, false, false, false, false, false };
            Error = new bool[] { false, false, false, false, false, false, false, false, false };

            // Way 0
            deltaAng(out Angle[0], Points.PointsT123[0], Points.PointsT123[1]);

            // Way 1
            deltaAng(out Angle[1], Points.PointsT123[1], Points.PointsT123[2]);

            // Way 2
            deltaAng(out Angle[2], Points.PointsT123[2], Points.PointsT123[3]);

            // Way 3
            deltaAng(out Angle[3], Points.PointsT123[3], Points.PointsT123[4]);

            // Way 4
            deltaAng(out Angle[4], Points.PointsT123[4], Points.PointsT123[5]);

            // Way 5
            deltaAng(out Angle[5], Points.PointsT123[5], Points.PointsT123[6]);

            // Way 6
            deltaAng(out Angle[6], Points.PointsT123[6], Points.PointsT123[7]);

            // Way 7
            deltaAng(out Angle[7], Points.PointsT123[7], Points.PointsT123[8]);

            // Way 8
            deltaAng(out Angle[8], Points.PointsT123[8], Points.PointsT123[9]);

            // Convert all Angles in Steps
            for (int i = 0; i < 9; i++) {
                Ang_to_Steps(Angle[i], out Steps[i]);
            }
        }


        private void initAng(WayAngle ang) {
            ang.Motor1_Angle = 0;
            ang.Motor1_Angle = 0;
            ang.Motor1_Angle = 0;
        }

        private void deltaAng(out WayAngle delta, PositionAng source, PositionAng dest)
        {
            delta.Motor1_Angle = dest.Theta1_Pos - source.Theta1_Pos;
            delta.Motor2_Angle = dest.Theta2_Pos - source.Theta2_Pos;
            delta.Motor3_Angle = dest.Theta3_Pos - source.Theta3_Pos;
        }

        private void Ang_to_Steps(WayAngle angle, out WaySteps steps)
        {
            steps.Motor1_Steps = (int)(angle.Motor1_Angle * FactorStepper);
            steps.Motor2_Steps = (int)(angle.Motor2_Angle * FactorStepper);
            steps.Motor3_Steps = (int)(angle.Motor3_Angle * FactorStepper);


        }
    }
}
