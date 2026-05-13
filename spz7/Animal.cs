using System;
using System.Collections.Generic;
using System.Text;

namespace spz7
{
    public class Animal
    {
        public string Name { get; set; }        
        public string Species { get; set; }     
        public string Breed { get; set; }        
        public int AgeMonths { get; set; }        
        public double Weight { get; set; }        
        public double DailyFoodCost { get; set; }
        public bool IsVaccinated { get; set; }  
        public bool IsPredator { get; set; }     

        public double GetYearlyFoodCost()
        {
            return DailyFoodCost * 365;
        }


        public Animal() { }

  
        public Animal(string name, string species, string breed, int ageMonths,
                      double weight, double dailyFoodCost, bool isVaccinated, bool isPredator)
        {
            Name = name;
            Species = species;
            Breed = breed;
            AgeMonths = ageMonths;
            Weight = weight;
            DailyFoodCost = dailyFoodCost;
            IsVaccinated = isVaccinated;
            IsPredator = isPredator;
        }
    }
}
