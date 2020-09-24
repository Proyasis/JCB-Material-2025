using Pros.RSM.Business.Models.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Pros.RSM.Business.Interfaces
{
    public interface IExpenseTypeService
    {
        ExpenseTypeModel CreateExpenseType(ExpenseTypeModel model);
        ExpenseTypeModel UpdateExpenseType(ExpenseTypeModel model);
        List<ExpenseTypeModel> GetAllExpenseType(string searchText);
        ExpenseTypeModel GetExpenseTypeById(int? id);
        ExpenseTypeModel DeleteExpenseType(ExpenseTypeModel model);
        ExpenseTypeModel CheckExpenseTypeNameExists(ExpenseTypeModel model);

    }
}
