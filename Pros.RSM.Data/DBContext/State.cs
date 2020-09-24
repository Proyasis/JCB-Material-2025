using System;
using System.Collections.Generic;

namespace Pros.RSM.Data.DBContext
{
    public partial class State
    {
        public State()
        {
            City = new HashSet<City>();
            Company = new HashSet<Company>();
            Customer = new HashSet<Customer>();
            Supplier = new HashSet<Supplier>();
            Trip = new HashSet<Trip>();
        }

        public byte RowKey { get; set; }
        public string StateName { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? ModifiedBy { get; set; }
        public string StateCode { get; set; }

        public virtual ICollection<City> City { get; set; }
        public virtual ICollection<Company> Company { get; set; }
        public virtual ICollection<Customer> Customer { get; set; }
        public virtual ICollection<Supplier> Supplier { get; set; }
        public virtual ICollection<Trip> Trip { get; set; }
    }
}
