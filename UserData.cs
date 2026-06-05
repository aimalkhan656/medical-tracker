using System;

namespace MedicalAnalysisApp
{
    public static class UserData
    {
        public static string Name { get; set; }
        public static string Gender { get; set; }
        public static DateTime DateOfBirth { get; set; }
        public static int SystolicPressure { get; set; }
        public static int DiastolicPressure { get; set; }
        public static int TotalCholesterol { get; set; }
        public static int HDL { get; set; }
        public static int LDL { get; set; }
        public static int RestingHeartRate { get; set; }
        public static string HeartRateDevice { get; set; }
        public static int HeartVolume { get; set; }
    }
}
