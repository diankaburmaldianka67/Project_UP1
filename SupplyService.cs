using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_UP
{
    public class SupplyService
    {
        public ObservableCollection<Supply> Supplies { get; }

        public SupplyService()
        {
            Supplies = new ObservableCollection<Supply>();
        }

        public void Add(Supply supply)
        {
            Supplies.Add(supply);
        }

        public void Remove(Supply supply)
        {
            Supplies.Remove(supply);
        }
    }
}
