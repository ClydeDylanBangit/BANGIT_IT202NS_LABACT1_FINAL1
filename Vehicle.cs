using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BANGIT_IT202NS_LABACT1_FINAL
{
    public class Vehicle
    {
        public string PlateNumber { get; set; }
        public string VehicleType { get; set; }
        public int HoursParked { get; set; }
        public string SlotNumber { get; set; }
        public string DiscountType { get; set; }

        // Rates Constants
        private const double CarRate = 50.0;
        private const double MotorcycleRate = 30.0;
        private const double VanRate = 70.0;
        private const double ServiceCharge = 20.0;
        private const double OvertimeRatePerHour = 15.0;


        public Vehicle(string plateNumber, string vehicleType, int hoursParked, string slotNumber, string discountType)
        {
            PlateNumber = plateNumber;
            VehicleType = vehicleType;
            HoursParked = hoursParked;
            SlotNumber = slotNumber;
            DiscountType = discountType;
        }


        public double CalculateStandardFee()
        {
            double rate = 0;
            switch (VehicleType)
            {
                case "Car": rate = CarRate; break;
                case "Motorcycle": rate = MotorcycleRate; break;
                case "Van": rate = VanRate; break;
            }
            return Math.Min(HoursParked, 8) * rate;
        }


        public double CalculateOvertimeFee()
        {
            if (HoursParked > 8)
            {
                return (HoursParked - 8) * OvertimeRatePerHour;
            }
            return 0;
        }

        public double GetServiceCharge()
        {
            return ServiceCharge;
        }

        public double CalculateTotalAmount()
        {
            double grossTotal = CalculateStandardFee() + CalculateOvertimeFee() + GetServiceCharge();
            double discountAmount = 0;

            if (DiscountType == "Senior Citizen")
            {
                discountAmount = grossTotal * 0.20; 
            }
            else if (DiscountType == "Employee")
            {
                discountAmount = grossTotal * 0.10; 
            }

            return grossTotal - discountAmount;
        }
    }
}
