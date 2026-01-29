using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fitness_TRACKER
{
    class clsActivity
    {
        private int aid;
        private string aname, met1, met2, met3, desc;

        public int ACTIVITYID
        {
            get
            {
                return aid;
            }
            set
            {
                aid = value;
            }
        }

        public string ACTIVITYNAME
        {
            get
            {
                return aname;
            }
            set
            {
                aname = value;
            }
        }

        public string METRIC1
        {
            get
            {
                return met1;
            }
            set
            {
                met1 = value;
            }
        }

        public string METRIC2
        {
            get
            {
                return met2;
            }
            set
            {
                met2 = value;
            }
        }

        public string METRIC3
        {
            get
            {
                return met3;
            }
            set
            {
                met3 = value;
            }
        }

        public string DESCRIPTION
        {
            get
            {
                return desc;
            }
            set
            {
                desc = value;
            }
        }
    }
}
