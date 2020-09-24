using System;
using System.Collections.Generic;
using System.Text;

namespace Pros.RSM.Business.Models.ViewModels
{
    public interface IPaginationModel
    {
        long TotalRecords { get; set; }
        int PageIndex { get; set; }
        int PageSize { get; set; }
        string SortBy { get; set; }
        string SortOrder { get; set; }
    }
}
