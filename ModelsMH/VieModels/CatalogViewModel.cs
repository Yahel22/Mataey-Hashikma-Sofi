using System.Collections.Generic;
using ModelsMH.Models;

namespace ModelsMH.VieModels
{
    public class CatalogViewModel
    {
        public List<Products> Products { get; set; } = new List<Products>();

        public int SelectedTypeID { get; set; }
    }
}