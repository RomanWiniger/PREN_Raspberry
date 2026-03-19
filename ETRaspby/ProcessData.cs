using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ETRaspby
{
    /// <summary>
    /// Complete Dataset including Start and End-Position an MotorSteps.
    /// Feedback from controller (Tiny) will be written in Done/Error in "WayParts"
    /// </summary>
    public class ProcessData
    {
        public bool DataNew { get; set; }            // set: TCP Message received; reset: UART_Manger 
        public bool ReadoutActive { get; set; }      // set: UART_Manger; reset: UART_Manger
        public WayPoints WayPoints { get; set; }
        public WayParts WayParts { get; set; }
        public float RotationAng { get; set; }
        public float RotationSteps { get; set; }

        public void ProcessSequence(UART uart)
        {
            ReadoutActive = true;       // Data is beeing Processed
            DataNew = false;            // Reset when first read

            for (int i = 0; i < 9; i++)
            {
                ProcessDataset(i, uart);      // Send to TinyK22
            }

            ReadoutActive = false;       // Finished Processing Dataset
        }

        private void ProcessDataset(int nr_dataset, UART uart)
        {
            int stepsRotation = 0;    // TODO
            bool errorHandling = false;    // TODO
            while (true)
            {
                uart.Write(string.Format("start {0} {1} {2} {3} {4} {5}",   WayParts.Steps[nr_dataset].Motor1_Steps,
                                                                            WayParts.Steps[nr_dataset].Motor2_Steps,
                                                                            WayParts.Steps[nr_dataset].Motor3_Steps,
                                                                            stepsRotation,          // Todo
                                                                            WayParts.Coil_Act[nr_dataset],  // Todo: Was kommt da raus
                                                                            errorHandling           // Todo
                                                                )
                    );

                errorHandling = false;

                for (int i = 0; i <= 20; i++)               // Wait 20s for an answer from Tiny
                {                                           // If no answer -> ErrorHandling
                    if (WayParts.Done[nr_dataset]) {
                        return;                             // if Tiny sends "Done" end DatasetProcess()
                    }

                    if (WayParts.Error[nr_dataset]) {
                        Console.WriteLine("Error Feedback from Tiny");
                        errorHandling = true;
                        break;
                    }
                    if (i == 20)
                    {
                        Console.WriteLine("No answer from Tiny within 20s -> initiate ErrorHandling");
                        errorHandling = true;
                    }


                    Thread.Sleep(1000);
                }

            }
        }
    }
}
