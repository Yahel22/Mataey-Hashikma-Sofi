using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ModelsMH.VieModels
{
    public class OrderSelectionViewModel
    {
        public List<SelectedProductViewModel> Items { get; set; }
            = new List<SelectedProductViewModel>();
    }

    public class SelectedProductViewModel
    {
        public int ProductID { get; set; }

        public int Amount { get; set; }
    }
}