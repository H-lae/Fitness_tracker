using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fitness_TRACKER
{
    class clsGoals
    {
        private DateTime S_Date, E_Date;
        private int T_Calories;

        public DateTime Start_Date
        {
            get
            {
                return S_Date;
            }
            set
            {
                S_Date = value;
            }    
        }
        public DateTime End_Date
        {
            get
            {
                return E_Date;
            }
            set
            {
                E_Date = value;
            }
        }
        public int Target_Cal
        {
            get
            {
                return T_Calories;
            }
            set
            {
                T_Calories = value;
            }
        }
    }
}
